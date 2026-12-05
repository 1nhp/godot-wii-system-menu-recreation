using Godot;
namespace UI.Components;

public partial class ArrowButton : Button
{
    [Export] public AnimationPlayer _animPlayer;
    [Export] public AnimationPlayer _animPlayer2;

    public GDScript ArrowButtonScr;

    public override void _Ready()
    {
        MouseEntered += _onArrowButtonHovered;
        MouseExited += _onArrowButtonMouseExited;
        Pressed += _onArrowButtonPressed;

        ArrowButtonScr = GD.Load<GDScript>("res://Sequences/ArrowButton.gd");
    }

    public void _onArrowButtonHovered()
    {
        ArrowButtonScr.Call("hovered", _animPlayer2);
    }
    public void _onArrowButtonMouseExited()
    {
        ArrowButtonScr.Call("left", _animPlayer2);
    }
    public void _onArrowButtonPressed()
    {
        ArrowButtonScr.Call("pressed");
    }

    public override void _ExitTree()
    {
        MouseEntered -= _onArrowButtonHovered;
        MouseExited -= _onArrowButtonMouseExited;
        Pressed -= _onArrowButtonPressed;

        ArrowButtonScr = null;
    }
}
