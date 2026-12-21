using Godot;

namespace VFX;

public partial class ChannelHover : Control
{
    [Export] public AnimationPlayer AnimPlayer { get; set; }

    public override void _Ready()
    {
        if (AnimPlayer == null)
            return;

        AnimPlayer.AnimationFinished += OnAnimFinished;
        AnimPlayer.Play("ChannelHover/Show");

    }

    public override void _ExitTree()
    {
        if (GodotObject.IsInstanceValid(AnimPlayer))
        {
            AnimPlayer.AnimationFinished -= OnAnimFinished;
        }
    }

    private void OnAnimFinished(StringName animName)
    {
        if (animName == "ChannelHover/Hide")
        {
            QueueFree();
        }
    }
}
