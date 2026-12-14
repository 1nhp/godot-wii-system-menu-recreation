using Godot;
using Helpers;
using UI.Components;
using Utils;
using Core.Autoloads;

public partial class ChannelManager : Node
{
    public static ChannelManager Instance { get; private set; }

    public override void _Ready()
    {
        Instance = this;
    }

    public bool LoadAndPlaceChannels()
    {
        foreach (var (key, value) in Globals.Savedata.Channels)
        {
            GD.Print($"{key} {value.Author} {value.Version} {value.Path} {value.Position}");
            LoadAndPlaceChannel(value.Path, key, value.Position);
        }

        return true;
    }

    public enum SaveChannelError
    {
        Success,
        PathNull,
        ChannelExists
    }

    public SaveChannelError SaveChannel(string key, string author, float version, string path, Vector2 position)
    {

        if (path == null)
        {
            GD.PushWarning("ChannelManager: failed to save channel.");
            return SaveChannelError.PathNull;
        }

        if (Globals.Savedata.Channels.ContainsKey(key))
        {
            GD.PushWarning($"ChannelManager: channel with key '{key}' already exists.");
            return SaveChannelError.ChannelExists;
        }

        Globals.Savedata.Channels.Add(key, new Channels(author, version, path, position));
        SavingSystem.Save(Globals.Savedata);
        return SaveChannelError.Success;
    }

    public bool LoadAndPlaceChannel(string path, string name, Vector2 position)
    {
        var error = SafePckLoader.LoadZip(path);

        if (error == false)
        {
            return false;
        }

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
                if (fileName.EndsWith("icon.tscn"))
                {
                    string fullFilePath = fullDirPath.PathJoin(fileName);
                    PackedScene channelScene = GD.Load<PackedScene>(fullFilePath);
                    Node2D channelInstance = channelScene.Instantiate<Node2D>();
                    mask.AddChild(channelInstance);
                    return true;
                }
            }
        }
        return true;
    }
}
