using Godot;
namespace Core.Autoloads;

using Godot.Collections;
using Utils;
using Helpers;
using Core.Autoloads;

public partial class SettingsManager : Node
{
    public static SettingsManager Instance { get; private set; }
    public Array<string> TexturePacksList { get; private set; } = new();

    public override void _Ready()
    {
        Instance = this;
        LoadAndApplySettings();
    }

    public void LoadSettings() { Globals.Savedata = SavingSystem.Load(); }
    public void SaveSettings() { SavingSystem.Save(Globals.Savedata); }

    public void LoadAndApplySettings()
    {
        Globals.Savedata = SavingSystem.Load();

        Engine.MaxFps = Globals.Savedata.FPS;
        FPSCounter.Instance.Toggle(Globals.Savedata.ShowFramerate);
        IsVsyncEnabled = Globals.Savedata.Vsync;
        IsFullscreenEnabled = Globals.Savedata.Fullscreen;

        ApplyTexturePack(Globals.Savedata.CurrentTexturePack);
    }

    public void FetchTexturePacks()
    {
        TexturePacksList.Clear();
        const string path = "user://texture_packs/";

        using var dir = DirAccess.Open(path);

        if (dir == null)
        {
            GD.PushWarning($"Could not open texture packs directory: {path}");
            return;
        }

        dir.ListDirBegin();

        string fileName;
        while ((fileName = dir.GetNext()) != "")
        {
            if (dir.CurrentIsDir())
                continue;
            TexturePacksList.Add(fileName);
        }

        dir.ListDirEnd();
    }

    public bool ApplyTexturePack(string fileName)
    {
        var success = SafePckLoader.LoadZip($"user://texture_packs/{fileName}");

        if (!success)
        {
            // TODO: Move the notification code somewhere else perhaps an
            // SignalBus
            var notification = ObjectHelper.Create<Notification>("Notification", Vector2.Zero, GetTree().CurrentScene.GetPath());
            notification.Message = Tr("notification_message_malicious_pack");
            notification.OneButton = true;
            notification.UpdateUI();
        }

        return success;
    }

    public bool IsVsyncEnabled
    {
        get => DisplayServer.WindowGetVsyncMode() != DisplayServer.VSyncMode.Disabled;
        set => DisplayServer.WindowSetVsyncMode(value ? DisplayServer.VSyncMode.Enabled : DisplayServer.VSyncMode.Disabled);
    }

    public bool IsFullscreenEnabled
    {
        get => DisplayServer.WindowGetMode() != DisplayServer.WindowMode.Windowed;
        set => DisplayServer.WindowSetMode(value ? DisplayServer.WindowMode.Fullscreen : DisplayServer.WindowMode.Windowed);
    }
}
