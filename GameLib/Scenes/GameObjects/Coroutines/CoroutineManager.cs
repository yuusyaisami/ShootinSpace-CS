using GameLib_CS.GameLib.Manager;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace GameLib_CS.GameLib.Scenes.GameObjects.Coroutines
{
    public class CoroutineManager
    {
        private List<Coroutine> _coroutines = new();
        private List<Coroutine> _toAdd = new();
        private List<Coroutine> _toRemove = new();

        public bool IsRunning => _coroutines.Count > 0 || _toAdd.Count > 0;
        public int IsNumCoroutines => Math.Max(_coroutines.Count, _toAdd.Count);

        public Coroutine StartCoroutine(IEnumerator routine)
        {
            Coroutine coroutine = new Coroutine(routine);
            _toAdd.Add(coroutine);
            return coroutine;
        }

        public void StopCoroutine(Coroutine coroutine)
        {
            if (coroutine == null) return;
            if (_coroutines.Contains(coroutine))
            {
                _toRemove.Add(coroutine);
            }
        }

        public void StopAllCoroutines()
        {
            _coroutines.Clear();
            _toAdd.Clear();
            _toRemove.Clear();
        }

        public void DelayExecute(Action action, float delay)
        {
            if (action == null || delay < 0) return;
            StartCoroutine(DelayCoroutine(action, delay));
        }

        private IEnumerator DelayCoroutine(Action action, float delay)
        {
            float elapsedTime = 0f;
            while (elapsedTime < delay)
            {
                elapsedTime += SDLTimer.DeltaTime;
                yield return null;
            }
            action?.Invoke();
        }
        public void DelayExecute(Action<bool> action,bool Is ,float delay)
        {
            if (action == null || delay < 0) return;
            StartCoroutine(DelayCoroutine(action, Is, delay));
        }

        private IEnumerator DelayCoroutine(Action<bool> action, bool Is, float delay)
        {
            float elapsedTime = 0f;
            while (elapsedTime < delay)
            {
                elapsedTime += SDLTimer.DeltaTime;
                yield return null;
            }
            action?.Invoke(Is);
        }

        public void Update(float deltaTime)
        {
            if (_toAdd.Count > 0)
            {
                _coroutines.AddRange(_toAdd);
                _toAdd.Clear();
            }

            for (int i = _coroutines.Count - 1; i >= 0; i--)
            {
                Coroutine coroutine = _coroutines[i];

                if (!coroutine.MoveNext(deltaTime))
                {
                    _coroutines.RemoveAt(i);
                }
            }

            if (_toRemove.Count > 0)
            {
                foreach (var coroutine in _toRemove)
                {
                    _coroutines.Remove(coroutine);
                }
                _toRemove.Clear();
            }
        }
    }

}
