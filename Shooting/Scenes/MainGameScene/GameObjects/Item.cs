using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using System;
using OpenTK.Mathematics;
using System.Collections;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components;
using GameLib_CS.GameLib.Utility;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects
{
    public enum ItemType
    {
        EnergyCharge,
        HPCharge,
        PowerUp,
        None,
    }

    public class Item : GameObject
    {
        private ItemType _itemType;
        private float _acceleration;
        private float _maxSpeed = 200;
        private float _applyValue = 10f;
        private float _score = 1000f;
        private float _magnetism = 100f;
        private bool _isAttracted = false; // **すでに磁力で引かれているかを判定**

        private Player _player;
        private Collider _collider;
        private Sprite _sprite;
        private SpriteAnimation _animation;
        private CoroutineManager _cm = new CoroutineManager();

        public override void Load()
        {
            _acceleration = 100;
            _collider = AddComponent<Collider>();
            _collider.Velocity = new Vector3(_maxSpeed, 0f, 0f);
            _collider.IsTrigger = true;
            _collider.SetRadius(20f);
            _collider.SetCollisionEnter(PickUpPlayer);

            _sprite = AddComponent<Sprite>();
            _sprite.SetTexture("images/Star.png");
            _sprite.SetSize(new Vector2(40));

            _animation = AddComponent<SpriteAnimation>();
            _animation.SetMatrix(1, 7);

            SEManager.Instance.LoadSE("item", "Sounds/GetItem.wav");
        }
        public void InitItem(DropItemData data)
        {
            _sprite.SetTexture(data.imagePath);
            _itemType = data.Type;
            _applyValue = data.Value;
            _sprite.SetColor(data.Color);
            if (data.row == -1) return;
            _animation.SetMatrix(data.row, data.column);
            _animation.Play(data.startRow, data.startColumn, true);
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
            _cm.StartCoroutine(StartAcceleration());
        }

        public override void Update()
        {
            base.Update();
            _cm.Update(SDLTimer.DeltaTime);

            if (_player != null && !_isAttracted)
            {
                float distance = Vector3.Distance(_player.GetTransform().GlobalPosition, GetTransform().GlobalPosition);
                if (distance <= _player.GetMagnetRadius())
                {
                    MagnetPlayer();
                }
                // 疑似的な当たり判定（新規）
                if (distance <= 20f) // 半径20の衝突範囲とみなす
                {
                    PickUpPlayer(null, _player.GetComponent<Collider>());
                }
            }
        }

        /// <summary>
        /// 自らプレイヤーに向かって回収される
        /// </summary>
        public void MagnetPlayer()
        {
            if (_isAttracted) return; // **すでに発動済みなら無視**

            _isAttracted = true;
            _collider.Velocity = Vector3.Zero;
            _cm.StartCoroutine(StartGoToPlayer());
        }

        private IEnumerator StartGoToPlayer()
        {
            float elapsedTime = 0;
            float distance = Vector3.Distance(_player.GetTransform().GlobalPosition, GetTransform().GlobalPosition);
            float duration = distance / _magnetism;

            while (elapsedTime < duration)
            {
                float t = elapsedTime / duration;
                float easing = Easing.EaseInQuad(t);
                elapsedTime += SDLTimer.DeltaTime;

                GetTransform().LocalPosition = Vector3.Lerp(
                    GetTransform().LocalPosition,
                    _player.GetTransform().GlobalPosition,
                    easing
                );

                yield return null;
            }

            GetTransform().LocalPosition = _player.GetTransform().GlobalPosition; // 最後の調整
        }

        private void PickUpPlayer(Collider me, Collider other)
        {
            if (other.GetOwner() is Player player)
            {
                _player = player;
                ApplyItem();
                SEManager.Instance.PlaySE("item");
            }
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
            else if(_itemType == ItemType.PowerUp)
            {
                _player.PowerUp();
            }

            Destroy(); // **アイテムを消す**
        }

        private IEnumerator StartAcceleration()
        {
            float elapsedTime = 0f;

            while (_collider.Velocity.X > -_maxSpeed) // 速度が最大値に到達するまで加速
            {
                elapsedTime += SDLTimer.DeltaTime;
                _collider.Velocity -= new Vector3(_acceleration * SDLTimer.DeltaTime, 0, 0);
                yield return null;
            }

            _collider.Velocity = new Vector3(-_maxSpeed, 0, 0); // 最大速度で固定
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
