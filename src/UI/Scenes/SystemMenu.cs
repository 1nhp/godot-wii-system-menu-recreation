using Core.Autoloads;
using UI.Components;
using Godot;
using Helpers;

namespace UI.Scenes;

public partial class SystemMenu : Node
{
    [Export] private CustomButton _BoardButton { get; set; }
    [Export] private CustomButton _WiiMenuButton { get; set; }
    [Export] private CustomButton _WiiSettingsButton { get; set; }

    [Export] private ArrowButton _ScrollButtonRight { get; set; }
    [Export] private ArrowButton _ScrollButtonLeft { get; set; }

    [Export] private Control ChannelsContainer { get; set; }

    [Export] private CanvasLayer _board { get; set; }
    [Export] private CanvasLayer _channels { get; set; }

    [Export] private AnimationPlayer _animPlayer { get; set; }
    [Export] private AnimationPlayer _animPlayer2 { get; set; }

    [Export] public ChannelHandler _channelHandler;

    private Tween _channelsTween;

    public override void _Ready()
    {
        MusicManager.Instance.PlayMusic("WiiTheme");
        _BoardButton.Clicked += _onBoardButtonPressed;
        _WiiMenuButton.Clicked += _onWiiMenuButtonPressed;
        _WiiSettingsButton.Clicked += _onWiiSettingsButtonPressed;

        Globals.Instance.LoadResources();
        ChannelManager.Instance.LoadAndPlaceChannels();

        _ScrollButtonRight.Clicked += _onScrollButtonRightPressed;
        _ScrollButtonLeft.Clicked += _onScrollButtonLeftPressed;

        _ScrollButtonLeft.MouseEntered += () => _onScrollButtonEntered(_ScrollButtonLeft, false);
        _ScrollButtonLeft.MouseExited += () => _onScrollButtonExited();

        _ScrollButtonRight.MouseEntered += () => _onScrollButtonEntered(_ScrollButtonRight, true);
        _ScrollButtonRight.MouseExited += () => _onScrollButtonExited();


        var files = DirAccess.GetFilesAt("res://Data/Channels/sonic_unleashed");
        GD.Print(files);
    }

    private void _onScrollButtonRightPressed() { ScrollChannels(770, true); }
    private void _onScrollButtonLeftPressed() { ScrollChannels(-770, false); }

    private bool? _hoveringRight = null;
    private bool _isAutoScrolling = false;

    private async void _onScrollButtonEntered(ArrowButton node, bool right)
    {
        _hoveringRight = right;
        if (_isAutoScrolling) return;
        _isAutoScrolling = true;

        while (_hoveringRight.HasValue && ChannelHandler.Instance.IsDragging)
        {
            await ToSignal(GetTree().CreateTimer(0.8), SceneTreeTimer.SignalName.Timeout);

            if (_hoveringRight.HasValue && ChannelHandler.Instance.IsDragging)
            {
                bool isRight = _hoveringRight.Value;
                float offset = isRight ? 770f : -770f;
                ScrollChannels(offset, isRight);
                node.ArrowButtonScr.Call("pressed", node._animPlayer3);
            }
        }

        _isAutoScrolling = false;
    }

    private void _onScrollButtonExited()
    {
        _hoveringRight = null;
    }

    private void _onBoardButtonPressed()
    {
        _animPlayer.Play("SystemMenu/BoardOpen");
    }
    private void _onWiiMenuButtonPressed()
    {
        _animPlayer.PlayBackwards("SystemMenu/BoardOpen");
    }
    private async void _onWiiSettingsButtonPressed()
    {
        await SceneManager.Instance.ChangeFadeScene(0, "res://Scenes/Settings.tscn", 4);
    }

    public override void _Process(double delta)
    {
        if (Input.IsActionPressed("scroll_channels_right"))
        {
            ScrollChannels(770, true);
        }
        if (Input.IsActionPressed("scroll_channels_left"))
        {
            ScrollChannels(-770, false);
        }
    }

    private float _scrollOffset = 0f;
    private bool _scrollDebounce = false;
    private int _maxScrollAmount = 4;
    private int _scrolls;
    private bool _isLeftButtonVisible = false;
    private bool _isRightButtonVisible = true;

    private async void ScrollChannels(float offset, bool right)
    {
        if (_scrollDebounce || _channels.ProcessMode == ProcessModeEnum.Disabled)
            return;

        if (right && _scrolls >= _maxScrollAmount)
            return;
        if (!right && _scrolls <= 0)
            return;

        _scrollDebounce = true;
        _board.ProcessMode = ProcessModeEnum.Disabled;
        ChannelsContainer.MouseBehaviorRecursive = Control.MouseBehaviorRecursiveEnum.Disabled;
        _scrolls += right ? 1 : -1;

        _animPlayer.SpeedScale = 0.9f;

        if (right)
        {
            _animPlayer.PlayBackwards("SystemMenu/Scrolling");
        }
        else
        {
            _animPlayer.Play("SystemMenu/Scrolling");
        }

        SoundManager.Instance.PlaySound("ScrollChannels");

        _channelsTween?.Kill();
        _scrollOffset -= offset;
        _channelsTween = CreateTween();
        _channelsTween.SetTrans(Tween.TransitionType.Quad);
        _channelsTween.TweenProperty(ChannelsContainer, "position:x", _scrollOffset, 0.3f);

        await ToSignal(_channelsTween, Tween.SignalName.Finished);
        UpdateScrollButtons();

        _scrollDebounce = false;
        _board.ProcessMode = ProcessModeEnum.Always;
        ChannelsContainer.MouseBehaviorRecursive = Control.MouseBehaviorRecursiveEnum.Enabled;
        _animPlayer.SpeedScale = 1f;
    }

    private void UpdateScrollButtons()
    {
        if (_scrolls > 0 && !_isLeftButtonVisible)
        {
            _animPlayer2.Play("SystemMenu/ShowScrollButtonLeft");
            _isLeftButtonVisible = true;
        }
        else if (_scrolls == 0 && _isLeftButtonVisible)
        {
            _animPlayer2.PlayBackwards("SystemMenu/ShowScrollButtonLeft");
            _isLeftButtonVisible = false;
        }

        if (_scrolls < _maxScrollAmount && !_isRightButtonVisible)
        {
            _animPlayer2.Play("SystemMenu/ShowScrollButtonRight");
            _isRightButtonVisible = true;
        }
        else if (_scrolls >= _maxScrollAmount && _isRightButtonVisible)
        {
            _animPlayer2.PlayBackwards("SystemMenu/ShowScrollButtonRight");
            _isRightButtonVisible = false;
        }
    }
}
