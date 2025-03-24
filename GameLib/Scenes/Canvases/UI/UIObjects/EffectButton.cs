using GameLib_CS.GameLib.Scenes._Renderer;
using GameLib_CS.GameLib.Scenes.Canvases.UI.Components;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects
{
    internal class EffectButton : Panel
    {
        private Image _backGround;
        private RichText _label;
        public Vector3 LabelOffset = Vector3.Zero;
        private UIClickable _uiClickable;
        public int OnEnterFrame = -1;
        public int OnExitFrame = -1;
        public int OnPressedClickFrame = -1;

        public Color4 OnEnterColor = Color4.LightGray;
        public Color4 OnExitColor = Color4.White;
        public Color4 OnPressedClickColor = Color4.White;

        public (EffectType effectType, int intensity) OnEnterEffect = new(EffectType.None, 1);
        public (EffectType effectType, int intensity) OnExitEffect = new(EffectType.None, 1);
        public (EffectType effectType, int intensity) OnPressedEffect = new(EffectType.None, 1);

        private Action _onReleasedAction;
        public Vector2 GetSize() => _backGround.GetSize();

        public override void Load()
        {
            base.Load();
            SetColor(new Color4(1.0f, 1.0f, 1.0f, 1.0f));
            _uiClickable = AddComponent<UIClickable>();
            _backGround = AddChild<Image>("backGround");
            _backGround.SetTexture("images/Btn2.png");

            _label = AddChild<RichText>("label");
            _label.SetSize(new Vector2(1920, 1080));
            _label.GetRectTransform().Anchor = Anchor.Center;

            _uiClickable.SetOnEnterMousePointer(OnEnterMouse);
            _uiClickable.SetOnExitMousePointer(OnExitMouse);
            _uiClickable.SetOnPressedClick(OnPressedClick);
            _uiClickable.SetOnReleasedClick(OnReleasedClick);
        }
        public RichText GetRichText() => _label;
        public void SetLabelText(string text)
        {
            _label.SetText(text);
            _label.GetRectTransform().LocalPosition = new Vector3((_backGround.GetSize().X / 2) + LabelOffset.X, (_backGround.GetSize().Y / 2) + LabelOffset.Y, 0f);
        }
        public void SetLabelFontSize(int fontSize)
        {
            _label.SetFontSize(fontSize);
        }
        public void SetOffSet(Vector3 offset)
        {
            LabelOffset = offset;
            _label.GetRectTransform().LocalPosition = new Vector3((_backGround.GetSize().X / 2) + LabelOffset.X, (_backGround.GetSize().Y / 2) + LabelOffset.Y, 0f);
        }
        public void SetTexture(string path)
        {
            _backGround.SetTexture(path);
        }
        public void SetSize(Vector2 size)
        {
            _backGround.SetSize(size);
            SetRectSize(size);
            _label.GetRectTransform().LocalPosition = new Vector3((_backGround.GetSize().X / 2) + LabelOffset.X, (_backGround.GetSize().Y / 2) + LabelOffset.Y, 0f);
        }
        public virtual void SetAnimation(int r, int c, int standbyFrame)
        {
            _backGround.AddComponent<ImageAnimation>();
            _backGround.GetComponent<ImageAnimation>().SetMatrix(r, c);
            _backGround.GetComponent<ImageAnimation>().SetFrameUV(standbyFrame);
        }
        public virtual void OnEnterMouse()
        {
            SetFrame(OnEnterFrame);
            SetColor(OnEnterColor);
            SetEffect(OnEnterEffect.effectType, OnEnterEffect.intensity);
        }
        public virtual void OnExitMouse()
        {
            SetFrame(OnExitFrame);
            SetColor(OnExitColor);
            SetEffect(OnExitEffect.effectType, OnExitEffect.intensity);
        }
        public virtual void OnPressedClick()
        {
            SetFrame(OnPressedClickFrame);
            SetColor(OnPressedClickColor);
            SetEffect(OnPressedEffect.effectType, OnPressedEffect.intensity);
        }
        public virtual void OnReleasedClick()
        {
            if (_uiClickable.IsHovered)
            {
                SetFrame(OnEnterFrame);
                SetColor(OnEnterColor);
                SetEffect(OnEnterEffect.effectType, OnEnterEffect.intensity);
                _onReleasedAction?.Invoke();
            }

            else
            {
                SetFrame(OnExitFrame);
                SetColor(OnExitColor);
                SetEffect(OnEnterEffect.effectType, OnEnterEffect.intensity);
            }

        }
        public void SetOnReleasedClick(Action click)
        {
            _onReleasedAction = click;
        }

        private void SetFrame(int frame)
        {
            if (frame == -1 || _backGround.GetComponent<ImageAnimation>() == null) return;
            _backGround.GetComponent<ImageAnimation>().SetFrameUV(frame);
        }
        public override void SetColor(Color4 color)
        {
            base.SetColor(color);
            if(_backGround != null)
            _backGround.SetColor(color);
        }
        public void SetAllOnColor(Color4 color)
        {
            SetColor(color);
            OnEnterColor = color;
            OnExitColor = color;
            OnPressedClickColor = color;
        }
        public void SetEffect(EffectType effect, int intensity)
        {
            _backGround.SetEffect(effect, intensity);
        }
        public RichText GetLabel() => _label;
        public override void SetActive(bool enable)
        {
            base.SetActive(enable);

        }
    }
}
