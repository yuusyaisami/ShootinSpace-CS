using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base
{
    // 弾幕
    public class Bullet : GameObject
    {
        private Sprite _sprite;
        private Collider _collider;
        private Entity _owner; // 誰の弾幕か
        public Entity GetOwner() =>_owner;
        private EntityType _entityType;

        private float _damage = 10f;
        private float _speed = 500f;
        public int Id = 0;
        private int _effectId = 0;
        private Vector2 _direction;
        public Vector2 GetDirection() => _direction;
        public Vector3 GetDirection3() => new Vector3(_direction);
        public override void Load()
        {
            base.Load();
            _collider = AddComponent<Collider>();
            _collider.Layer = CollisionLayer.Bullet;

            
            _collider.SetCollisionEnter(OnColliderEnter);
            _collider.IsTrigger = true;
            _sprite = AddComponent<Sprite>();
            _collider.SetTransform(true);
            _collider.SetRadius(10);
            _sprite.SetSize(new Vector2(20f), false);
            _sprite.SetFlipY(true);

            _sprite.SetLayer(1);

            SetEntityType(EntityType.Physics);
        }
        public override void Update()
        {
            base.Update();
            if (GetTransform().GlobalPosition.X > 1920/2f) Destroy();
            else if (GetTransform().GlobalPosition.X < -1920/2f) Destroy();
            else if(GetTransform().GlobalPosition.Y > 1080/2f) Destroy();
            else if (GetTransform().GlobalPosition.Y < -1080f/2) Destroy();
        }
        public void SetOwner(Entity owner)
        {
            _owner = owner;
            SetEntityType(_owner.GetEntityType());
            if(_owner is Player)
            {
                _collider.AddTargetLayer(CollisionLayer.Enemy);
            }
            else
            {
                _collider.AddTargetLayer(CollisionLayer.Player);
            }
        }
        public void SetDirection(Vector2 direction)
        {
            _direction = direction;
            _collider.Velocity = new Vector3(direction.X * _speed, direction.Y * _speed, 0f);
        }
        public void SetDamage(float damage)
        {
            _damage = damage;
        }
        public void SetEntityType(EntityType entityType)
        {
            _entityType = entityType;
        }
        public void SetSpeed(float speed)
        {
            _speed = speed;
            _collider.Velocity = new Vector3(_direction.X * _speed, _direction.Y * _speed, 0f);
        }
        public void OnColliderEnter(Collider me, Collider other)
        {
            // 体力を減らす処理を入れる
            Health hp = other.GetOwner().GetComponent<Health>();
            if (hp != null)
            {
                // ヒットした相手がPlayerだった
                if(hp.GetOwner() is Player)
                {
                    if(_owner is Player)
                    {
                        // 弾幕の所有者がPlayer
                    }
                    else if(_owner is Enemy)
                    {
                        // 弾幕の所有者はEnemy
                        hp.HitDamage(_damage, _entityType);
                        Destroy();
                    }
                }
                else if(hp.GetOwner() is Enemy)
                {
                    if(_owner is Player)
                    {
                        // 弾幕の所有者はPlayer
                        hp.HitDamage(_damage, _entityType);
                        OnCreateHitEffect();
                        Destroy();
                    }
                    else if(_owner is Enemy)
                    {
                        // 弾幕の所有者は同じタイプ
                    }
                }
            }
            
        }
        /// <summary>
        /// 死亡時に生成するエフェクト
        /// </summary>
        public virtual void OnCreateHitEffect()
        {
            WaveEffect effect = CreateWaveEffect1();
            effect.PlayEffect();
        }
        public WaveEffect CreateWaveEffect1()
        {
            WaveEffect effect = GetScene().AddGameObject<WaveEffect>($"waveEffect{_owner.Name}{Id}{_effectId}");
            effect.GetTransform().LocalPosition = GetTransform().GlobalPosition;
            return effect;
        }
        public void ForceDead()
        {
            OnCreateHitEffect();


            AutoCollectItem itemInstance = GetScene().AddGameObject<AutoCollectItem>($"item{Name}");
            itemInstance.GetTransform().LocalPosition = GetTransform().GlobalPosition;
            Destroy();
        }
        public override void Destroy()
        {
            
            base.Destroy();
        }


    }
}
