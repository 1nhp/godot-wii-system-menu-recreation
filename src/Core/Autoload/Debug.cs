using Godot;
namespace Core.Autoloads;
using Helpers;

public partial class Debug : Node
{
    public override void _Input(InputEvent @event)
    {
        if (!OS.IsDebugBuild()) return;

        if (@event.IsActionPressed("restart_scene")) GetTree().ReloadCurrentScene();
        if (@event.IsActionPressed("restart_first_scene")) GetTree().ChangeSceneToFile("res://Scenes/SystemSetup01.tscn");

        if (@event.IsActionPressed("screenshot"))
        {
            TakeScreenshotAsync();
        }
    }

    public async void TakeScreenshotAsync()
    {
        SoundManager.Instance.PlaySound("Dragging");

        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        const string dirPath = "user://screenshots";
        if (!DirAccess.DirExistsAbsolute(dirPath))
            DirAccess.MakeDirRecursiveAbsolute(dirPath);

        Image image = GetViewport().GetTexture().GetImage();
        string filePath = $"{dirPath}/screenshot_{Time.GetUnixTimeFromSystem()}.png";
        image.SavePng(filePath);
        SoundManager.Instance.PlaySound("Result");
        var notification = ObjectHelper.Create<Notification>("Notification", Vector2.Zero, GetTree().CurrentScene.GetPath());
        SoundManager.Instance.StopSound("Dragging");
        notification.Message = Tr("Screenshot saved.");
        notification.OneButton = true;
        notification.UpdateUI();
    }
}
