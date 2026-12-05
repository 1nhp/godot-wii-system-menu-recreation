using Godot;
using Helpers;
using System.Collections.Generic;
using UI.Components;
using Utils;

public partial class ChannelSelectorUI : Node
{
    [Export] ChannelSelectorLogic ChannelSelectorLogic;
    [Export] VBoxContainer ChannelsContainer;

    [Export] private AnimationPlayer _animPlayer { get; set; }
    [Export] private CustomButton _closeButton { get; set; }

    [Export] public string AnimationName { get; set; } = "AnimOpen";
    [Export] public string CloseAnimationName { get; set; } = "AnimOpen";
    [Export] private TextureRect _window { get; set; }

    public bool Closing;

    public override void _Ready()
    {
        _animPlayer.Play(AnimationName);
        _animPlayer.AnimationFinished += _onAnimationFinished;
        _closeButton.Pressed += _onCloseButtonPressed;
        CreateChannels();
    }

    private async void _onCloseButtonPressed()
    {
        CloseMenu();
    }

    public override void _ExitTree()
    {
        _animPlayer.AnimationFinished -= _onAnimationFinished;
        _closeButton.Pressed -= _onCloseButtonPressed;
    }

    private void _onAnimationFinished(StringName animName)
    {
        if (!Closing)
        {
            _window.SetMouseBehaviorRecursive(Control.MouseBehaviorRecursiveEnum.Enabled);
        }
        else
        {
            QueueFree();
        }
    }

    public async void CloseMenu()
    {
        _window.SetMouseBehaviorRecursive(Control.MouseBehaviorRecursiveEnum.Disabled);
        await ToSignal(GetTree().CreateTimer(0.2), SceneTreeTimer.SignalName.Timeout);
        Closing = true;
        _animPlayer.PlayBackwards(CloseAnimationName);
        await ToSignal(GetTree().CreateTimer(0.5), SceneTreeTimer.SignalName.Timeout);
    }

    public void CreateChannels()
    {
        foreach (var (key, value) in ChannelSelectorLogic.Channels)
        {
            var ChannelSelectorModal = ObjectHelper.Create<Control>("ChannelSelectorModal", new Vector2(0, 0), ChannelsContainer.GetPath());
            var label = ChannelSelectorModal.GetNode<Panel>("Panel").GetNode<Label>("Name");
            var label2 = ChannelSelectorModal.GetNode<Panel>("Panel").GetNode<Label>("Author");
            var label3 = ChannelSelectorModal.GetNode<Panel>("Panel").GetNode<Label>("Version");
            var placeButton = ChannelSelectorModal.GetNode<Panel>("Panel").GetNode<CustomButton>("PlaceButton");
            placeButton.SetMeta("channel_path", value.Path);
            placeButton.Pressed += () => _placeButtonPressed(placeButton);

            label.Text = key;
            label2.Text = value.Author;
            label3.Text = value.Version.ToString();
        }
    }

    private void _placeButtonPressed(CustomButton button)
    {
        CloseMenu();
        button.Pressed -= () => _placeButtonPressed(button);
    }
}
