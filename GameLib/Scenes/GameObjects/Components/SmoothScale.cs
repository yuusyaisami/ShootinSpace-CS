using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK.Mathematics;

namespace GameLib_CS.GameLib.Scenes.GameObjects.Components
{
    using GameLib_CS.GameLib.Scenes.GameObjects.Components;
    using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
    using GameLib_CS.GameLib.Utility;
    using OpenTK.Mathematics;
    using System.Collections;
    using System;
    using GameLib_CS.GameLib.Manager;

    public class SmoothScale : Component
    {
        private Vector2 _startScale;
        private Vector2 _endScale;
        private float _duration;
        private bool _pingPong = false;
        private Func<float, float> _easing = Easing.Linear;
        private CoroutineManager _coroutineManager = new CoroutineManager();

        public SmoothScale SetScales(Vector2 start, Vector2 end)
        {
            _startScale = start;
            _endScale = end;
            return this;
        }

        public SmoothScale SetDuration(float duration)
        {
            _duration = duration;
            return this;
        }

        public SmoothScale SetEasing(Func<float, float> easingFunc)
        {
            _easing = easingFunc;
            return this;
        }

        public SmoothScale SetPingPong(bool enable)
        {
            _pingPong = enable;
            return this;
        }

        public override void Load()
        {
            base.Load();
        }
        public void PlayEffect()
        {
            _coroutineManager.StartCoroutine(ScaleCoroutine());
        }
        public override void Update()
        {
            base.Update();
            _coroutineManager.Update(SDLTimer.DeltaTime);
        }

        private IEnumerator ScaleCoroutine()
        {
            do
            {
                yield return _coroutineManager.StartCoroutine(ScaleBetween(_startScale, _endScale, _duration));
                if (_pingPong)
                    yield return _coroutineManager.StartCoroutine(ScaleBetween(_endScale, _startScale, _duration));
            } while (_pingPong);
        }

        private IEnumerator ScaleBetween(Vector2 from, Vector2 to, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += SDLTimer.DeltaTime;
                float t = _easing(MathHelper.Clamp(elapsed / duration, 0f, 1f));
                GetOwner().GetTransform().LocalScale = Vector2.Lerp(from, to, t);
                yield return null;
            }
            GetOwner().GetTransform().LocalScale = to;
        }
    }

}
