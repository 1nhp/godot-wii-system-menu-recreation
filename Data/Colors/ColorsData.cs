using Godot;

[GlobalClass]
public partial class ColorsData : Resource
{
	[Export] public Color color { get; set; } = Colors.White;
}
