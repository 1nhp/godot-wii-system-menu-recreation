using Godot;
using Helpers;

public partial class ChannelManager : Node
{
    ChannelManager Instance { get; private set; }

    public override _Ready()
    {
        Instance = this;
    }

    public LoadAndPlaceChannel()
    {
    }
}
