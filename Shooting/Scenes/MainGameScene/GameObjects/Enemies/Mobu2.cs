using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Bullets;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components.Shoots;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Factories;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Enemies
{
    internal class Mobu2 : Enemy
    {
        private CoroutineManager _cm;
        private ThreePointBurstShoot _shoot;

        public override void Load()
        {
            base.Load();
            _cm = GetCoroutineManager();
            _shoot = AddComponent<ThreePointBurstShoot>();
            _shoot.SetRangeDirection(180 - 45, 180 + 45);
            _shoot.SetBulletSpeed(300);
            _shoot.SetBullet<Normal1Bullet>();
            GetComponent<Health>().HP = 10f;
            GetComponent<Sprite>().SetSize(new Vector2(50f, 50f));
            GetComponent<Collider>().SetRadius(50f / 2);
        }
        public override void FreeMove()
        {
            IsfreeMove = true;
            MovePoint(new Vector2(-1000f, GetTransform().LocalPosition.Y * RandomManager.Instance.GetRandomFloat(0.5f, 1.5f)));
        }
        public override void Update()
        {
            base.Update();
        }
        public override void Start()
        {
            base.Start();
        }
        public override void Shoot()
        {

            _shoot.Fire();
        }
    }
}
