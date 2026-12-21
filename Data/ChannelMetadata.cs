using Godot;

[GlobalClass]
public partial class ChannelMetadata : Resource
{
	[Export] public string ChannelName { get; set; }
	[Export] public string ID { get; set; }
	[Export] public string Author { get; set; }
	[Export] public float Version { get; set; }
}
