using GameLib_CS.GameLib.Manager;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base
{
    public class WaitAction : IAction
    {
        private float _waitTime;

        public WaitAction(float waitTime)
        {
            _waitTime = waitTime;
        }

        public IEnumerator Execute(Enemy enemy)
        {
            float elapsed = 0f;
            while (elapsed < _waitTime)
            {
                elapsed += SDLTimer.DeltaTime;
                yield return null;
            }
        }
    }

}
