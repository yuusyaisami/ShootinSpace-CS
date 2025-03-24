using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base
{
    // IActionを実装した新しいアクション
    public class IndexedShootAction : IAction
    {
        private int _shootIndex;

        public IndexedShootAction(int shootIndex)
        {
            _shootIndex = shootIndex;
        }

        public IEnumerator Execute(Enemy enemy)
        {
            Shoot shootComponent = enemy.GetShoot(_shootIndex);
            if (shootComponent != null)
            {
                shootComponent.Fire();
            }
            yield return null; // 即終了
        }
    }

}
