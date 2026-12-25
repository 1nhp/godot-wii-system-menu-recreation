using Core.Autoloads;
using UI.Components;
using VFX;
using Godot;
using Helpers;
using System;

namespace UI.Scenes;

public partial class SystemMenu : Control
{
	public static SystemMenu Instance { get; private set; }

	[Export] private CustomButton _BoardButton { get; set; }
	[Export] private CustomButton _WiiMenuButton { get; set; }
	[Export] private CustomButton _WiiSettingsButton { get; set; }

	[Export] private ArrowButton _ScrollButtonRight { get; set; }
	[Export] private ArrowButton _ScrollButtonLeft { get; set; }

	[Export] public Control ChannelsContainer { get; set; }
	[Export] public Control ChannelsGrid { get; set; }
	[Export] public Control EmptyChannelsGrid { get; set; }

	[Export] private CanvasLayer _board { get; set; }
	[Export] private CanvasLayer _channels { get; set; }
	[Export] private CanvasLayer _main { get; set; }
	[Export] private CanvasLayer _bottomalyout { get; set; }

	[Export] private AnimationPlayer _animPlayer { get; set; }
	[Export] private AnimationPlayer _animPlayer2 { get; set; }
	[Export] private AnimationPlayer _animPlayer3 { get; set; }

	[Export] public ChannelHandler _channelHandler;

	public int month = 12;
	public int birthday = 23;

	private Tween _channelsTween;

	public override void _Ready()
	{
		_channels.Visible = false;
		_board.Visible = false;
		_main.Visible = false;
		_bottomalyout.Visible = false;

		Instance = this;

		_BoardButton.Clicked += _onBoardButtonPressed;
		_WiiMenuButton.Clicked += _onWiiMenuButtonPressed;
		_WiiSettingsButton.Clicked += _onWiiSettingsButtonPressed;

		Globals.Instance.LoadResources();

		_ScrollButtonRight.Clicked += _onScrollButtonRightPressed;
		_ScrollButtonLeft.Clicked += _onScrollButtonLeftPressed;

		_ScrollButtonLeft.MouseEntered += () => _onScrollButtonEntered(_ScrollButtonLeft, false);
		_ScrollButtonLeft.MouseExited += () => _onScrollButtonExited();

		_ScrollButtonRight.MouseEntered += () => _onScrollButtonEntered(_ScrollButtonRight, true);
		_ScrollButtonRight.MouseExited += () => _onScrollButtonExited();

		ToggleMenu(false);
	}

	public void StartMenu()
	{
		ProcessMode = ProcessModeEnum.Always;
		_channels.Visible = true;
		_board.Visible = true;
		_main.Visible = true;
		_bottomalyout.Visible = true;
		MusicManager.Instance.PlayMusic("WiiTheme");
		ChannelManager.Instance.LoadAndPlaceChannels();
		CheckForBirthday();
		var files = DirAccess.GetFilesAt("res://Data/Channels/sonic_unleashed");
		GD.Print(files);
	}

	public void ToggleMenu(bool visible){
		_channels.Visible = visible;
		_board.Visible = visible;
		_main.Visible = visible;
		_bottomalyout.Visible = visible;

		if(!visible){
			ProcessMode = ProcessModeEnum.Disabled;

		} else{
			ProcessMode = ProcessModeEnum.Always;
		}

	}

	// Time flies huh... its 8 hours left before i turn 17..
	// IMPLETMENTED: BIRTHDAY COMPLIMENT WITH VFX (HARDCODED FOR NOW BUT MANN)

	public async void CheckForBirthday()
	{
		DateTime today = DateTime.Now;

		if (today.Month == 12 && today.Day == 23 && !Globals.Savedata.BirthdayWished)
		{
			MusicManager.Instance.ChangeMusicVolume("WiiTheme", 0);
			MusicManager.Instance.PlayMusic("Birthday");

			ObjectHelper.Create<CanvasLayer>("BirthdayAge", Vector2.Zero, GetPath());
			ObjectHelper.Create<Particle>("BirthdayConfetti", Vector2.Zero, GetPath());

			Globals.Savedata.BirthdayWished = true;
			SavingSystem.Save(Globals.Savedata);

			await ToSignal(GetTree().CreateTimer(7), SceneTreeTimer.SignalName.Timeout);
			var notification = ObjectHelper.Create<Notification>("Notification", Vector2.Zero, "/root/");
			notification.Message = Tr("notification_developer_birthday");
			notification.OneButton = true;
			notification._ConfirmButtonText = Tr("notification_birthday_button");
			notification.UpdateUI();

			notification.ConfirmButton.Pressed += () =>
			{
				ObjectHelper.Create<Particle>(
					"Confetti",
					notification.ConfirmButton.GlobalPosition + (notification.ConfirmButton.Size / 2f),
					GetPath()
				);
			};

			MusicManager.Instance.OnMusicFinished += (id) =>
			{
				if (id != "Birthday") return;
				MusicManager.Instance.ChangeMusicVolume("WiiTheme", 1, true);
			};
		}
		else
		{
			Globals.Savedata.BirthdayWished = false;
			SavingSystem.Save(Globals.Savedata);
		}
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
		await FadeTransition.Instance.Fade(4f);
		ToggleMenu(false);
		SceneManager.Instance.ChangeScene("res://Scenes/Settings.tscn");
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
		ChannelsGrid.MouseBehaviorRecursive = Control.MouseBehaviorRecursiveEnum.Disabled;
		EmptyChannelsGrid.MouseBehaviorRecursive = Control.MouseBehaviorRecursiveEnum.Disabled;
		_scrolls += right ? 1 : -1;


		if (right)
		{
			_animPlayer.PlayBackwards("SystemMenu/Scrolling");
			_animPlayer3.Play("SystemMenu/BottomLayoutScrollingRight");
		}
		else
		{
			_animPlayer.Play("SystemMenu/Scrolling");
			_animPlayer3.Play("SystemMenu/BottomLayoutScrollingLeft");
		}

		SoundManager.Instance.PlaySound("ScrollChannels");

		_channelsTween?.Kill();
		_scrollOffset -= offset;
		_channelsTween = CreateTween();
		_channelsTween.SetTrans(Tween.TransitionType.Quad);
		_channelsTween.TweenProperty(ChannelsContainer, "position:x", _scrollOffset, 0.3f);

		await ToSignal(_channelsTween, Tween.SignalName.Finished);
		await ToSignal(GetTree().CreateTimer(0.02), SceneTreeTimer.SignalName.Timeout);

		UpdateScrollButtons();

		_scrollDebounce = false;
		_board.ProcessMode = ProcessModeEnum.Always;
		ChannelsGrid.MouseBehaviorRecursive = Control.MouseBehaviorRecursiveEnum.Enabled;
		EmptyChannelsGrid.MouseBehaviorRecursive = Control.MouseBehaviorRecursiveEnum.Enabled;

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
