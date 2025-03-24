using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base
{
    public class ShootAction : IAction
    {
        public IEnumerator Execute(Enemy enemy)
        {
            enemy.Shoot();
            yield return null; // 即終了
        }
    }

}
