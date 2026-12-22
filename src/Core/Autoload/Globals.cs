using Godot;
using Core.Autoloads;
using Helpers;
using UI.Components;

namespace Core.Autoloads;

public partial class Globals : Node
{
    public static Globals Instance { get; private set; }
    public ColorsDB Colors { get; set; }
    public static AppSaveData Savedata { get; set; } = new AppSaveData();

    public override void _Ready()
    {
        Instance = this;
        LoadResources();

        DirAccess.MakeDirRecursiveAbsolute("user://texture_packs");
        DirAccess.MakeDirRecursiveAbsolute("user://channels");
        _Warmup();
    }

    public void LoadResources()
    {
        Colors ??= GD.Load<ColorsDB>("res://Data/Colors/Colors.tres");
    }

    // OPTIMIZATION: Do object warmup to prevent stutters later on
    private void _Warmup()
    {
        var notification = ObjectHelper.Create<Notification>("Notification", Vector2.Zero, GetTree().CurrentScene.GetPath());
        notification.Message = Tr("This is a test message");
        notification.Silent = true;
        notification.OneButton = true;
        notification.UpdateUI();
        notification.QueueFree();
        var ChannelSelector = ObjectHelper.Create<CanvasLayer>("ChannelSelector", Vector2.Zero, GetTree().CurrentScene.GetPath());
        ChannelSelector.QueueFree();
        var ChannelSelectorModal = ObjectHelper.Create<Control>("ChannelSelectorModal", Vector2.Zero, GetTree().CurrentScene.GetPath());
        ChannelSelectorModal.QueueFree();

        var channelButton = ObjectHelper.Create<ChannelButton>(
            "ChannelButton",
            Vector2.Zero,
            GetTree().CurrentScene.GetPath()
        );
        channelButton.QueueFree();

        var Confetti = ObjectHelper.Create<Control>("Confetti", Vector2.Zero, GetTree().CurrentScene.GetPath());
        Confetti.QueueFree();
    }

}
