using Godot;
namespace UI.Components;

[GlobalClass]
public partial class ArrowButton : CustomButton
{
    [Export] public AnimationPlayer _animPlayer;
    [Export] public AnimationPlayer _animPlayer2;
    [Export] public AnimationPlayer _animPlayer3;
    [Export] public Label _iconLabel;

    [Export] public string IconText = "+";
    public GDScript ArrowButtonScr;

    public override void _Ready()
    {
        MouseEntered += _OnMouseEntered;
        MouseExited += _OnMouseExited;
        Pressed += _OnPressed;

        ArrowButtonScr = GD.Load<GDScript>("res://Sequences/ArrowButton.gd");
        _iconLabel.Text = IconText;
        base._Ready();
    }

    public void _OnMouseEntered()
    {
        if (HasBeenHovered) return;
        ArrowButtonScr.Call("hovered", _animPlayer2, _animPlayer3);
    }
    public void _OnMouseExited()
    {
        ArrowButtonScr.Call("left", _animPlayer2, _animPlayer3);
    }

    public void _OnPressed()
    {
        if (HasBeenPressed)
            return;

        ArrowButtonScr.Call("pressed", _animPlayer3);
    }

    public override void _ExitTree()
    {
        ArrowButtonScr = null;

        MouseEntered -= _OnMouseEntered;
        MouseExited -= _OnMouseExited;
        Pressed -= _OnPressed;
    }
}
