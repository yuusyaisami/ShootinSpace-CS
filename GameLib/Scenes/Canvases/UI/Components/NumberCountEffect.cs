using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects;
using System;
using System.Collections;
using GameLib_CS.GameLib.Utility;

namespace GameLib_CS.GameLib.Scenes.Canvases.UI.Components
{
    public class NumberCountEffect : TextEffectComponent
    {
        private RichText _richText;

        private int _currentValue = 0;
        private int _targetValue = 0;
        private float _duration = 1f;
        private Action _onEndEffect;

        private Coroutine _countCoroutine;
        private bool _isCounting = false;

        public override void Load()
        {
            base.Load();

            if (GetOwner() is RichText rt)
            {
                _richText = rt;
            }
            else
            {
                throw new Exception("NumberCountEffect は RichText 専用です。");
            }

            UpdateTextInstant();
        }

        public override void StartAnimation()
        {
            if (_isCounting) return;

            _countCoroutine = StartCoroutine(CountCoroutine());
        }

        /// <summary>
        /// 強制的にアニメーションを終了して即座に最終値を表示
        /// </summary>
        public void ForceEndAnimation()
        {
            if (_countCoroutine != null)
            {
                StopCoroutine(_countCoroutine);
            }

            _currentValue = _targetValue;
            UpdateTextInstant();
            _onEndEffect?.Invoke();
            _isCounting = false;
        }

        /// <summary>
        /// 新しい目標値を設定（自動的にアニメーション開始）
        /// </summary>
        public void SetValue(int targetValue, float duration = 2f)
        {
            _targetValue = targetValue;
            _duration = duration;

            if (_countCoroutine != null)
            {
                StopCoroutine(_countCoroutine);
            }

            _countCoroutine = StartCoroutine(CountCoroutine());
        }

        /// <summary>
        /// エフェクト終了時のコールバックを設定
        /// </summary>
        public void SetOnEndEffect(Action onEndEffect)
        {
            _onEndEffect = onEndEffect;
        }

        /// <summary>
        /// コルーチンによる数値加算処理
        /// </summary>
        private IEnumerator CountCoroutine()
        {
            _isCounting = true;

            int startValue = _currentValue;
            int diff = _targetValue - startValue;
            float elapsedTime = 0f;

            while (elapsedTime < _duration)
            {
                elapsedTime += SDLTimer.DeltaTime;
                float t = elapsedTime / _duration;
                float easing = Easing.EaseInOutQuad(t);
                _currentValue = startValue + (int)(diff * easing);
                UpdateTextInstant();
                yield return null;
            }

            _currentValue = _targetValue;
            UpdateTextInstant();
            _isCounting = false;
            _onEndEffect?.Invoke();
        }

        /// <summary>
        /// 数値を即座にRichTextに表示
        /// </summary>
        private void UpdateTextInstant()
        {
            _richText.SetText(_currentValue.ToString());
        }
    }
}
