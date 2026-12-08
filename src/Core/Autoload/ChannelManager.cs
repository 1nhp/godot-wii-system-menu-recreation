using Godot;
using Helpers;
using UI.Components;
using Utils;
using System.Collections.Generic;

public partial class ChannelManager : Node
{
    public static ChannelManager Instance { get; private set; }

    public override void _Ready()
    {
        Instance = this;
    }

    public void LoadAndPlaceChannel(string path, string name, Vector2 position)
    {
        SafePckLoader.LoadZip(path);

        string basePath = "res://Data/Channels/";
        string[] channels = DirAccess.GetDirectoriesAt(basePath);

        foreach (string dirName in channels)
        {
            string fullDirPath = basePath.PathJoin(dirName);
            string[] files = DirAccess.GetFilesAt(fullDirPath);

            var channelButton = ObjectHelper.Create<ChannelButton>(
                "ChannelButton",
                position,
                "/root/SystemMenu/Channels/ChannelsContainer/ChannelsGrid2"
            );
            channelButton.Position = position;
            channelButton.PopupText = name;
            var mask = channelButton.GetNode("TextureRect");

            foreach (string fileName in files)
            {
                if (fileName.EndsWith(".tscn"))
                {
                    string fullFilePath = fullDirPath.PathJoin(fileName);
                    PackedScene channelScene = GD.Load<PackedScene>(fullFilePath);
                    Node2D channelInstance = channelScene.Instantiate<Node2D>();
                    mask.AddChild(channelInstance);
                }
            }
        }
    }
}
