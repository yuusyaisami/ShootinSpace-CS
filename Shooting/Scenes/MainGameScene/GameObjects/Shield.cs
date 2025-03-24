using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using System.Collections;
using OpenTK.Mathematics;
using System;
using GameLib_CS.GameLib.Utility;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects
{
    internal class Shield : GameObject
    {
        public Sprite _sprite;
        private CoroutineManager _cm = new CoroutineManager();

        private float _startScale = 1.5f; // 初期スケール（大きく出現）
        private float _endScale = 1.0f;   // 通常スケール
        private float _duration = 0.3f;   // アニメーション時間
        private float _fadeDuration = 0.5f; // フェードアウト時間
        private Vector2 _size = new Vector2(80f, 70f);

        public override void Load()
        {
            base.Load();
            _sprite = AddComponent<Sprite>();
            _sprite.SetTexture("images/Energy.png");
            _sprite.SetSize(_size);
        }

        public override void Update()
        {
            base.Update();
            _cm.Update(SDLTimer.DeltaTime);
        }

        public override void SetActive(bool active)
        {
            if (active)
            {
                _sprite.SetColor(new Color4(1f, 1f, 1f, 1f)); // 不透明に戻す
                _cm.StartCoroutine(StartAppearAnimation());
                base.SetActive(active);
            }
            else
            {
                _cm.StartCoroutine(StartDisappearAnimation());
            }
        }

        /// <summary>
        /// シールドが出現する際のスケールアニメーション
        /// </summary>
        private IEnumerator StartAppearAnimation()
        {
            float elapsedTime = 0f;

            while (elapsedTime < _duration)
            {
                float t = elapsedTime / _duration;
                float easing = Easing.EaseOutElastic(t);
                float scale = (1 - easing) * (_startScale - _endScale) + _endScale;
                _sprite.SetSize(new Vector2(_size.X * scale, _size.Y * scale));

                elapsedTime += SDLTimer.DeltaTime;
                yield return null;
            }

            _sprite.SetSize(_size); // **サイズを固定**
        }

        /// <summary>
        /// シールドが消える際のフェードアウトアニメーション
        /// </summary>
        private IEnumerator StartDisappearAnimation()
        {
            float elapsedTime = 0f;
            Color4 originalColor = _sprite.GetColor();

            while (elapsedTime < _fadeDuration)
            {
                float t = elapsedTime / _fadeDuration;
                float alpha = 1 - t; // 徐々に透明になる
                _sprite.SetColor(new Color4(originalColor.R, originalColor.G, originalColor.B, alpha));

                elapsedTime += SDLTimer.DeltaTime;
                yield return null;
            }

            _sprite.SetColor(new Color4(originalColor.R, originalColor.G, originalColor.B, 0f));
            base.SetActive(false); // 完全に透明になったら非アクティブにする
        }
    }
}
