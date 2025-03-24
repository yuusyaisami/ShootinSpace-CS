using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects.Unique;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.GameLib.Scenes.GameObjects.Components
{
    internal class ParticleTrail : Component
    {
        private float _spawnInterval = 0.1f; // パーティクルの生成間隔
        private int _id;
        private float _elapsedTime = 0f;
        private Color4 _trailColor = Color4.White;
        private string _particlePath = "images/Bullet1.png";
        private float _particleLifetime = 0.75f;
        private Vector2 _particleSize = new Vector2(20, 20);

        private Vector2 _spawnCenter = Vector2.Zero;
        private float _spawnRadius = 50f; // デフォルトの範囲
        private bool _autoSetBySprite = true;
        public ParticleTrail SetTrailColor(Color4 color)
        {
            _trailColor = color;
            return this;
        }

        public ParticleTrail SetLifetime(float lifetime)
        {
            _particleLifetime = lifetime;
            return this;
        }

        public ParticleTrail SetParticleSize(Vector2 size)
        {
            _particleSize = size;
            return this;
        }
        public ParticleTrail SetSpawnRadius(float radius)
        {
            _spawnRadius = radius;
            _autoSetBySprite = false;
            return this;
        }

        public ParticleTrail SetSpawnCenter(Vector2 center)
        {
            _spawnCenter = center;
            return this;
        }

        public Vector2 GetRandomSpawnPoint(float particleRadius = 0f)
        {
            var point = RandomManager.Instance.GeneratePointInCircle(
                _spawnCenter.X,
                _spawnCenter.Y,
                _spawnRadius,
                particleRadius
            );

            return point;

        }

        public override void SetOwner(GameObject owner)
        {
            base.SetOwner(owner);

            if (!_autoSetBySprite) return; // 手動設定済みの場合はスキップ

            Sprite sprite = owner.GetComponent<Sprite>();
            if (sprite != null)
            {
                Vector2 size = sprite.GetSize();
                _spawnRadius = MathF.Min(size.X, size.Y) / 2f;
            }
        }

        public override void Update()
        {
            base.Update();

            _elapsedTime += SDLTimer.DeltaTime;

            if (_elapsedTime >= _spawnInterval)
            {
                SpawnParticle();
                _elapsedTime = 0f;
            }
        }

        private void SpawnParticle()
        {
            SpriteObject particle = GetOwner().GetScene().AddGameObject<SpriteObject>($"{GetOwner().Name}PT{_id++}");

            // Spriteの設定
            particle.SetTexture(_particlePath);
            particle.SetSize(_particleSize);
            particle.SetColor(_trailColor);
            particle.SetLayer(-1);

            SpriteAnimation sa = particle.AddComponent<SpriteAnimation>();
            sa.SetMatrix(1, 4);
            sa.Play(0, 3, true);

            // パーティクルの初期位置を設定
            particle.GetTransform().LocalPosition = GetOwner().GetTransform().GlobalPosition;
            Vector2 delta = GetRandomSpawnPoint();
            particle.GetTransform().LocalPosition += new Vector3(delta.X, delta.Y, 0f);

            // パーティクル消滅用コルーチン
            particle.AddComponent<AutoDestroy>().SetLifetime(_particleLifetime);

            // 追加：親がColliderを持っているかチェックして速度を渡す
            Collider parentCollider = GetOwner().GetComponent<Collider>();
            if (parentCollider != null)
            {
                Vector3 parentVelocity = parentCollider.Velocity;

                // パーティクルは親より少し遅く動く（0.8倍の速度）
                particle.AddComponent<SimpleMover>().SetVelocity(parentVelocity * 0.8f);
            }
        }

    }
    public class SimpleMover : Component
    {
        private Vector3 _velocity = Vector3.Zero;

        public SimpleMover SetVelocity(Vector3 velocity)
        {
            _velocity = velocity;
            return this;
        }

        public override void Update()
        {
            base.Update();

            GetOwner().GetTransform().LocalPosition += _velocity * SDLTimer.DeltaTime;
        }
    }

    // パーティクル自動消滅用コンポーネント
    public class AutoDestroy : Component
    {
        private float _lifetime = 2f;
        private float _elapsedTime;

        public AutoDestroy SetLifetime(float lifetime)
        {
            _lifetime = lifetime;
            return this;
        }

        public override void Update()
        {
            base.Update();
            if (_lifetime == -1) return;
            _elapsedTime += SDLTimer.DeltaTime;

            if (_elapsedTime >= _lifetime)
            {
                GetOwner().Destroy();
            }
        }
    }
}