using GameLib_CS.GameLib.Scenes.Canvases.UI.Components;
using GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects;
using GameLib_CS.GameLib.Utility;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.TitleScene.UIs
{
    internal class MenuPanel : Panel
    {
        private Action _onStartNewGame;
        private Action _onContinueGame;

        public MenuBtn _newGameBtn;
        public MenuBtn _continueBtn;
        private Image _backGround;
        private MoveAnimation _moveAnimation;
        public override void Load()
        {
            base.Load();
            _moveAnimation = AddComponent<MoveAnimation>();

            _newGameBtn = AddChild<MenuBtn>("newGameBtn");
            _newGameBtn.SetSize(new Vector2(300, 100));
            _newGameBtn.SetLabelText("NewGame");
            _newGameBtn.GetRectTransform().LocalPosition = new Vector3(200, 700, 0f);

            _continueBtn = AddChild<MenuBtn>("continueBtn");
            _continueBtn.SetSize(new Vector2(300, 100));
            _continueBtn.SetLabelText("Continue");
            _continueBtn.GetRectTransform().LocalPosition = new Vector3(500, 700, 0f);

        }
        public void SetOnStartNewGame(Action onStartNewGame)
        {
            _onStartNewGame = onStartNewGame;
            _newGameBtn.SetOnReleasedClick(_onStartNewGame);
        }
        public void SetContinueGame(Action onContinueGame)
        {
            _onContinueGame = onContinueGame;
            _continueBtn.SetOnReleasedClick(_onContinueGame);
        }
             
        public override void SetActive(bool enable)
        {
            base.SetActive(enable);
            if (enable)
            {
                GetRectTransform().LocalPosition = new Vector3(-1000f, 600f, 0f);
                _moveAnimation.StartAnimation(new Vector3(0, 0f, 0f), 1f, Easing.EaseInCirc);
            }
        }
    }
}
