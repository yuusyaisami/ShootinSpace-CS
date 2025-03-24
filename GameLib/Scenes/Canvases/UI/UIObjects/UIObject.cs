using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Scenes.Canvases.UI.Components;
using GameLib_CS.GameLib.Scenes.GameObjects;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects
{
    public abstract class UIObject
    {
        public string Name { get; set; }
        public bool IsActive { get; set; }

        public bool IsUpdate { get; set; } // visual上は存在するが機能は有効でない
        public bool IsVisible { get; set; }

        public bool IsStarted { get; set; }
        public int Layer { get; set; } = 0; // **レイヤー**
        private Dictionary<Type, UIComponent> _components = new();
        private Dictionary<string, UIObject> _children = new();
        private UIObject _parent;
        private RectTransform _rect;
        private Scene _scene;
        private PanelObject _panelObject;

        private Color4 _color = Color4.White;

        public UIObject()
        {
            IsActive = true;
            IsVisible = true;
            IsUpdate = true;
            IsStarted = false;
            _rect = AddComponent<RectTransform>();
        }
        /// <summary>
        /// **子UIを追加 (ジェネリクス)**
        /// name をキーに UIObject を追加し、任意のコンストラクタ引数を渡せる
        /// </summary>
        public T AddChild<T>(string name, params object[] args) where T : UIObject
        {
            if (_children.ContainsKey(name))
            {
                throw new Exception($"既に {name} という名前の UIObject が存在します。");
            }

            // **ジェネリクスと可変長引数を使ってインスタンス生成**
            T child = (T)Activator.CreateInstance(typeof(T), args);
            child.Name = name;
            child._parent = this;
            child.SetPanelObject(GetPanelObject());
            _children[name] = child;

            // シーンをセット
            if (_scene != null)
            {
                child.SetScene(_scene);
            }

            _scene?.GetCanvas().SetNeedsSort();
            return child;
        }

        public void RemoveChild(string name)
        {
            if (_children.ContainsKey(name))
            {
                _children.Remove(name);
                _scene?.GetCanvas().SetNeedsSort();
            }
        }
        public void SetPanelObject(PanelObject panelObject)
        {
            _panelObject = panelObject;
        }
        public PanelObject GetPanelObject()
        {
            return _panelObject;
        }
        public void RemoveAllChild()
        {
            _children.Clear();
        }
        public T AddComponent<T>() where T : UIComponent, new()
        {
            if (!_components.ContainsKey(typeof(T)))
            {
                T component = new T();
                component.SetOwner(this);
                component.Load();
                if(IsStarted)
                    component.Start();
                
                _components[typeof(T)] = component;
            }
            return (T)_components[typeof(T)];
        }
        // **コンポーネントを取得**
        public T GetComponent<T>() where T : UIComponent
        {
            return _components.TryGetValue(typeof(T), out var component) ? (T)component : null;
        }
        public List<T> GetComponents<T>() where T : UIComponent
        {
            List<T> result = new List<T>();

            foreach (var component in _components.Values)
            {
                if (component is T matchedComponent)
                {
                    result.Add(matchedComponent);
                }
            }

            return result;
        }

        public virtual void SetActive(bool enable)
        {
            IsActive = enable;
        }
        public bool GetActive()
        {
            return IsActive;
        }
        public virtual void SetLayer(int layer)
        {
            Layer = layer;
            _scene.GetCanvas().SetNeedsSort();
        }
        public int GetLayer()
        {
            return Layer;
        }

        public UIObject GetParent()
        {
            return _parent;
        }
        public Scene GetScene()
        {
            return _scene;
        }

        public List<UIObject> GetRootChildren()
        {
            List<UIObject> allChildren = new();
            foreach(var  child in _children.Values)
            {
                allChildren.Add(child);
            }
            return allChildren;
        }
        public List<UIObject> GetAllChildDeep()
        {
            List<UIObject> sumList = new List<UIObject>();
            foreach (var rootObj in _children.Values)
            {
                CollectObject(rootObj, sumList, true);
            }
            return sumList;
        }
        public void CollectObject(UIObject obj, List<UIObject> list, bool includeUnActiveObject)
        {
            if (!includeUnActiveObject && !obj.GetActive()) return;
            list.Add(obj);
            foreach (var child in obj.GetRootChildren())
            {
                CollectObject(child, list, includeUnActiveObject);
            }
        }

        public virtual void SetScene(Scene scene)
        {
            _scene = scene;
            Load();
            if (scene.IsActive)
            {
                Start();
            }
        }
        public virtual void Load()
        {
            foreach (var component in _components.Values)
            {
                component.Load();
            }
        }
        public virtual void Start()
        {
            IsStarted = true;
            foreach (var component in _components.Values)
            {
                if(!component.IsExcutedStart)
                component.Start();
            }
            foreach (var child in _children.Values)
            {
                
                child.Start();
            }
        }
        public virtual void Update()
        {
            if (!IsActive) return;
            if (!IsUpdate) return;
            if (_panelObject != null && !_panelObject.GetIsExcutedFrame()) return;

            foreach( var component in _components.Values)
            {
                component.Update();
            }
            foreach (var child in _children.Values)
            {
                child.Update();
            }
        }
        public RectTransform GetRectTransform()
        {
            return _rect;
        }

        public virtual void Render(Matrix4 projection, Matrix4 view)
        {

        }
        public virtual Color4 GetColor()
        {
            return _color;
        }

        /// <summary>
        /// 自身と自身の子供の色を変える
        /// </summary>
        /// <param name="color"></param>
        /// <param name="isAdoptionChildren"></param>
        public virtual void SetColors(Color4 color, bool isAdoptionChildren=true)
        {
            SetColor(color);
            if (!isAdoptionChildren) return;
            foreach(var ui in GetRootChildren())
            {
                ui.SetColors(color);
            }
        }
        public virtual void SetColor(Color4 color)
        {
            _color = color;
        }
        
    }
}
