using Core.Autoloads;
using Godot;
using Utils;

namespace UI.Components;

[GlobalClass]
public partial class CustomOptionButton : OptionButton
{
    private ButtonAnimator _animator;
    private PopupAnimator _PopupAnimator;

    [Export] private string ClickSound { get; set; } = "Click";
    [Export] private string Setting { get; set; } = "SpriteResolutionSelected";

    private PopupMenu _popup;
    private PanelContainer _PopupContainer;

    public override void _Ready()
    {
        _animator = new ButtonAnimator(this);

        MouseEntered += OnMouseEntered;
        MouseExited += OnMouseExited;

        Pressed += OnPressed;
        ItemSelected += OnItemSelected;

        _popup = GetPopup();
        _popup.HideOnCheckableItemSelection = false;

        _PopupContainer = _popup.GetChild<PanelContainer>(0, true);
        _PopupContainer.PivotOffset = _popup.Size / 2;

        _PopupAnimator = new PopupAnimator(_PopupContainer, _popup);

        Selected = GetSettingValue.Get<int>(Setting);
    }

    public override void _ExitTree()
    {
        MouseEntered -= OnMouseEntered;
        MouseExited -= OnMouseExited;
        Pressed -= OnPressed;

        base._ExitTree();
    }

    private void OnMouseEntered()
    {
        SoundManager.Instance.PlaySound("ButtonHover");
        _animator.PlayAnim(ButtonAnimator.Animations.Hover);
    }

    private void OnMouseExited()
    {
        _animator.PlayAnim(ButtonAnimator.Animations.HoverOut);
    }

    private async void OnPressed()
    {
        _animator.PlayAnim(ButtonAnimator.Animations.Click);
        await _PopupAnimator.PlayAnim(PopupAnimator.Animations.In);

        SoundManager.Instance.PlaySound(ClickSound);
    }

    private async void OnItemSelected(long id)
    {
        SoundManager.Instance.PlaySound("Click");
        await _PopupAnimator.PlayAnim(PopupAnimator.Animations.Out);
    }
}
