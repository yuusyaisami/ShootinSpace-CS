using GameLib_CS.GameLib.Scenes;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.PanelObjects;
using GameLib_CS.Shooting.Scenes.NewGameScene.GameObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.NewGameScene
{
    internal class NewGameScene : Scene
    {
        IntroductionPanel _introductionPanel;
        Camera _camera;
        public override void Load()
        {
            base.Load();
            _camera = AddGameObject<Camera>("mainCamera");
            _introductionPanel = AddGameObject<IntroductionPanel>("introductionPanel");
            
        }
    }
}
