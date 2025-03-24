using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.GameLib.Manager;
using OpenTK.Mathematics;
using System.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Utility;

namespace GameLib_CS.Shooting.Scenes.TitleScene.GameObjects
{
    internal class BackStar1 : GameObject
    {
        Sprite _sprite;
        SpriteAnimation _anim;
        RandomManager _rm;

        Vector3 _velocity;
        float _speed = 100;
        float _destroyTime = 5f;

        CoroutineManager _coroutineManager = new CoroutineManager();
        public override void Load()
        {
            base.Load();
            _rm = RandomManager.Instance;
            _velocity = new Vector3(_rm.GetRandomFloat(-0.8f, 0.8f), _rm.GetRandomFloat(0.1f, 0.8f), _rm.GetRandomFloat(-0.8f, 0.8f));
            _sprite = AddComponent<Sprite>();
            _sprite.SetTexture("images/Star.png");
            _sprite.SetSize(new Vector2(50, 50));

            _anim = AddComponent<SpriteAnimation>();
            _anim.SetMatrix(1, 7);
            _anim.SetMatrixUV(2);
            _coroutineManager.DelayExecute(Destroy, _destroyTime);
            _coroutineManager.StartCoroutine(AnimationCoroutine());
            _anim.Play(1, 4, true);

        }
        public override void Update()
        {
            base.Update();
            Vector3 delta = _velocity * _speed * SDLTimer.DeltaTime;
            GetTransform().LocalPosition = new Vector3(GetTransform().LocalPosition.X + delta.X, GetTransform().LocalPosition.Y + delta.Y, GetTransform().LocalPosition.Z + delta.Z);
            _coroutineManager.Update(SDLTimer.DeltaTime);
        }
        public IEnumerator AnimationCoroutine()
        {
            float elapsedTime = 0f;
            while (true)
            {
                elapsedTime += SDLTimer.DeltaTime;
                float t = elapsedTime / _destroyTime;
                float easing = Easing.EaseInBack(t);
                GetTransform().LocalScale = new Vector2((1 - easing));

                float color = 1f;
                if (GetTransform().LocalPosition.Z < 0f)
                    color = 1 - (GetTransform().LocalPosition.Z / 1000f);
                _sprite.SetColor(new Color4(color, color, color, (1 - easing)));
                if (elapsedTime > _destroyTime)
                {
                    break;
                }
                yield return null;
            }
        }
    }
}
