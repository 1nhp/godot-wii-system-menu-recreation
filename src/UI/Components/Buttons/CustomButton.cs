using Core.Autoloads;
using Godot;

namespace UI.Components;

using UI.Components;

public partial class CustomButton : PopupButtonHandler
{
	private ButtonAnimator _animator;

	[Export]
	public string ClickSound { get; set; } = "ButtonDecide";
	[Export]
	public float DebounceDelay = 1.1f;
	[Export]
	public bool HasBeenPressed;

	[Export]
	public float HoverDebounceDelay = 0f;
	[Export]
	public bool HasBeenHovered;

	[Export]
	public bool Animate = true;

	[Signal]
	public delegate void ClickedEventHandler();

	public override void _Ready()
	{
		_animator = new ButtonAnimator(this);
		MouseEntered += _OnMouseEntered;
		MouseExited += _OnMouseExited;
		Pressed += _OnPressed;
		base._Ready();
	}

	public override void _ExitTree()
	{
		MouseEntered -= _OnMouseEntered;
		MouseExited -= _OnMouseExited;
		Pressed -= _OnPressed;
		base._ExitTree();
	}

	private async void _OnMouseEntered()
	{
		if (HasBeenPressed)
			return;
		if (HasBeenHovered)
			return;

		HasBeenHovered = true;
		SoundManager.Instance.PlaySound("ButtonHover");
		if (Animate) _animator.PlayAnim(ButtonAnimator.Animations.Hover);

		await ToSignal(
			GetTree().CreateTimer(HoverDebounceDelay),
			SceneTreeTimer.SignalName.Timeout
		);
		HasBeenHovered = false;
	}

	private void _OnMouseExited()
	{
		if (Animate) _animator.PlayAnim(ButtonAnimator.Animations.HoverOut);
		base.OnMouseExited();
	}

	private async void _OnPressed()
	{
		if (HasBeenPressed)
			return;

		HasBeenPressed = true;

		EmitSignal(SignalName.Clicked);
		SoundManager.Instance.PlaySound(ClickSound);
		if (Animate) _animator.PlayAnim(ButtonAnimator.Animations.Click);

		await ToSignal(
			GetTree().CreateTimer(DebounceDelay),
			SceneTreeTimer.SignalName.Timeout
		);
		HasBeenPressed = false;
	}

	public override void _GuiInput(InputEvent @event)
	{
		if (Disabled && @event is InputEventMouseButton mouseEvent)
		{
			if (mouseEvent.ButtonIndex == MouseButton.Left && mouseEvent.Pressed)
			{
				SoundManager.Instance.PlaySound("Wrong");
			}
		}
	}
}
