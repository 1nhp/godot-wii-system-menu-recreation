using Godot;
namespace Core.Autoloads;

public partial class Globals : Node
{
    public static Globals Instance { get; private set; }
    public ColorsDB Colors { get; set; }

    public override void _Ready()
    {
        Instance = this;
        LoadResources();

        DirAccess.MakeDirRecursiveAbsolute("user://texture_packs");
        DirAccess.MakeDirRecursiveAbsolute("user://channels");
    }

    public void LoadResources()
    {
        Colors ??= GD.Load<ColorsDB>("res://Data/Colors/Colors.tres");
    }
}
