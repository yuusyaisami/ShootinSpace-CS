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
    internal class BackStar2 : GameObject
    {
        Sprite _sprite;
        SpriteAnimation _anim;
        RandomManager _rm;

       
        float _destroyTime = 1f;

        CoroutineManager _coroutineManager = new CoroutineManager();
        public override void Load()
        {
            base.Load();
            _rm = RandomManager.Instance;
            _sprite = AddComponent<Sprite>();
            _sprite.SetTexture("images/fallEffect.png");
            _sprite.SetSize(new Vector2(300, 1080));

            _anim = AddComponent<SpriteAnimation>();
            _anim.SetMatrix(1, 7);
            _anim.SetMatrixUV(2);
            _anim.SetPlaySpeed(1f / 7f);
            _coroutineManager.DelayExecute(Destroy, _destroyTime);
            _coroutineManager.StartCoroutine(AnimationCoroutine());
            _anim.Play(0, 6, true);

        }
        public override void Update()
        {
            base.Update();
          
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
                if (elapsedTime > _destroyTime)
                {
                    break;
                }
                yield return null;
            }
        }
    }
}
