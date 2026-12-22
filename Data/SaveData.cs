using System.Collections.Generic;
using Godot;

public record Channels(string Author, float Version, string Path, Vector2 Position, string id);

public class AppSaveData
{
    public int FPS { get; set; } = 60;
    public bool Vsync { get; set; } = false;
    public bool Fullscreen { get; set; } = false;
    public bool ShowFramerate { get; set; } = false;
    public string SpriteResolution { get; set; } = "_720";
    public int SpriteResolutionSelected { get; set; } = 0;
    public int FrameRateSelected { get; set; } = 0;
    public string CurrentTexturePack { get; set; } = "";
    public Dictionary<string, Channels> Channels { get; set; } = new();
    public bool BirthdayWished { get; set; } = false;
}
