using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.GameLib.Utility;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components.Shoots;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using OpenTK.Mathematics;
using System.Text;
using System.Threading.Tasks;
using static OpenTK.Graphics.OpenGL.GL;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects
{
    public class Enemy : Entity
    {
        private Queue<IAction> _actionQueue = new Queue<IAction>();
        private List<DropItemData> _dropItems = new List<DropItemData>();
        private List<Shoot> _shootComponents = new List<Shoot>();
        private CoroutineManager _coroutineManager = new CoroutineManager();
        private bool _isProcessing = false;

        private bool IsShoot = true;
        public bool IsfreeMove;
        private float _speed = 100f; // こいつ自身の速度
        private float _directDamage = 10f;

        private float _shootInterval = 2f;
        private float _elapsedTime;

        private ItemType _dropItemType;
        private float _dropItemValue;
        private float _dropID;
        private float _dropNumAutoItem = 5;

        private int _shootID = 0;


        public override void Load()
        {
            base.Load();
            GetComponent<Collider>().IsTrigger = true;
            GetComponent<Collider>().Layer = CollisionLayer.Enemy;
            GetComponent<Collider>().AddTargetLayer(CollisionLayer.Player);
            GetComponent<Collider>().AddTargetLayer(CollisionLayer.Bullet);
        }
        public override void Update()
        {
            base.Update();
            _coroutineManager.Update(SDLTimer.DeltaTime);
            if (GetTransform().LocalPosition.X > 1980f) Destroy();
            else if (GetTransform().LocalPosition.X < -1980f/2) Destroy();
            else if (GetTransform().LocalPosition.Y > 1080f/2 + 100f) Destroy();
            else if (GetTransform().LocalPosition.Y < -1080f/2 - 100f) Destroy();
            if (IsfreeMove)
            {
                _elapsedTime += SDLTimer.DeltaTime;
                if (_elapsedTime > _shootInterval)
                {
                    Shoot();
                    _elapsedTime = 0f;
                }
            }
            if (!_isProcessing && _actionQueue.Count > 0)
            {
                _isProcessing = true;
                var action = _actionQueue.Dequeue();
                _coroutineManager.StartCoroutine(ProcessAction(action));
            }
        }

        // シュートを追加・登録
        public T AddShoot<T>() where T : Shoot, new()
        {
            T shoot = AddComponent<T>();
            _shootComponents.Add(shoot);
            shoot.ID = _shootID++;
            return shoot;
        }

        // インデックスを指定してシュートを取得
        public Shoot GetShoot(int index)
        {
            if (index >= 0 && index < _shootComponents.Count)
            {
                return _shootComponents[index];
            }

            Console.WriteLine($"Shoot index {index} out of range!");
            return null;
        }

        private IEnumerator ProcessAction(IAction action)
        {
            // IActionのExecute内でコルーチンを起動
            yield return _coroutineManager.StartCoroutine(action.Execute(this));

            // CoroutineManagerに実行中のコルーチンがある間は待機する
            while (_coroutineManager.IsNumCoroutines > 1)
            {
                yield return null;
            }

            _isProcessing = false;
        }
        public void ClearActions()
        {
            _actionQueue.Clear();  // アクションキューをクリア
            _coroutineManager.StopAllCoroutines();  // すべてのコルーチンを停止
            _isProcessing = false;  // 実行中フラグをリセット
        }



        // アクション追加用メソッド
        public Enemy EnqueueMove(Vector2 position, float duration, Func<float, float> easing = null)
        {
            _actionQueue.Enqueue(new MoveAction(position, duration, easing));
            return this;
        }
        public Enemy EnqueueMove(float x, float y, float duration, Func<float, float> easing = null)
        {
            _actionQueue.Enqueue(new MoveAction(new Vector2(x, y), duration, easing));
            return this;
        }

        public Enemy EnqueueRotate(float angle, float duration, Func<float, float> easing = null)
        {
            _actionQueue.Enqueue(new RotateAction(angle, duration, easing));
            return this;
        }

        public Enemy EnqueueWait(float waitTime)
        {
            _actionQueue.Enqueue(new WaitAction(waitTime));
            return this;
        }

        public Enemy EnqueueShoot(float waitTime = 0f)
        {
           
            _actionQueue.Enqueue(new ShootAction());
            if (waitTime != 0f) EnqueueWait(waitTime);
            return this;
        }
        public Enemy EnqueueShoot(int shootIndex, float waitTime = 0f)
        {
            _actionQueue.Enqueue(new IndexedShootAction(shootIndex));
            if (waitTime > 0f) EnqueueWait(waitTime);
            return this;
        }


        public Enemy EnqueueBezierMove(Vector2 controlPoint, Vector2 endPoint, float duration, Func<float, float> easing = null)
        {
            Vector2 startPoint = new Vector2(GetTransform().LocalPosition.X, GetTransform().LocalPosition.Y);
            _actionQueue.Enqueue(new BezierMoveAction(startPoint, controlPoint, endPoint, duration, easing));
            return this;
        }

        public Enemy EnqueueFree()
        {
            _actionQueue.Enqueue(new  FreeAction());
            return this;
        }

        public virtual void Shoot()
        {

        }
        public virtual void FreeMove()
        {
            IsfreeMove = true;
            MovePoint(new Vector2(-1000f, GetTransform().LocalPosition.Y * RandomManager.Instance.GetRandomFloat(0.5f, 1.5f)));
        }
        /// <summary>
        /// 指定の座標に一定時間をかけて移動
        /// </summary>
        public void MovePoint(Vector2 point, Action onArrive = null)
        {
            float distance = Vector2.Distance(new Vector2(GetTransform().LocalPosition.X, GetTransform().LocalPosition.Y), point);
            float duration = distance / _speed; // 距離に応じて移動時間を調整
            MovePoint(point, duration, Easing.Linear, onArrive);
        }

        /// <summary>
        /// 指定の座標に `duration` 秒かけて `easing` を適用して移動
        /// </summary>
        public void MovePoint(Vector2 point, float duration, Func<float, float> easing, Action onArrive = null)
        {
            _coroutineManager.StartCoroutine(MoveCoroutine(point, duration, easing, onArrive));
        }

        /// <summary>
        /// コルーチンでスムーズな移動処理
        /// </summary>
        private IEnumerator MoveCoroutine(Vector2 point, float duration, Func<float, float> easing, Action onArrive)
        {
            Vector3 startPos = GetTransform().LocalPosition;
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                elapsedTime += SDLTimer.DeltaTime;
                float t = MathF.Min(elapsedTime / duration, 1.0f); // 0 から 1 の間に正規化
                float easedT = easing(t); // イージング関数適用
                GetTransform().LocalPosition = Vector3.Lerp(startPos, new Vector3(point.X, point.Y, 0f), easedT);
                yield return null;
            }

            GetTransform().LocalPosition = new Vector3(point.X, point.Y, 0f); // 最終的にぴったり位置を合わせる

            onArrive?.Invoke(); // 到着時の処理を実行
        }
        public CoroutineManager GetCoroutineManager()
        {
            return _coroutineManager;
        }
        public override void OnCollision(Collider a, Collider b)
        {
            base.OnCollision(a, b);
            if(b.GetOwner() is Player)
            {
                Health hp = b.GetOwner().GetComponent<Health>();
                hp.HitDamage(_directDamage, EntityType.Physics);
            }
        }

        public void RegisterDropItem(DropItemData data)
        {
            _dropItems.Add(data);

        }

        public void ClearDropItems()
        {
            _dropItems.Clear();
        }
        public void ForceDead()
        {
            float dis = Vector3.Distance(GetTransform().GlobalPosition, Vector3.Zero);
            DelayExecute(OnDead, dis * 0.001f);
        }
        public override void OnDead()
        {
            base.OnDead();
            SEManager.Instance.LoadSE("ed","Sounds/EnemyDead.mp3");
            SEManager.Instance.PlaySE("ed");
            CreateItems();

            CreateAutoItems(_dropNumAutoItem);
            Destroy();
        }

        private void CreateItems()
        {
            Sprite sprite = GetComponent<Sprite>();
            Vector2 spawnSize = sprite != null ? sprite.GetSize() : new Vector2(50f, 50f); // デフォルト値を設定

            Vector2 center = new Vector2(
                GetTransform().GlobalPosition.X,
                GetTransform().GlobalPosition.Y
            );

            foreach (var dropItem in _dropItems)
            {
                Vector2 spawnPos = RandomManager.Instance.GeneratePointsInCircle(
                    center.X,
                    center.Y,
                    Math.Min(spawnSize.X, spawnSize.Y) / 2f,
                    1 // 1個ずつ生成
                )[0];

                Item itemInstance = GetScene().AddGameObject<Item>($"item{Name}{_dropID++}");
                itemInstance.InitItem(dropItem);
                itemInstance.GetTransform().LocalPosition = new Vector3(spawnPos.X, spawnPos.Y, 0f);
                itemInstance.SetItemType(dropItem.Type);
                itemInstance.SetValue(dropItem.Value);
            }
            

        }
        public void CreateAutoItems(float num)
        {
            Sprite sprite = GetComponent<Sprite>();
            Vector2 spawnSize = sprite != null ? sprite.GetSize() : new Vector2(50f, 50f); // デフォルト値を設定

            Vector2 center = new Vector2(
                GetTransform().GlobalPosition.X,
                GetTransform().GlobalPosition.Y
            );
            for (int i = 0; i < num; i++)
            {
                Vector2 spawnPos = RandomManager.Instance.GeneratePointsInCircle(
                    center.X,
                    center.Y,
                    Math.Min(spawnSize.X, spawnSize.Y) / 2f,
                    1 // 1個ずつ生成
                )[0];
                AutoCollectItem itemInstance = GetScene().AddGameObject<AutoCollectItem>($"item{Name}{_dropID++}");
                itemInstance.GetTransform().LocalPosition = new Vector3(spawnPos.X, spawnPos.Y, 0f);

            }
        }

    }
    public struct DropItemData
    {
        public ItemType Type;
        public float Value;
        public int row, column, startRow, startColumn;
        public string imagePath;
        public Color4 Color;

        public DropItemData(ItemType type, float value, Color4 color, string path = "images/Star.png", int r = 1, int c = 7, int startR = 1, int startC = 4)
        {
            Type = type;
            Value = value;
            imagePath = path;
            Color = color;
            row = r;
            column = c;
            startRow = startR;
            startColumn = startC;

        }
    }

}
