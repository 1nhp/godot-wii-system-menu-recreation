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
    public int DebounceDelay = 1;
    [Export]
    public bool HasBeenPressed;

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

    private void _OnMouseEntered()
    {
        if (HasBeenPressed)
            return;

        SoundManager.Instance.PlaySound("ButtonHover");
        _animator.PlayAnim(ButtonAnimator.Animations.Hover);
    }

    private void _OnMouseExited()
    {
        _animator.PlayAnim(ButtonAnimator.Animations.HoverOut);
        base.OnMouseExited();
    }

    private async void _OnPressed()
    {
        if (HasBeenPressed)
            return;

        HasBeenPressed = true;

        EmitSignal(SignalName.Clicked);
        SoundManager.Instance.PlaySound(ClickSound);
        _animator.PlayAnim(ButtonAnimator.Animations.Click);

        await ToSignal(
            GetTree().CreateTimer(DebounceDelay),
            SceneTreeTimer.SignalName.Timeout
        );
        HasBeenPressed = false;
    }
}
