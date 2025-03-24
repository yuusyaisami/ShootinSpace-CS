using GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using GameLib_CS.GameLib.Manager;
using System.Collections;
using System.Threading.Tasks;
// ゲームオブジェクトを継承するが内容はUIPanel
namespace GameLib_CS.GameLib.Scenes.GameObjects
{
    public class PanelObject : GameObject
    {
        private Panel _panel;
        private List<UIObject> _uiChildren = new();
        private CoroutineManager _coroutineManager = new CoroutineManager();
        public override void Load()
        {
            base.Load();
            _panel = GetScene().GetCanvas().AddUIObject<Panel>(Name+"Panel", this);
            _panel.SetPanelObject(this);
        }
        public Panel GetPanel() => _panel;
        /// <summary>
        /// **ジェネリックを使い型推論で UI オブジェクトを作成 & 追加**
        /// </summary>
        public T AddUIChild<T>(string name, params object[] args) where T : UIObject
        {
            // **UIPanel & 内部リストに登録**
            T newObject = _panel.AddChild<T>(name,args);
            newObject.SetPanelObject(this); // 親のActive状態を継承する
            _uiChildren.Add(newObject);

            return newObject;
        }
        /// <summary>
        /// UIオブジェクトを削除
        /// </summary>
        public void RemoveUIChild(UIObject uiObject)
        {
            _panel.RemoveChild(uiObject.Name);
            _uiChildren.Remove(uiObject);
        }
        /// <summary>
        /// 全てのUIオブジェクトを削除
        /// </summary>
        public void ClearUIChildren()
        {
            foreach (var child in _uiChildren)
            {
                _panel.RemoveChild(child.Name);
            }
            _uiChildren.Clear();
        }
        /// <summary>
        /// UIの表示・非表示を制御
        /// </summary>
        public override void SetActive(bool enable)
        {
            base.SetActive(enable);
            _panel.SetActive(enable);
        }
        public override void Update()
        {
            base.Update();
            _coroutineManager.Update(SDLTimer.DeltaTime);
            _panel.GetRectTransform().LocalPosition = GetTransform().LocalPosition;
        }
        public virtual Coroutine StartCoroutine(IEnumerator action)
        {
            return _coroutineManager.StartCoroutine(action);
        }
        public virtual void StopCoroutine(Coroutine action)
        {
            _coroutineManager.StopCoroutine(action);
        }
        public void DelayExecute(Action action, float delay)
        {
            _coroutineManager.DelayExecute(action, delay);
        }
        public void StopAllCoroutines()
        {
            _coroutineManager.StopAllCoroutines();
        }
    }
}
