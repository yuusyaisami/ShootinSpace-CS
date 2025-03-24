using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects.Unique;
using GameLib_CS.GameLib.Utility;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;


namespace GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects
{
    internal class SliderBar : Panel
    {
        private float _currentValue = 1f;
        private float _targetValue = 1f;
        public float GetTargetValue() => _targetValue;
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
        public void SetSize(Vector2 size)
        {
            _size = size;
            _back.SetSize(size);
            _value.SetSize(size);
            _delayBar.SetSize(size);
            _delayBar.GetRectTransform().LocalScale = new Vector2(0, 1f);
        }

        private Image _back;
        private Image _value;
        private Image _delayBar; // 遅れて反映される差分バー

        public override void Load()
        {
            base.Load();
            _back = AddChild<Image>("back");
            _delayBar = AddChild<Image>("delay");
            _value = AddChild<Image>("value");

            // 順序的に back → delay → value で AddChild すると前面に value が来る
            _back.SetTexture(_backPath);
            _delayBar.SetTexture(_valuePath);
            _value.SetTexture(_valuePath);

            _back.SetSize(_size);
            _delayBar.SetSize(_size);
            _value.SetSize(_size);

            _back.SetColors(Color4.Black);
            _delayBar.SetColor(new Color4(1f, 0.2f, 0.2f, 1f)); // 赤系
            _value.SetColors(Color4.White);

            _delayBar.SetLayer(1);

        }
        public void InitValue(float max, float min)
        {
            _maxValue = max;
            _minValue = min;
        }
        public void SetValue(float value)
        {
            _targetValue = value;
            _currentValue = value;
        }
        public void SmoothSetValue(float targetValue, float duration, Func<float, float> easingFunction)
        {
            // 現時点で補間中かどうかに関係なく、現在の値から補間を開始
            // _currentValue は UpdateCurrentValue によって毎フレーム更新されているので、それを起点にする
            _previousValue = _currentValue;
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

            float ratio = (_currentValue - _minValue) / (_maxValue - _minValue);
            ratio = Math.Clamp(ratio, 0f, 1f);
            float targetRatio = ((_targetValue - _minValue) / (_maxValue - _minValue));
            float diff = targetRatio - ratio; // 向き込みで扱う

            // 白バー（現在値）
            _value.GetRectTransform().LocalScale = new Vector2(ratio, 1f);
            _value.GetRectTransform().LocalPosition = new Vector3((_size.X * ratio - _size.X) / 2f, 0f, 0f);

            // 赤バー（差分部分）
            float absDiff = Math.Abs(diff);
            _delayBar.GetRectTransform().LocalScale = new Vector2(absDiff, 1f);

            // 表示位置を「valueバーの端に寄せて」描画（左右どちらにも対応）
            float barStartX = (_size.X * ratio - _size.X) / 2f;
            if (diff > 0)
            {
                // 増加中：右に伸びる赤バー → valueバーの右端が基点
                _delayBar.GetRectTransform().LocalPosition = new Vector3(_size.X * ratio * 0.5f + _size.X * absDiff * 0.5f + barStartX, 0f, 0f);
            }
            else
            {
                // 減少中：左に縮む赤バー → valueバーの右端が基点
                _delayBar.GetRectTransform().LocalPosition = new Vector3(_size.X * ratio * 0.5f - _size.X * absDiff * 0.5f + barStartX, 0f, 0f);
            }

            if (t >= 1f)
            {
                _currentValue = _targetValue;
                _isLerping = false;
            }
        }

        public override void Update()
        {
            base.Update();
            UpdateCurrentValue();
            //UpdateValue();
        }
        public override void SetColor(Color4 color)
        {
            base.SetColor(color);
            _value.SetColors(color);
            _back.SetColors(Color4.Black);
            _delayBar.SetColors(new Color4(1f, 0.2f, 0.2f, 1f)); // 赤系
        }

       
    }
}
