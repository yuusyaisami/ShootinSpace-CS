using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.Canvases.UI.Components;
using GameLib_CS.GameLib.Utility;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects
{
    internal class SlideBarBox : Panel
    {
        private float _currentValue = 1f;
        private float _targetValue = 1f;
        private float _previousValue = 1f;
        private float _maxValue = 1f;
        private float _minValue = 0f;
        private float _numValueElement = 15;
        private float _span = 5f;

        private float _lerpDuration = 1.0f; // 変化にかかる時間
        private float _elapsedTime = 0f;
        private bool _isLerping = false;
        private Func<float, float> _easingFunction = Easing.EaseOutQuad; // Easing関数のデフォルト

        private string _outLinePath = "images/Box.png";
        private string _valueElementPath = "images/Box.png";

        private Vector2 _size;

        private float _outLineSize = 4f;
        private Image _upLine;
        private Image _leftLine;
        private Image _rightLine;
        private Image _downLine;
        private List<Image> values;
        private UIClickable _clickable;

        public override void Load()
        {
            base.Load();
            SetSize(new Vector2(300, 50));
            CreateOutLine();
            CreateValueElement();
            SetColors(Color4.White);

        }
        public override void SetColors(Color4 color, bool a = true)
        {
            base.SetColors(color);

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

        public void SetSize(Vector2 size)
        {
            _size = size;
            GetRectTransform().Size = size;
        }
        public override void Update()
        {
            base.Update();
            UpdateBar();
        }
        public void UpdateBar()
        {
            if (_currentValue > _maxValue) _currentValue = _maxValue;
            else if (_currentValue < _minValue) _currentValue = _minValue;
            float normal = _currentValue / (_maxValue - _minValue);
            float numVisible = 0f;
            if (_currentValue <= 0f) numVisible = -1f;
            else numVisible = normal * _numValueElement;

            for (int i = 0; i < values.Count; i++)
            {
                if (values.Count >= i)
                {
                    if (numVisible >= i)
                        values[i].SetActive(true);
                    else
                        values[i].SetActive(false);
                }
            }
        }
        public void CreateValueElement()
        {
            values = new List<Image>();
            float sumX = _size.X - _outLineSize * 2;
            float sizeX = sumX / _numValueElement;
            float y = _size.Y - (_outLineSize + _span) * 2;
            Vector2 ValueElementSize = new Vector2(sizeX - _span - _span / _numValueElement, y);

            for (int i = 0; i < _numValueElement; i++)
            {
                values.Add(AddChild<Image>("valueE" + i.ToString()));
                values[i].SetTexture(_valueElementPath);
                values[i].GetRectTransform().LocalPosition = new Vector3(_outLineSize + _span + ValueElementSize.X * i + _span * i, _outLineSize + _span, 0f);
                values[i].SetSize(ValueElementSize);
            }
        }

        public void CreateOutLine()
        {

            //上
            _upLine = AddChild<Image>("upLine");
            _upLine.SetSize(new Vector2(_size.X, _outLineSize));
            _upLine.SetTexture(_outLinePath);

            // 左
            _leftLine = AddChild<Image>("leftLine");
            _leftLine.SetSize(new Vector2(_outLineSize, _size.Y));
            _leftLine.SetTexture(_outLinePath);

            // 右
            _rightLine = AddChild<Image>("rightLine");
            _rightLine.SetSize(new Vector2(_outLineSize, _size.Y));
            _rightLine.GetRectTransform().LocalPosition = new Vector3(_size.X - _outLineSize, 0f, 0f);
            _rightLine.SetTexture(_outLinePath);

            // 下
            _downLine = AddChild<Image>("downLine");
            _downLine.SetSize(new Vector2(_size.X, _outLineSize));
            _downLine.GetRectTransform().LocalPosition = new Vector3(0f, _size.Y - _outLineSize, 0f);
            _downLine.SetTexture(_outLinePath);
        }
    }
}
