using System;
using System.Collections.Generic;
using System.Linq;
using OpenTK.Mathematics;
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Manager;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Factories;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components.Shoots
{
    internal class ThreePointBurstShoot : Shoot
    {
        private float _min, _max;
        private float _width=15; // 間隔
        private float _numBullet=3; // 数
        public void SetRangeDirection(float min, float max)
        {
            _min = min;
            _max = max;
        }
        public void SetNumBullet(int nul)
        {
            _numBullet = nul;
        }
        public override void Fire()
        {
            // 基準となる角度
            float _degree = RandomManager.Instance.GetRandomFloat(_min, _max);

            float sumAngle = _width * _numBullet;
            for(int i = 0; i < _numBullet; i++)
            {
                Bullet bullet = CreateBullet(_degree - sumAngle/2 + i * _width);
            }
        }
    }
}
