using ENet;
using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components;
using OpenTK.Mathematics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.NewGameScene.GameObjects.Enemies
{
    internal class Meteoroid1 : Enemy
    {
        private SpriteAnimation _animation;
        private RandomManager _rm = RandomManager.Instance;
        private float speed = 500f;

        public override void Load()
        {
            base.Load();
            AddComponent<ParticleTrail>();
            GetComponent<Health>().HP = 30f;
            GetComponent<Sprite>().SetSize(new Vector2(140f, 140f));
            GetComponent<Sprite>().SetTexture("images/Meteoroid.png");
            //GetComponent<Sprite>().SetColor(Color4.AliceBlue);
            GetComponent<Sprite>().SetColor(new Color4(2f, 2f, 2f, 1f));
            _animation = AddComponent<SpriteAnimation>();
            _animation.SetMatrix(1, 3);
            _animation.SetMatrixUV(_rm.GetRandomInt(0, 2));
            GetComponent<Collider>().SetRadius(140f / 2);
            GetComponent<Collider>().Velocity = new Vector3(_rm.GetRandomFloat(-1, -0.5f) * speed, _rm.GetRandomFloat(-0.25f, 0.25f) * speed /2f, 0f);
            StartCoroutine(Rotation(_rm.GetRandomFloat(-45, 45), new Vector2(_rm.GetRandomFloat(-1, -0.5f), _rm.GetRandomFloat(-0.25f, 0.25f))));
        }
        public override void Start()
        {
            base.Start();
            GetComponent<Collider>().Velocity = new Vector3(_rm.GetRandomFloat(-1, -0.5f) * speed, _rm.GetRandomFloat(-0.25f, 0.25f) * speed / 2f, 0f);
            StartCoroutine(Rotation(_rm.GetRandomFloat(-45, 45), new Vector2(_rm.GetRandomFloat(-1, -0.5f), _rm.GetRandomFloat(-0.25f, 0.25f))));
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
