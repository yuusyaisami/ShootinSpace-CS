using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base;
using OpenTK.Mathematics;
namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components
{


    public class HomingComponent : Component
    {
        private GameObject _target;
        private float _rotateSpeed = 200f;
        private float _homingDuration = 1.5f;
        private float _elapsedTime = 0f;
        private Bullet _bullet;

        public void Initialize(GameObject target, float rotateSpeed, float duration)
        {
            _target = target;
            _rotateSpeed = rotateSpeed;
            _homingDuration = duration;
            _bullet = GetOwner() as Bullet;
        }

        public override void Update()
        {
            if (_target == null || _elapsedTime >= _homingDuration)
            {
                //GetOwner().Destroy();
                return;
            }

            Vector3 direction = (_target.GetTransform().GlobalPosition - GetOwner().GetTransform().GlobalPosition).Normalized();
            Vector3 currentDirection = _bullet.GetDirection3();

            float angleDiff = Vector3.CalculateAngle(currentDirection, direction);
            float maxRotate = _rotateSpeed * SDLTimer.DeltaTime;

            if (angleDiff > maxRotate)
                direction = Vector3.Lerp(currentDirection, direction, maxRotate / angleDiff).Normalized();

            _bullet.SetDirection(new Vector2(direction.X, direction.Y));

            _elapsedTime += SDLTimer.DeltaTime;
        }
    }
}
