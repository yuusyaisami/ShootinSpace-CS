using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.GameLib.Manager;
using OpenTK.Mathematics;
using SDL2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.GameLib.Scenes.Canvases.UI.Components
{
    /// <summary>
    /// アタッチするとクリック検知できる
    /// </summary>
    internal class UIClickable : UIComponent
    {
        private Action? _onReleasedClick;
        private Action? _onPressedClick;
        private Action? _onEnterMousePointer;
        private Action? _onExitMousePointer;
        private Action? _onOtherPressedClick;

        public bool IsHovered;
        private bool _isPressed;
        private bool _previousIsHovered;

        private InputAction _mouseClick;
        public void SetOnReleasedClick(Action action)
        {
            _onReleasedClick = action;
        }
        public void SetOnPressedClick(Action action)
        {
            _onPressedClick = action;
        }
        public void TriggerOnPressedClick()
        {
            if (_onPressedClick != null) _onPressedClick(); 
        }
        public void TriggerOnReleasedClick()
        {
            if (_onReleasedClick != null) _onReleasedClick();
        }
        public void TriggerOnOtherPressedClick()
        {
            if (_onOtherPressedClick != null) _onOtherPressedClick();
        }
        public void SetOnEnterMousePointer(Action action)
        {
            _onEnterMousePointer = action;
        }
        public void SetOnExitMousePointer(Action action)
        {
            _onExitMousePointer = action;
        }
        public void SetOnOtherPressedClick(Action action)
        {
            _onOtherPressedClick = action;
        }
        private bool IsPointInsideRotatedRect(Vector2 point, Vector2 rectPos, Vector2 rectSize, float angle)
        {
            Vector2 localPoint = point - rectPos;
            float cosA = (float)Math.Cos(-angle);
            float sinA = (float)Math.Sin(-angle);

            // マウス座標をボタンのローカル座標系に回転変換
            Vector2 rotatedPoint = new Vector2(
                localPoint.X * cosA - localPoint.Y * sinA,
                localPoint.X * sinA + localPoint.Y * cosA
            );

            // ローカル空間でAABBチェック
            return rotatedPoint.X > 0 && rotatedPoint.X < rectSize.X &&
                   rotatedPoint.Y > 0 && rotatedPoint.Y < rectSize.Y;
        }
        public override void Update()
        {
            if (!GetOwner().IsActive || !GetOwner().IsUpdate) return ;

            int x, y;
            SDL.SDL_GetMouseState(out x, out y);

            if (GetOwner().GetScene() != null)
            {
                Vector2 mousePosCanvas = GetOwner().GetScene().GetCanvas().ScreenToCanvas(new Vector2(x, y));
                RectTransform rect = GetOwner().GetRectTransform();

                IsHovered = IsPointInsideRotatedRect(mousePosCanvas, new Vector2(rect.GlobalPosition.X, rect.GlobalPosition.Y), rect.Size, GetOwner().GetRectTransform().GlobalRotation.Z);

                if (IsHovered)
                {
                    if (_previousIsHovered != IsHovered)
                    {
                        _previousIsHovered = IsHovered;
                        if (_onEnterMousePointer != null)
                            _onEnterMousePointer();
                    }
                }
                else
                {
                    if (_previousIsHovered != IsHovered)
                    {
                        _previousIsHovered = IsHovered;
                        if (_onExitMousePointer != null)
                            _onExitMousePointer();
                    }
                }
            }
        }
    }
}
