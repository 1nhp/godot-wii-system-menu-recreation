using Godot;
using System;

public partial class Clock : Node
{
    [Export] public Label DateLabel { get; set; }
    [Export] public RichTextLabel TimeLabel { get; set; }
    [Export] public bool TimeOnly { get; set; }
    [Export] public bool DateOnly { get; set; }

    public override void _Ready()
    {
        if (TimeOnly && DateLabel != null)
        {
            DateLabel.QueueFree();
            DateLabel = null;
        }

        if (DateOnly && TimeLabel != null)
        {
            TimeLabel.QueueFree();
            TimeLabel = null;
        }

        UpdateClockLoop();
    }

    private async void UpdateClockLoop()
    {
        while (IsInstanceValid(this))
        {
            DateTime now = DateTime.Now;

            if (!TimeOnly && DateLabel != null)
            {
                DateLabel.Text = now.ToString("ddd, MMM d");
            }

            if (!DateOnly && TimeLabel != null)
            {
                string hour = now.ToString("%h");
                string minute = now.ToString("mm");
                string amPm = now.ToString("tt");

                TimeLabel.Text = $"[font glyph_spacing=5]{hour}[pulse freq=2 color=#ffffff00]:[/pulse]{minute}[/font][font_size=36] {amPm}[/font_size]";
            }

            double secondsUntilNextMinute = 60.0 - now.Second - (now.Millisecond / 1000.0);
            await ToSignal(GetTree().CreateTimer(secondsUntilNextMinute), SceneTreeTimer.SignalName.Timeout);
        }
    }
}
