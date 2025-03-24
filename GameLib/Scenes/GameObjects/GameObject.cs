using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using OpenTK.Mathematics;
using SDL2;
using System;
using System.Collections;

namespace GameLib_CS.GameLib.Scenes.GameObjects
{
    public abstract class GameObject
    {
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public bool IsVisible { get; set; }
        public bool IsUpdate { get; set; }
        public bool IsExcutedFrame { get; set; } // フレームごとに計算されているオブジェか
        private Scene _scene = null;
        private Transform _transform;

        private GameObject? _parent;
        private List<GameObject> _children = new();
        private Dictionary<Type, Component> _components = new();

        private CoroutineManager _coroutineManager = new();
        public bool IsExcuteStarted = false;

        public GameObject()
        {
            Name = "UnnamedObject";
            _transform = AddComponent<Transform>(); // **デフォルトで Transform を追加**
            IsActive = true;
            IsUpdate = true;
            IsVisible = true;
            IsExcutedFrame = true;
        }

        /// <summary>
        /// 親をセットする、MoveParentで完全なる移行ができる
        /// </summary>
        /// <param name="parent"></param>
        public void SetParent(GameObject? parent)
        {
            if(parent == _parent) return;
            if (_parent != null)
            {
                _parent._children.Remove(this);

            }
            _parent = parent;
        }
        public void MoveParent()
        {
            if(_parent.GetChild(Name) == null)
            {
                _parent.AddChild(this, Name);
            }
        }
        // **親を取得**
        public GameObject? GetParent()
        {
            return _parent;
        }

        // **子オブジェクトを追加 (テンプレートメソッド)**
        public T AddChild<T>(string name, params object[] args) where T : GameObject
        {
            T newChild = (T)Activator.CreateInstance(typeof(T), args);
            newChild.Name = name;
            _children.Add(newChild);
            newChild.SetParent(this);
            newChild.SetScene(_scene);
            // **カメラなら Scene に登録**
            if (newChild is Camera camera)
            {
                _scene?.RegisterCamera(name, camera);
            }
            return newChild;
        }
        public void RemoveComponent<T>() where T : Component
        {
            if (_components.ContainsKey(typeof(T)))
            {
                _components.Remove(typeof(T));
            }
        }
        public GameObject AddChild(GameObject obj, string name, params object[] args)
        {
            obj.Name = name;
            _children.Add(obj);
            obj.SetParent(this);
            obj.SetScene(_scene);
            if (obj is Camera camera)
            {
                _scene?.RegisterCamera(name, camera);
            }
            return obj;
        }

        public void RemoveChild(string name)
        {
            foreach (var child in _children)
            {
                if (child.Name == name)
                {
                    _children.Remove(child);
                    return;
                }
            }
        }
        // **シーンを設定**
        public void SetScene(Scene scene)
        {
            _scene = scene;
            if (scene.IsLoad) // sceneがロードされている = 変数を読み込む
                Load();
            if (scene.IsActive) // sceneがアクティブ=初期変数でない
                Start(); // sceneがセットされたらStart
        }
        public Scene GetScene()
        {
            return _scene;
        }
        // **子オブジェクトを取得**
        public List<GameObject> GetChildren()
        {
            return _children;
        }
        // 名前検索 存在しなかった場合null
        public GameObject GetChild(string name)
        {
            foreach(var c in _children)
            {
                if(c.Name == name)
                {
                    return c;
                }
            }
            return null;
        }
        // **コンポーネントを追加**
        public T AddComponent<T>() where T : Component, new()
        {
            if (!_components.ContainsKey(typeof(T)))
            {
                T component = new T();
                component.SetOwner(this);
                _components[typeof(T)] = component;
            }
            return (T)_components[typeof(T)];
        }

        // **コンポーネントを取得**
        public T GetComponent<T>() where T : Component
        {
            return _components.TryGetValue(typeof(T), out var component) ? (T)component : null;
        }
        public virtual void Load()
        {
            // 設定や初期変数を読み込む
            foreach (var component in _components.Values)
            {
                component.Load();
            }
        }
        public virtual void Start()
        {
            IsExcuteStarted = true;
            // 初期変数や設定を有効にする
            foreach (var component in _components.Values)
            {
                component.Start();
            }
        }
        // **仮想メソッド (継承クラスで実装)**
        public virtual void Update()
        {
            if (!IsActive || !IsUpdate) return;
            _coroutineManager.Update(SDLTimer.DeltaTime);

            // コレクションのコピーを作成してループ
            foreach (var child in _children.ToList())
            {
                child.Update();
            }

            foreach (var component in _components.Values.ToList())
            {
                if(component.IsActive)
                    component.Update();
            }
        }


        public virtual void Render()
        {

        }

        public virtual void HandleEvent(SDL.SDL_Event e)
        {
            if (!IsActive) return;
            foreach (var child in _children)
            {
                child.HandleEvent(e);
            }
        }
        public virtual void Destroy()
        {
            if(_parent != null)
            {
                _parent.RemoveChild(Name);
            }
            else
            {
                GetScene().RemoveGameObject(Name);
            }
        }
        public virtual void SetActive(bool active)
        {
            IsActive = active;
            IsExcutedFrame = active;
            foreach (var obj in GetAllChildDeep())
            {
                obj.SetIsExcutedFrame(active);
            }
        }
        public List<GameObject> GetAllChild()
        {
            return _children;
        }
        public List<GameObject> GetAllChildDeep()
        {
            List<GameObject> sumList = new List<GameObject>();
            foreach(var rootObj in _children)
            {
                CollectObject(rootObj, sumList, true);
            }
            return sumList;
        }

        public void CollectObject(GameObject obj, List<GameObject> list, bool includeUnActiveObject)
        {
            if (!includeUnActiveObject && !obj.GetActive()) return;
            list.Add(obj);
            foreach(var child in obj.GetChildren())
            {
                CollectObject(child, list, includeUnActiveObject);
            }
        }
        
            
        public void SetIsExcutedFrame(bool isFrameExcuted)
        {
            IsExcutedFrame = isFrameExcuted;
        }
        public bool GetIsExcutedFrame()
        {
            return IsExcutedFrame;
        }
        public bool GetActive()
        {
            return IsActive;
        }

        public virtual void SetLayer(int layer)
        {
            Sprite sprite = GetComponent<Sprite>();
            if(sprite != null)
            {
                sprite.SetLayer(layer);
            }
        }
        public Transform GetTransform() { return _transform; }


        // コルーチン系
        public Coroutine StartCoroutine(IEnumerator routine)
        {
            return _coroutineManager.StartCoroutine(routine);
        }
        public void StopCoroutine(Coroutine coroutine)
        {
            _coroutineManager.StopCoroutine(coroutine);
        }
        public float GetAngleDegrees(Vector2 from, Vector2 to)
        {
            Vector2 dir = to - from;
            float rad = MathF.Atan2(dir.Y, dir.X);
            float deg = MathHelper.RadiansToDegrees(rad);
            return deg < 0 ? deg + 360f : deg;
        }
        public string GetFullPath()
        {
            if (_parent == null)
                return Name;
            else
                return _parent.GetFullPath() + "/" + Name;
        }


    }
}
