using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using OpenTK.Mathematics;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components.Shoots
{
    internal class DoubleShoot : Shoot
    {
        private float _angle = 0;
        private float _num = 1;
        public override void Load()
        {
            base.Load();

        }
        public void SetAngle(float angle)
        {
            _angle = angle;
        }
        public void SetNum(float num)
        {
            _num = num;
        }
        public override void Fire()
        {
            for(int i = 0; i < _num; i++)
            {
                Bullet bullet = CreateBullet(0);
                bullet.GetTransform().LocalPosition = new Vector3(bullet.GetTransform().LocalPosition.X,bullet.GetTransform().LocalPosition.Y + (15f * (i - _num/2)), 0f);
            }

        }
    }
}
