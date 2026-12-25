using Core.Autoloads;
using Godot;
using VFX;
using Helpers;
using System;

namespace UI.Components;

[GlobalClass]
public partial class ChannelButton : PopupButtonHandler
{
    private ButtonAnimator _animator;
    public ChannelHover ChannelHover;

    [Export] private string ClickSound;
    [Export] public TextureRect DraggingTexture2D;
    [Export] public TextureRect IconMask;
    [Export] public AnimationPlayer AnimPlayer;
    [Export] public AnimationPlayer AnimPlayer2;
    [Export] public AnimationPlayer AnimPlayer3;
    [Export] public ColorRect Line;

    [Export] private VisibleOnScreenNotifier2D _visibleOnScreenNotifier;

    [Export] public bool EmptyChannelActive = true;
    [Export] public bool ShowChannelHover = true;
    public int SlotIndex { get; set; }
    public bool Dragging = false;

    public async override void _Ready()
    {
        MouseEntered += OnMouseEntered;
        MouseExited += OnMouseChannelExited;
        Pressed += OnPressed;
        base._Ready();

        _visibleOnScreenNotifier.ScreenEntered += _onScreenEntered;
        _visibleOnScreenNotifier.ScreenExited += _onScreenExited;

    }

    public void ToggleDraggingSprite(bool visible)
    {
        if (!visible)
        {
            DraggingTexture2D.Texture = null;
            DraggingTexture2D.GetNode<TextureRect>("Shadow").Texture = null;
            DraggingTexture2D.GetNode<TextureRect>("Outline").Texture = null;
            IconMask.Visible = true;
            if (IsInstanceValid(ChannelHover))
            {
                ChannelHover.Visible = true;
            }
            SelfModulate = new Color(1, 1, 1, 1);
        }
        else
        {
            DraggingTexture2D.Modulate = new Color(1, 1, 1);
            DraggingTexture2D.Visible = true;
            DraggingTexture2D.Texture = GD.Load<Texture2D>("res://Assets/Sprites/SystemMenu/ChannelButtonDragging.svg");
            DraggingTexture2D.GetNode<TextureRect>("Shadow").Texture = GD.Load<Texture2D>("res://Assets/Sprites/SystemMenu/ChannelButtonDragging.svg");
            DraggingTexture2D.GetNode<TextureRect>("Outline").Texture = GD.Load<Texture2D>("res://Assets/Sprites/SystemMenu/ChannelButtonDragging_outline.svg");
            IconMask.Visible = false;
            if (IsInstanceValid(ChannelHover))
            {
                ChannelHover.Visible = false;
            }
            SelfModulate = new Color(0, 0, 0, 0);
        }
    }

    private void _onScreenEntered()
    {
        if (DraggingTexture2D.Visible) return;
        ProcessMode = ProcessModeEnum.Always;
        GetNode<TextureRect>("TextureRect").Visible = true;
    }
    private void _onScreenExited()
    {
        if (DraggingTexture2D.Visible) return;
        ProcessMode = ProcessModeEnum.Disabled;
        GetNode<TextureRect>("TextureRect").Visible = false;
    }

    public override void _ExitTree()
    {
        MouseEntered -= OnMouseEntered;
        MouseExited -= OnMouseChannelExited;
        Pressed -= OnPressed;

        _visibleOnScreenNotifier.ScreenEntered -= _onScreenEntered;
        _visibleOnScreenNotifier.ScreenExited -= _onScreenExited;

        if (GodotObject.IsInstanceValid(ChannelHover))
        {
            ChannelHover.QueueFree();
            ChannelHover = null;
        }

        base._ExitTree();
    }

    private void OnMouseEntered()
    {
        if (!ShowChannelHover) return;

        SoundManager.Instance.PlaySound("ButtonHover");

        if (GodotObject.IsInstanceValid(ChannelHover))
        {
            ChannelHover.AnimPlayer.Play("ChannelHover/Show");
            return;
        }

        ChannelHover = ObjectHelper.Create<ChannelHover>(
            "ChannelHover",
            GlobalPosition,
            GetPath()
        );
    }

    private void OnMouseChannelExited()
    {

        if (!IsInstanceValid(ChannelHover))
            return;

        ChannelHover.AnimPlayer.Play("ChannelHover/Hide");
        base.OnMouseExited();
    }

    private void OnPressed()
    {
        SoundManager.Instance.PlaySound(ClickSound);
    }
}
