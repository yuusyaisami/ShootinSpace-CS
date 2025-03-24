using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.CommonObjects
{
    public class DriftBullet : Component
    {
        private float _rotateSpeedDeg = 30f; // 毎秒30度
        private bool _clockwise = true;
        private bool _randomOffset = false;

        private Vector2 _velocity;
        private Collider _collider;

        public DriftBullet SetRotateSpeed(float degPerSecond)
        {
            _rotateSpeedDeg = degPerSecond;
            return this;
        }

        public DriftBullet SetClockwise(bool clockwise)
        {
            _clockwise = clockwise;
            return this;
        }

        public DriftBullet EnableRandomInitialRotation(bool enable)
        {
            _randomOffset = enable;
            return this;
        }

        public override void Start()
        {
            base.Start();
            _collider = GetOwner().GetComponent<Collider>();
            if (_collider == null)
            {
                Console.WriteLine("[DriftBulletComponent] Colliderが見つかりません");
                GetOwner().Destroy();
                return;
            }

            _velocity = _collider.Velocity.Xy;

            if (_randomOffset)
            {
                float angle = Random.Shared.NextSingle() * 360f;
                _velocity = RotateVector(_velocity, MathHelper.DegreesToRadians(angle));
            }
        }

        public override void Update()
        {
            base.Update();

            float deltaAngle = _rotateSpeedDeg * SDLTimer.DeltaTime;
            if (!_clockwise) deltaAngle = -deltaAngle;

            _velocity = RotateVector(_velocity, MathHelper.DegreesToRadians(deltaAngle));
            if(_collider != null)
            _collider.Velocity = new Vector3(_velocity.X, _velocity.Y, 0f);
        }

        private Vector2 RotateVector(Vector2 vec, float angleRad)
        {
            float cos = MathF.Cos(angleRad);
            float sin = MathF.Sin(angleRad);
            return new Vector2(
                vec.X * cos - vec.Y * sin,
                vec.X * sin + vec.Y * cos
            );
        }
    }
}
