using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.GameLib.Manager
{
    using GameLib_CS.GameLib.Scenes;
    using SDL2;
    using System.Xml.Linq;

    public class SceneManager
    {
        private static SceneManager _instance;
        public static SceneManager Instance => _instance ??= new SceneManager();

        private Dictionary<string, Scene> _scenes = new();
        private Scene? _activeScene; // 現在のアクティブなシーン
        private Scene? _loadingScene; // ロード画面用

        private SceneManager() { }

        public Scene? RegisterScene(string name, Scene scene)
        {
            if (!_scenes.ContainsKey(name))
            {
                _scenes[name] = scene;
                scene.Name = name;
                return scene;
            }
            return null;
        }

        // アクティブsceneを有効にする(falseの場合セットのみ)
        public void SetActiveScene(string name, bool active=true)
        {
            if (!_scenes.TryGetValue(name, out var scene))
            {
                Console.WriteLine($"scene'{name}'は登録されていません");
                return;
            }
            _activeScene?.Unload();
            _activeScene = scene;
            _activeScene.Load();
            if (active) _activeScene.OnEnter();
        }

        // ロードsceneを設定する
        public void SetLoadingScene(string loadName, bool active=false)
        {
            if(_scenes.TryGetValue(loadName, out var scene))
            {
                _loadingScene?.Unload();
                _loadingScene = scene;

                _loadingScene.Load();
                if (active) _loadingScene.OnEnter();
            }
        }

        // ロードsceneを無効にする
        public void UnLoadScene(bool activeScene=true)
        {
                // ロードsceneを終了させアクティブsceneを有効にする
            _loadingScene?.Unload();
            _loadingScene = null;
            if (activeScene) _activeScene?.OnEnter();

        }
        // **シーンをロード**
        public void LoadScene(string activeName, string loadName, bool useLoadingScene = false)
        {
            if (useLoadingScene)
            {
                // アクティブsceneとロードsceneを有効にする
                SetActiveScene(activeName, false);
                SetLoadingScene(loadName, true);
                
                // シーンのロード後に通常のシーンをロード
                Console.WriteLine($"ロードシーン '{_loadingScene.Name}' を表示...");
                //System.Threading.Tasks.Task.Delay(5000).ContinueWith(_ => UnLoadScene(true)); // 2秒後に切り替え
            }
            else
            {
                SetActiveScene(activeName, true);
            }
        }

        public void Update()
        {
            _activeScene?.Update();
            _loadingScene?.Update();
        }
        public void HandleEvent(SDL.SDL_Event e)
        {
            _activeScene?.HandleEvent(e);
            _loadingScene?.HandleEvent(e);
        }

        public void Render()
        {
            _activeScene?.Render();
            _loadingScene?.Render();
        }
    }

}