using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Manager;
using OpenTK.Mathematics;

namespace GameLib_CS.GameLib.Scenes.GameObjects.Components
{
    public enum ColliderType
    {
        Box,
        Circle
    }
    public enum CollisionLayer
    {
        Default,
        Player,
        Enemy,
        Bullet,
    }

    public class Collider : Component
    {
        public CollisionLayer Layer = CollisionLayer.Default;
        public HashSet<CollisionLayer> TargetLayers = new(); // 判定対象レイヤー
        public ColliderType Type { get; set; }
        private Vector3 _size;  // Box用の場合、幅・高さ（Zは使わない）
        private float _radius;  // Circle用
                                // Transform の回転情報も利用する前提
                                // GetOwner().GetTransform()でワールド座標と回転が取れるものとする
                                // 衝突イベント用の Action。引数は (自分, 衝突した相手)
                                // Velocity：毎フレーム更新される移動量（例：物理処理用）
        private bool IsRotationTransform { get; set; }
        public Vector3 Velocity { get; set; } = Vector3.Zero;

        // このオブジェクトが障害物として振る舞うかどうか
        public bool IsObstacle { get; set; } = false;
        public bool IsStatic { get; set; } = false;  // 静的コライダーかどうか

        public bool IsTrigger { get; set; } = false; // mtvの効果を受けない

        // 前フレームで衝突していた Collider の集合（状態管理用）
        private HashSet<Collider> _prevCollisions = new HashSet<Collider>();

        private Action<Collider, Collider> collisionEnter;
        private Action<Collider, Collider> collisionStay;
        private Action<Collider, Collider> collisionExit;

        public Collider()
        {
            Type = ColliderType.Box;

        }
        public void AddTargetLayer(CollisionLayer layer)
        {
            TargetLayers.Add(layer);
        }
        public void SetType(ColliderType type)
        {
            Type = type;
        }
        public void SetTransform(bool isRotationTransform)
        {
            IsRotationTransform = isRotationTransform;
        }
        // Box用サイズ設定
        public void SetSize(Vector2 size)
        {
            _size = new Vector3(size.X, size.Y, 0f);
        }

        // Circle用半径設定
        public void SetRadius(float radius)
        {
            _radius = radius;
        }
        // 衝突開始時のコールバック登録
        public void SetCollisionEnter(Action<Collider, Collider> action)
        {
            collisionEnter = action;
        }

        // 衝突中のコールバック登録
        public void SetCollisionStay(Action<Collider, Collider> action)
        {
            collisionStay = action;
        }

        // 衝突終了時のコールバック登録
        public void SetCollisionExit(Action<Collider, Collider> action)
        {
            collisionExit = action;
        }

        // ColliderManager 等から呼び出すメソッド
        public void OnCollisionEnter(Collider other)
        {
            collisionEnter?.Invoke(this, other);
        }

        public void OnCollisionStay(Collider other)
        {
            collisionStay?.Invoke(this, other);
        }

        public void OnCollisionExit(Collider other)
        {
            collisionExit?.Invoke(this, other);
        }
        /// <summary>
        /// 外部から、今回のフレームで衝突している Collider の集合を渡して状態更新を行う。
        /// 前フレームとの比較により、CollisionEnter／Stay／Exit を自動判定します。
        /// </summary>
        public void UpdateCollisionState(HashSet<Collider> currentCollisions)
        {
            // 新たに衝突が始まった相手 → CollisionEnter
            foreach (var col in currentCollisions)
            {
                if (!_prevCollisions.Contains(col))
                {
                    OnCollisionEnter(col);
                }
                else
                {
                    OnCollisionStay(col);
                }
            }

            // 以前衝突していたが、今回衝突していない相手 → CollisionExit
            foreach (var col in _prevCollisions)
            {
                if (!currentCollisions.Contains(col))
                {
                    OnCollisionExit(col);
                }
            }

            // 今回の状態を保存
            _prevCollisions = currentCollisions;
        }
        /// <summary>
        /// 毎フレーム、Velocity の値をもとに Transform の LocalPosition を更新する。
        /// （このメソッドは GameObject の Update 内または専用のループで呼び出すことを想定）
        /// </summary>
        public void ApplyVelocity()
        {
            // 例として、GetOwner().GetTransform().LocalPosition に Velocity 分だけ加算する
            var transform = GetOwner().GetTransform();
            transform.LocalPosition += Velocity * SDLTimer.DeltaTime;
        }

        public override void Update()
        {
            base.Update();
            ApplyVelocity();
            if (IsRotationTransform) RotationTransform();
        }
        public void RotationTransform()
        {
            float angleRad = MathF.Atan2(Velocity.Y, Velocity.X); // ラジアン
            float angleDeg = MathHelper.RadiansToDegrees(angleRad); // 度数法に変換

            GetOwner().GetTransform().LocalRotation = new Vector3(
                GetOwner().GetTransform().LocalRotation.X,
                GetOwner().GetTransform().LocalRotation.Y,
                angleDeg);
        }
        /// <summary>
        /// Raycast判定：Collider の種類に応じた処理を行う
        /// </summary>
        public bool Raycast(Vector3 origin, Vector3 direction, float maxDistance)
        {
            if (Type == ColliderType.Box)
            {
                return RaycastOBB(origin, direction, maxDistance);
            }
            else if (Type == ColliderType.Circle)
            {
                return RaycastCircle(origin, direction, maxDistance);
            }
            return false;
        }

        /// <summary>
        /// OBB 用の Raycast 判定
        /// ※オブジェクトの Transform の回転情報を考慮し、Ray をローカル空間に変換して AABB 判定を行う
        /// </summary>
        private bool RaycastOBB(Vector3 origin, Vector3 direction, float maxDistance)
        {
            // 例：オブジェクトのワールド座標と回転を取得
            Vector3 pos = GetOwner().GetTransform().GlobalPosition;
            float rotation = GetOwner().GetTransform().GlobalRotation.Z; // 例として2Dの角度
                                                                 // Ray をローカル空間に変換
            Matrix3 rotationMatrix = Matrix3.CreateRotationZ(-rotation);
            Vector3 localOrigin = rotationMatrix * (origin - pos);
            Vector3 localDirection = rotationMatrix * direction;

            // AABB として _size を使って判定（中心が (0,0) になるように）
            Vector3 min = -(_size / 2);
            Vector3 max = (_size / 2);

            float tMin = float.NegativeInfinity;
            float tMax = float.PositiveInfinity;

            for (int i = 0; i < 2; i++) // 2Dの場合X,Yのみ
            {
                float invD = 1.0f / localDirection[i];
                float t0 = (min[i] - localOrigin[i]) * invD;
                float t1 = (max[i] - localOrigin[i]) * invD;
                if (invD < 0) (t0, t1) = (t1, t0);

                tMin = MathF.Max(tMin, t0);
                tMax = MathF.Min(tMax, t1);
                if (tMax < tMin)
                    return false;
            }

            return tMin >= 0 && tMin <= maxDistance;
        }

        /// <summary>
        /// Circle 用の Raycast 判定
        /// ※Rayと円の交点を二次方程式で求める方法
        /// </summary>
        private bool RaycastCircle(Vector3 origin, Vector3 direction, float maxDistance)
        {
            Vector3 center = GetOwner().GetTransform().GlobalPosition;
            Vector3 oc = origin - center;

            float a = Vector3.Dot(direction, direction);
            float b = 2.0f * Vector3.Dot(oc, direction);
            float c = Vector3.Dot(oc, oc) - _radius * _radius;
            float discriminant = b * b - 4 * a * c;

            if (discriminant < 0) return false;
            else
            {
                float t = (-b - MathF.Sqrt(discriminant)) / (2.0f * a);
                return t >= 0 && t <= maxDistance;
            }
        }

        /// <summary>
        /// Collider 同士の衝突判定
        /// </summary>
        public bool CheckCollision(Collider other, out Vector3 mtv)
        {
            mtv = Vector3.Zero;

            if (this.Type == ColliderType.Box && other.Type == ColliderType.Box)
            {
                return OBBvsOBB(this, other, out mtv);
            }
            else if (this.Type == ColliderType.Circle && other.Type == ColliderType.Circle)
            {
                return CircleVsCircle(this, other, out mtv);
            }
            else if (this.Type == ColliderType.Box && other.Type == ColliderType.Circle)
            {
                return OBBvsCircle(this, other, out mtv);
            }
            else if (this.Type == ColliderType.Circle && other.Type == ColliderType.Box)
            {
                return OBBvsCircle(other, this, out mtv);
            }
            return false;
        }

        private bool OBBvsOBB(Collider a, Collider b, out Vector3 mtv)
        {
            mtv = Vector3.Zero;

            Vector2[] verticesA = GetOBBVertices(a);
            Vector2[] verticesB = GetOBBVertices(b);

            List<Vector2> axes = new List<Vector2>
    {
        GetEdgeNormal(verticesA[0], verticesA[1]),
        GetEdgeNormal(verticesA[1], verticesA[2]),
        GetEdgeNormal(verticesB[0], verticesB[1]),
        GetEdgeNormal(verticesB[1], verticesB[2])
    };

            float minOverlap = float.PositiveInfinity;
            Vector2 smallestAxis = Vector2.Zero;

            foreach (var axis in axes)
            {
                float minA, maxA, minB, maxB;
                ProjectVertices(verticesA, axis, out minA, out maxA);
                ProjectVertices(verticesB, axis, out minB, out maxB);

                if (maxA < minB || maxB < minA)
                {
                    return false; // 衝突なし
                }

                float overlap = MathF.Min(maxA, maxB) - MathF.Max(minA, minB);
                if (overlap < minOverlap)
                {
                    minOverlap = overlap;
                    smallestAxis = axis;
                }
            }

            // 中心同士のベクトルをチェック
            Vector2 centerA = GetOBBCenter(a);
            Vector2 centerB = GetOBBCenter(b);
            Vector2 diff = centerB - centerA;

            // 完全に内部に入り込んでいるかチェック（非常に小さい値で判断）
            if (diff.LengthSquared < 1e-2f)
            {
                // 完全に内部に入っている場合
                // 相手オブジェクトの一番近いエッジまでの最短距離方向に押し戻す
                Vector2 closestEdgeDirection = FindClosestEdgeDirection(centerA, verticesB);
                smallestAxis = closestEdgeDirection;
                minOverlap = ComputeMinimumExitDistance(centerA, verticesB, closestEdgeDirection);
            }
            else
            {
                Vector2 direction = Vector2.Normalize(diff);
                if (Vector2.Dot(direction, smallestAxis) < 0)
                {
                    smallestAxis = -smallestAxis;
                }
            }

            mtv = new Vector3(smallestAxis.X, smallestAxis.Y, 0f) * minOverlap;
            return true;
        }




        /// <summary>
        /// Circle 同士の衝突判定（押し出しベクトルを計算）
        private bool CircleVsCircle(Collider a, Collider b, out Vector3 mtv)
        {
            mtv = Vector3.Zero;

            Vector3 posA = a.GetOwner().GetTransform().GlobalPosition;
            Vector3 posB = b.GetOwner().GetTransform().GlobalPosition;
            float rSum = a._radius + b._radius;

            Vector3 direction = posB - posA;
            float distance = direction.Length;

            if (distance >= rSum)
            {
                return false;
            }

            float overlap = rSum - distance;
            Vector3 normal = direction.Normalized();
            mtv = normal * overlap;

            return true;
        }

        private bool OBBvsCircle(Collider box, Collider circle, out Vector3 mtv)
        {
            mtv = Vector3.Zero;

            Vector3 boxPos = box.GetOwner().GetTransform().GlobalPosition;
            float boxRot = box.GetOwner().GetTransform().GlobalRotation.Z;
            Vector3 circlePos = circle.GetOwner().GetTransform().GlobalPosition;

            // ローカル空間での位置を計算
            Matrix3 rotationMatrix = Matrix3.CreateRotationZ(-boxRot);
            Vector3 localCirclePos = rotationMatrix * (circlePos - boxPos);
            Vector3 halfSize = box._size / 2;

            // 最近接点を取得（OBB上でCircle中心に最も近い点）
            Vector3 closestPoint = new Vector3(
                Clamp(localCirclePos.X, -halfSize.X, halfSize.X),
                Clamp(localCirclePos.Y, -halfSize.Y, halfSize.Y),
                0f);

            Vector3 localNormal = localCirclePos - closestPoint;
            float distance = localNormal.Length;

            // Circleが完全に内部に入っているか判定
            bool isInside = MathF.Abs(localCirclePos.X) < halfSize.X &&
                            MathF.Abs(localCirclePos.Y) < halfSize.Y;

            if (isInside)
            {
                // 内部に完全に入った場合の特殊処理
                Vector3 pushDir = GetBoxExitDirection(localCirclePos, halfSize);
                Vector3 worldPushDir = rotationMatrix.Transposed() * pushDir;

                float penetrationDepth = circle._radius + ComputeOBBInternalExitDistance(localCirclePos, halfSize, pushDir);
                mtv = worldPushDir.Normalized() * penetrationDepth;

                return true;
            }

            if (distance >= circle._radius || distance < 1e-8f)
            {
                return false;
            }

            float overlap = circle._radius - distance;
            Vector3 normal = (rotationMatrix.Transposed() * localNormal).Normalized();
            mtv = normal * overlap;

            return true;
        }


        /// <summary>
        /// 頂点を指定軸に投影し、最小値と最大値を取得
        /// </summary>
        private void ProjectVertices(Vector2[] vertices, Vector2 axis, out float min, out float max)
        {
            min = float.PositiveInfinity;
            max = float.NegativeInfinity;

            foreach (var vertex in vertices)
            {
                float projection = Vector2.Dot(vertex, axis);
                if (projection < min) min = projection;
                if (projection > max) max = projection;
            }
        }

        /// <summary>
        /// 2つの頂点間のエッジ法線を取得
        /// </summary>
        private Vector2 GetEdgeNormal(Vector2 a, Vector2 b)
        {
            Vector2 edge = b - a;
            return Vector2.Normalize(new Vector2(-edge.Y, edge.X));
        }

        /// <summary>
        /// OBB のワールド座標での中心を取得
        /// </summary>
        private Vector2 GetOBBCenter(Collider col)
        {
            return new Vector2(col.GetOwner().GetTransform().GlobalPosition.X, col.GetOwner().GetTransform().GlobalPosition.Y);
        }

        /// <summary>
        /// OBB の頂点を計算（回転を考慮）
        /// </summary>
        private Vector2[] GetOBBVertices(Collider col)
        {
            var transform = col.GetOwner().GetTransform();
            Vector2 center = new Vector2(transform.GlobalPosition.X, transform.GlobalPosition.Y);
            float rotation = transform.GlobalRotation.Z;
            Vector2 halfSize = new Vector2(col._size.X * 0.5f, col._size.Y * 0.5f);

            // ローカル空間での OBB の 4 つの頂点
            Vector2[] localVertices = new Vector2[4]
            {
        new Vector2(-halfSize.X, -halfSize.Y),
        new Vector2( halfSize.X, -halfSize.Y),
        new Vector2( halfSize.X,  halfSize.Y),
        new Vector2(-halfSize.X,  halfSize.Y)
            };

            // 2D 回転行列を適用
            Vector2[] worldVertices = new Vector2[4];
            for (int i = 0; i < 4; i++)
            {
                worldVertices[i] = center + RotateVector(localVertices[i], rotation);
            }
            return worldVertices;
        }

        /// <summary>
        /// 2D ベクトルを回転（Z 軸回転のみ）
        /// </summary>
        private Vector2 RotateVector(Vector2 vec, float angle)
        {
            float cos = MathF.Cos(angle);
            float sin = MathF.Sin(angle);
            return new Vector2(vec.X * cos - vec.Y * sin, vec.X * sin + vec.Y * cos);
        }

        // OBB の回転軸を取得
        private Vector2[] GetOBBAxes()
        {
            Transform transform = GetOwner().GetTransform();
            float angle = transform.GlobalRotation.Z; // 角度を取得（ラジアン単位）

            Vector2 right = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
            Vector2 up = new Vector2(-right.Y, right.X);

            return new Vector2[] { right, up };
        }

        // 指定軸に対する OBB の投影を取得
        private void ProjectOntoAxis(Collider collider, Vector2 axis, out float min, out float max)
        {
            Vector2[] vertices = collider.GetVertices();
            min = max = Vector2.Dot(vertices[0], axis);

            foreach (var vertex in vertices)
            {
                float projection = Vector2.Dot(vertex, axis);
                min = MathF.Min(min, projection);
                max = MathF.Max(max, projection);
            }
        }

        // OBB の中心を取得
        private Vector2 GetCenter()
        {
            return new Vector2(GetOwner().GetTransform().LocalPosition.X, GetOwner().GetTransform().LocalPosition.Y);
        }

        // OBB の頂点座標を取得
        private Vector2[] GetVertices()
        {
            Transform transform = GetOwner().GetTransform();
            Vector2 pos = new Vector2(transform.LocalPosition.X, transform.LocalPosition.Y);
            Vector2 halfSize = new Vector2(_size.X / 2, _size.Y / 2);

            float angle = transform.GlobalRotation.Z;
            Matrix2 rotationMatrix = new Matrix2(
                MathF.Cos(angle), -MathF.Sin(angle),
                MathF.Sin(angle), MathF.Cos(angle)
            );

            return new Vector2[]
            {
        pos + rotationMatrix * new Vector2(-halfSize.X, -halfSize.Y),
        pos + rotationMatrix * new Vector2(halfSize.X, -halfSize.Y),
        pos + rotationMatrix * new Vector2(halfSize.X, halfSize.Y),
        pos + rotationMatrix * new Vector2(-halfSize.X, halfSize.Y)
            };
        }


        public float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
        private Vector3 GetBoxExitDirection(Vector3 localPos, Vector3 halfSize)
        {
            float dx = halfSize.X - MathF.Abs(localPos.X);
            float dy = halfSize.Y - MathF.Abs(localPos.Y);

            if (dx < dy)
            {
                return new Vector3(localPos.X > 0 ? 1 : -1, 0, 0);
            }
            else
            {
                return new Vector3(0, localPos.Y > 0 ? 1 : -1, 0);
            }
        }
        private float ComputeOBBInternalExitDistance(Vector3 localPos, Vector3 halfSize, Vector3 exitDir)
        {
            if (exitDir.X != 0)
                return halfSize.X - MathF.Abs(localPos.X);
            else
                return halfSize.Y - MathF.Abs(localPos.Y);
        }

        private Vector2 FindClosestEdgeDirection(Vector2 point, Vector2[] vertices)
        {
            float minDistance = float.PositiveInfinity;
            Vector2 closestPoint = Vector2.Zero;

            for (int i = 0; i < vertices.Length; i++)
            {
                Vector2 a = vertices[i];
                Vector2 b = vertices[(i + 1) % vertices.Length];

                Vector2 edgePoint = ClosestPointOnLineSegment(a, b, point);
                float distance = (point - edgePoint).LengthSquared;

                if (distance < minDistance)
                {
                    minDistance = distance;
                    closestPoint = edgePoint;
                }
            }

            Vector2 direction = point - closestPoint;

            if (direction.LengthSquared < 1e-8f)
                return new Vector2(0f, 1f); // 極めて近い場合は上向きに逃がす

            return Vector2.Normalize(direction);
        }
        private Vector2 ClosestPointOnLineSegment(Vector2 a, Vector2 b, Vector2 point)
        {
            Vector2 ab = b - a;
            float t = Vector2.Dot(point - a, ab) / ab.LengthSquared;
            t = Clamp(t, 0f, 1f);
            return a + t * ab;
        }
        private float ComputeMinimumExitDistance(Vector2 point, Vector2[] vertices, Vector2 direction)
        {
            float minDistance = float.PositiveInfinity;

            for (int i = 0; i < vertices.Length; i++)
            {
                Vector2 a = vertices[i];
                Vector2 b = vertices[(i + 1) % vertices.Length];
                Vector2 edge = b - a;
                Vector2 edgeNormal = Vector2.Normalize(new Vector2(-edge.Y, edge.X));

                float dot = Vector2.Dot(direction, edgeNormal);
                if (MathF.Abs(dot) < 1e-5f)
                    continue; // 平行な場合はスキップ

                float distance = Vector2.Dot(a - point, edgeNormal) / dot;

                if (distance > 0f && distance < minDistance)
                {
                    minDistance = distance;
                }
            }

            // もし非常に近すぎて距離が不明瞭な場合、僅かな距離を返す
            if (float.IsPositiveInfinity(minDistance))
                return 0.01f;

            return minDistance;
        }

        public struct AABB
        {
            public Vector2 Min;
            public Vector2 Max;
        }

        public AABB GetBounds()
        {
            Transform transform = GetOwner().GetTransform();
            Vector2 position = new Vector2(transform.GlobalPosition.X, transform.GlobalPosition.Y);

            if (Type == ColliderType.Circle)
            {
                // Circleの場合は半径を使ってAABBを計算
                return new AABB
                {
                    Min = position - new Vector2(_radius),
                    Max = position + new Vector2(_radius)
                };
            }
            else if (Type == ColliderType.Box)
            {
                // Boxの場合は、回転を考慮したOBBの頂点を取得し、それらからAABBを計算
                Vector2[] vertices = GetOBBVertices(this);

                Vector2 min = vertices[0];
                Vector2 max = vertices[0];

                for (int i = 1; i < vertices.Length; i++)
                {
                    min = Vector2.ComponentMin(min, vertices[i]);
                    max = Vector2.ComponentMax(max, vertices[i]);
                }

                return new AABB
                {
                    Min = min,
                    Max = max
                };
            }
            else
            {
                throw new InvalidOperationException("未定義のColliderTypeが指定されています。");
            }
        }


    }

}
