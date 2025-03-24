using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base
{
    public class FreeAction : IAction
    {
        public IEnumerator Execute(Enemy enemy)
        {
            enemy.IsfreeMove = true;
            enemy.FreeMove();
            yield return null; // 即終了
        }
    }
}
