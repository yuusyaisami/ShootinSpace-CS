using GameLib_CS.GameLib.Scenes.Canvases.UI.Components;
using GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.Shooting.Scenes.NewGameScene.GameObjects;
using OpenTK.Mathematics;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.PanelObjects
{
    internal class GameStatePanel : PanelObject
    {
        private Player _player;
        private HPPanel _hpPanel;
        private EnergyPanel _energyPanel;
        private RichText _scoreText;
        private NumberCountEffect _score;
        private BossPanel _bossPanel;
        private DeadPanel _deadPanel;
        private float _currentScore = -1;

        private Image _back;
        //private EnergyPanel _energyPanel;

        public override void Load()
        {
            base.Load();
            _hpPanel = AddUIChild<HPPanel>("hpPanel");
            _energyPanel = AddUIChild<EnergyPanel>("energyPanel");
            _energyPanel.GetRectTransform().LocalPosition = new Vector3(0f, 60f, 0f);
            _scoreText = AddUIChild<RichText>("score");
            _score = _scoreText.AddComponent<NumberCountEffect>();
            _scoreText.GetRectTransform().LocalPosition = new Vector3(0, 1080f - _scoreText.GetAutoSize().Y, 0f);

            _deadPanel = AddChild<DeadPanel>("deadPanel");
            _bossPanel = AddChild<BossPanel>("bossPanel");
            _deadPanel.SetActive(false);
            
        }
        public override void Start()
        {
            base.Start();
            _player = (Player)GetScene().GetGameObjectDeep("player");
            _hpPanel.SetPlayer(_player);
            _bossPanel.GetTransform().LocalPosition = new Vector3(900f, 40f, 0f);
            _energyPanel.SetPlayer(_player);
        }
        public void SetDeadPanel()
        {
            
            _deadPanel.AllUpdate(false);
            SetActive(true);
            _deadPanel.SetActive(true);
        }
        public override void Update()
        {
            base.Update();
            if (_player != null && _currentScore != _player.GetScore())
            {
                _score.SetValue((int)_player.GetScore());
                _currentScore = _player.GetScore();
            }
        }
    }
}
