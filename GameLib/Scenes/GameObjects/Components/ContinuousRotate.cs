using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using System;
using System.Collections;
using OpenTK.Mathematics;
using GameLib_CS.GameLib.Utility;

namespace GameLib_CS.GameLib.Scenes.GameObjects.Components
{
    public class ContinuousRotate : Component
    {
        private Vector3 _rotationSpeed = Vector3.Zero;  // 各軸の回転速度
        private CoroutineManager _coroutineManager = new CoroutineManager();
        private bool _smoothStart = false;
        private float _startDuration = 0.5f;

        /// <summary> X 軸の回転速度を設定 </summary>
        public ContinuousRotate SetSpeedX(float degreesPerSecond)
        {
            _rotationSpeed.X = degreesPerSecond;
            return this;
        }

        /// <summary> Y 軸の回転速度を設定 </summary>
        public ContinuousRotate SetSpeedY(float degreesPerSecond)
        {
            _rotationSpeed.Y = degreesPerSecond;
            return this;
        }

        /// <summary> Z 軸の回転速度を設定 </summary>
        public ContinuousRotate SetSpeedZ(float degreesPerSecond)
        {
            _rotationSpeed.Z = degreesPerSecond;
            return this;
        }

        /// <summary> 回転軸の全体速度を一括設定 (X, Y, Z 全て) </summary>
        public ContinuousRotate SetSpeed(float x, float y, float z)
        {
            _rotationSpeed = new Vector3(x, y, z);
            return this;
        }

        /// <summary> スムーズに回転開始する時間を設定 </summary>
        public ContinuousRotate SmoothStart(float duration)
        {
            _smoothStart = true;
            _startDuration = duration;
            return this;
        }

        public override void Load()
        {
            base.Load();
            if (_smoothStart)
            {
                _coroutineManager.StartCoroutine(SmoothStartCoroutine());
            }
        }

        public override void Update()
        {
            base.Update();
            _coroutineManager.Update(SDLTimer.DeltaTime);

            var transform = GetOwner().GetTransform();
            Vector3 deltaRotation = _rotationSpeed * SDLTimer.DeltaTime;
            transform.LocalRotation += deltaRotation;
        }

        /// <summary> 回転をスムーズに開始するコルーチン </summary>
        private IEnumerator SmoothStartCoroutine()
        {
            float elapsed = 0f;
            Vector3 originalSpeed = _rotationSpeed;
            _rotationSpeed = Vector3.Zero;

            while (elapsed < _startDuration)
            {
                elapsed += SDLTimer.DeltaTime;
                float t = elapsed / _startDuration;
                _rotationSpeed = originalSpeed * t;
                yield return null;
            }

            _rotationSpeed = originalSpeed;
        }

        /// <summary> 目標角度まで回転する </summary>
        public void RotateToTarget(Vector3 targetRotation, float duration, Func<float, float> easing = null, Action onComplete = null)
        {
            _coroutineManager.StartCoroutine(RotateCoroutine(targetRotation, duration, easing ?? Easing.Linear, onComplete));
        }

        /// <summary> コルーチンで目標角度までスムーズに回転 </summary>
        private IEnumerator RotateCoroutine(Vector3 targetRotation, float duration, Func<float, float> easing, Action onComplete)
        {
            Vector3 startRotation = GetOwner().GetTransform().LocalRotation;
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                elapsedTime += SDLTimer.DeltaTime;
                float t = MathF.Min(elapsedTime / duration, 1.0f);
                float easedT = easing(t);
                GetOwner().GetTransform().LocalRotation = Vector3.Lerp(startRotation, targetRotation, easedT);
                yield return null;
            }

            GetOwner().GetTransform().LocalRotation = targetRotation; // 最終位置調整
            onComplete?.Invoke(); // コールバック実行
        }
    }
}
