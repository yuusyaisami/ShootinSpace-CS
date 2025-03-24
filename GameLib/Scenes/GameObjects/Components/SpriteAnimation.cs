using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using OpenTK.Mathematics;
namespace GameLib_CS.GameLib.Scenes.GameObjects.Components
{
    internal class SpriteAnimation : Component
    {
        private Sprite _sprite;   // 対象のスプライト
        private int _frameCountX; // スプライトシートの列の数
        private int _frameCountY; // スプライトシートの行の数
        private float _frameTime = 0.5f; // 1フレームの表示時間 (秒)
        private float _elapsedTime; // 経過時間
        private int _currentFrame = -1; // 現在のフレーム番号
        private bool _isPlaying;   // アニメーション再生フラグ
        private Action _onEndAnimation;

        CoroutineManager _coroutineManager = new CoroutineManager();
        Coroutine _currentCoroutine;

        public override void SetOwner(GameObject owner)
        {
            base.SetOwner(owner);

            // **Sprite を自動で取得**
            _sprite = owner.GetComponent<Sprite>();
            if (_sprite == null)
            {
                throw new Exception("SpriteAnimator は Sprite コンポーネントが必要です。");
            }
        }
        public void SetPlaySpeed(float time)
        {
            _frameTime = time;
        }
        public SpriteAnimation SetMatrix(int r, int c)
        {
            _frameCountX = c;
            _frameCountY = r;
            return this;
        }
        public SpriteAnimation SetMatrixUV(int currentFrame)
        {
            //if (currentFrame == _currentFrame) return;
            _currentFrame = currentFrame;
            int frameX = _currentFrame % _frameCountX;
            int frameY = _currentFrame / _frameCountX;

            float uvWidth = 1.0f / _frameCountX;
            float uvHeight = 1.0f / _frameCountY;

            Vector2 uvMin = new Vector2(frameX * uvWidth, frameY * uvHeight);
            Vector2 uvMax = uvMin + new Vector2(uvWidth, uvHeight);

            _sprite.SetUVCoordinates(uvMin, uvMax);
            return this;
        }
        // エンドは含まれない
        public void Play(int start, int end = -1, bool loop = false)
        {
            // 終了フレームが指定されない場合、最後まで再生
            if (end == -1) end = _frameCountY * _frameCountX;

            // 既に再生中なら停止する
            if (_currentCoroutine != null)
            {
                _coroutineManager.StopCoroutine(_currentCoroutine);
                _currentCoroutine = null;
            }

            // 新しくコルーチンをスタートして、その参照を保存する
            _currentCoroutine = _coroutineManager.StartCoroutine(PlayAnimationRoutine(start, end, loop));
        }

        //アニメーションを止める(stopStateFrameは止めるときのアニメ)
        public void Stop(int stopStateFrame=-1)
        {
            _isPlaying = false;
            _coroutineManager.StopCoroutine(_currentCoroutine);
            if(stopStateFrame > 0 && stopStateFrame < _frameCountY * _frameCountX)
            {
                SetMatrixUV(stopStateFrame);
            }
        }
        private IEnumerator PlayAnimationRoutine(int start, int end, bool loop)
        {
            _currentFrame = start;
            _isPlaying = true;
            while (true)
            {
                SetMatrixUV(_currentFrame);
                _currentFrame++;
                if (_currentFrame == end)
                {
                    if (loop) _currentFrame = start;
                    else
                    {
                        if (_onEndAnimation != null) _onEndAnimation();
                        _isPlaying = false;
                        break;
                    }
                }
                yield return new WaitForSeconds(_frameTime);
            }
        }
        public override void Update()
        {
            base.Update();
            _coroutineManager.Update(SDLTimer.DeltaTime);
        }

        public void SetOnEndAnimation(Action action)
        {
            _onEndAnimation = action;
        }
    }
}
