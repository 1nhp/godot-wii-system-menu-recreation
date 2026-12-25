using Godot;
using UI.Managers;

namespace UI.Components;

public partial class PopupButtonHandler : Button
{
    [Export] private Vector2 _popupOffset;
    private double _hoverTime = 0;
    [Export] public float PopupDelay = 0.2f;
    [Export] public string PopupText = "TEST";
    [Export] public bool ShowPopup;
    public Vector2 buttonCenter;

    public PopupBoxManager PopupBoxManager;

    public override void _Ready()
    {
        PopupBoxManager = new PopupBoxManager();
        AddChild(PopupBoxManager);
        MouseExited += OnMouseExited;
        Pressed += OnPressed;
    }

    public override void _Process(double delta)
    {
        if (IsHovered() && ShowPopup)
        {
            if (_hoverTime < PopupDelay)
            {
                _hoverTime += 1 * delta;
            }
            else
            {
                buttonCenter = GlobalPosition + _popupOffset + (Size / 2.0f);
                if (buttonCenter == null) return;
                PopupBoxManager.Create(buttonCenter, Tr(PopupText));
            }
        }
    }

    public void OnMouseExited()
    {
        if (!ShowPopup) return;
        buttonCenter = GlobalPosition + _popupOffset + (Size / 2.0f);
        PopupBoxManager.Remove(buttonCenter);
        _hoverTime = 0;
    }

    public void OnPressed()
    {
        if (!ShowPopup) return;
        buttonCenter = GlobalPosition + _popupOffset + (Size / 2.0f);
        PopupBoxManager.Remove(buttonCenter);
        _hoverTime = 0;
    }

    public override void _ExitTree()
    {
        PopupBoxManager.QueueFree();
        PopupBoxManager = null;
        MouseExited -= OnMouseExited;
    }
}
