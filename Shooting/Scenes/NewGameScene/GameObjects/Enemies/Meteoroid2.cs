using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components.Shoots;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
using GameLib_CS.GameLib.Manager;
using ENet;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Bullets;

namespace GameLib_CS.Shooting.Scenes.NewGameScene.GameObjects.Enemies
{
    internal class Meteoroid2 : Enemy
    {
        private ThreePointBurstShoot _shoot;
        private SpriteAnimation _animation;
        private RandomManager _rm = RandomManager.Instance;

        private float speed = 300f;
       
        public override void Load()
        {
            base.Load();
            _shoot = AddComponent<ThreePointBurstShoot>();
            _shoot.SetRangeDirection(180 - 45, 180 + 45);
            _shoot.SetNumBullet(10);
            _shoot.SetBulletSpeed(300);
            _shoot.SetBullet<Meteoroid1Bullet>();
            _shoot.SetColor(new Color4(1.8f, 1.5f, 1.2f, 1f));
            GetComponent<Sprite>().SetTexture("images/Meteoroid.png");
            GetComponent<Sprite>().SetColor(Color4.IndianRed);
            _animation = AddComponent<SpriteAnimation>();
            _animation.SetMatrix(1, 3);
            _animation.SetMatrixUV(_rm.GetRandomInt(0, 2));

            GetComponent<Health>().HP = 40f;
            GetComponent<Sprite>().SetSize(new Vector2(120f, 120f));
            GetComponent<Collider>().SetRadius(120f / 2);
            StartCoroutine(Rotation(_rm.GetRandomFloat(-45, 45), new Vector2(_rm.GetRandomFloat(-1, -0.5f), _rm.GetRandomFloat(-0.25f, 0.25f))));
        }
        public override void Start()
        {
            base.Start();
            StartCoroutine(ShootCoroutine(2f));
        }
        public override void FreeMove()
        {
            GetComponent<Collider>().Velocity = new Vector3(_rm.GetRandomFloat(-1, -0.5f) * speed, _rm.GetRandomFloat(-0.25f, 0.25f) * speed / 2f, 0f);
        }
        public IEnumerator ShootCoroutine(float interval)
        {
            float elapsedTime = 0f;
            while(true)
            {
                elapsedTime += SDLTimer.DeltaTime;
                if(elapsedTime > interval)
                {
                    _shoot.Fire();
                    elapsedTime = 0f;
                }
                yield return null;
            }
        }
        // 一秒間に回転する量 velo
        public IEnumerator Rotation(float veloRotate, Vector2 veloMove)
        {
            float elapsedTime = 0f;
            while (true)
            {
                if (GetTransform().GlobalPosition.X < -2200) break;
                GetTransform().LocalRotation += new Vector3(0f, 0f, veloRotate * SDLTimer.DeltaTime);
                yield return null;
            }
            Destroy();
        }
    }
}
