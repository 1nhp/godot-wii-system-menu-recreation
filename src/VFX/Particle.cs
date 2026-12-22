using System;
using Godot;

public partial class Particle : CanvasLayer
{
	public override void _Ready()
	{
		foreach (Node child in GetChildren())
		{
			if (child is GpuParticles2D gpuParticle2D)
			{
				gpuParticle2D.Emitting = true;

				Action onFinished = null;
				onFinished = () =>
				{
					gpuParticle2D.Finished -= onFinished;
					_onParticleFinished(gpuParticle2D);
				};

				gpuParticle2D.Finished += onFinished;
			}
		}
	}

	private void _onParticleFinished(Node node)
	{
		node.QueueFree();
	}
}
