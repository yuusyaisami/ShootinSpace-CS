using GameLib_CS.GameLib.Scenes;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.Shooting.Scenes.TitleScene.PanelObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.TitleScene
{
    internal class TitleScene : Scene
    {
        private MainTitlePanel _titlePanel;
        private Camera _camera;
        public override void Load()
        {
            base.Load();
            _camera = AddGameObject<Camera>("mainCamera");
            _titlePanel = AddGameObject<MainTitlePanel>("titlePanel");
        }
    }
}
