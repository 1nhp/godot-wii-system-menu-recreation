using Godot;
using Core.Autoloads;
using Helpers;
using UI.Components;
using UI.Scenes;
using System;
using VFX;

public partial class HealthWarningScreen : Node
{
    [Export] private RichTextLabel ContinueTextLabel { get; set; }
    private Tween _tween;
    private bool _canContinue = false;
    private bool _debounce = true;

    public async override void _Ready()
    {
        await ToSignal(GetTree().CreateTimer(2), SceneTreeTimer.SignalName.Timeout);
        _tween = CreateTween();
        _tween.TweenProperty(ContinueTextLabel, "modulate:a", 1, 0.4);
        _canContinue = true;

        DateTime today = DateTime.Now;

        if (today.Month == 12 && today.Day == 23 && !Globals.Savedata.BirthdayWished)
        {
            SoundManager.Instance.PlaySound("ButtonToggled");
        }
    }

    public async override void _Input(InputEvent @event)
    {
        if ((@event.IsActionPressed("mouse_left") || @event.IsActionPressed("ui_accept")) && _canContinue && _debounce)
        {
            _debounce = false;
            SoundManager.Instance.PlaySound("Click");
            ContinueTextLabel.Visible = false;
            await FadeTransition.Instance.Fade(4f);
            SystemMenu.Instance.StartMenu();
            QueueFree();
        }
    }
}
