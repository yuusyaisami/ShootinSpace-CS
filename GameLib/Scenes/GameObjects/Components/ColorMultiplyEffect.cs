using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using OpenTK.Mathematics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.GameLib.Scenes.GameObjects.Components
{
    public class ColorMultiplyEffect : Component
    {
        private Color4 _targetMultiplier;
        private float _duration;
        private CoroutineManager _coroutineManager = new CoroutineManager();
        private Sprite _sprite;
        private Color4 _originalColor;
        private Color4 _targetColor;


        public ColorMultiplyEffect SetMultiplier(Color4 multiplier)
        {
            _targetMultiplier = multiplier;
            return this;
        }

        public ColorMultiplyEffect SetDuration(float duration)
        {
            _duration = duration;
            return this;
        }

        public override void Load()
        {
            base.Load();
            _sprite = GetOwner().GetComponent<Sprite>();
            if (_sprite != null)
            {
                _originalColor = _sprite.GetColor();
                
            }
        }
        public void PlayEffect()
        {
            _coroutineManager.StartCoroutine(ColorCoroutine());
        }
        public ColorMultiplyEffect SetTargetColor(Color4 color)
        {
            _targetColor = color;
            return this;
        }

        public void PlayOverwriteEffect()
        {
            _coroutineManager.StartCoroutine(ColorOverwriteCoroutine());
        }

        public override void Update()
        {
            base.Update();
            _coroutineManager.Update(SDLTimer.DeltaTime);
        }

        private IEnumerator ColorCoroutine()
        {
            float elapsed = 0f;

            while (elapsed < _duration)
            {
                elapsed += SDLTimer.DeltaTime;
                float t = elapsed / _duration;

                Color4 currentMultiplier = new Color4(
                    MathHelper.Lerp(1f, _targetMultiplier.R, t),
                    MathHelper.Lerp(1f, _targetMultiplier.G, t),
                    MathHelper.Lerp(1f, _targetMultiplier.B, t),
                    MathHelper.Lerp(1f, _targetMultiplier.A, t)
                );

                Color4 currentColor = new Color4(
                    _originalColor.R * currentMultiplier.R,
                    _originalColor.G * currentMultiplier.G,
                    _originalColor.B * currentMultiplier.B,
                    _originalColor.A * currentMultiplier.A
                );

                _sprite.SetColor(currentColor);
                yield return null;
            }

            _sprite.SetColor(new Color4(
                _originalColor.R * _targetMultiplier.R,
                _originalColor.G * _targetMultiplier.G,
                _originalColor.B * _targetMultiplier.B,
                _originalColor.A * _targetMultiplier.A
            ));
        }
        private IEnumerator ColorOverwriteCoroutine()
        {
            float elapsed = 0f;
            _originalColor = _sprite.GetColor();
            while (elapsed < _duration)
            {
                elapsed += SDLTimer.DeltaTime;
                float t = elapsed / _duration;

                Color4 currentColor = new Color4(
                    MathHelper.Lerp(_originalColor.R, _targetColor.R, t),
                    MathHelper.Lerp(_originalColor.G, _targetColor.G, t),
                    MathHelper.Lerp(_originalColor.B, _targetColor.B, t),
                    MathHelper.Lerp(_originalColor.A, _targetColor.A, t)
                );

                _sprite.SetColor(currentColor);
                yield return null;
            }

            _sprite.SetColor(_targetColor);
        }

    }
}
