using Godot;
using System;
using System.Collections.Generic;
using Core.Autoloads;
using UI.Components;
using UI.Components.Controllers;
using Helpers;
using VFX;

public partial class SystemSetup04 : SystemMenuController
{
    [Export] private HoverTextController HoverController { get; set; }

    [Export] public Label HoverText { get; set; }

    [Export] public CustomCheckButton VsyncCheckButton { get; set; }
    [Export] public CustomCheckButton FullScreenCheckButton { get; set; }
    [Export] public CustomCheckButton ShowFrameRateCheckButton { get; set; }
    [Export] public CustomOptionButton TexturePackDropdown { get; set; }
    [Export] public CustomOptionButton ScreenResolutionDropdown { get; set; }
    [Export] public CustomOptionButton FramerateDropdown { get; set; }

    [Export] public Control OptionsContainer { get; set; }


    private readonly Dictionary<Control, (Action entered, Action exited)> _hoverHandlers = new();

    private static readonly Vector2I[] ScreenResolutions =
    {
        new Vector2I(800, 600),
        new Vector2I(1024, 600),
        new Vector2I(1280, 1024),
        new Vector2I(1280, 720),
        new Vector2I(1366, 768),
        new Vector2I(1440, 900),
        new Vector2I(1600, 900),
        new Vector2I(1920, 1080),
        new Vector2I(2560, 1440),
        new Vector2I(3840, 2160),
    };

    private static readonly string[] SpriteResolutions =
    {
        "",
        "_720",
        "_1080",
        "_4K"
    };

    private static readonly int[] Framerates =
    {
        30,
        60,
        90,
        120,
        144,
        240,
    };

    public override void _Ready()
    {
        base._Ready();

        SettingsManager.Instance.FetchTexturePacks();

        int selectedIndex = 0;
        string currentPack =
            Globals.Savedata.CurrentTexturePack;

        for (int i = 0; i < SettingsManager.Instance.TexturePacksList.Count; i++)
        {
            string texturePack = SettingsManager.Instance.TexturePacksList[i];
            TexturePackDropdown.AddItem(texturePack);
            if (texturePack == currentPack)
                selectedIndex = i;
        }

        if (SettingsManager.Instance.TexturePacksList.Count > 0)
            TexturePackDropdown.Select(selectedIndex);


        VsyncCheckButton.Toggled += _onVsyncCheckButtonToggled;
        FullScreenCheckButton.Toggled += _onFullScreenCheckButtonToggled;
        ShowFrameRateCheckButton.Toggled += _onFrameRateCheckButtonToggled;

        HoverController.Register(
            VsyncCheckButton,
            Tr("SystemSetup04_hovertext_vsync")
        );

        HoverController.Register(
            FullScreenCheckButton,
            Tr("SystemSetup04_hovertext_fullscreen")
        );

        HoverController.Register(
            ShowFrameRateCheckButton,
            Tr("SystemSetup04_hovertext_show_framerate")
        );

        HoverController.Register(
            FramerateDropdown,
            Tr("SystemSetup04_hovertext_framerate")
        );

        HoverController.Register(
            TexturePackDropdown,
            Tr("SystemSetup04_hovertext_texture_pack")
        );

        TexturePackDropdown.ItemSelected += _onTexturePackDropdownItemSelected;

        //ScreenResolutionDropdown.ItemSelected += _onScreenResolutionDropdownItemSelected;
        FramerateDropdown.ItemSelected += _onFramerateDropdownItemSelected;
    }

    // Unused screen resolution option
    //public bool ScreenResolutionWasSet = false;
    //private void _onScreenResolutionDropdownItemSelected(long id)
    //{
    //	var notification =
    //		ObjectHelper.Create<Notification>("Notification", Vector2.Zero, GetTree().CurrentScene.GetPath());
    //	notification.Message = "Are you sure you want to change the screen resolution?\n\n" +
    //						   "doing this might result in a `No Signal` screen on some monitors continue? ";
    //	notification._ConfirmButtonText = "Set resolution";
    //
    //		int selectedId = (int)id;
    //		SignalBus.NotificationFinishedEventHandler onFinished = null;
    //		onFinished = async response =>
    //		{
    //			if (!response) return;
    //			ApplyScreenResolution(selectedId);
    //		};
    //		SignalBus.Instance.NotificationFinished += onFinished;
    //
    //		notification.UpdateUI();
    //	}

    //private async void ApplyScreenResolution(int id)
    //{
    //	DisplayServer.WindowSetSize(ScreenResolutions[id]);
    //	GetWindow().Size = ScreenResolutions[id];
    //}

    private async void _onTexturePackDropdownItemSelected(long id)
    {
        var settings = SettingsManager.Instance;

        Globals.Savedata.CurrentTexturePack =
            settings.TexturePacksList[(int)id];

        var notification = ObjectHelper.Create<Notification>("Notification", Vector2.Zero, GetTree().CurrentScene.GetPath());
        notification.Message = Tr("notification_message_texture_pack_changed");
        notification._ConfirmButtonText = Tr("notification_restart_button");
        notification.UpdateUI();

        SignalBus.NotificationFinishedEventHandler onFinished = null;
        onFinished = async response =>
        {
            if (!response) return;
            await FadeTransition.Instance.FadeOut(2);
            await ToSignal(GetTree().CreateTimer(1), SceneTreeTimer.SignalName.Timeout);
            RebootProgram.Reboot();
        };

        SignalBus.Instance.NotificationFinished += onFinished;
        settings.SaveSettings();
    }

    private void _onFramerateDropdownItemSelected(long id)
    {
        Globals.Savedata.FPS = Framerates[id];
        Globals.Savedata.FrameRateSelected = (int)id;
        SettingsManager.Instance.SaveSettings();
        SettingsManager.Instance.LoadAndApplySettings();
    }

    public override void _ExitTree()
    {
        VsyncCheckButton.Toggled -= _onVsyncCheckButtonToggled;
        FullScreenCheckButton.Toggled -= _onFullScreenCheckButtonToggled;
        ShowFrameRateCheckButton.Toggled -= _onFrameRateCheckButtonToggled;

        TexturePackDropdown.ItemSelected -= _onTexturePackDropdownItemSelected;
        //ScreenResolutionDropdown.ItemSelected -= _onScreenResolutionDropdownItemSelected;
        FramerateDropdown.ItemSelected -= _onFramerateDropdownItemSelected;
    }

    private void _onVsyncCheckButtonToggled(bool toggled)
    {
        Globals.Savedata.Vsync = toggled;
        SettingsManager.Instance.SaveSettings();
        SettingsManager.Instance.LoadAndApplySettings();
    }

    private void _onFullScreenCheckButtonToggled(bool toggled)
    {
        Globals.Savedata.Fullscreen = toggled;
        SettingsManager.Instance.SaveSettings();
        SettingsManager.Instance.LoadAndApplySettings();
    }

    private void _onFrameRateCheckButtonToggled(bool toggled)
    {
        Globals.Savedata.ShowFramerate = toggled;
        SettingsManager.Instance.SaveSettings();
        SettingsManager.Instance.LoadAndApplySettings();
    }
}
