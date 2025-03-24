using GameLib_CS.GameLib.Scenes;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.Shooting.Scenes.CommonObjects;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Bullets;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.DataBase;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Enemies;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Factories;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Fields;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Fields.Obstacles;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.PanelObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene
{
    internal class MainGameScene : BattleScene
    {
        private Field _field;
        public override void Load()
        {
            base.Load();
            InitFactory();

            AddGameObject<Camera>("MainCamera");
            AddGameObject<Player>("Player");
            AddGameObject<GameStatePanel>("gameStatePanel");
            _field = AddGameObject<Field>("Field");
        }
    }
}
