
using GameLib_CS.GameLib.Manager;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Factories;
using OpenTK.Mathematics;
using System.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components.Shoots
{
    internal class RandomShoot : Shoot
    {
        private float _minAngle = 0f;
        private float _maxAngle = 360f;
        private int _bulletCount = 10; // 一度に発射する弾数
        private int _bulletTime = 1;
        private float _bulletTimeInterval = 0.25f;

        public void SetAngleRange(float minAngle, float maxAngle)
        {
            _minAngle = minAngle;
            _maxAngle = maxAngle;
        }

        public void SetBulletCount(int count)
        {
            _bulletCount = count;
        }
        public void SetTime(int time, float interval)
        {
            _bulletTime = time;
            _bulletTimeInterval = interval;
        }

        public override void Fire()
        {
            StartCoroutine(FireCoroutine());
        }
        public IEnumerator FireCoroutine()
        {
            int count = 0;
            Vector2 ownerPos = new Vector2(GetOwner().GetTransform().GlobalPosition.X, GetOwner().GetTransform().GlobalPosition.Y);
            while (count < _bulletTime)
            {
                count++;
                for (int i = 0; i < _bulletCount; i++)
                {
                    float angle = RandomManager.Instance.GetRandomFloat(_minAngle, _maxAngle);
                    float radian = MathHelper.DegreesToRadians(angle);
                    Vector2 dir = new Vector2(MathF.Cos(radian), MathF.Sin(radian));
                    Bullet bullet = CreateBullet(dir);
                    Vector2 randomPos = RandomManager.Instance.GeneratePointInCircle(0, 0, 500f, 1);
                    bullet.GetTransform().LocalPosition = new Vector3(ownerPos.X + randomPos.X, ownerPos.Y + randomPos.Y, 0f);
                }
                yield return new WaitForSeconds(_bulletTimeInterval);
            }
        }
    }
}
