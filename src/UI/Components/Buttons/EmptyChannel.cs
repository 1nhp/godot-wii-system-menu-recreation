using Helpers;
using Godot;
using Core.Autoloads;
using UI.Managers;
using VFX;
using UI.Scenes;

namespace UI.Components;

public partial class EmptyChannel : PopupButtonHandler
{
    [Export] private string ClickSound;
    [Export] private VisibleOnScreenNotifier2D _visibleOnScreenNotifier;
    [Export] public bool ShowChannelHover = false;
    public ChannelHover ChannelHover;

    public override void _Ready()
    {
        Pressed += OnPressed;
        MouseEntered += OnMouseEntered;
        MouseExited += OnMouseChannelExited;

        base._Ready();
        _visibleOnScreenNotifier.ScreenEntered += _onScreenEntered;
        _visibleOnScreenNotifier.ScreenExited += _onScreenExited;
    }

    public override void _ExitTree()
    {
        _visibleOnScreenNotifier.ScreenEntered -= _onScreenEntered;
        _visibleOnScreenNotifier.ScreenExited -= _onScreenExited;
    }

    private void _onScreenEntered() { ProcessMode = ProcessModeEnum.Always; ; }
    private void _onScreenExited() { ProcessMode = ProcessModeEnum.Disabled; }

    private void OnPressed()
    {
        SoundManager.Instance.PlaySound(ClickSound);
        var channelselector = ObjectHelper.Create<CanvasLayer>("ChannelSelector", new Vector2(0, 0), "/root/SystemMenu/");
        var channelselectorUI = channelselector.GetNode<ChannelSelectorUI>("ChannelSelectorUI");
        channelselectorUI.ButtonPosition = Position;
    }

    private void OnMouseEntered()
    {
        if (!ShowChannelHover) return;

        SoundManager.Instance.PlaySound("ButtonHover");

        if (GodotObject.IsInstanceValid(ChannelHover))
        {
            ChannelHover.AnimPlayer.Play("ChannelHover/Show");
            return;
        }

        ChannelHover = ObjectHelper.Create<ChannelHover>(
            "ChannelHover",
            GlobalPosition,
            GetPath()
        );
    }

    private void OnMouseChannelExited()
    {
        if (!IsInstanceValid(ChannelHover))
            return;

        ChannelHover.AnimPlayer.Play("ChannelHover/Hide");
        base.OnMouseExited();
    }
}
