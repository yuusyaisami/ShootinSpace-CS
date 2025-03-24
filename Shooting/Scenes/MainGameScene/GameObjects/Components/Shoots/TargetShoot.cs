using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Factories;
using System;
using System.Collections.Generic;
using System.Linq;
using OpenTK.Mathematics;   
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Scenes.GameObjects;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components.Shoots
{
    internal class TargetShoot : Shoot
    {
        public GameObject _target;
        public void SetTarget(GameObject target)
        {
            _target = target;
        }
        public override void Fire()
        {
            Vector2 dir = new Vector2(
                _target.GetTransform().GlobalPosition.X - GetOwner().GetTransform().GlobalPosition.X,
                _target.GetTransform().GlobalPosition.Y - GetOwner().GetTransform().GlobalPosition.Y
                );
            Bullet bullet = CreateBullet(dir);
        }
    }
}
