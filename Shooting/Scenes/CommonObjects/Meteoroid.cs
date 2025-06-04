using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using OpenTK.Mathematics;
using System.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.CommonObjects
{
    internal class Meteoroid : GameObject
    {
        public float Speed = 500;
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
            _sprite.SetSize(new Vector2(500f, 500f));
            _anim = AddComponent<SpriteAnimation>();

            _sprite.SetTexture("images/Meteoroid.png");
            _anim.SetMatrix(1, 3);
            _anim.SetMatrixUV(_rm.GetRandomInt(0, 3));
            
            _cm.StartCoroutine(Rotation(_rm.GetRandomFloat(-45, 45), new Vector2(_rm.GetRandomFloat(-1, -0.5f), _rm.GetRandomFloat(-0.25f, 0.25f))));
        }
        // 一秒間に回転する量 velo
        public IEnumerator Rotation(float veloRotate, Vector2 veloMove)
        {
            float elapsedTime = 0f;
            while (true)
            {
                if (GetTransform().GlobalPosition.X < -2200) break;
                Speed += Acceleration * SDLTimer.DeltaTime; //加速度
                float color = Math.Max(0.3f, Math.Abs(1 - GetTransform().LocalPosition.Z / _depth));
                
                GetTransform().LocalScale = new Vector2(color);
                //_sprite.SetColor(new Color4(color, color, color, 1f));
                _sprite.SetColor(new Color4(1.2f, 1.2f, 1.2f, 1f));
                GetTransform().LocalRotation += new Vector3(0f, 0f, veloRotate * SDLTimer.DeltaTime);
                GetTransform().LocalPosition += new Vector3(veloMove.X * SDLTimer.DeltaTime * Speed * color, veloMove.Y * SDLTimer.DeltaTime * Speed * color, 0f);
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
