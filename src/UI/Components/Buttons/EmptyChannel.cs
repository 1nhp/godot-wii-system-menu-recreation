using Helpers;
using Godot;
using Core.Autoloads;
using UI.Managers;

namespace UI.Components;

public partial class EmptyChannel : PopupButtonHandler
{
    [Export] private string ClickSound;

    public override void _Ready()
    {
        Pressed += OnPressed;
        base._Ready();
    }


    private void OnPressed()
    {
        SoundManager.Instance.PlaySound(ClickSound);
        var channelselector = ObjectHelper.Create<CanvasLayer>("ChannelSelector", new Vector2(0, 0), "/root/SystemMenu/");
        var channelselectorUI = channelselector.GetNode<ChannelSelectorUI>("ChannelSelectorUI");
        channelselectorUI.ButtonPosition = Position;
    }
}
