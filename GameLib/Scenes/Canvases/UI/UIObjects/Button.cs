using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.Canvases.UI.Components;
using OpenTK.Mathematics;
using SDL2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects
{
    internal class Button : UIObject
    {
        private Image _background;
        private Text _label;
        private UIClickable _clickable;
        public bool _isHovered;
        private bool _isPressed;
        private Vector2 _labelPivot=new Vector2(0.5f, 0.5f);

        private bool _previousIsHovered;

        private InputAction _mouseClick;

        public override void SetScene(Scene scene)
        {
            base.SetScene(scene);
        }

        public override void Load()
        {
            base.Load();
            _background = AddChild<Image>(Name + "Background");
            _label = AddChild<Text>(Name + "Text");
            _clickable = AddComponent<UIClickable>();
            _mouseClick = InputManager.Instance.GetAction("Select");
        }

        public override void Update()
        {
            base.Update();
            if (!IsActive) return;
            if(!IsUpdate) return;

            UpdateTextAnchor();
        }
        public void UpdateTextAnchor()
        {
            float cosA = (float)Math.Cos(GetRectTransform().GlobalRotation.Z);
            float sinA = (float)Math.Sin(GetRectTransform().GlobalRotation.Z);

            float back_width = (_background.GetSize().X * _labelPivot.X);
            float back_height = (_background.GetSize().Y * _labelPivot.Y);

            float text_width = (_label.GetSize().X * _labelPivot.X);
            float text_height = (_label.GetSize().Y * _labelPivot.Y);

            Vector2 localOffset = new Vector2(
                back_width - text_width,
                back_height - (text_height * 1.5f)
            );

            // 回転を適用
            Vector2 rotatedOffset = new Vector2(
                localOffset.X * cosA - localOffset.Y * sinA,
                localOffset.X * sinA + localOffset.Y * cosA
            );

            _label.GetRectTransform().LocalPosition = new Vector3(
                rotatedOffset.X,
                rotatedOffset.Y,
                _label.GetRectTransform().LocalPosition.Z
            );
        }
        public void SetRotation(float angle)
        {
            GetRectTransform().LocalRotation = new Vector3(0f, 0f, angle);
        }
        public Image GetBackGround()
        {
            return _background;
        }
        public Text GetLabel()
        {
            return _label;
        }
        public void SetLabelPivot(Vector2 pivot)
        {
            _labelPivot = pivot;
        }
        public void SetLabelText(string text)
        {
            _label.SetText(text);
        }
        public void SetBackGroundTexture(string imagePath)
        {
            _background.SetTexture(imagePath);
        }
        public virtual void SetSize(Vector2 size)
        {
            _background.SetSize(size, false);
            GetRectTransform().Size = size;
        }
        public Vector2 GetSize()
        {
            return _background.GetSize();
        }
        public bool GetIsHovered()
        {
            return _isHovered;
        }
        public override void SetLayer(int layer)
        {
            base.SetLayer(layer);
            _background.SetLayer(layer);
            _label.SetLayer(layer);
        }
        public override void SetColor(Color4 color)
        {
            base.SetColor(color);
        }
        public override Color4 GetColor()
        {
            return _background.GetColor();
        }
    }
}
