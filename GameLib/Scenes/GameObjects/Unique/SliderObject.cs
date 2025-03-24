using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Utility;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.GameLib.Scenes.GameObjects.Unique
{
    internal class SliderObject : GameObject
    {
        private float _currentValue = 1f;
        private float _targetValue = 1f;
        private float _previousValue = 1f;
        private float _maxValue = 1f;
        private float _minValue = 0f;
        private float _span = 1f;

        private float _lerpDuration = 1.0f;
        private float _elapsedTime = 0f;
        private bool _isLerping = false;
        private Func<float, float> _easingFunction = Easing.EaseOutQuad;

        private string _backPath = "images/Box.png";
        private string _valuePath = "images/Box.png";

        private Vector2 _size;

        private SpriteObject _back;
        private SpriteObject _value;

      

        public override void Load()
        {
            base.Load();
            _back = AddChild<SpriteObject>("back");
            _value = AddChild<SpriteObject>("value");

            _back.SetTexture(_backPath);
            _value.SetTexture(_valuePath);
            _back.SetSize(_size);
            _value.SetSize(_size);

            _back.SetColor(Color4.White);
            _value.SetColor(Color4.White);
        }

        public void SetValue(float value)
        {
            _targetValue = value;
            _currentValue = value;
        }
        public void SmoothSetValue(float targetValue, float duration, Func<float, float> easingFunction)
        {
            if (_isLerping) _currentValue = _targetValue;
            _targetValue = targetValue;
            _lerpDuration = duration;
            _easingFunction = easingFunction;
            _elapsedTime = 0f;
            _isLerping = true;
        }
        private void UpdateCurrentValue()
        {
            if (!_isLerping) return;

            _elapsedTime += SDLTimer.DeltaTime;
            float t = Math.Clamp(_elapsedTime / _lerpDuration, 0f, 1f);
            float easedT = _easingFunction(t);

            _currentValue = _previousValue + (_targetValue - _previousValue) * easedT;

            if (t >= 1f)
            {
                _currentValue = _targetValue;
                _isLerping = false;
            }
        }

        private void UpdateValue()
        {
            float normalSize = _currentValue / _maxValue;
            _value.GetTransform().Size = new Vector2(_size.X * normalSize, _size.Y);
            float delta = (1 - normalSize) * _size.X;
            _value.GetTransform().LocalPosition = new Vector3(-delta / 2, 0, 0);
        }
    }
}
