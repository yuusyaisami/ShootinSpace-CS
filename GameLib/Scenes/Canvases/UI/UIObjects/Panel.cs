using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Manager;
using OpenTK.Mathematics;
namespace GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects
{
    public class Panel : UIObject
    {
        private CoroutineManager _coroutineManager = new CoroutineManager();
        public override void Update()
        {
            base.Update();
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
        public void SetRectSize(Vector2 size)
        {
            GetRectTransform().Size = size;
        }
    }

}
