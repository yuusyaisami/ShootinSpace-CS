using GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects;
using GameLib_CS.GameLib.Utility;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.PanelObjects
{
    internal class EnergyPanel : Panel
    {
        private float _currentEnergy = -1;
        private SlideBarBox _slideBar;
        private Player _player;
        private Health _health;

        public override void Load()
        {
            base.Load();
            _slideBar = AddChild<SlideBarBox>("slideBar");
            _slideBar.SetColors(Color4.BlueViolet);
        }
        public void SetPlayer(Player player)
        {
            _player = player;
            _health = _player.GetComponent<Health>();
        }
        public override void Update()
        {
            base.Update();
            if (_player != null && _player.GetComponent<Health>().Energy != _currentEnergy)
            {
                if (_health.Energy == 0f) _slideBar.SetValue(0);
                _slideBar.SmoothSetValue(_health.Energy / _health.MaxEnergy, 1f, Easing.EaseInOutBounce);
            }

        }
    }
}
