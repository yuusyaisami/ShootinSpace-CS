using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using System.Collections;
using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Utility;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Utility.Easings2D;

namespace GameLib_CS.GameLib.Scenes.Canvases.UI.Components
{
    internal class MoveAnimation : UIComponent
    {
        private CoroutineManager _coroutineManager = new CoroutineManager();

        private Func<float, float> _easingFunction;
        private IEasing2D _easing2DFunction;
        private float _duration;

        // ** 差分移動に使用される座標 **
        private Vector3 _originalPosition;

        // ** 絶対移動に使用される座標 **
        private Vector3 _targetPosition;

        private Action _onFinish;
        public override void Load()
        {
            base.Load();
            Vector2 start = new Vector2(0, 0);
            Vector2 end = new Vector2(10, 0);
            float amplitude = 2;  // 波の振幅
            int frequency = 3;     // 波の周波数

            _easing2DFunction = new SinWaveEasing(amplitude, frequency);
            _easingFunction = Easing.Linear;
            _duration = 0.7f;
        }
        public override void Start()
        {
            base.Start();
        }
        public override void Update()
        {
            base.Update();
            _coroutineManager.Update(SDLTimer.DeltaTime);
        }
        public void SetCurrentToTarget(Vector3 target, float duration, Func<float, float> easingFunction)
        {
            _originalPosition = GetOwner().GetRectTransform().LocalPosition;
            _targetPosition = target;
            _duration = duration;
            _easingFunction = easingFunction;
        }
        public void SetOriginalPosition(Vector3 originalPosition) 
        {
            _originalPosition = GetOwner().GetRectTransform().LocalPosition;
        }
        // 必ずoriginalPositionに戻れることを保障する差分移動メソッド
        // SetOriginalPositionをStartの前に呼び出す必要がある。
        public void SetDeltaMove(Vector3 deltaPosition, float duration, Func<float, float> easingFunction)
        {
            _targetPosition = _originalPosition + deltaPosition;
            _duration = duration;
            _easingFunction = easingFunction; 
        }


        public void StartAnimation(Vector3 target, float duration, Func<float, float> easingFunction, Action onFinish=null)
        {
            SetCurrentToTarget(target, duration, easingFunction);
            _onFinish = onFinish;
            Play(false);
        }
        public void Start2DAnimation(Vector3 target, float duration, IEasing2D easingFunction, Action onFinish = null)
        {
            _originalPosition = GetOwner().GetRectTransform().LocalPosition;
            _targetPosition = target;
            _duration = duration;
            _easing2DFunction = easingFunction;
            _onFinish = onFinish;
            Play(true);
        }

        public void SetEasing2D(IEasing2D easing2D)
        {
            _easing2DFunction = easing2D;
        }
        public void SetEasing(Func<float, float> easingFunction)
        {
            _easingFunction = easingFunction;
        }
        // SetCurrentToTargetかSetOriginalで位置を確定する必要がある
        public void Play(bool use2D)
        {
            if (!use2D)
                _coroutineManager.StartCoroutine(StartAnimationCoroutine());
            else _coroutineManager.StartCoroutine(StartAnimation2DCoroutine());
        }
        public void ReturnPlay()
        {
            _originalPosition = _targetPosition;
            _targetPosition = GetOwner().GetRectTransform().LocalPosition;
            _coroutineManager.StartCoroutine(StartAnimationCoroutine());
        }
        private IEnumerator StartAnimationCoroutine()
        {
            float elapsedTime = 0f;

            while (elapsedTime < _duration) 
            {
                float t = elapsedTime / _duration;
                float easedT = _easingFunction(t);

                GetOwner().GetRectTransform().LocalPosition = _originalPosition + (_targetPosition - _originalPosition) * easedT;
                elapsedTime += SDLTimer.DeltaTime;
                yield return null;
            }
            if(_onFinish != null)
            _onFinish();
            _onFinish = null;
            GetOwner().GetRectTransform().LocalPosition = _targetPosition;
        }
        private IEnumerator StartAnimation2DCoroutine()
        {
            float elapsedTime = 0f;

            Vector2 startPos = new Vector2(_originalPosition.X, _originalPosition.Y);
            Vector2 endPos = new Vector2(_targetPosition.X, _targetPosition.Y);

            while (elapsedTime < _duration)
            {
                float t = elapsedTime / _duration;
                Vector2 easedPos = _easing2DFunction.Ease(t, startPos, endPos); // 位置補間を直接計算

                GetOwner().GetRectTransform().LocalPosition = new Vector3(easedPos.X, easedPos.Y, _originalPosition.Z);
                elapsedTime += SDLTimer.DeltaTime;
                yield return null;
            }

            // 最終位置を正確に設定
            GetOwner().GetRectTransform().LocalPosition = _targetPosition;
        }


    }
}
