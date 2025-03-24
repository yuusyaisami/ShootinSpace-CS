using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using System.Collections;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Utility;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects
{
    internal class HitPlayer : GameObject
    {
        public Sprite _sprite;
        public SpriteAnimation _animation;
        private CoroutineManager _cm = new CoroutineManager();

        private float _size = 42f;
        private float _startSize = 60f;
        private float _duration = 0.5f;
        public override void Load()
        {
            base.Load();
            _sprite = AddComponent<Sprite>();
            _sprite.SetSize(new Vector2(_size));
            _sprite.SetTexture("images/Bullet1.png");
            _sprite.SetColor(Color4.Red);
            _animation = AddComponent<SpriteAnimation>();
            _animation.SetMatrix(1, 4);
            _animation.SetPlaySpeed(0.25f);
            
        }
        public override void Update()
        {
            base.Update();
            _cm.Update(SDLTimer.DeltaTime);
        }
        public override void SetActive(bool active)
        {
            base.SetActive(active);
            if (active)
            {
                _animation.Play(0, 4, true);
                _cm.StartCoroutine(StartScaleAnimation());
            }
            else
            {
                _animation.Stop();
                _cm.StopAllCoroutines();
            }
        }
        /// <summary>
        /// スケールアニメーションを行うコルーチン
        /// </summary>
        public IEnumerator StartScaleAnimation()
        {
            float elapsedTime = 0f; // **ローカル変数としてリセット**

            while (elapsedTime < _duration)
            {
                float t = elapsedTime / _duration;
                float easing = Easing.EaseOutBounce(t);
                _sprite.SetSize(new Vector2((1 - easing) * (_startSize - _size) + _size));

                elapsedTime += SDLTimer.DeltaTime;
                yield return null; // **フレームごとに実行**
            }

            _sprite.SetSize(new Vector2(_size)); // **アニメーション終了後のリセット**
        }
    }
}
