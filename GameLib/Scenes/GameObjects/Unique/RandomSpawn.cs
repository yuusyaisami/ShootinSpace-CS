using GameLib_CS.GameLib.Manager;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;

namespace GameLib_CS.GameLib.Scenes.GameObjects.Unique
{
    // 登録されたGameObjectをランダムで範囲内にスポーンさせる。
    internal class RandomSpawn : GameObject
    {
        private RandomManager rm;
        private readonly List<(Type prefabType, float priority)> _spawnPrefab = new();
        private float _spawnWidth;
        private float _spawnHeight;
        private float _spawnDepth;

        private bool _autoSpawn;
        private float _spawnInterval;
        private float _elapsedTime;
        private int _id;

        /// <summary>
        /// Load 時に RandomManager を取得
        /// </summary>
        public override void Load()
        {
            base.Load();
            rm = RandomManager.Instance;

            _spawnWidth = 1920;
            _spawnHeight = 1080;
        }

        public void SetSize(float width, float height, float depth)
        {
            _spawnWidth = width;
            _spawnHeight = height;
            _spawnDepth = depth;
        }
        public void StartAutoSpawn(float interval)
        {
            _autoSpawn = true;
            _spawnInterval = interval;
            _elapsedTime = 0f;
        }

        /// <summary>
        /// スポーンさせるプレハブのタイプと出現優先度を登録
        /// </summary>
        public void AddPrefab<T>(float priority) where T : GameObject, new()
        {
            _spawnPrefab.Add((typeof(T), priority));
        }

        /// <summary>
        /// 指定した数のGameObjectをランダムにスポーン
        /// </summary>
        public void SpawnObjects(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var selectedPrefab = GetRandomPrefab();
                if (selectedPrefab != null)
                {
                    GameObject instance = (GameObject)Activator.CreateInstance(selectedPrefab);
                    instance.Name = $"randomSpawn{_id++}";
                    var position = GetRandomSpawnPosition();
                    instance.GetTransform().LocalPosition = position;
                    GetScene().AddGameObject(instance);
                }
            }
        }

        /// <summary>
        /// 優先度に応じてランダムでPrefabを選択
        /// </summary>
        private Type GetRandomPrefab()
        {
            float totalPriority = 0f;
            foreach (var prefab in _spawnPrefab)
            {
                totalPriority += prefab.priority;
            }

            float randomValue = rm.GetRandomFloat(0, totalPriority);
            float cumulative = 0f;

            foreach (var prefab in _spawnPrefab)
            {
                cumulative += prefab.priority;
                if (randomValue <= cumulative)
                {
                    return prefab.prefabType;
                }
            }

            return null;
        }

        /// <summary>
        /// Spawnの範囲内でランダムな位置を取得
        /// このオブジェクトの位置を中心に取る
        /// </summary>
        private Vector3 GetRandomSpawnPosition()
        {
            var center = GetTransform().LocalPosition;
            float x = rm.GetRandomFloat(center.X - _spawnWidth / 2, center.X + _spawnWidth / 2);
            float y = rm.GetRandomFloat(center.Y - _spawnHeight / 2, center.Y + _spawnHeight / 2);
            float z = rm.GetRandomFloat(center.Z - _spawnDepth / 2, center.Z + _spawnDepth / 2); // Z軸は現在位置を維持（必要に応じて調整可能）

            return new Vector3(x, y, z);
        }

        public override void Update()
        {
            base.Update();
            if (!_autoSpawn) return;
            _elapsedTime += SDLTimer.DeltaTime;
            if(_elapsedTime > _spawnInterval)
            {
                _elapsedTime = 0;
                SpawnObjects(1);
            }
        }
    }
}
