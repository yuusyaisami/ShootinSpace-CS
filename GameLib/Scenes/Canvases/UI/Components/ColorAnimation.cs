using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using System.Collections;
using System.Collections.Generic;
using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Utility;
using OpenTK.Mathematics;
using System;

namespace GameLib_CS.GameLib.Scenes.Canvases.UI.Components
{
    internal class ColorAnimation : UIComponent
    {
        private CoroutineManager _coroutineManager = new CoroutineManager();
        private Func<float, float> _easingFunction;

        private List<Color4> _colorSequence;
        private int _currentIndex;
        private float _duration;
        private bool _loop;
        private bool _pingPong;
        private bool _isPlaying;
        private bool _reverse; // PingPongの方向制御

        public override void Load()
        {
            base.Load();
            _easingFunction = Easing.Linear;
            _duration = 1.0f;
            _colorSequence = new List<Color4>();
            _currentIndex = 0;
            _isPlaying = false;
            _reverse = false;
        }

        public override void Update()
        {
            base.Update();
            _coroutineManager.Update(SDLTimer.DeltaTime);
        }

        /// <summary>
        /// **複数の色を順番にアニメーションする**
        /// </summary>
        /// <param name="colors">変化させる色のリスト</param>
        /// <param name="duration">各色のアニメーション時間</param>
        /// <param name="easingFunction">イージング関数</param>
        /// <param name="loop">ループするか</param>
        /// <param name="pingPong">往復するか</param>
        public void StartColorAnimation(List<Color4> colors, float duration, Func<float, float> easingFunction, bool loop = false, bool pingPong = false)
        {
            if (colors == null || colors.Count < 2)
            {
                Console.WriteLine("ColorAnimation: 色のリストが2つ以上必要です。");
                return;
            }

            _colorSequence = colors;
            _duration = duration;
            _easingFunction = easingFunction;
            _loop = loop;
            _pingPong = pingPong;
            _currentIndex = 0;
            _reverse = false;
            _isPlaying = true;

            PlayNextColor();
        }

        /// <summary>
        /// **アニメーションを中断**
        /// </summary>
        public void StopAnimation()
        {
            _isPlaying = false;
        }

        private void PlayNextColor()
        {
            if (!_isPlaying) return;

            Color4 startColor = GetOwner().GetColor();
            Color4 targetColor = _colorSequence[_currentIndex];

            _coroutineManager.StartCoroutine(ColorAnimationCoroutine(startColor, targetColor));
        }

        private IEnumerator ColorAnimationCoroutine(Color4 startColor, Color4 targetColor)
        {
            float elapsedTime = 0f;

            while (elapsedTime < _duration)
            {
                float t = elapsedTime / _duration;
                float easedT = _easingFunction(t);

                // 修正: Color4 ではなく Vector4 を使用して演算
                Vector4 startVec = new Vector4(startColor.R, startColor.G, startColor.B, startColor.A);
                Vector4 targetVec = new Vector4(targetColor.R, targetColor.G, targetColor.B, targetColor.A);
                Vector4 resultVec = startVec + (targetVec - startVec) * easedT;
                Color4 newColor = new Color4(resultVec.X, resultVec.Y, resultVec.Z, resultVec.W);

                GetOwner().SetColor(newColor);
                elapsedTime += SDLTimer.DeltaTime;
                yield return null;
            }

            GetOwner().SetColor(targetColor);

            // 次の色へ
            if (_pingPong)
            {
                if (_reverse)
                {
                    _currentIndex--;
                    if (_currentIndex < 0)
                    {
                        _reverse = false;
                        _currentIndex = 1;
                    }
                }
                else
                {
                    _currentIndex++;
                    if (_currentIndex >= _colorSequence.Count)
                    {
                        _reverse = true;
                        _currentIndex = _colorSequence.Count - 2;
                    }
                }
            }
            else
            {
                _currentIndex++;
                if (_currentIndex >= _colorSequence.Count)
                {
                    if (_loop)
                    {
                        _currentIndex = 0; // ループ
                    }
                    else
                    {
                        _isPlaying = false;
                        yield break;
                    }
                }
            }

            PlayNextColor();
        }

    }
}
