using System;
using System.Collections;
using OpenTK.Mathematics;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.GameLib.Manager;

namespace GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects
{
    internal class GradationImage : Image
    {
        private CoroutineManager _cm = new CoroutineManager();

        private Color4 _startColor;
        private Color4 _targetColor;
        private float _duration;
        private Action _onAnimationComplete;

        public override void SetScene(Scene scene)
        {
            base.SetScene(scene);
            SetTexture("images/Box.png");
            SetColor(Color4.Black);
        }

        public override void Update()
        {
            base.Update();
            _cm.Update(SDLTimer.DeltaTime);
        }

        /// <summary>
        /// 即座に色を設定
        /// </summary>
        public void SetColorImmediate(Color4 color)
        {
            _cm.StopAllCoroutines();
            SetColor(color);
        }

        /// <summary>
        /// 徐々に色を変化させる（グラデーション）
        /// </summary>
        /// <param name="targetColor">最終的な色</param>
        /// <param name="duration">変化にかける秒数</param>
        /// <param name="onComplete">アニメーション終了時のコールバック</param>
        public void FadeTo(Color4 targetColor, float duration, Action onComplete = null)
        {
            _startColor = GetColor();
            _targetColor = targetColor;
            _duration = duration;
            _onAnimationComplete = onComplete;

            _cm.StopAllCoroutines();
            _cm.StartCoroutine(ColorTransitionCoroutine());
        }

        /// <summary>
        /// フェードイン（透明 → 不透明）
        /// </summary>
        public void FadeIn(float duration, Action callback = null)
        {
            Color4 currentColor = GetColor();
            FadeTo(new Color4(currentColor.R, currentColor.G, currentColor.B, 1f), duration, callback);
        }

        /// <summary>
        /// フェードアウト（不透明 → 透明）
        /// </summary>
        public void FadeOut(float duration, Action callback = null)
        {
            FadeTo(new Color4(GetColor().R, GetColor().G, GetColor().B, 0f), duration, callback);
        }

        /// <summary>
        /// 色遷移のコルーチン
        /// </summary>
        private IEnumerator ColorTransitionCoroutine()
        {
            float elapsedTime = 0f;

            Vector4 startVec = new Vector4(_startColor.R, _startColor.G, _startColor.B, _startColor.A);
            Vector4 targetVec = new Vector4(_targetColor.R, _targetColor.G, _targetColor.B, _targetColor.A);

            while (elapsedTime < _duration)
            {
                elapsedTime += SDLTimer.DeltaTime;
                float t = MathHelper.Clamp(elapsedTime / _duration, 0f, 1f);
                Vector4 currentVec = Vector4.Lerp(startVec, targetVec, t);

                SetColor(new Color4(currentVec.X, currentVec.Y, currentVec.Z, currentVec.W));
                yield return null;
            }

            SetColor(_targetColor);

            _onAnimationComplete?.Invoke();
        }

        /// <summary>
        /// Alpha値だけを徐々に変化させる
        /// </summary>
        /// <param name="fromAlpha">開始時のAlpha値</param>
        /// <param name="toAlpha">終了時のAlpha値</param>
        /// <param name="duration">変化にかける時間</param>
        /// <param name="onComplete">アニメーション終了時のコールバック</param>
        public void FadeAlpha(float fromAlpha, float toAlpha, float duration, Action onComplete = null)
        {
            _cm.StopAllCoroutines();
            _cm.StartCoroutine(AlphaTransitionCoroutine(fromAlpha, toAlpha, duration, onComplete));
        }

        private IEnumerator AlphaTransitionCoroutine(float fromAlpha, float toAlpha, float duration, Action onComplete)
        {
            float elapsedTime = 0f;
            Color4 originalColor = GetColor();

            while (elapsedTime < duration)
            {
                elapsedTime += SDLTimer.DeltaTime;
                float t = MathHelper.Clamp(elapsedTime / duration, 0f, 1f);
                float currentAlpha = MathHelper.Lerp(fromAlpha, toAlpha, t);

                SetColor(new Color4(originalColor.R, originalColor.G, originalColor.B, currentAlpha));
                yield return null;
            }

            SetColor(new Color4(originalColor.R, originalColor.G, originalColor.B, toAlpha));

            onComplete?.Invoke();
        }


        /// <summary>
        /// 透明度を設定 (即時変更)
        /// </summary>
        public void SetAlpha(float alpha)
        {
            var color = GetColor();
            SetColor(new Color4(color.R, color.G, color.B, alpha));
        }

        /// <summary>
        /// 現在の色を取得する
        /// </summary>
        public Color4 GetCurrentColor()
        {
            return GetColor();
        }

        public float GetAlpha()
        {
            return GetColor().A;
        }

        /// <summary>
        /// ランダムカラーへアニメーション（遊び心）
        /// </summary>
        public void AnimateRandomColor(float duration)
        {
            Random rnd = new Random();
            Color4 randomColor = new Color4(
                (float)rnd.NextDouble(),
                (float)rnd.NextDouble(),
                (float)rnd.NextDouble(),
                1f);
            FadeTo(randomColor, duration);
        }
    }
}
