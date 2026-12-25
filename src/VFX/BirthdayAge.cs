using Godot;
using System;
using Helpers;
using Core.Autoloads;
using UI.Scenes;

public partial class BirthdayAge : CanvasLayer
{
	public async override void _Ready()
	{
		Vector2 screen_size = GetViewport().GetVisibleRect().Size;
		GetNode<AnimationPlayer>("AnimationPlayer").AnimationFinished += (animName) =>
		{
			QueueFree();
		};

		for (int i = 0; i < 40; i++)
		{
			await ToSignal(GetTree().CreateTimer(0.1f), SceneTreeTimer.SignalName.Timeout);

            var confetti = ObjectHelper.Create<Particle>(
                "Confetti",
                new Vector2((float)GD.RandRange(0.0, screen_size.X), (float)GD.RandRange(0.0, screen_size.Y)),
                SystemMenu.Instance.GetPath());

			SoundManager.Instance.PlaySound("Firework", 0.9f, 1.03f, randomPitch: true);
			SoundManager.Instance.ChangeSound2DPosition("Firework", confetti.Offset);
		}
		SoundManager.Instance.PlaySound("FireworkSparkle", 0.9f, 1.3f, randomPitch: true);
	}
}
