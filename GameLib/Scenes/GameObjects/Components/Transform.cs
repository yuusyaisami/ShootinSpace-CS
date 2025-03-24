using OpenTK.Mathematics;
using System;
using GameLib_CS.GameLib.Scenes.Canvases;
using GameLib_CS.GameLib.Scenes._Renderer;

namespace GameLib_CS.GameLib.Scenes.GameObjects.Components
{

    public class Transform : Component
    {
        // **ローカル座標**
        private Vector3 _localPosition = Vector3.Zero;
        private Vector3 _localRotation = Vector3.Zero;
        private Vector2 _localScale = Vector2.One;

        // **行列キャッシュ**
        private Matrix4 _cachedMatrix = Matrix4.Identity;
        private bool _isMatrixDirty = true; // **行列の更新が必要か**

        // **ワールド座標 (親から計算)**
        public Vector3 GlobalPosition => CalculateGlobalPosition();
        public Vector2 GlobalPosition2 => new Vector2(CalculateGlobalPosition().X, CalculateGlobalPosition().Y);
        public Vector3 GlobalRotation => CalculateGlobalRotation();
        public Vector2 GlobalScale => CalculateGlobalScale();

        // **ローカル座標の取得・設定**
        public Vector3 LocalPosition
        {
            get => _localPosition;
            set
            {
                _localPosition = value;
                MarkDirty();
            }
        }

        public Vector3 LocalRotation
        {
            get => _localRotation;
            set
            {
                _localRotation = value;
                MarkDirty();
            }
        }

        public Vector2 LocalScale
        {
            get => _localScale;
            set
            {
                _localScale = value;
                MarkDirty();
            }
        }

        // オブジェクトのサイズ（通常はテクスチャサイズなど）
        private Vector2 _size = Vector2.One;
        public Vector2 Size
        {
            get => _size;
            set
            {
                _size = value;
                MarkDirty();
            }
        }

        // ★ アンカーを追加（デフォルトはCenter）
        private Anchor _anchor = Anchor.Center;
        public Anchor Anchor
        {
            get => _anchor;
            set
            {
                _anchor = value;
                MarkDirty();
            }
        }

        // **親の Transform を取得**
        private Transform? GetParentTransform()
        {
            return GetOwner().GetParent()?.GetComponent<Transform>();
        }

        // **ワールド座標の計算**
        private Vector3 CalculateGlobalPosition()
        {
            Transform? parentTransform = GetParentTransform();
            return parentTransform != null ? parentTransform.GlobalPosition + _localPosition : _localPosition;
        }

        private Vector3 CalculateGlobalRotation()
        {
            Transform? parentTransform = GetParentTransform();
            return parentTransform != null ? parentTransform.GlobalRotation + _localRotation : _localRotation;
        }

        private Vector2 CalculateGlobalScale()
        {
            Transform? parentTransform = GetParentTransform();
            return parentTransform != null ? parentTransform.GlobalScale * _localScale : _localScale;
        }

        // **ピボットオフセットの計算**
        // アンカーに応じたオフセットを、サイズから算出します
        private Vector2 GetAnchorOffset()
        {
            float x = _anchor switch
            {
                Anchor.TopLeft or Anchor.MiddleLeft or Anchor.BottomLeft => 0f,
                Anchor.TopCenter or Anchor.Center or Anchor.BottomCenter => 0.5f,
                Anchor.TopRight or Anchor.MiddleRight or Anchor.BottomRight => 1f,
                _ => 0f
            };

            float y = _anchor switch
            {
                Anchor.TopLeft or Anchor.TopCenter or Anchor.TopRight => 0f,
                Anchor.MiddleLeft or Anchor.Center or Anchor.MiddleRight => 0.5f,
                Anchor.BottomLeft or Anchor.BottomCenter or Anchor.BottomRight => 1f,
                _ => 0f
            };

            return new Vector2(x, y);
        }


        // **ポジション・回転・スケールを設定**
        public void SetPosition(Vector3 position, bool isGlobal = true)
        {
            if (isGlobal)
            {
                Transform? parentTransform = GetParentTransform();
                _localPosition = parentTransform != null ? position - parentTransform.GlobalPosition : position;
            }
            else
            {
                _localPosition = position;
            }
            MarkDirty();
        }

        public void SetRotation(Vector3 rotation, bool isGlobal = true)
        {
            if (isGlobal)
            {
                Transform? parentTransform = GetParentTransform();
                _localRotation = parentTransform != null ? rotation - parentTransform.GlobalRotation : rotation;
            }
            else
            {
                _localRotation = rotation;
            }
            MarkDirty();
        }

        public void SetScale(Vector2 scale, bool isGlobal = true)
        {
            if (isGlobal)
            {
                Transform? parentTransform = GetParentTransform();
                _localScale = parentTransform != null ? scale / parentTransform.GlobalScale : scale;
            }
            else
            {
                _localScale = scale;
            }
            MarkDirty();
        }

        // **行列を取得（キャッシュ）**
        public Matrix4 GetMatrix4()
        {
            if (_isMatrixDirty)
            {
                RecalculateMatrix();
            }
            return _cachedMatrix;
        }

        private void RecalculateMatrix()
        {
            Vector3 globalPosition = GlobalPosition;
            Vector3 globalRotation = GlobalRotation;
            Vector2 globalScale = GlobalScale;

            Matrix4 scale = Matrix4.CreateScale(globalScale.X, globalScale.Y, 1f);
            Matrix4 rotation =
                Matrix4.CreateRotationZ(MathHelper.DegreesToRadians(globalRotation.Z)) *
                Matrix4.CreateRotationY(MathHelper.DegreesToRadians(globalRotation.Y)) *
                Matrix4.CreateRotationX(MathHelper.DegreesToRadians(globalRotation.X));
            Matrix4 translation = Matrix4.CreateTranslation(globalPosition);

            _cachedMatrix = scale * rotation * translation;
            _isMatrixDirty = false;
        }






        // **行列を再計算するフラグを設定**
        private void MarkDirty()
        {
            _isMatrixDirty = true;
            // **子オブジェクトも影響を受けるため、再帰的にフラグを設定**
            foreach (var child in GetOwner().GetChildren())
            {
                Transform? childTransform = child.GetComponent<Transform>();
                if (childTransform != null)
                {
                    childTransform.MarkDirty();
                }
            }
        }
    }
}
