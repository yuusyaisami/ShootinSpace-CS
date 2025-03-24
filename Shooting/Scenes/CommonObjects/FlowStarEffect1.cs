using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using OpenTK.Mathematics;
using GameLib_CS.GameLib.Scenes.GameObjects.Unique;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace GameLib_CS.Shooting.Scenes.CommonObjects
{
    internal class FlowStarEffect1 : GameObject
    {
        public float Speed = 20;
        public float Acceleration = 100f;
        private float _depth = 1000;
        Sprite _sprite;
        SpriteAnimation _anim;

        RandomManager _rm = RandomManager.Instance;
        CoroutineManager _cm = new CoroutineManager();
        public override void Load()
        {
            base.Load();
            _sprite = AddComponent<Sprite>();
            _sprite.SetSize(new Vector2(100f, 100f));
            _sprite.SetColor(Color4.Yellow);
            _anim = AddComponent<SpriteAnimation>();

            _sprite.SetTexture("images/Star.png");
            _anim.SetMatrix(1, 7);
            _anim.SetMatrixUV(_rm.GetRandomInt(1, 4));

            _cm.StartCoroutine(Rotation(_rm.GetRandomFloat(-20, 20), new Vector2(_rm.GetRandomFloat(-1, -0.5f), _rm.GetRandomFloat(-0.1f, 0.1f))));
        }
        // 一秒間に回転する量 velo
        public IEnumerator Rotation(float veloRotate, Vector2 veloMove)
        {
            float elapsedTime = 0f;
            while (true)
            {
                if (GetTransform().GlobalPosition.X < -2200) break;
                Speed += Acceleration * SDLTimer.DeltaTime; //加速度
                float color = Math.Max(0.2f, Math.Abs(1 - GetTransform().LocalPosition.Z / _depth));

                GetTransform().LocalScale = new Vector2(color );

                GetTransform().LocalRotation += new Vector3(veloRotate * SDLTimer.DeltaTime * 0.1f, veloRotate * SDLTimer.DeltaTime * 0.1f, veloRotate * SDLTimer.DeltaTime);
                GetTransform().LocalPosition += new Vector3(veloMove.X * SDLTimer.DeltaTime * Speed, veloMove.Y * SDLTimer.DeltaTime * Speed, 0f);
                yield return null;
            }
            Destroy();
        }
        public override void Update()
        {
            base.Update();
            _cm.Update(SDLTimer.DeltaTime);
        }
    }
}
