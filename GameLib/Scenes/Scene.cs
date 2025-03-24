using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.Canvases;
using SDL2;
using GameLib_CS.GameLib.Manager;

namespace GameLib_CS.GameLib.Scenes
{
    public class Scene
    {

        public string Name { get; set; }
        public bool IsActive { get; set; }
        public bool IsLoad { get; set; }
        public bool IncludePostProcessUI { get; set; } // ポストプロセスをUIにも与える
        private Dictionary<string, GameObject> _rootObjects = new(); // scene直下にあるオブジェクト
        private Dictionary<string, Camera> _cameras = new(); // シーン内にあるカメラ
        
        private Canvas _canvas;
        private Shader _shader;
        private ColliderManager _colliderManager;
        public Scene()
        {
            IncludePostProcessUI = false; 
            _colliderManager = new ColliderManager(this);
        }

        // ゲームオブジェクトを追加
        public T AddGameObject<T>(string name, params object[] args) where T : GameObject
        {
            if (_rootObjects.ContainsKey(name))
            {
                Console.WriteLine($"GameObject '{name}' は既に存在します。<上書き>");
                name = $"{name}_new";
            }

            // **リフレクションでコンストラクタを呼び出す**
            T newObject = (T)Activator.CreateInstance(typeof(T), args);
            newObject.Name = name;
            _rootObjects[name] = newObject;
            _rootObjects[name].SetScene(this);

            // **カメラなら登録**
            if (newObject is Camera camera)
            {
                RegisterCamera(name, camera);
            }

            return newObject;
        }

        public void AddGameObject(GameObject obj, string name = "")
        {
            if(name == "")
            {
                name = obj.Name;
            }
            if (_rootObjects.ContainsKey(name))
            {
                Console.WriteLine($"GameObject '{name}' は既に存在します。<上書き>");
                name = $"{name}_new";
            }
            obj.Name = name;
            _rootObjects[name] = obj;
            _rootObjects[name].SetScene(this);
            // **カメラなら登録**
            if (obj is Camera camera)
            {
                RegisterCamera(name, camera);
            }
        }
        // ゲームオブジェクトを取得
        public GameObject? GetGameObject(string name)
        {
            return _rootObjects.TryGetValue(name, out var obj) ? obj : null;
        }

        // **GameObject を削除**
        public void RemoveGameObject(string name)
        {
            if (_rootObjects.ContainsKey(name))
            {
                _rootObjects.Remove(name);
            }

            if (_cameras.ContainsKey(name))
            {
                _cameras.Remove(name);
            }
        }

        // **カメラを登録**
        public void RegisterCamera(string name, Camera camera, bool active=true)
        {
            if (!_cameras.ContainsKey(name))
            {
                _cameras[name] = camera;
                _cameras[name].SetActive(active);
            }
        }

        // **カメラを取得**
        public Camera? GetCamera(string name)
        {
            return _cameras.TryGetValue(name, out var camera) ? camera : null;
        }

        // **キャンバスを取得**
        public Canvas GetCanvas()
        {
            return _canvas;
        }
        // **シーンのリソースをロード**
        public virtual void Load()
        {
            // ここで初期のgameシーンを読み込む
            IsLoad = true;
            _canvas = new Canvas(this);

            Console.WriteLine($"シーン '{Name}' のリソースをロード中...");
        }
        public virtual void ObjectLoad()
        {
            foreach(var obj in _rootObjects.Values)
            {
                obj.Load();
            }
        }

        // **シーンがアクティブになったときの処理**
        public virtual void OnEnter()
        {
            // ここですべて現存するgameシーンにStartの命令を出す
            IsActive = true;
            foreach (var obj in GetAllGameObjects(true))
            {
                if(!obj.IsExcuteStarted)
                obj.Start();
                Console.WriteLine($"シーン '{Name}' が有効になりました！");
            }
            _canvas.Start();
        }

        // **シーンのアンロード**
        public virtual void Unload()
        {
            Console.WriteLine($"シーン '{Name}' のリソースを解放...");
            _rootObjects.Clear();
            _cameras.Clear();
            IsActive = false;
            IsLoad = false;
            
        }
        // **シーンの更新**
        public virtual void Update()
        {
            _colliderManager.Update();

            // 🔹 `_rootObjects.Values` を `.ToList()` でコピーしてループ
            foreach (var obj in _rootObjects.Values.ToList())
            {
                obj.Update();
            }

            _canvas.Update();
        }


        // **シーンの描画**
        public virtual void Render()
        {
            PostProcessRenderer.Instance.StartRender();
            foreach (var camera in _cameras.Values)
            {
                camera.Render();
            }
            if(IncludePostProcessUI) _canvas.Render();
            PostProcessRenderer.Instance.EndRender();
            PostProcessRenderer.Instance.ApplyPostProcess();
            if(!IncludePostProcessUI) _canvas.Render();
        }

        // **すべてのGameObjectを取得する** (引数１: アクティブ状態を考慮する)
        public List<GameObject> GetAllGameObjects(bool includeUnActiveObject=false)
        {
            List<GameObject> allObjects = new List<GameObject>();

            foreach (var obj in _rootObjects.Values)
            {
                CollectGameObjects(obj, allObjects, includeUnActiveObject);
            }

            return allObjects;
        }
        public GameObject? GetGameObjectDeep(string name)
        {
            // まず直下のオブジェクトをチェック
            if (_rootObjects.TryGetValue(name, out var obj))
            {
                return obj;
            }

            // 階層をたどって検索
            foreach (var rootObj in _rootObjects.Values)
            {
                GameObject? found = SearchGameObjectRecursive(rootObj, name);
                if (found != null) return found;
            }

            return null;
        }

        // ** 再帰的に子オブジェクトを検索 **
        private GameObject? SearchGameObjectRecursive(GameObject obj, string name)
        {
            foreach (var child in obj.GetChildren())
            {
                if (child.Name == name) return child;

                // 再帰的に子オブジェクトを検索
                GameObject? found = SearchGameObjectRecursive(child, name);
                if (found != null) return found;
            }

            return null;
        }

        private void CollectGameObjects(GameObject obj, List<GameObject> list, bool option1)
        {
            if (!option1 && !obj.GetActive()) return; 
            list.Add(obj);
            foreach (var child in obj.GetChildren())
            {
                CollectGameObjects(child, list, option1);
            }
        }

        // **イベント処理**
        public virtual void HandleEvent(SDL.SDL_Event e)
        {
            foreach (var obj in _rootObjects.Values)
            {
                obj.HandleEvent(e);
            }
        }
    }
}
