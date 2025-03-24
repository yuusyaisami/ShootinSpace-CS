using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.GameLib.Manager;
using OpenTK.Mathematics;
using System;
using System.Collections;
using GameLib_CS.GameLib.Scenes.GameObjects.Unique;

namespace GameLib_CS.GameLib.Scenes.GameObjects.Components
{
    public class ParticleEffect : Component
    {
        private CoroutineManager _coroutineManager = new CoroutineManager();

        // エフェクトの基本パラメータ
        private string _path;
        private float _duration = 0.5f;
        private int _count = 10;

        private float _minAngle = 0f;
        private float _maxAngle = 360f;

        private float _minSpeed = 100f;
        private float _maxSpeed = 300f;

        private float _interval = 0f;
        private float _positionOffsetRadius = 0f;

        // アニメーション設定
        private bool _enableAnimation = false;
        private int _animRows = 1;
        private int _animCols = 1;
        private float _animSpeed = 0.1f;

        // セットアップ用メソッド群
        public ParticleEffect SetPath(string path)
        {
            _path = path;
            return this;
        }

        public ParticleEffect SetDuration(float duration)
        {
            _duration = duration;
            return this;
        }

        public ParticleEffect SetCount(int count)
        {
            _count = count;
            return this;
        }

        public ParticleEffect SetAngleRange(float minAngle, float maxAngle)
        {
            _minAngle = minAngle;
            _maxAngle = maxAngle;
            return this;
        }

        public ParticleEffect SetSpeedRange(float minSpeed, float maxSpeed)
        {
            _minSpeed = minSpeed;
            _maxSpeed = maxSpeed;
            return this;
        }

        public ParticleEffect SetInterval(float interval)
        {
            _interval = interval;
            return this;
        }

        public ParticleEffect SetPositionOffset(float radius)
        {
            _positionOffsetRadius = radius;
            return this;
        }

        public ParticleEffect EnableAnimation(int rows, int cols, float speed)
        {
            _enableAnimation = true;
            _animRows = rows;
            _animCols = cols;
            _animSpeed = speed;
            return this;
        }

        public void PlayEffect()
        {
            _coroutineManager.StartCoroutine(SpawnParticlesCoroutine());
        }

        private IEnumerator SpawnParticlesCoroutine()
        {
            for (int i = 0; i < _count; i++)
            {
                if (_interval > 0f)
                {
                    float delay = RandomManager.Instance.GetRandomFloat(0f, _interval);
                    yield return new WaitForSeconds(delay);
                }

                SpawnSingleParticle();
            }
        }

        private void SpawnSingleParticle()
        {
            float angleDeg = RandomManager.Instance.GetRandomFloat(_minAngle, _maxAngle);
            float angleRad = MathHelper.DegreesToRadians(angleDeg);
            float speed = RandomManager.Instance.GetRandomFloat(_minSpeed, _maxSpeed);
            Vector2 velocity = new Vector2(MathF.Cos(angleRad), MathF.Sin(angleRad)) * speed;

            // 現在位置＋ブレで生成位置を決定
            Vector3 basePosition = GetOwner().GetTransform().GlobalPosition;
            Vector2 offset = Vector2.Zero;

            if (_positionOffsetRadius > 0f)
            {
                offset = RandomManager.Instance.GeneratePointInCircle(0, 0, _positionOffsetRadius, 0);
            }

            Vector3 spawnPosition = basePosition + new Vector3(offset.X, offset.Y, 0f);

            // Particle生成
            SpriteObject particle = GetOwner().GetScene().AddGameObject<SpriteObject>($"Particle{offset.X}{offset.Y}");
            particle.GetTransform().LocalPosition = spawnPosition;
            particle.GetTransform().LocalRotation = new Vector3(0f, 0f, angleDeg);

            // テクスチャ設定
            particle.GetComponent<Sprite>().SetTexture(_path);

            // アニメーション設定（必要であれば）
            if (_enableAnimation)
            {
                var anim = particle.AddComponent<SpriteAnimation>()
                                   .SetMatrix(_animRows, _animCols);
                anim.SetPlaySpeed(_animSpeed);
                anim.Play(0, _animCols - 1);
            }

            // 挙動（移動・寿命）設定
            particle.AddComponent<ParticleBehavior>()
                    .SetVelocity(velocity)
                    .SetLifespan(_duration);
        }

        public override void Update()
        {
            base.Update();
            _coroutineManager.Update(SDLTimer.DeltaTime);
        }
    }
}
