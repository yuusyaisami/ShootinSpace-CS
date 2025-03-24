using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.GameLib.Utility;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base;
using System.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK.Mathematics;
using System.Security.Cryptography;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components
{
    internal class Health : Component
    {
        public float HP { get; set; }
        public float MaxHP { get; set; }

        public float Energy { get; set; }
        public float MaxEnergy { get; set; }

        public float DefPhysics { get; set; } // パーセントカット
        public float DefEnergy { get; set; }

        public bool IsInvincible { get; set; }

        public float BaffDefPhysics { get; set; } // 追加効果のダメージカット
        public float BaffDefEnergy { get; set; }
        public bool IsAlive { get; set; }
        public bool IsShield { get; set; }
        private Action<float> _onHitDamage;
        private Action _onDead;
        private Action _onChargeEnergy;
        private Action _onHealHP;
        private int _effectID;
        public override void Load()
        {
            base.Load();
            HP = 30f;
            MaxHP = 30f;

            Energy = 0f;
            MaxEnergy = 100f;

            DefPhysics = 0.8f;
            DefEnergy = 1.2f; // 通常ダメージの1.2f倍ダメージ
            BaffDefPhysics = 1.0f;
            BaffDefEnergy = 1.0f;
            IsAlive = true;
        }
        public void SetOnHitDamage(Action<float> onHitDamage)
        {
            _onHitDamage = onHitDamage;
        }
        public void SetOnChargeEnergy(Action onChargeEnergy)
        {
            _onChargeEnergy = onChargeEnergy;
        }
        public void SetOnHealHP(Action onHealHP)
        {
            _onHealHP = onHealHP;
        }
        public void SetOnDead(Action onDead)
        {
            _onDead = onDead;
        }
        // 無敵時間の演出を入れる
        public IEnumerator SetInvincible(float duration)
        {
            Sprite _sprite = GetOwner().GetComponent<Sprite>();
            IsInvincible = true;
            float elapsedTime = 0f ;
            while(elapsedTime < duration)
            {
                elapsedTime += SDLTimer.DeltaTime;
                float t = elapsedTime / duration;
                float easing = Easing.EaseInOutCubic(t);
                _sprite.SetColor(new OpenTK.Mathematics.Color4(1f, Math.Max(0.7f, easing), Math.Max(0.7f, easing), Math.Max(0.25f, easing)));
                yield return null;
            }
            _sprite.SetEffect(GameLib.Scenes._Renderer.EffectType.None, 1f);
            _sprite.SetColor(new OpenTK.Mathematics.Color4(1f, 1f, 1f, 1f));
            IsInvincible = false;

        }
        public void HitDamage(float damage, EntityType type)
        {
            if (IsInvincible)
            {
                return;
            }
            if(HP > 0)
            {
                if (type == EntityType.Physics)
                {
                    _Damage(damage, type);
                }
                else if (type == EntityType.Energy)
                {
                    Entity owner = (Entity)GetOwner();
                    if (owner.GetEntityType() != EntityType.Energy)
                        _Damage(damage, type);
                    else
                    {
                        ChargeEnergy(10);
                        
                    }
                }
                
            }
            if(HP <= 0)
            {
                HP = 0;
                IsAlive = false;
                if(_onDead != null) _onDead();
            }
            if (Energy > MaxEnergy) Energy = MaxEnergy;
        }
        private void _Damage(float damage, EntityType type)
        {
            if (_onHitDamage != null) _onHitDamage(damage);
            if (type == EntityType.Physics)
            {
                HP -= damage * DefPhysics * BaffDefPhysics;
            }
            else if (type == EntityType.Energy)
            {
                HP -= damage * DefEnergy * BaffDefEnergy;
            }
        }
        public void ChargeEnergy(float energy)
        {
            Energy += energy;
            WaveEffect wave = GetOwner().GetScene().AddGameObject<WaveEffect>($"{GetOwner().Name}WaveEffect{_effectID}");
            wave.GetTransform().LocalPosition = GetOwner().GetTransform().GlobalPosition;
            wave.SetScale(new Vector2(3f, 3f), new Vector2(0.1f, 0.1f));
            wave.SetDuration(0.5f);
            wave.SetLifetime(0.5f);
            wave.SetRotationSpeed(40, 40, 50);
            wave.PlayEffect();
            Energy = Math.Min(Energy, MaxEnergy);
            if (_onChargeEnergy != null) _onChargeEnergy();
        }
        public void HealHP(float value)
        {
            HP += value;
            HP = Math.Min(HP, MaxHP);
            if (_onHealHP != null) _onHealHP();
        }
    }
}
