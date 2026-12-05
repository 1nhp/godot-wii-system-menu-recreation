using Godot;
namespace Core.Autoloads;

using Godot.Collections;
using Utils;
using Helpers;

public partial class SettingsManager : Node
{
    public static SettingsManager Instance { get; private set; }
    public AppSaveData CurrentSettings { get; private set; } = new AppSaveData();
    public Array<string> TexturePacksList { get; private set; } = new();

    public override void _Ready()
    {
        Instance = this;
        LoadAndApplySettings();
    }

    public void LoadSettings() { CurrentSettings = SavingSystem.Load(); }
    public void SaveSettings() { SavingSystem.Save(CurrentSettings); }

    public void LoadAndApplySettings()
    {
        CurrentSettings = SavingSystem.Load();

        Engine.MaxFps = CurrentSettings.FPS;
        FPSCounter.Instance.Toggle(CurrentSettings.ShowFramerate);
        IsVsyncEnabled = CurrentSettings.Vsync;
        IsFullscreenEnabled = CurrentSettings.Fullscreen;

        ApplyTexturePack(CurrentSettings.CurrentTexturePack);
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
            notification.Message = "⚠\n Failed to load texture pack \n\n The texture pack that has been checked against, contains code so it was not loaded to keep you safe. \n\n Please download texture packs only from sources you trust.";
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
