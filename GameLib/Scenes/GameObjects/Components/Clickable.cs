using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.Canvases.UI.Components;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;

using OpenTK.Mathematics;
public class Clickable : Component
{
    private Action _onPressedClick;
    private Action _onEnterMousePointer;
    private Action _onExitMousePointer;
    private Action _onReleasedClick;

    private bool _isHovered;
    private bool _isPressed;

    private bool _previousIsHovered;
    private InputAction _clickAction = InputManager.Instance.GetAction("Select");
    public void SetOnReleasedClick(Action action)
    {
        _onReleasedClick = action;
    }
    public void SetOnPressedClick(Action action)
    {
        _onPressedClick = action;
    }
    public void SetOnEnterMousePointer(Action action)
    {
        _onEnterMousePointer = action;
    }
    public void SetOnExitMousePointer(Action action)
    {
        _onExitMousePointer = action;
    }
    public bool GetIsHovered()
    {
        return _isHovered;
    }
    public bool IsOnMousePointer(Vector3 origin, Vector3 direction, float maxDistance)
    {
        Collider collider = GetOwner().GetComponent<Collider>();
        if (collider == null) return false;

        return collider.Raycast(origin, direction, maxDistance);
    }
    public void OnSetRay(Vector3 origin, Vector3 direction)
    {
        if(IsOnMousePointer(origin, direction, 5000))
        {
            _isHovered = true;
            if(_previousIsHovered != _isHovered)
            {
                _previousIsHovered = _isHovered;
                if(_onEnterMousePointer != null)
                    _onEnterMousePointer();
            }
        }
        else
        {
            _isHovered = false;
            if(_previousIsHovered != _isHovered)
            {
                _previousIsHovered = _isHovered;
                if (_onExitMousePointer != null)
                    _onExitMousePointer();
            }
        }

        if (_onReleasedClick != null && _isHovered && _clickAction.IsReleased)
        {
            _onReleasedClick();
        }
        if (_onPressedClick != null && _isHovered && _clickAction.IsPressed)
        {
            _onPressedClick();
        }
    }

}