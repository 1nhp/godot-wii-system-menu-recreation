using Godot;
using Godot.Collections;
[GlobalClass]

public partial class ColorsDB : Resource
{
    [Export]
    public Dictionary<string, ColorsData> ColorsDatabase { get; set; } = new();

    public ColorsData this[string key]
    {
        get => ColorsDatabase.TryGetValue(key, out var color) ? color : null;
    }
}
