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

    [Export] public Vector2 ButtonPosition = new Vector2(0, 0);

    public bool Closing;

    public override void _Ready()
    {
        _animPlayer.AnimationFinished += _onAnimationFinished;
        _closeButton.Pressed += _onCloseButtonPressed;
        _animPlayer.Play(AnimationName);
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
            GetParent().QueueFree();
        }
    }

    public async void CloseMenu()
    {
        Closing = true;
        _window.SetMouseBehaviorRecursive(Control.MouseBehaviorRecursiveEnum.Disabled);
        await ToSignal(GetTree().CreateTimer(0.2), SceneTreeTimer.SignalName.Timeout);
        _animPlayer.PlayBackwards(CloseAnimationName);
        await ToSignal(GetTree().CreateTimer(0.5), SceneTreeTimer.SignalName.Timeout);
    }

    public void CreateChannels()
    {
        foreach (var (name, value) in ChannelSelectorLogic.Channels)
        {
            var ChannelSelectorModal = ObjectHelper.Create<Control>("ChannelSelectorModal", new Vector2(0, 0), ChannelsContainer.GetPath());
            var label = ChannelSelectorModal.GetNode<Panel>("Panel").GetNode<Label>("Name");
            var label2 = ChannelSelectorModal.GetNode<Panel>("Panel").GetNode<Label>("Author");
            var label3 = ChannelSelectorModal.GetNode<Panel>("Panel").GetNode<Label>("Version");
            var placeButton = ChannelSelectorModal.GetNode<Panel>("Panel").GetNode<CustomButton>("PlaceButton");
            placeButton.SetMeta("channel_path", value.Path);
            placeButton.Pressed += () => _placeButtonPressed(name, value.Author, value.Version, value.Path, value.id);

            label.Text = name;
            label2.Text = value.Author;
            label3.Text = value.Version.ToString();
        }
    }

    private void _placeButtonPressed(string name, string author, float version, string path, string id)
    {
        var error = ChannelSelectorLogic.PlaceButtonPressed(name, author, version, path, ButtonPosition, id);
        if (error == true)
        {
            CloseMenu();
        }
    }
}
