using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Bullets;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components.Shoots;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Effects;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Factories;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Enemies
{
    internal class Mobu1 : Enemy
    {
        private SpriteAnimation _animation;
        private CoroutineManager _cm;
        private TargetShoot _shoot;
        private CircleShoot _circleShoot;

        public override void Load()
        {
            base.Load();
            _cm = GetCoroutineManager();
            _shoot = AddShoot<TargetShoot>();
            _circleShoot = AddShoot<CircleShoot>();
            _shoot.SetBullet<Normal1Bullet>();
            _shoot.SetBulletSize(10f);


            _circleShoot.SetFireDelay(0.05f);
            _circleShoot.SetBullet<Energy1Bullet>();
            _circleShoot.SetBulletCount(5);
            _circleShoot.SetCreateField(new Vector2(200, 200));
            _circleShoot.SetColor(Color4.AliceBlue);
            _shoot.SetTarget(GetScene().GetGameObjectDeep("player"));
            GetComponent<Health>().HP = 120f;
            GetComponent<Sprite>().SetSize(new Vector2(70f, 50f));
            GetComponent<Sprite>().SetTexture("images/EnemySeet.png");
            GetComponent<Sprite>().SetColor(new Color4(2f, 2f, 1f, 1f));
            _animation = AddComponent<SpriteAnimation>();
            _animation.SetMatrix(1, 4);
            _animation.SetMatrixUV(0);
            GetComponent<Collider>().SetRadius(50f / 2);

            RegisterDropItem(new DropItemData(ItemType.None, 10, Color4.White));
            RegisterDropItem(new DropItemData(ItemType.None, 10, Color4.White));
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
            base.Shoot();
            _shoot.Fire();
        }
        public override void OnDead()
        {
            GetComponent<Collider>().IsActive = false;
            _animation.Play(3, 4);
            SmokeEffect smoke = AddChild<SmokeEffect>("smoke");
            smoke.Play();
            _cm.DelayExecute(base.OnDead, 1.25f);
        }
    }
}
