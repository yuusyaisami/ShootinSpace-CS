using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components;
using OpenTK.Mathematics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Utility;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base
{
    internal class AutoCollectItem : GameObject
    {
        private ItemType _itemType;
        private float _applyValue = 0.5f;
        private float _score = 100f;

        // 初速設定
        private float _initialSpeed = 300f; // 最初の速度
        private float _randomSpreadAngle = 30f; // 逆方向への拡散角度
        private float _delayBeforeChase = 0.1f; // 追尾開始までの時間

        // 追尾関連
        private float _chaseDuration = 0.5f; // 追尾フェーズの最大時間
        private float _maxChaseSpeed = 3000f; // 追尾時の最大速度
        private float _minChaseSpeed = 10f; // 追尾開始時の最低速度
        private float _accelerationTime = 0.25f; // 追尾開始のスムーズな移行時間

        private bool _isChasing = false;
        private bool _isStartingChase = false;
        private float _chaseTimeElapsed = 0f; // 追尾時間

        private Player _player;
        private Sprite _sprite;
        private SpriteAnimation _animation;
        private CoroutineManager _cm = new CoroutineManager();
        private Vector3 _velocity; // **Colliderを使わず、自前で速度管理**

        public override void Load()
        {
            _sprite = AddComponent<Sprite>();
            _sprite.SetTexture("images/Star.png");
            _sprite.SetColor(Color4.LightGreen);
            _sprite.SetAlpha(RandomManager.Instance.GetRandomFloat(0.2f, 0.5f));
            _sprite.SetSize(new Vector2(40));
            SetLayer(-1);

            _animation = AddComponent<SpriteAnimation>();
            _animation.SetMatrix(1, 7);
        }

        public void SetItemType(ItemType type)
        {
            _itemType = type;
        }

        public void SetValue(float value)
        {
            _applyValue = value;
        }

        public override void Start()
        {
            base.Start();
            _player = FindPlayer(); // **プレイヤーを探す**
            _animation.Play(1, 4, true);

            if (_player != null)
            {
                ApplyInitialVelocity();
                _cm.StartCoroutine(DelayThenSmoothChase());
            }
        }

        public override void Update()
        {
            base.Update();
            _cm.Update(SDLTimer.DeltaTime);

            if (_isChasing && _player != null)
            {
                _chaseTimeElapsed += SDLTimer.DeltaTime;
                float t = MathF.Min(_chaseTimeElapsed / _chaseDuration, 1.0f);
                float easing = Easing.EaseOutQuad(t); // **時間経過で滑らかに加速**
                float currentSpeed = MathHelper.Lerp(_minChaseSpeed, _maxChaseSpeed, easing);

                Vector3 direction = (_player.GetTransform().GlobalPosition - GetTransform().GlobalPosition).Normalized();
                _velocity = direction * currentSpeed;
            }

            // **Colliderを使わず、自前で位置更新**
            GetTransform().LocalPosition += _velocity * SDLTimer.DeltaTime;

            // **プレイヤーとの距離を計測し、近づいたら取得**
            if (_player != null && Vector3.Distance(GetTransform().GlobalPosition, _player.GetTransform().GlobalPosition) < 20f)
            {
                ApplyItem();
            }
        }

        /// <summary>
        /// 最初の速度をランダムな角度でプレイヤーの反対方向に設定
        /// </summary>
        private void ApplyInitialVelocity()
        {
            if (_player == null) return;

            Vector3 playerPos = _player.GetTransform().GlobalPosition;
            Vector3 itemPos = GetTransform().GlobalPosition;
            Vector3 directionToPlayer = (playerPos - itemPos).Normalized();

            // **逆方向に拡散**
            float baseAngle = MathF.Atan2(-directionToPlayer.Y, -directionToPlayer.X); // 逆方向の角度
            float randomOffset = RandomManager.Instance.GetRandomFloat(-_randomSpreadAngle, _randomSpreadAngle);
            float finalAngle = baseAngle + MathHelper.DegreesToRadians(randomOffset);

            // **速度ベクトルを計算**
            _velocity = new Vector3(MathF.Cos(finalAngle), MathF.Sin(finalAngle), 0f) * _initialSpeed;
        }

        /// <summary>
        /// 追尾フェーズにスムーズに移行する
        /// </summary>
        private IEnumerator DelayThenSmoothChase()
        {
            yield return new WaitForSeconds(_delayBeforeChase);
            _isStartingChase = true;

            float elapsed = 0f;
            Vector3 initialVelocity = _velocity;

            while (elapsed < _accelerationTime)
            {
                elapsed += SDLTimer.DeltaTime;
                float t = elapsed / _accelerationTime;
                float easing = Easing.EaseInQuad(t); // **最初はゆっくり追尾開始**

                _velocity = Vector3.Lerp(initialVelocity, Vector3.Zero, easing);
                yield return null;
            }

            _isStartingChase = false;
            _isChasing = true;
            _chaseTimeElapsed = 0f; // **追尾時間をリセット**
        }

        private void ApplyItem()
        {
            if (_player == null) return;

            if (_itemType == ItemType.HPCharge)
            {
                _player.GetComponent<Health>().HealHP(_applyValue);
                _player.AddScore(_score);
            }
            else if (_itemType == ItemType.EnergyCharge)
            {
                _player.GetComponent<Health>().ChargeEnergy(_applyValue);
                _player.AddScore(_score);
            }

            Destroy(); // **アイテムを消す**
        }

        /// <summary>
        /// ゲーム内のプレイヤーを探す
        /// </summary>
        private Player FindPlayer()
        {
            var sceneObjects = GetScene().GetAllGameObjects();
            foreach (var obj in sceneObjects)
            {
                if (obj is Player player)
                {
                    return player;
                }
            }
            return null;
        }
    }
}
