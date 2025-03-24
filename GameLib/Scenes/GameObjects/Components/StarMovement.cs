using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Utility;
using OpenTK.Mathematics;
using System;
using System.Collections;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components
{
    public class StarMovement : Component
    {
        private Vector3 _velocity = new Vector3(0, -1, 0);
        private float _speed = 100f;
        private float _lifetime = 5f;
        private Vector2 _size = new Vector2(20f);
        private Func<float, float> _fadeEasing = Easing.EaseInBack;
        private Vector2 _brightnessRange = new Vector2(0.6f, 1.0f);

        private CoroutineManager _coroutineManager = new CoroutineManager();
        private Sprite _sprite;
        private RandomManager _rm = RandomManager.Instance;


        public override void Load()
        {
            base.Load();

            _sprite = GetOwner().GetComponent<Sprite>();
            if (_sprite == null)
            {
                Console.WriteLine("[StarMovementComponent] Sprite が見つかりません。");
                return;
            }

            _sprite.SetSize(_size);
            
        }
        public void ApplySetting()
        {
            _coroutineManager.DelayExecute(() => GetOwner().Destroy(), _lifetime);
            _coroutineManager.StartCoroutine(FadeCoroutine());
        }

        public override void Update()
        {
            base.Update();
            _coroutineManager.Update(SDLTimer.DeltaTime);

            var transform = GetOwner().GetTransform();
            transform.LocalPosition += _velocity * _speed * SDLTimer.DeltaTime;
        }

        private IEnumerator FadeCoroutine()
        {
            float elapsed = 0f;
            while (elapsed < _lifetime)
            {
                elapsed += SDLTimer.DeltaTime;
                float t = Math.Clamp(elapsed / _lifetime, 0f, 1f);
                float eased = _fadeEasing(t);

                Color4 color = _sprite.GetColor();
                float baseColor = _rm.GetRandomFloat(_brightnessRange.X, _brightnessRange.Y);
                float alpha = 1f - eased;
                
                

                GetOwner().GetTransform().LocalScale = new Vector2(1f - eased);
                yield return null;
            }
        }

        // ======= オプション設定 =======

        public StarMovement SetVelocity(Vector3 direction)
        {
            _velocity = direction.Normalized();
            return this;
        }

        public StarMovement SetSpeed(float speed)
        {
            _speed = speed;
            return this;
        }

        public StarMovement SetLifetime(float time)
        {
            _lifetime = time;
            return this;
        }

        public StarMovement SetSize(Vector2 size)
        {
            _size = size;
            return this;
        }

        public StarMovement SetFadeEasing(Func<float, float> easing)
        {
            _fadeEasing = easing;
            return this;
        }

        public StarMovement SetBrightnessRange(float min, float max)
        {
            _brightnessRange = new Vector2(min, max);
            return this;
        }
        public StarMovement SetColor(Color4 color)
        {
            _sprite.SetColor(color);
            return this;
        }
    }
}
