using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using OpenTK.Mathematics;
using SDL2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.GameLib.Scenes.GameObjects
{
    public class Camera : GameObject
    {
        private Matrix4 _projection;
        private Matrix4 _view;
        private Vector2 _viewportSize;
        private float _zoom = 1.0f;
        private float _fov = 60f;
        private float _depthNear = 0.1f;
        private float _depthFar = 10000f;

        public InputAction mouseAction = InputManager.Instance.GetAction("Select");

        public Camera() : base()
        {
            _viewportSize = new Vector2(1920, 1080);
            _projection = Matrix4.CreatePerspectiveFieldOfView(
                MathHelper.DegreesToRadians(60.0f),
                1920f / 1080f,
                _depthNear, _depthFar
            );

            float Z = (float)((_viewportSize.Y / 2f) / Math.Tan(MathHelper.DegreesToRadians(_fov / 2f)));

            _view = Matrix4.LookAt(
                new Vector3(0.0f, 0.0f, 0.0f), // カメラ位置
                Vector3.Zero,
                new Vector3(0.0f, 1.0f, 0.0f) // **Y 軸の向きを反転**
            );
            GetTransform().LocalPosition = new Vector3(0f, 0f, -Z);
            UpdateProjection();
            UpdateView();

        }

        private void UpdateProjection()
        {
            // _projection = Matrix4.CreateOrthographicOffCenter(0, _viewportSize.X, _viewportSize.Y, 0, -1, 1);

            
        }

        private void UpdateView()
        {
            Vector3 position = GetComponent<Transform>().GlobalPosition;
            Vector3 forward = new Vector3(0, 0, 1);
            // カメラの回転を考慮する場合は回転も含める
            Matrix4 rotationMatrix = Matrix4.CreateRotationX(MathHelper.DegreesToRadians(GetComponent<Transform>().GlobalRotation.X)) *
                                     Matrix4.CreateRotationY(MathHelper.DegreesToRadians(GetComponent<Transform>().GlobalRotation.Y)) *
                                     Matrix4.CreateRotationZ(MathHelper.DegreesToRadians(GetComponent<Transform>().GlobalRotation.Z));
            Vector3 cameraDirection = Vector3.TransformVector(forward, rotationMatrix);

            _view = Matrix4.LookAt(
            position, // **カメラの位置**
            position + cameraDirection, // **カメラの正面方向**
            new Vector3(0.0f, 1.0f, 0.0f)); // **Y軸方向**
            _view *= Matrix4.CreateScale(-1.0f, 1.0f, 1.0f);
        }

        public void SetViewportSize(Vector2 size)
        {
            _viewportSize = size;
            UpdateProjection();
        }

        public void SetZoom(float zoom)
        {
            _zoom = Math.Clamp(zoom, 0.1f, 10f);
            UpdateProjection();
        }

        public override void Render()
        {
            UpdateView();
            // **シーン内の全オブジェクトから `Sprite` を持つものを取得**
            var visibleSprites = GetScene().GetAllGameObjects()
                .Select(obj => obj.GetComponent<Sprite>())
                .Where(sprite => sprite != null && sprite.GetOwner().IsVisible)
                .ToList();

            // **描画順を決定**
            var sortedSprites = visibleSprites
                .OrderBy(sprite => sprite.GetLayer())  // **レイヤーでソート**
                .ThenBy(sprite => -sprite.GetOwner().GetTransform().GlobalPosition.Z) // **Z座標でソート**
                .ThenBy(sprite => sprite.GetOwner().GetTransform().GlobalPosition.Y) // **Y座標でソート**
                .ToList();
            // 毎フレームの開始時
            RendererManager.Instance.ClearInstances();
            // **描画**
            foreach (var sprite in sortedSprites)
            {
                if(sprite.IsActive)
                    sprite.Render();

            }
            // 最後にまとめて描画
            RendererManager.Instance.RenderAll(_projection, _view);
        }

        // **ワールド座標 → スクリーン座標**
        public Vector2 WorldToScreen(Vector3 worldPosition)
        {
            Vector3 cameraPosition = GetComponent<Transform>().GlobalPosition;
            Vector3 relativePosition = worldPosition - cameraPosition;
            relativePosition *= _zoom;

            return new Vector2(
                (_viewportSize.X / 2) + relativePosition.X,
                (_viewportSize.Y / 2) - relativePosition.Y // Y軸反転
            );
        }

        // **スクリーン座標 → ワールド座標**
        public Vector3 ScreenToWorld(Vector2 screenPosition, float depth = 0.0f)
        {
            // **NDC (Normalized Device Coordinates) に変換**
            Vector4 ndcPos = new Vector4(
                (screenPosition.X / _viewportSize.X) * 2.0f - 1.0f,  // スクリーン座標を [-1, 1] に正規化
                1.0f - (screenPosition.Y / _viewportSize.Y) * 2.0f,  // OpenGLはY軸が逆
                depth * 2.0f - 1.0f,  // デフォルトの深度 (0.0 はカメラ前面, 1.0 は遠く)
                1.0f
            );

            // **逆行列を計算**
            Matrix4 invProjection = _projection.Inverted();
            Matrix4 invView = _view.Inverted();

            // **NDC → クリップ座標**
            Vector4 clipPos = invProjection * ndcPos;
            clipPos /= clipPos.W;  // 透視変換後のW成分で割る

            // **ワールド座標を取得**
            Vector4 worldPos = invView * clipPos;

            return new Vector3(worldPos.X, worldPos.Y, worldPos.Z);
        }
        // **スクリーン座標 → ワールド座標** (UI)
        public Vector3 ScreenToWorld(Vector2 screenPosition)
        {
            Vector3 cameraPosition = GetComponent<Transform>().GlobalPosition;
            Vector3 worldPosition = new Vector3(
                (screenPosition.X - (_viewportSize.X / 2)) / _zoom,
                -(screenPosition.Y - (_viewportSize.Y / 2)) / _zoom, // Y軸反転
                0
            );

            return worldPosition + cameraPosition;
        }
        public Vector3 ScreenToRayDirection(Vector2 screenPos)
        {
            // 0. スクリーンサイズとviewPortSizeをスケールする
            screenPos = screenPos*(_viewportSize / WindowManager.GetWindowSize());

            // 1. スクリーン座標を [-1, 1] の正規化デバイス座標 (NDC) に変換
            float ndcX = (screenPos.X / _viewportSize.X) * 2.0f - 1.0f;
            float ndcY = 1.0f - (screenPos.Y / _viewportSize.Y) * 2.0f; // OpenGLはY軸が逆

            // 2. カメラ空間でのレイ方向を計算
            float aspect = _viewportSize.X / _viewportSize.Y;
            float tanFov = MathF.Tan(MathHelper.DegreesToRadians(_fov / 2));

            // **Z軸の向きを-1.0にする (カメラは -Z 方向を向いている)**
            Vector3 rayDirCamera = new Vector3(ndcX * aspect * tanFov, ndcY * tanFov, -1.0f).Normalized();

            // 3. ビュー行列の逆行列を取得
            Matrix4 invView = _view.Inverted();

            // 4. カメラ空間のレイをワールド空間に変換
            Vector3 rayDirWorld = Vector3.TransformNormal(rayDirCamera, invView);

            return rayDirWorld.Normalized();
        }








        public void DetectPoint(Vector2 screenPosition, float maxDistance)
        {
            Vector3 origin = GetComponent<Transform>().GlobalPosition;
            Vector3 direction = ScreenToRayDirection(screenPosition);

            foreach (var obj in GetScene().GetAllGameObjects())
            {
                Clickable clickable = obj.GetComponent<Clickable>();
                if (clickable != null)
                {
                    clickable.OnSetRay(origin, direction);
                }
            }
        }


        public override void Update()
        {
            base.Update();
            int x, y;
            SDL.SDL_GetMouseState(out x, out y);
            DetectPoint(new Vector2(x, y), 5000);
        }

    }
}
