using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components.Shoots;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using OpenTK.Mathematics;
using System.Threading.Tasks;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Bullets;

namespace GameLib_CS.Shooting.Scenes.NewGameScene.GameObjects.Enemies
{
    internal class BezierEnemy : Enemy
    {
        private BezierShoot _bezierShoot;
        private int _pattern = 0;
        public override void Load()
        {
            base.Load();
            _bezierShoot = AddShoot<BezierShoot>();
            _bezierShoot.SetBulletCount(20);
            _bezierShoot.SetFireDelay(0.05f);
            _bezierShoot.SetCreateDelay(0.05f);
            _bezierShoot.SetBezierPoints((new OpenTK.Mathematics.Vector2(0, 0), new OpenTK.Mathematics.Vector2(1920, 0), new OpenTK.Mathematics.Vector2(1920, 1080)));
            _bezierShoot.SetBullet<Energy1Bullet>();
            _bezierShoot.SetColor(Color4.YellowGreen);
        }
        public void SetLine(Vector2 control, Vector2 endPos)
        {
            _bezierShoot.SetBezierPoints((GetTransform().GlobalPosition.Xy, control, endPos));
        }
        public void SetLine(Vector2 start, Vector2 control, Vector2 endPos)
        {
            _bezierShoot.SetBezierPoints((start, control, endPos));
        }
        public void SetBulletDirection(Vector2 direction, bool clockwise)
        {
            _bezierShoot.SetBulletDirection(direction);
            _bezierShoot.SetClockwise(clockwise);
        }

        public void SetPattern(int pattern)
        {
            _pattern = pattern;
        }
        

    }
}
