using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Factories;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Fields.BackGrounds;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Fields.Obstacles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Fields
{
    internal class Field : GameObject
    {
        private Map _map;
        private BackGround _back;
        private BackGround _dosei;
        private EnemySpawner _enemySpawner; 
        
        public override void Load()
        {
            base.Load();
            _map = AddChild<Map>("map");
            _back = AddChild<BackGround>("Back");
            _back.SetTexture("images/BackGround1.png");
            _back.SetColor(new OpenTK.Mathematics.Color4(0.8f, 0.8f, 0.8f, 1f));
            _dosei = AddChild<BackGround>("Dosei");
            _dosei.SetTexture("images/dosei_BG.png");
            _dosei.SetSizeFactor(0.5f, 0.6f);

            _dosei.SetParallax(0.75f);

            _back.SetSizeFactor(6, 1.75f);
            _dosei.SetNumTexture(1);

            _enemySpawner = AddChild<EnemySpawner>("EnemySpawner");
        }
    }
}
