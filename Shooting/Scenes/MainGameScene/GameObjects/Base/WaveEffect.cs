using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using OpenTK.Mathematics;
using GameLib_CS.GameLib.Utility;
using GameLib_CS.GameLib.Scenes.GameObjects.Unique;
using System;
using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base
{
    public class WaveEffect : GameObject
    {
        private Sprite _sprite;
        private SmoothScale _scale;
        private ContinuousRotate _rotate;
        private AutoDestroy _autoDestroy;
        private ColorMultiplyEffect _colorMultiply;
        private CoroutineManager _cm = new CoroutineManager();

        private Color4 _fromColor;
        private Color4 _toColor;
        private Vector2 _fromScale;
        private Vector2 _toScale;
        private float _duration;
        private float _rotationSpeedX;
        private float _rotationSpeedY;
        private float _rotationSpeedZ;
        private float _lifetime;
        private float _spawnRadius;
        private bool _isPingPong = false;
        private bool _fadeInOnce = false;
        private bool _hasFadedIn = false;



        private Func<float, float> _easingFunction;

        private static readonly Vector2 _defaultScaleFrom = new Vector2(0.1f);
        private static readonly Vector2 _defaultScaleTo = new Vector2(7f);
        private static readonly Color4 _defaultFromColor = new Color4(1f, 1f, 1f, 0.18f);
        private static readonly Color4 _defaultToColor = new Color4(1f, 1f, 1f, 0.1f);
        private static readonly float _defaultDuration = 0.3f;
        private static readonly float _defaultRotationSpeedX = 0f;
        private static readonly float _defaultRotationSpeedY = 0f;
        private static readonly float _defaultRotationSpeedZ = 180f;
        private static readonly float _defaultLifetime = 0.3f;
        private static readonly float _defaultSpawnRadius = 50f;
        private static readonly Func<float, float> _defaultEasing = Easing.Linear;

        private RandomManager _rm = RandomManager.Instance;

        public override void Load()
        {
            base.Load();
            _sprite = AddComponent<Sprite>();
            _sprite.SetTexture("images/hadou1.png");

            _scale = AddComponent<SmoothScale>();
            _rotate = AddComponent<ContinuousRotate>();
            _autoDestroy = AddComponent<AutoDestroy>();
            _colorMultiply = AddComponent<ColorMultiplyEffect>();

            // デフォルト値の適用
            SetColor(_defaultFromColor, _defaultToColor);
            SetScale(_defaultScaleFrom, _defaultScaleTo);
            SetDuration(_defaultDuration);
            SetEasing(_defaultEasing);
            SetRotationSpeed(_defaultRotationSpeedX, _defaultRotationSpeedY, _defaultRotationSpeedZ);
            SetLifetime(_defaultLifetime);
        }
        public WaveEffect SetPingPong(bool enable)
        {
            _isPingPong = enable;
            return this;
        }

        public WaveEffect SetColor(Color4 fromColor, Color4 toColor)
        {
            _fromColor = fromColor;
            _toColor = toColor;
            _sprite.SetColor(_fromColor);
            return this;
        }
        public WaveEffect SetAlpha(float fromAlpha,  float toAlpha)
        {
            _fromColor.A = fromAlpha;
            _toColor.A = toAlpha;
            _sprite.SetColor(_fromColor);
            return this;
        }

        public WaveEffect SetScale(Vector2 fromScale, Vector2 toScale)
        {
            _fromScale = fromScale;
            _toScale = toScale;
            return this;
        }
        public WaveEffect EnableFadeInOnce(bool enable)
        {
            _fadeInOnce = enable;
            return this;
        }


        public WaveEffect SetDuration(float duration)
        {
            _duration = duration;
            return this;
        }

        public WaveEffect SetEasing(Func<float, float> easingFunction)
        {
            _easingFunction = easingFunction;
            return this;
        }

        public WaveEffect SetRotationSpeed(float x, float y, float z)
        {
            _rotationSpeedX = x;
            _rotationSpeedY = y;
            _rotationSpeedZ = z;
            return this;
        }
        public WaveEffect SetSpawnRadius(float radius)
        {
            _spawnRadius = radius;
            return this;
        }
        public WaveEffect SetLifetime(float lifetime)
        {
            _lifetime = lifetime;
            return this;
        }

        public void PlayEffect()
        {
            // ランダム位置にぶれ
            GetTransform().LocalPosition = new Vector3(
                GetTransform().LocalPosition.X + _rm.GetRandomFloat(-_spawnRadius, _spawnRadius),
                GetTransform().LocalPosition.Y + _rm.GetRandomFloat(-_spawnRadius, _spawnRadius),
                0
            );

            // 拡大・回転・色変化（通常方向）
            _scale.SetScales(_fromScale, _toScale).SetDuration(_duration).SetEasing(_easingFunction).PlayEffect();
            _rotate.SetSpeed(
                _rm.GetRandomFloat(-_rotationSpeedX - 20, _rotationSpeedX + 20),
                _rm.GetRandomFloat(-_rotationSpeedY - 20, _rotationSpeedY + 20),
                _rm.GetRandomFloat(_rotationSpeedZ - 30, _rotationSpeedZ + 30)
            ).SmoothStart(_duration);

            if (_fadeInOnce && !_hasFadedIn)
            {
                Color4 start = _toColor;
                start.A = 0f;
                _sprite.SetColor(start);
                _colorMultiply.SetTargetColor(_toColor).SetDuration(_duration).PlayOverwriteEffect();
                _hasFadedIn = true;
            }
            else
            {
                _colorMultiply.SetTargetColor(_toColor).SetDuration(_duration).PlayOverwriteEffect();
            }


            if (_isPingPong)
            {
                // ピンポン再生の場合：逆再生処理を予約
                _cm.DelayExecute(() =>
                {
                    // 戻す（逆方向に再度再生）
                    _scale.SetScales(_toScale, _fromScale).SetDuration(_duration).SetEasing(_easingFunction).PlayEffect();
                    _colorMultiply.SetTargetColor(_fromColor).SetDuration(_duration).PlayOverwriteEffect();
                }, _duration);

            }
            else
            {
                // 通常：一方向＋寿命で消滅
                _autoDestroy.SetLifetime(_lifetime);
            }
        }


        public override void Start()
        {
            base.Start();
        }
        public override void Update()
        {
            base.Update();
            _cm.Update(SDLTimer.DeltaTime);
        }
    }
}
