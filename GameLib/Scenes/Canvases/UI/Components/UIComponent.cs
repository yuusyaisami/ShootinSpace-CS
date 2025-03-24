using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.GameLib.Scenes.Canvases.UI.Components
{
    public abstract class UIComponent
    {
        private UIObject _owner { get; set; }
        public bool IsExcutedLoad;
        public bool IsExcutedStart;

        private CoroutineManager _coroutineManager = new CoroutineManager();
        public virtual void SetOwner(UIObject owner)
        {
            _owner = owner;
        }
        public UIObject GetOwner()
        {
            return _owner;
        }

        public virtual void Update()
        {
            _coroutineManager.Update(SDLTimer.DeltaTime);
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

        public virtual void Load()
        {
            IsExcutedLoad = true;
        }
        public virtual void Start()
        {
            IsExcutedStart = true;
        }
    }
}
