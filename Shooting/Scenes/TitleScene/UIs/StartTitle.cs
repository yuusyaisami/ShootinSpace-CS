using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes._Renderer;
using GameLib_CS.GameLib.Scenes.Canvases.UI.Components;
using GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using OpenTK.Mathematics;
using System.Collections;
using System.Runtime.CompilerServices;

namespace GameLib_CS.Shooting.Scenes.TitleScene.UIs
{
    public class StartTitle : Panel
    {
        private Action _onChangeMenuPanel;
        private RichText _titleText;
        private RichText _descriptionText;
        private Image _back;

        private bool IsClicked;
        private RandomManager _rm = RandomManager.Instance;


        public InputAction _mouseAction = InputManager.Instance.GetAction("Select");
        public override void Load()
        {
            base.Load();

            //_back = AddChild<Image>("back");
            //_back.SetSize(GetScene().GetCanvas().GetCanvasSize());
            //_back.SetTexture("images/BackGround2.png");

            _titleText = AddChild<RichText>("title");
            _titleText.AddComponent<TypewriterEffect>();

            _descriptionText = AddChild<RichText>("description");
            _descriptionText.AddComponent<TypewriterEffect>();
        }
        public override void Start()
        {
            base.Start();
            _titleText.SetFontSize(120);
            _titleText.SetSize(new Vector2(1920, 200));
            _titleText.SetText("Space War! 480");
            
            _titleText.GetRectTransform().LocalPosition = new Vector3(1920 / 2f, 80, 0f);
            _titleText.GetRectTransform().Anchor = Anchor.Center;
            _titleText.ExecuteEffects();
            DelayExecute(ShowDescriptionText, 1.5f);
            _descriptionText.GetRectTransform().LocalPosition = new Vector3(1920 / 2f + 100f, 160f, 0f);
            _descriptionText.GetRectTransform().Anchor = Anchor.Center;
        }
        public void SetStartBtnAction(Action action)
        {
            _onChangeMenuPanel = action;
        }
        public override void Update()
        {
            base.Update();
            if (_mouseAction.IsReleased && !IsClicked)
            {
                _descriptionText.SetText("Authenticate user");
                _descriptionText.SetSize(new Vector2(1920, 1080));
                _descriptionText.GetComponent<TypewriterEffect>().SetSpeed(0.05f);
                _descriptionText.ExecuteEffects();
                DelayExecute(ShowMenu, 1f);
                IsClicked = true;
            }
        }
        public void ShowDescriptionText()
        {
            _descriptionText.GetComponent<TypewriterEffect>().SetSpeed(0.05f);
            _descriptionText.SetText("Please Press LeftClick");
            _descriptionText.ExecuteEffects();
        }
        public void ShowMenu()
        {
            IsUpdate = false;
            _onChangeMenuPanel?.Invoke();
        }
    }
}