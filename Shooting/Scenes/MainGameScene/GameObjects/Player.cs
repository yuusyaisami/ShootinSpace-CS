using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using System;
using System.Collections.Generic;
using OpenTK.Mathematics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components;
using System.Runtime.CompilerServices;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Bullets;
using GameLib_CS.GameLib.Utility;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components.Shoots;
using GameLib_CS.Shooting.Scenes.NewGameScene.GameObjects;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.PanelObjects;
using SharpDX.Multimedia;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects
{
    
    internal class Player : Entity
    {
        private Collider _collider;
        private Sprite _sprite;
        private Health _health;
        private DoubleShoot _shoot;

        private Shield _shield;
        private HitPlayer _hitPlayer;
        private SpriteAnimation _animation;
        private ParticleEffect _particleEffect;
        private WaveEffect _waveEffect;

        private float _speed = 600;
        private float _fastSpeed = 600f;
        private float _slowSpeed = 300f;
        private float _magnetRadius = 100f;

        private float _shootInterval = 0.05f;
        private float _shootBulletSpeed = 3000f;
        private float _shootElapsedTime;
        private float _consumptionEnergy = 1f;

        private float _score;
        public float GetScore() => _score;

        private float _changeInterval = 1f;
        private float _changeElapsedTime;
        private bool _canChange;

        private InputAction downAction;
        private InputAction upAction;
        private InputAction leftAction;
        private InputAction rightAction;
        private InputAction clickAction;
        private InputAction slowAction;

        private AdvancedTargetShoot _targetShoot;
        private int _numPowerUp = 0;
        private int _soundCount = 0;

        private InputAction changeTypeAction;
        public override void Load()
        {
            base.Load();
            GetTransform().LocalPosition = new Vector3(-200, 0f, 0f);
            _shield = AddChild<Shield>("shield");
            _hitPlayer = AddChild<HitPlayer>("hitPlayer");
            _hitPlayer.SetActive(false);
            _shield.SetActive(false);
            _collider = GetComponent<Collider>();
            _collider.Layer = CollisionLayer.Player;
            _collider.AddTargetLayer(CollisionLayer.Enemy);
            _collider.AddTargetLayer(CollisionLayer.Bullet);
            _collider.AddTargetLayer(CollisionLayer.Default);
            _sprite = GetComponent<Sprite>();
            _sprite.SetSize(new Vector2(80f, 60f), false);
            _sprite.SetTexture("images/Flayer.png");
            _animation = AddComponent<SpriteAnimation>();
            _particleEffect = AddComponent<ParticleEffect>();
            _particleEffect.SetPath("images/bakuhatu1.png");
            _particleEffect.SetAngleRange(0f, 360f);
            _particleEffect.SetInterval(0.05f);
            _particleEffect.EnableAnimation(1, 8, 0.8f);
            _particleEffect.SetDuration(5f);
            _particleEffect.SetPositionOffset(100);
            _particleEffect.SetSpeedRange(5, 20f);
            _particleEffect.SetCount(20);
            _animation.SetMatrix(1, 2);
            _animation.SetMatrixUV(0);


          
          
            _collider.SetRadius(18f);
            _health = GetComponent<Health>();
            _health.SetOnHitDamage(OnHitDamage);
            _shoot = AddComponent<DoubleShoot>();
            
            _shoot.SetDamage(7f);
            _shoot.SetBulletSpeed(_shootBulletSpeed);
            _targetShoot = AddComponent<AdvancedTargetShoot>();
            _targetShoot.IsActive = false;
            _targetShoot.SetBullet<Energy1Bullet>();
            _targetShoot.SetColor(new Color4(2, 2, 1, 0.8f));
            _targetShoot.SetBulletSpeed(_shootBulletSpeed);
            _targetShoot.SetDamage(2f);
            
            downAction = InputManager.Instance.GetAction("MoveDown");
            upAction = InputManager.Instance.GetAction("MoveUp");
            leftAction = InputManager.Instance.GetAction("MoveLeft");
            rightAction = InputManager.Instance.GetAction("MoveRight");
            clickAction = InputManager.Instance.GetAction("Select");
            slowAction = InputManager.Instance.GetAction("Shift");
            changeTypeAction = InputManager.Instance.GetAction("RotationRight");
        }
        public override void Start()
        {
            base.Start();
            _shoot.SetBullet<Normal1Bullet>();
        }
        public override void Update()
        {
            base.Update();
            Vector2 normalizeVelocity = new Vector2(0f);
            if (downAction.IsHeld)
            {
                normalizeVelocity += new Vector2(0f, -_speed);
            }
            else if(upAction.IsHeld)
            {
                normalizeVelocity += new Vector2(0f, _speed);
                _animation.SetMatrixUV(1);
            }
            else
            {
                normalizeVelocity = new Vector2(normalizeVelocity.X, 0f);
                _animation.SetMatrixUV(0);
            }
            if (rightAction.IsHeld)
            {
                normalizeVelocity += new Vector2(_speed, 0f);
            }
            else if (leftAction.IsHeld)
            {
                normalizeVelocity += new Vector2(-_speed, 0f);
            }
            else 
            {
                normalizeVelocity = new Vector2(0f, normalizeVelocity.Y);
            }
            normalizeVelocity.NormalizeFast();
            _collider.Velocity = new Vector3(normalizeVelocity.X * _speed, normalizeVelocity.Y * _speed, 0f);
            if (slowAction.IsPressed) SetSlowSpeed(true);
            else if (slowAction.IsReleased) SetSlowSpeed(false);
            ChangeType();
            if (clickAction.IsHeld)
            {
               Shoot();
            }
        }

        private void ChangeType()
        {
            _changeElapsedTime += SDLTimer.DeltaTime;
            if (_changeInterval < _changeElapsedTime)
            {
                _canChange = true;

            }
            if (changeTypeAction.IsPressed && _canChange)
            {
                TriggerChangeType();
            }
        }
        private void SetSlowSpeed(bool isSlow)
        {
            if (isSlow)
            {
                _speed = _slowSpeed;
                _hitPlayer.SetActive(true);
            }
            else
            {
                _speed = _fastSpeed;
                _hitPlayer.SetActive(false);
            }
        }
        public void TriggerChangeType()
        {
            _changeElapsedTime = 0f;
            _canChange = false;
            if (entityType == EntityType.Physics)
            {
                entityType = EntityType.Energy;
                _shield.SetActive(true);
                _shoot.SetBullet<Energy1Bullet>();
            }
            else if (entityType == EntityType.Energy)
            {
                entityType = EntityType.Physics;
                _shield.SetActive(false);
                _shoot.SetBullet<Normal1Bullet>();
            }
        }
        public void OnHitDamage(float damage)
        {
            StartCoroutine(_health.SetInvincible(3f));
            SEManager.Instance.PlaySE("hitDamage");
            for (int i = 0; i < 5; i++)
            {
                _waveEffect = AddChild<WaveEffect>($"waveEffect{i*SDLTimer.DeltaTime}");
                _waveEffect.SetScale(new Vector2(2f), new Vector2(0.1f));
                _waveEffect.SetDuration(3f);
                _waveEffect.SetLifetime(3f);
                _waveEffect.SetColor(Color4.IndianRed, Color4.DarkRed);
                _waveEffect.SetEasing(Easing.EaseSlowFastSlowFast);
                _waveEffect.SetAlpha(0.8f, 0.5f);
                _waveEffect.SetRotationSpeed(30, 30, 180);
                _waveEffect.PlayEffect();
            }
        }
        public void Shoot()
        {
            _shootElapsedTime += SDLTimer.DeltaTime;
            if (_shootInterval < _shootElapsedTime)
            {
                if (entityType == EntityType.Energy)
                {
                    if (_health.Energy < _consumptionEnergy) return;
                    _health.Energy -= _consumptionEnergy;
                }
                
                _shoot.Fire();
                _soundCount++;
                if(_soundCount % 2 == 0)
                SEManager.Instance.PlaySE("Shoot");
                if(_targetShoot.IsActive)
                {
                    _targetShoot.AutoTargetSearch(1500f, 120f); // 射程800px・視野角90度

                    _targetShoot.Fire();
                    
                    

                }
                _shootElapsedTime = 0f;
            }
        }
        public float GetMagnetRadius()
        {
            return _magnetRadius;
        }
        public void AddScore(float score)
        {
            _score += score;
        }
        public void PowerUp()
        {
            _shoot.SetDamage(_shoot.GetDamage() + 1f);
            _numPowerUp++;
            
            SEManager.Instance.PlaySE("powerUP");
            switch (_numPowerUp)
            {
                case 1:
                    _shoot.SetNum(2) ;
                    break;
                case 2:
                    _targetShoot.IsActive = true;
                    break;

            }
        }
        public override void OnDead()
        {
            base.OnDead();
            _particleEffect.PlayEffect();
            for(int i = 0; i < 5; i++)
            {
                _waveEffect = AddChild<WaveEffect>($"waveEffect{i * SDLTimer.DeltaTime}");
                _waveEffect.SetScale(new Vector2(0.1f), new Vector2(3f));
                _waveEffect.SetDuration(3f);
                _waveEffect.SetLifetime(3f);
                _waveEffect.SetColor(Color4.IndianRed, Color4.DarkRed);
                _waveEffect.SetEasing(Easing.EaseSlowFastSlowFast);
                _waveEffect.SetAlpha(0.3f, 0.1f);
                _waveEffect.SetRotationSpeed(30, 30, 180);
                _waveEffect.PlayEffect();
                
                SEManager.Instance.PlaySE("Dead");
                SEManager.Instance.FadeOutSE("Boss1", 1);
                GameStatePanel intro = (GameStatePanel)GetScene().GetGameObjectDeep("gameStatePanel");
                IntroductionField introductionField = (IntroductionField)GetScene().GetGameObjectDeep("introductionField");
                intro.SetDeadPanel();

                introductionField.IsUpdate = false;
            }
          
            DelayExecute(SetActive, false, 1f);
        }
    }
}
