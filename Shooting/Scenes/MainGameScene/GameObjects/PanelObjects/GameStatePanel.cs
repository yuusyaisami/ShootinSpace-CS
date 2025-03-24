using GameLib_CS.GameLib.Manager;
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
using System.Collections;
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
        private Image _back;
        private float _currentScore = -1;
        private EffectButton _button;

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
            _back = AddUIChild<Image>("back");
            _back.SetTexture("images/Box.png");
            _back.SetSize(1920f, 1080f);
            _back.SetColor(new Color4(0,0,0,0));
            _button = AddUIChild<EffectButton>("effectBtn");
            _button.SetOnReleasedClick(() => { SceneManager.Instance.SetActiveScene("introductionGameScene"); });
            _button.SetLabelFontSize(84);
            _button.SetLabelText("Again");
            _button.SetSize(new Vector2(600f, 150f));
            _button.SetOffSet(new Vector3(60, -20, 0));
            _button.GetRectTransform().LocalPosition = new Vector3(1920 / 2f - _button.GetSize().X/2, 650, 0);
            _button.SetActive(false);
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
        public void SetBossEndPanel()
        {
            
        }
        public void DeadBoss()
        {
            StartCoroutine(MoveScore());
        }
        public IEnumerator MoveScore()
        {
            float elapsedTime = 0f;
            Vector3 start = _score.GetOwner().GetRectTransform().LocalPosition;
            _score.GetOwner().SetLayer(1);
            
            while(elapsedTime < 2f)
            {
                float t = elapsedTime / 2f;
                float x = MathHelper.Lerp(start.X, 1920 / 2 - _score.GetOwner().GetRectTransform().Size.X / 2, t);
                float y = MathHelper.Lerp(start.Y, 1080 / 2 - 1080 / _score.GetOwner().GetRectTransform().Size.Y / 2, t);
                _score.GetOwner().GetRectTransform().LocalPosition = new Vector3(x, y, 0);
                _back.SetColor(new Color4(0, 0, 0, t));
                elapsedTime += SDLTimer.DeltaTime;
                yield return null;
            }
            _button.SetActive(true);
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
