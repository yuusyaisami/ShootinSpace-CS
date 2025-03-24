using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK.Mathematics;

namespace GameLib_CS.GameLib.Manager
{
    internal class RandomManager
    {
        private static Random _random;

        // シングルトン
        private static RandomManager _instance;
        public static RandomManager Instance => _instance ??= new RandomManager();

        private RandomManager()
        {
            SetSeed((int)DateTime.Now.Ticks); // デフォルトのシードは現在時刻
        }

        /// <summary>
        /// シード値を設定する（再現性のある乱数を作る時に使用）
        /// </summary>
        public void SetSeed(int seed)
        {
            _random = new Random(seed);
        }

        /// <summary>
        /// 指定範囲内のランダムな整数を取得
        /// </summary>
        public int GetRandomInt(int min, int max)
        {
            return _random.Next(min, max + 1); // max を含むように +1
        }

        /// <summary>
        /// 指定範囲内のランダムな小数（float）を取得
        /// </summary>
        public float GetRandomFloat(float min, float max)
        {
            return (float)(_random.NextDouble() * (max - min) + min);
        }

        /// <summary>
        /// 指定範囲内のランダムな小数（double）を取得
        /// </summary>
        public double GetRandomDouble(double min, double max)
        {
            return _random.NextDouble() * (max - min) + min;
        }

        /// <summary>
        /// 50%の確率で true / false を返す
        /// </summary>
        public bool GetRandomBool()
        {
            return _random.Next(0, 2) == 0;
        }

        /// <summary>
        /// 指定確率（%）で true を返す
        /// </summary>
        public bool GetChance(float percentage)
        {
            return GetRandomFloat(0, 100) < percentage;
        }


        /// <summary>
        /// ランダムに点を配置し、互いに半径内に重ならないようにする
        /// </summary>
        /// <param name="width">配置範囲の横幅</param>
        /// <param name="height">配置範囲の縦幅</param>
        /// <param name="radius">点の半径</param>
        /// <param name="numPoints">配置する点の数</param>
        /// <returns>配置された点のリスト（失敗したら空リスト）</returns>
        public List<Vector2> GeneratePoints(float width, float height, float radius, int numPoints)
        {
            List<Vector2> points = new List<Vector2>();
            int maxAttempts = 1000; // 試行回数の上限（無限ループ防止）
            int attempt = 0;

            while (points.Count < numPoints && attempt < maxAttempts)
            {
                attempt++;

                // ランダムな座標を生成
                float x = (float)_random.NextDouble() * width;
                float y = (float)_random.NextDouble() * height;
                Vector2 newPoint = new Vector2(x, y);

                // 他の点と距離チェック
                bool isValid = true;
                foreach (var point in points)
                {
                    if (Vector2.Distance(point, newPoint) < (radius * 2))
                    {
                        isValid = false;
                        break;
                    }
                }

                if (isValid)
                {
                    points.Add(newPoint);
                }
            }

            if (points.Count < numPoints)
            {
                Console.WriteLine("Warning: Could not place all points within the given constraints.");
            }

            return points;
        }
        /// <summary>
        /// 既存の点群と半径が重ならない位置にランダムな点を一つ生成する
        /// </summary>
        /// <param name="existingPoints">既存の点群 (Vector3のリスト)</param>
        /// <param name="radius">重ならないようにする半径</param>
        /// <param name="width">生成範囲の幅</param>
        /// <param name="height">生成範囲の高さ</param>
        /// <param name="depth">生成範囲の奥行</param>
        /// <param name="maxAttempts">最大試行回数</param>
        /// <returns>生成された点 (生成失敗時は null)</returns>
        public Vector3? GenerateNonOverlappingPoint(List<Vector3> existingPoints, float radius, float width, float height, float depth, int maxAttempts = 1000)
        {
            int attempts = 0;

            while (attempts < maxAttempts)
            {
                attempts++;

                // ランダムな位置を生成
                float x = GetRandomFloat(0, width);
                float y = GetRandomFloat(0, height);
                float z = GetRandomFloat(0, depth);

                Vector3 candidate = new Vector3(x, y, z);

                // 重なりをチェック
                bool isValid = true;
                foreach (var point in existingPoints)
                {
                    if (Vector3.Distance(point, candidate) < (radius * 2))
                    {
                        isValid = false;
                        break;
                    }
                }

                if (isValid)
                {
                    return candidate;
                }
            }

            Console.WriteLine("Warning: 重ならない点を生成できませんでした。");
            return null;
        }
        public Vector2 GeneratePointInCircle(float centerX, float centerY, float radius, float pointRadius, int maxAttempts = 1000)
        {
            int attempt = 0;

            while (attempt < maxAttempts)
            {
                attempt++;

                double angle = _random.NextDouble() * Math.PI * 2;
                double r = Math.Sqrt(_random.NextDouble()) * radius;

                float x = centerX + (float)(r * Math.Cos(angle));
                float y = centerY + (float)(r * Math.Sin(angle));
                Vector2 newPoint = new Vector2(x, y);

                // 点のサイズ（pointRadius）を考慮した生成範囲を返す
                if (Vector2.Distance(new Vector2(centerX, centerY), newPoint) <= radius - pointRadius)
                    return newPoint;
            }

            Console.WriteLine("Warning: Circle内に適切な点を生成できませんでした。");
            return Vector2.Zero;
        }

        public List<Vector2> GeneratePointsInCircle(float centerX, float centerY, float radius, int numPoints)
        {
            List<Vector2> points = new List<Vector2>();
            int maxAttempts = 1000;
            int attempt = 0;

            while (points.Count < numPoints && attempt < maxAttempts)
            {
                attempt++;

                // 極座標でランダムな点を生成
                double angle = _random.NextDouble() * Math.PI * 2;
                double r = Math.Sqrt(_random.NextDouble()) * radius;

                float x = centerX + (float)(r * Math.Cos(angle));
                float y = centerY + (float)(r * Math.Sin(angle));
                Vector2 newPoint = new Vector2(x, y);

                // 他の点と距離チェック
                bool isValid = true;
                foreach (var point in points)
                {
                    if (Vector2.Distance(point, newPoint) < (radius * 2))
                    {
                        isValid = false;
                        break;
                    }
                }

                if (isValid)
                {
                    points.Add(newPoint);
                }
            }

            return points;
        }

    }
}
