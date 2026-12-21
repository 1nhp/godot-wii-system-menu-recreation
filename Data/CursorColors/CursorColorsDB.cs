using Godot;
using Godot.Collections;
[GlobalClass]
public partial class CursorColorsDB : Resource
{
    [Export]
    public Dictionary<string, string> ColorsDatabase { get; set; } = new();

    public string this[string key]
    {
        get
        {
            ColorsDatabase.TryGetValue(key, out string path);
            return path;
        }
    }
}
