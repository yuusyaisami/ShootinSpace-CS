using GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.PanelObjects
{
    internal class Energy : Panel
    {
        private float _currentEnergy;
        private SlideBarBox _slideBar;
        private Player _player;
    }
}
