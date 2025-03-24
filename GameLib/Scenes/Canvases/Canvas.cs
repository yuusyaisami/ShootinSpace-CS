using System;
using System.Collections.Generic;
using System.Linq;
using OpenTK.Mathematics;
using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.Canvases.UI.Components;
using GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects;
using SDL2;
using GameLib_CS.GameLib.Scenes.GameObjects;

namespace GameLib_CS.GameLib.Scenes.Canvases
{
    public class Canvas
    {
        private Dictionary<string, UIObject> _rootObjects = new();
        private List<UIObject> _renderList = new(); // **描画リスト**
        private bool _needsSort = true; // **ソートが必要かどうか**
        private Scene _scene;
        private int _canvasWidth = 1920;
        private int _canvasHeight = 1080;

        private Matrix4 _projection;
        private Matrix4 _view;

        private InputAction _mouseClick;

        public Canvas(Scene scene) 
        {
            _scene = scene;
            _projection = Matrix4.CreateOrthographicOffCenter(0, _canvasWidth, _canvasHeight, 0, -1000, 1000);
            _view = Matrix4.Identity;
            _mouseClick = InputManager.Instance.GetAction("Select");
        }
        public Vector2 GetCanvasSize()
        {
            return new Vector2(_canvasWidth, _canvasHeight);
        }

        /// <summary>
        /// UIオブジェクトを追加（既存のオブジェクトがある場合は上書き）
        /// </summary>
        public T AddUIObject<T>(string name, PanelObject panelObject, params object[] args) where T : UIObject
        {
            if (_rootObjects.ContainsKey(name))
            {
                Console.WriteLine($"[Canvas] UIObject '{name}' はすでに存在します <上書き>");
            }

            T newObject = (T)Activator.CreateInstance(typeof(T), args);
            newObject.Name = name;
            newObject.SetPanelObject(panelObject);
            newObject.SetScene(_scene);
            newObject.Load();
            _rootObjects[name] = newObject;

            _needsSort = true; // **ソートが必要**
            return newObject;
        }
        /// <summary>
        /// UIオブジェクトを追加（既存のオブジェクトがある場合は上書き）
        /// </summary>
        public T AddUIObject<T>(string name, params object[] args) where T : UIObject
        {
            if (_rootObjects.ContainsKey(name))
            {
                Console.WriteLine($"[Canvas] UIObject '{name}' はすでに存在します <上書き>");
            }

            T newObject = (T)Activator.CreateInstance(typeof(T), args);
            newObject.Name = name;

            newObject.SetScene(_scene);
            newObject.Load();
            _rootObjects[name] = newObject;

            _needsSort = true; // **ソートが必要**
            return newObject;
        }

        /// <summary>
        /// UIオブジェクトを削除
        /// </summary>
        public void RemoveUIObject(string name)
        {
            if (_rootObjects.Remove(name))
            {
                Console.WriteLine($"[Canvas] UIObject '{name}' を削除しました");
                _needsSort = true;
            }
        }

        /// <summary>
        /// すべての UI を描画
        /// </summary>
        public void Render()
        {

            UpdateRenderList();
            RendererManager.Instance.ClearInstances();
            foreach (var uiObject in _renderList)
            {
                
                uiObject.Render(_projection, _view);
            }
            RendererManager.Instance.RenderAll(_projection, _view);
        }

        /// <summary>
        /// すべての UI オブジェクトを取得（再帰的）
        /// </summary>
        private void UpdateRenderList()
        {
            _renderList.Clear();
            foreach (var rootObject in _rootObjects.Values)
            {
                CollectUIObjects(rootObject, _renderList);
            }

            // **layer > z > y の順でソート**
            _renderList = _renderList.OrderByDescending(o => -o.Layer)
                                     .ThenByDescending(o => o.GetComponent<RectTransform>()?.GlobalPosition.Z ?? 0)
                                     .ThenBy(o => o.GetComponent<RectTransform>()?.GlobalPosition.Y ?? 0)
                                     .ToList();
        }

        public void Update()
        {
            foreach(var uiObject in _rootObjects.Values)
            {
                if (!uiObject.GetActive()) continue;
                if (uiObject.GetPanelObject() != null && !uiObject.GetPanelObject().GetIsExcutedFrame()) continue;
                uiObject.Update();
            }
            CheckMouseState();
        }
        public void Start()
        {
            foreach(var uiObject in _rootObjects.Values)
            {
                List<UIObject> _startList = new List<UIObject>();
                CollectUIObjects(uiObject, _startList);
                foreach(var ui in _startList)
                {
                    if(!ui.IsStarted)
                    ui.Start();
                }
            }
        }
        public void CheckMouseState()
        {
            if(_mouseClick.IsPressed || _mouseClick.IsReleased)
            {
                int x, y;
                SDL.SDL_GetMouseState(out x, out y);
                Vector2 pos = ScreenToCanvas(new Vector2(x, y));
                HandleClickEvent(pos);
            }

        }
        /// <summary>
        /// UIオブジェクトを再帰的に取得
        /// </summary>
        private void CollectUIObjects(UIObject obj, List<UIObject> list, bool includeUnActiveObject=false)
        {
            if (!includeUnActiveObject)
            {
                if (!obj.GetActive()) return;
                if (obj.GetPanelObject() != null && !obj.GetPanelObject().GetIsExcutedFrame()) return;
            }
            list.Add(obj);
            foreach (var child in obj.GetRootChildren())
            {
                CollectUIObjects(child, list);
            }
        }
        public void SetNeedsSort()
        {
            _needsSort = true;
        }
        /// <summary>
        /// **スクリーン座標 (ピクセル) を Canvas 座標に変換**
        /// </summary>
        public Vector2 ScreenToCanvas(Vector2 screenPos)
        {
            // **SDLのウィンドウサイズを取得**
            int winWidth, winHeight;
            SDL.SDL_GetWindowSize(SDL.SDL_GL_GetCurrentWindow(), out winWidth, out winHeight);

            // **スクリーン座標を 0~1 の範囲に正規化**
            float normX = screenPos.X / winWidth;
            float normY = screenPos.Y / winHeight;

            // **Canvasのサイズ (Orthographic Projection)**
            float canvasWidth = _canvasWidth;  // Projection の範囲
            float canvasHeight = _canvasHeight;

            // **正規化座標を Canvas 座標にマッピング**
            float canvasX = normX * canvasWidth;
            float canvasY = normY * canvasHeight;

            return new Vector2(canvasX, canvasY);
        }
        public void HandleClickEvent(Vector2 pos)
        {
            List<UIObject> allUi = new List<UIObject>();
            List<UIClickable> allClickable = new List<UIClickable>();
            List<UIClickable> allAdaptation = new List<UIClickable>();
            foreach (var ui in _rootObjects.Values)
            {
                CollectUIObjects(ui, allUi);
            }
            foreach(var ui in allUi)
            {
                UIClickable c = ui.GetComponent<UIClickable>();
                if(c != null)
                    allClickable.Add(c);
            }
            foreach(var ui in allClickable)
            {
                if (ui.IsHovered) allAdaptation.Add(ui);
            }
            allAdaptation.OrderByDescending(o => -o.GetOwner().GetLayer()).ThenByDescending(o => o.GetOwner().GetRectTransform().GlobalPosition.Z);
            if (allAdaptation.Count > 0 && _mouseClick.IsPressed) allAdaptation[0].TriggerOnPressedClick();
            if (allAdaptation.Count > 0 && _mouseClick.IsReleased) allAdaptation[0].TriggerOnReleasedClick();
            // otherの処理
            if(allAdaptation.Count > 0)
            allClickable.Remove(allAdaptation[0]);
            foreach(var ui in allClickable)
            {
                ui.TriggerOnOtherPressedClick();
            }
        }
        public Vector2 ParsePosition(string xInput, string yInput)
        {
            int winWidth, winHeight;
            SDL.SDL_GetWindowSize(SDL.SDL_GL_GetCurrentWindow(), out winWidth, out winHeight);

            float canvasWidth = _canvasWidth;  // Projection の範囲
            float canvasHeight = _canvasHeight;

            float x = ParseSingleAxis(xInput, winWidth, canvasWidth);
            float y = ParseSingleAxis(yInput, winHeight, canvasHeight);

            return new Vector2(x, y);
        }

        /// <summary>
        /// "center+100" や "left+50" のような文字列を Canvas 座標に変換
        /// </summary>
        private float ParseSingleAxis(string input, int screenSize, float canvasSize)
        {
            input = input.Trim().ToLower();
            float baseValue = 0;

            if (input.StartsWith("center"))
            {
                baseValue = canvasSize / 2;
                input = input.Replace("center", "");
            }
            else if (input.StartsWith("left") || input.StartsWith("top"))
            {
                baseValue = 0;
                input = input.Replace("left", "").Replace("top", "");
            }
            else if (input.StartsWith("right") || input.StartsWith("bottom"))
            {
                baseValue = canvasSize;
                input = input.Replace("right", "").Replace("bottom", "");
            }

            float offset = 0;
            if (!string.IsNullOrEmpty(input))
            {
                if (float.TryParse(input, out offset))
                {
                    // 負の値は方向を逆にする（right-100 → left方向に100）
                    if (baseValue == canvasSize) offset = -offset;
                }
                else
                {
                    Console.WriteLine($"[Canvas] 無効な座標入力: {input}");
                }
            }

            return baseValue + offset;
        }

    }

}
