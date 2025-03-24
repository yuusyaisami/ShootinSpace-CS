using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.Canvases.UI.Components;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using OpenTK.Mathematics;
using System;
using System.Collections;

namespace GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects
{
    internal class ImageAnimation : UIComponent
    {
        private Image _image;        // 対象のUI Image
        private int _frameCountX;
        private int _frameCountY;
        private int _currentFrame;
        private float _frameTime = 0.1f;
        private bool _isPlaying;
        private CoroutineManager _cm = new CoroutineManager();
        private Coroutine _currentCoroutine;
        private Action _onEndAnimation;

        public override void Load()
        {
            base.Load();

            _image = (Image)GetOwner();
        }

        /// <summary>
        /// スプライトシートの構造を指定 (行, 列)
        /// </summary>
        public void SetMatrix(int rows, int cols)
        {
            _frameCountX = cols;
            _frameCountY = rows;
        }
        public void SetFrameUV(int currentFrame)
        {
            //if (currentFrame == _currentFrame) return;
            _currentFrame = currentFrame;
            int frameX = _currentFrame % _frameCountX;
            int frameY = _currentFrame / _frameCountX;

            float uvWidth = 1.0f / _frameCountX;
            float uvHeight = 1.0f / _frameCountY;

            Vector2 uvMin = new Vector2(frameX * uvWidth, frameY * uvHeight);
            Vector2 uvMax = uvMin + new Vector2(uvWidth, uvHeight);

            _image.SetUVCoordinates(uvMin, uvMax);
        }

        /// <summary>
        /// アニメーションを再生
        /// </summary>
        public void Play(int start, int end, bool loop = false, float frameTime = 0.1f)
        {
            _cm.StopAllCoroutines();
            _cm.StartCoroutine(PlayAnimationCoroutine(start: start, end: end, loop: loop, frameTime: frameTime));
        }

        /// <summary>
        /// アニメーションを停止
        /// </summary>
        public void Stop()
        {
            _cm.StopAllCoroutines();
        }

        /// <summary>
        /// アニメーション再生コルーチン
        /// </summary>
        private IEnumerator PlayAnimationCoroutine(int start, int end, bool loop, float frameTime)
        {
            _currentFrame = start;

            while (true)
            {
                SetFrameUV(_currentFrame);
                yield return new WaitForSeconds(frameTime);

                _currentFrame++;
                if (_currentFrame > end)
                {
                    if (loop) _currentFrame = start;
                    else break;
                }
            }

            _onEndAnimation?.Invoke();
        }

        /// <summary>
        /// フレームをセットする
        /// </summary>
        private void SetFrame(int currentFrame)
        {
            int frameX = currentFrame % _frameCountX;
            int frameY = currentFrame / _frameCountX;

            Vector2 uvMin = new Vector2(frameX / (float)_frameCountX, frameY / (float)_frameCountY);
            Vector2 uvMax = uvMin + new Vector2(1f / _frameCountX, 1f / _frameCountY);

            _image.SetUVCoordinates(uvMin, uvMax);
        }

        /// <summary>
        /// アニメーション終了時に実行する処理を設定
        /// </summary>
        public void SetOnEndAnimation(Action callback)
        {
            _onEndAnimation = callback;
        }

        public override void Update()
        {
            base.Update();
            _cm.Update(SDLTimer.DeltaTime);
        }
    }
}
