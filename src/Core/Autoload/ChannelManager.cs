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
            {
                GD.Print($"{key} {value.Author} {value.Version} {value.Path} {value.Position}");
                LoadAndPlaceChannel(key, value.Author, value.Version, value.Path, value.Position, value.id);
            }
        }

        return true;
    }

    public enum SaveChannelError
    {
        Success,
        PathNull,
        ChannelExists
    }

    public SaveChannelError SaveChannel(string key, string author, float version, string path, Vector2 position, string id, bool Moving = false)
    {
        if (path == null)
        {
            GD.PushWarning("ChannelManager: failed to save channel.");
            return SaveChannelError.PathNull;
        }

        if (Globals.Savedata.Channels.ContainsKey(key) && !Moving)
        {
            GD.PushWarning($"ChannelManager: channel with key '{key}' already exists.");
            return SaveChannelError.ChannelExists;
        }

        Globals.Savedata.Channels[key] = new Channels(author, version, path, position, id); ;
        SavingSystem.Save(Globals.Savedata);
        return SaveChannelError.Success;
    }

    public void RemoveChannel(string key)
    {
        if (Globals.Savedata.Channels.Remove(key))
        {
            SavingSystem.Save(Globals.Savedata);
        }
    }

    public bool LoadAndPlaceChannel(string key, string author, float version, string path, Vector2 position, string id)
    {
        if (!SafePckLoader.LoadZip(path))
        {
            return false;
        }

        // Target the specific channel's directory directly
        string targetDir = "res://Data/Channels/".PathJoin(id);

        if (!DirAccess.DirExistsAbsolute(targetDir))
        {
            GD.PushError($"Channel directory not found: {targetDir}");
            return false;
        }

        string[] files = DirAccess.GetFilesAt(targetDir);
        foreach (string fileName in files)
        {
            if (fileName.EndsWith("icon.tscn"))
            {
                var channelButton = ObjectHelper.Create<ChannelButton>(
                    "ChannelButton",
                    position,
                    "/root/SystemMenu/Channels/ChannelsContainer/ChannelsGrid2"
                );
                channelButton.Position = position;
                channelButton.PopupText = key;
                channelButton.SetMeta("key", key);
                channelButton.SetMeta("author", author);
                channelButton.SetMeta("version", version);
                channelButton.SetMeta("path", path);
                channelButton.SetMeta("position", position);
                channelButton.SetMeta("id", id);


                var mask = channelButton.GetNode("TextureRect").GetNode("iconMask");

                string fullFilePath = targetDir.PathJoin(fileName);
                PackedScene channelScene = GD.Load<PackedScene>(fullFilePath);
                Node2D channelInstance = channelScene.Instantiate<Node2D>();
                mask.AddChild(channelInstance);
                return true;
            }
        }

        return false;
    }
}
