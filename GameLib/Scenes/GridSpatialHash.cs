using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using OpenTK.Mathematics;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.GameLib.Scenes
{
    public class GridSpatialHash
    {
        private float cellSize;
        private Dictionary<(int, int), List<Collider>> cells = new();

        public GridSpatialHash(float cellSize)
        {
            this.cellSize = cellSize;
        }

        private (int, int) GetCell(Vector2 pos)
        {
            int x = (int)MathF.Floor(pos.X / cellSize);
            int y = (int)MathF.Floor(pos.Y / cellSize);
            return (x, y);
        }

        public void Clear()
        {
            cells.Clear();
        }

        // ★変更点：Colliderのバウンディングボックス全体を登録
        public void Add(Collider collider)
        {
            var bounds = collider.GetBounds(); // ColliderのAABB（Bounding Box）を取得

            var minCell = GetCell(bounds.Min);
            var maxCell = GetCell(bounds.Max);

            for (int x = minCell.Item1; x <= maxCell.Item1; x++)
            {
                for (int y = minCell.Item2; y <= maxCell.Item2; y++)
                {
                    var key = (x, y);
                    if (!cells.TryGetValue(key, out var list))
                    {
                        list = new List<Collider>();
                        cells[key] = list;
                    }
                    list.Add(collider);
                }
            }
        }

        // Colliderが属するすべてのセル周囲を取得
        public List<Collider> GetNearbyColliders(Collider collider)
        {
            HashSet<Collider> nearby = new();
            var bounds = collider.GetBounds();

            var minCell = GetCell(bounds.Min);
            var maxCell = GetCell(bounds.Max);

            for (int x = minCell.Item1 - 1; x <= maxCell.Item1 + 1; x++)
            {
                for (int y = minCell.Item2 - 1; y <= maxCell.Item2 + 1; y++)
                {
                    if (cells.TryGetValue((x, y), out var list))
                    {
                        foreach (var col in list)
                            nearby.Add(col);
                    }
                }
            }
            return nearby.ToList();
        }
    }


}
