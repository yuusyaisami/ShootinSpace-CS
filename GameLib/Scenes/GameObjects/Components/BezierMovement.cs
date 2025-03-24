using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.GameLib.Utility;
using OpenTK.Mathematics;

namespace GameLib_CS.GameLib.Scenes.GameObjects.Components
{

    public class BezierMovementComponent : Component
    {
        private Vector2 _p0, _p1, _p2;
        private float _speed; // ピクセル / 秒
        private float _t;     // 曲線の進行度（0〜1）

        private float _estimatedLength; // 曲線の全長
        private Collider _collider;

        public void Initialize(Vector2 p0, Vector2 p1, Vector2 p2, float speed)
        {
            _p0 = p0;
            _p1 = p1;
            _p2 = p2;
            _speed = speed;
            _t = 0f;

            _estimatedLength = BezierUtility.EstimateLength(p0, p1, p2);
            _collider = GetOwner().GetComponent<Collider>();
        }

        public override void Update()
        {
            base.Update();

            // 曲線上の進行度を速度ベースで進める
            float deltaDistance = _speed * SDLTimer.DeltaTime;
            float deltaT = deltaDistance / _estimatedLength;
            _t += deltaT;

            // Clampして終端を検知
            float tClamped = MathHelper.Clamp(_t, 0f, 1f);

            Vector2 pos = BezierUtility.Quadratic(_p0, _p1, _p2, tClamped);
            Vector2 dir = BezierUtility.QuadraticDerivative(_p0, _p1, _p2, tClamped).Normalized();

            GetOwner().GetTransform().LocalPosition = new Vector3(pos.X, pos.Y, 0f);

            // 物理連携（Colliderに速度を与える）
            if (_collider != null)
            {
                _collider.Velocity = new Vector3(dir.X, dir.Y, 0f) * _speed;
            }

            // 曲線終端に到達したら削除（または後続へ）
            if (_t >= 1f)
            {
                // 完全にベジェ終わったので、今の速度は維持されつつこのコンポーネントを終了
                GetOwner().RemoveComponent<BezierMovementComponent>();
            }
        }

    }


}
