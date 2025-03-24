using System;
using System.Collections;

namespace GameLib_CS.GameLib.Scenes.GameObjects.Coroutines
{
    public class Coroutine
    {
        private IEnumerator _routine;
        private float _waitTime; // 現在の待機時間を記録
        private bool _isWaiting; // 待機中かどうか

        public Coroutine(IEnumerator routine)
        {
            _routine = routine;
            _waitTime = 0f;
            _isWaiting = false;
        }

        public bool MoveNext(float deltaTime)
        {
            // **待機時間があるならカウントダウン**
            if (_isWaiting)
            {
                _waitTime -= deltaTime;
                if (_waitTime > 0) return true; // まだ待機中
                _isWaiting = false; // 待機解除
            }

            // **次のステップを実行**
            if (_routine.MoveNext())
            {
                // **現在のyield return の値をチェック**
                if (_routine.Current is WaitForSeconds wait)
                {
                    _waitTime = wait.GetWaitTime();
                    _isWaiting = true;
                }
                return true;
            }

            return false; // コルーチンが終了
        }
    }
}
