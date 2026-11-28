using Core.Managers;
using Godot;
using WSMR.Core.Managers;
using WSMR.UI.Components;
namespace UI.Components;

public partial class ArrowButton : Button
{
    [Export] public AnimationPlayer _animPlayer;
    [Export] public AnimationPlayer _animPlayer2;

    public override void _Ready()
    {
        MouseEntered += _onArrowButtonHovered;
        MouseExited += _onArrowButtonMouseExited;
    }

    public void _onArrowButtonHovered(){
        _animPlayer2.Play("hovered");
        SoundManager.Instance.PlaySound("ButtonHover");
    }
    public void _onArrowButtonMouseExited(){_animPlayer2.Play("mouse_left");}
}
