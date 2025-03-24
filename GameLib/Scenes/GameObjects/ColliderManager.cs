using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using OpenTK.Mathematics;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace GameLib_CS.GameLib.Scenes.GameObjects
{
    internal class ColliderManager
    {
        private readonly Scene _scene;
        private const float FixedDeltaTime = 1.0f / 46.0f; // 60FPS 固定
        private float timeAccumulator = 0f;
        private readonly GridSpatialHash spatialHash;

        // 毎フレーム新規生成するのではなく、再利用可能なコレクションを保持
        private readonly List<Collider> colliderPool = new List<Collider>();
        private readonly ConcurrentDictionary<Collider, ConcurrentBag<Collider>> collisionMap = new();

        public ColliderManager(Scene scene)
        {
            _scene = scene;
            spatialHash = new GridSpatialHash(50f); // セルサイズは必要に応じて調整
        }

        public void Update()
        {
            timeAccumulator += SDLTimer.DeltaTime;
            while (timeAccumulator >= FixedDeltaTime)
            {
                FixedUpdate();
                timeAccumulator -= FixedDeltaTime;
            }
        }

        private void FixedUpdate()
        {
            // コレクションの再利用：毎フレームクリアするが、新たに生成しない
            colliderPool.Clear();
            collisionMap.Clear();

            // ※ 改善点：可能なら、移動していないコライダーについては空間ハッシュの再登録を避ける実装に変更する
            spatialHash.Clear();

            foreach (var gameObject in _scene.GetAllGameObjects())
            {
                Collider collider = gameObject.GetComponent<Collider>();
                if (collider != null && collider.IsActive)
                {
                    colliderPool.Add(collider);
                    spatialHash.Add(collider);
                    collisionMap[collider] = new ConcurrentBag<Collider>();
                }
            }

            UpdateColliders(colliderPool);
        }

        private void UpdateColliders(List<Collider> colliders)
        {
            int maxIterations = 5;
            int iteration = 0;
            bool hasCollision;

            do
            {
                // 各反復で局所的なMTV（最小移動ベクトル）を蓄積するためのConcurrentDictionary
                var localTotalMTVs = new ConcurrentDictionary<Collider, Vector2>();
                int collisionFlag = 0; // 0: 衝突なし, 1: 衝突あり

                Parallel.ForEach(colliders, collider =>
                {
                    // 各コライダーごとに局所的なMTVを初期化
                    Vector2 localMTV = Vector2.Zero;
                    var neighbors = spatialHash.GetNearbyColliders(collider);

                    foreach (var other in neighbors)
                    {
                        if (collider == other) continue;
                        if (!collider.TargetLayers.Contains(other.Layer)) continue;
                        if (collider.IsObstacle && other.IsObstacle) continue;

                        if (collider.CheckCollision(other, out Vector3 mtv))
                        {
                            collisionMap[collider].Add(other);
                            collisionMap[other].Add(collider);

                            // 両方ともTriggerでなければ衝突ありとフラグを立てる（スレッドセーフに更新）
                            if (!collider.IsTrigger && !other.IsTrigger)
                            {
                                Interlocked.Exchange(ref collisionFlag, 1);
                                
                            }
                            if(collider.IsTrigger || other.IsTrigger) continue;

                            Vector2 MTV = new Vector2(mtv.X, mtv.Y);

                            // 衝突対象同士の中心点から方向を求め、MTVの向きを調整
                            Vector3 centerA = collider.GetOwner().GetTransform().GlobalPosition;
                            Vector3 centerB = other.GetOwner().GetTransform().GlobalPosition;
                            Vector2 direction = new Vector2(centerB.X - centerA.X, centerB.Y - centerA.Y);

                            if (direction.LengthSquared > 1e-6f)
                            {
                                direction = Vector2.Normalize(direction);
                                if (Vector2.Dot(direction, MTV) < 0)
                                {
                                    MTV = -MTV;
                                }
                            }

                            // 衝突解決：障害物フラグに応じたMTVの配分
                            if (collider.IsObstacle && !other.IsObstacle)
                            {
                                localTotalMTVs.AddOrUpdate(other, MTV, (key, oldVal) => oldVal + MTV);
                            }
                            else if (!collider.IsObstacle && other.IsObstacle)
                            {
                                localTotalMTVs.AddOrUpdate(collider, -MTV, (key, oldVal) => oldVal - MTV);
                            }
                            else if (!collider.IsObstacle && !other.IsObstacle)
                            {
                                Vector2 halfMTV = MTV / 2;
                                localTotalMTVs.AddOrUpdate(collider, halfMTV, (key, oldVal) => oldVal + halfMTV);
                                localTotalMTVs.AddOrUpdate(other, -halfMTV, (key, oldVal) => oldVal - halfMTV);
                            }
                        }
                        else
                        {
                            collider.OnCollisionExit(other);
                            other.OnCollisionExit(collider);
                        }
                    }

                    // 各コライダーごとに局所的なMTVを更新
                    localTotalMTVs.AddOrUpdate(collider, localMTV, (key, oldVal) => oldVal + localMTV);
                });

                // 各コライダーに対してMTVを適用し、位置を更新
                foreach (var collider in colliders)
                {
                    if (localTotalMTVs.TryGetValue(collider, out Vector2 totalMTV) && totalMTV != Vector2.Zero)
                    {
                        ApplyFinalMTV(collider, totalMTV);
                    }
                }

                iteration++;
                hasCollision = (collisionFlag == 1);
            }
            while (hasCollision && iteration < maxIterations);

            if (iteration >= maxIterations)
            {
                Console.WriteLine("[Warning] Collision resolution reached max iterations.");
            }

            // 各コライダーの衝突状態を更新
            foreach (var collider in colliders)
            {
                if (collisionMap.TryGetValue(collider, out var collidingSet))
                {
                    HashSet<Collider> set = new(collidingSet);
                    collider.UpdateCollisionState(set);
                }
            }
        }

        private void ApplyFinalMTV(Collider col, Vector2 totalMTV)
        {
            if (float.IsNaN(totalMTV.X) || float.IsNaN(totalMTV.Y) || float.IsInfinity(totalMTV.X) || float.IsInfinity(totalMTV.Y))
            {
                Console.WriteLine($"[Warning] Collider '{col.GetOwner().Name}' has invalid MTV!");
                return;
            }

            Transform transform = col.GetOwner().GetTransform();
            Vector3 newPos = transform.LocalPosition + new Vector3(totalMTV.X, totalMTV.Y, 0);

            if (col.IsObstacle)
            {
                return;
            }

            newPos.X = Clamp(newPos.X, -1000f, 1000f);
            newPos.Y = Clamp(newPos.Y, -1000f, 1000f);
            transform.LocalPosition = newPos;
        }

        public float Clamp(float value, float min, float max)
        {
            return MathF.Max(min, MathF.Min(value, max));
        }
    }
}
