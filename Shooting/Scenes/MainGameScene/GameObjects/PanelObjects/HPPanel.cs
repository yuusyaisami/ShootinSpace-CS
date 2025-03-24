using GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components;
using GameLib_CS.GameLib.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.PanelObjects
{
    internal class HPPanel : Panel
    {
        private float _currentHP;
        private SlideBarBox _slideBar;
        private Player _player;

        public override void Load()
        {
            base.Load();
            _slideBar = AddChild<SlideBarBox>("slideBar");
        }
        public void SetPlayer(Player player)
        {
            _player = player;
        }
       public override void Update()
       {
            base.Update();
            if (_player != null && _player.GetComponent<Health>().HP != _currentHP) 
            {
                _slideBar.SmoothSetValue(_player.GetComponent<Health>().HP / _player.GetComponent<Health>().MaxHP, 1f, Easing.EaseInOutBounce);
            }
            
       }
    }
}
