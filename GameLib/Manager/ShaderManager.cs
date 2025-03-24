using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.GameLib.Manager
{
    public class ShaderManager
    {
        private static ShaderManager _instance;
        private Dictionary<string, Shader> _shaders = new Dictionary<string, Shader>();
        private LinkedList<string> _usageOrder = new LinkedList<string>(); // FIFO管理
        private readonly object _lock = new object();

        public int MaxCacheSize { get; private set; } = 50; // キャッシュ最大数

        private ShaderManager() { }

        public static ShaderManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new ShaderManager();
                }
                return _instance;
            }
        }

        /// <summary>
        /// シェーダーをロード（キャッシュがあれば取得）
        /// </summary>
        public Shader LoadShader(string vertexPath, string fragmentPath)
        {
            lock (_lock)
            {
                string key = $"{vertexPath}_{fragmentPath}";

                if (_shaders.TryGetValue(key, out Shader existingShader))
                {
                    //Console.WriteLine($"[ShaderManager] 既にロード済み: {key}");
                    UpdateUsageOrder(key);
                    return existingShader;
                }

                // キャッシュ制限を超えた場合、最も古いシェーダーを削除
                if (_shaders.Count >= MaxCacheSize)
                {
                    RemoveOldestShader();
                }

                // 新しいシェーダーをロードしてキャッシュ
                Shader newShader = new Shader(vertexPath, fragmentPath);
                _shaders[key] = newShader;
                _usageOrder.AddLast(key); // 使用履歴を更新

                return newShader;
            }
        }

        /// <summary>
        /// 既存のシェーダーを取得（存在しない場合はnull）
        /// </summary>
        public Shader GetShader(string vertexPath, string fragmentPath)
        {
            lock (_lock)
            {
                string key = $"{vertexPath}_{fragmentPath}";
                if (_shaders.TryGetValue(key, out Shader shader))
                {
                    UpdateUsageOrder(key);
                    return shader;
                }
                return null;
            }
        }

        /// <summary>
        /// 特定のシェーダーを削除
        /// </summary>
        public void UnloadShader(string vertexPath, string fragmentPath)
        {
            lock (_lock)
            {
                string key = $"{vertexPath}_{fragmentPath}";
                if (_shaders.Remove(key, out Shader shader))
                {
                    shader.Delete();
                    _usageOrder.Remove(key);
                    Console.WriteLine($"[ShaderManager] シェーダー削除: {key}");
                }
            }
        }

        /// <summary>
        /// 全てのシェーダーを解放
        /// </summary>
        public void UnloadAllShaders()
        {
            lock (_lock)
            {
                foreach (var shader in _shaders.Values)
                {
                    shader.Delete();
                }
                _shaders.Clear();
                _usageOrder.Clear();
                Console.WriteLine("[ShaderManager] 全シェーダーを削除しました");
            }
        }

        /// <summary>
        /// 最も古いシェーダーを削除 (FIFO方式)
        /// </summary>
        private void RemoveOldestShader()
        {
            if (_usageOrder.Count > 0)
            {
                string oldestKey = _usageOrder.First.Value;
                _usageOrder.RemoveFirst();
                UnloadShader(oldestKey.Split('_')[0], oldestKey.Split('_')[1]);
            }
        }

        /// <summary>
        /// 使用履歴を更新（LRU: 使用したシェーダーを最新にする）
        /// </summary>
        private void UpdateUsageOrder(string key)
        {
            _usageOrder.Remove(key);
            _usageOrder.AddLast(key);
        }

        /// <summary>
        /// キャッシュの最大数を変更（小さくした場合は余剰分を削除）
        /// </summary>
        public void SetMaxCacheSize(int newSize)
        {
            lock (_lock)
            {
                MaxCacheSize = newSize;
                while (_shaders.Count > MaxCacheSize)
                {
                    RemoveOldestShader();
                }
            }
        }
    }
}
