using System;
using System.Collections.Generic;
using GameLib_CS.GameLib.Scenes._Renderer;
using System.Threading;

namespace GameLib_CS.GameLib.Manager
{
    public class TextureManager
    {
        private static readonly Lazy<TextureManager> _instance = new(() => new TextureManager());
        public static TextureManager Instance => _instance.Value;

        private readonly Dictionary<string, Texture> _textures = new Dictionary<string, Texture>();
        private readonly LinkedList<string> _usageOrder = new LinkedList<string>();
        private readonly object _lock = new object();

        public int MaxCacheSize { get; private set; } = 100;

        private TextureManager() { }

        private string GetTextureKey(string path, int width, int height)
            => $"{path}_{width}x{height}";
        // 登録メソッドを追加
        public void RegisterTexture(string key, Texture texture)
        {
            lock (_lock)
            {
                if (_textures.ContainsKey(key)) return;

                if (_textures.Count >= MaxCacheSize)
                    RemoveOldestTexture();

                _textures[key] = texture;
                UpdateUsageOrder(key);
            }
        }

        // 任意キーで取得
        public Texture GetTextureByKey(string key)
        {
            lock (_lock)
            {
                if (_textures.TryGetValue(key, out var texture))
                {
                    UpdateUsageOrder(key);
                    return texture;
                }
                return null;
            }
        }

        public Texture LoadTexture(string path, int width, int height)
        {
            lock (_lock)
            {
                if (string.IsNullOrEmpty(path))
                    path = "images/Empty.png";

                string fullKey = GetTextureKey(path, width, height);

                // まずフルキーで検索
                if (_textures.TryGetValue(fullKey, out var existingTexture))
                {
                    UpdateUsageOrder(fullKey);
                    return existingTexture;
                }

                // フルキーがなければ、path（特殊用途、Textなど）だけで検索
                if (_textures.TryGetValue(path, out existingTexture))
                {
                    UpdateUsageOrder(path);
                    return existingTexture;
                }

                if (_textures.Count >= MaxCacheSize)
                    RemoveOldestTexture();

                // 通常の画像ファイルとしてロード（Textでは呼ばれない）
                var texture = new Texture(path);
                Console.WriteLine("[TextureManager] テクスチャロード: " + fullKey);
                _textures[fullKey] = texture;
                UpdateUsageOrder(fullKey);

                return texture;
            }
        }


        public string GetTextureKeyForGenerated(string name) => $"generated_{name}";



        /// <summary>
        /// テクスチャ取得（存在しない場合はnull）
        /// </summary>
        public Texture GetTexture(string path, int width, int height)
        {
            string key = GetTextureKey(path, width, height);
            if (_textures.TryGetValue(key, out var texture))
            {
                UpdateUsageOrder(key);
                return texture;
            }
            return null;
        }

        /// <summary>
        /// テクスチャをアンロード
        /// </summary>
        public void UnloadTexture(string path, int width, int height)
        {
            string key = GetTextureKey(path, width, height);
            if (_textures.Remove(key, out var texture))
            {
                texture.Dispose();
                _usageOrder.Remove(key);
                Console.WriteLine($"[TextureManager] テクスチャ削除: {key}");
            }
        }

        /// <summary>
        /// 全てのテクスチャを解放
        /// </summary>
        public void UnloadAllTextures()
        {
            foreach (var texture in _textures.Values)
                texture.Dispose();

            _textures.Clear();
            _usageOrder.Clear();
            Console.WriteLine("[TextureManager] 全テクスチャを削除しました");
        }

        /// <summary>
        /// キャッシュ最大数を変更（超過分は削除）
        /// </summary>
        public void SetMaxCacheSize(int newSize)
        {
            MaxCacheSize = newSize;
            while (_textures.Count > MaxCacheSize)
                RemoveOldestTexture();
        }

        private void RemoveOldestTexture()
        {
            if (_usageOrder.Count == 0) return;

            string oldestKey = _usageOrder.First.Value;
            _usageOrder.RemoveFirst();

            if (_textures.Remove(oldestKey, out var texture))
            {
                texture.Dispose();
                Console.WriteLine($"[TextureManager] 古いテクスチャ削除: {oldestKey}");
            }
        }

        private void UpdateUsageOrder(string key)
        {
            _usageOrder.Remove(key);
            _usageOrder.AddLast(key);
        }

    }
}
