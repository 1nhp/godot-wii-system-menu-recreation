using Godot;
using System.Collections.Generic;
using Utils;
using Helpers;
using UI.Components;

public partial class ChannelSelectorLogic : Node
{
    public List<string> ChannelFiles = new List<string>();
    public Dictionary<string, (string Author, float Version, string Path, string id)> Channels = new();

    public override void _Ready()
    {
        FetchChannels();
        LoadMetadata();
    }

    public void FetchChannels()
    {
        string path = "user://channels/";
        string[] files = DirAccess.GetFilesAt(path);

        foreach (string fileName in files)
        {
            if (fileName.EndsWith(".zip"))
            {
                ChannelFiles.Add(fileName);
            }
        }
    }

    public void LoadMetadata()
    {
        foreach (string file in ChannelFiles)
        {
            string fullZipPath = "user://channels/" + file;
            string metadataInternalPath = FindMetadataPathInZip(fullZipPath);

            if (!string.IsNullOrEmpty(metadataInternalPath))
            {
                ChannelMetadata resource =
                    ZipUtils.LoadResourceFromZip<ChannelMetadata>(
                        fullZipPath,
                        metadataInternalPath
                    );

                string key = resource.ChannelName;
                Channels[resource.ChannelName] = (resource.Author, resource.Version, fullZipPath, resource.ID);
            }
            else
            {
                GD.PrintErr($"No metadata.tres found inside {file}");
            }
        }
    }


    private string FindMetadataPathInZip(string zipPath)
    {
        using var reader = new ZipReader();
        Error err = reader.Open(zipPath);
        if (err != Error.Ok) return null;

        foreach (string internalFile in reader.GetFiles())
        {
            if (internalFile.EndsWith("metadata.tres"))
            {
                return internalFile;
            }
        }

        return null;
    }

    public bool PlaceButtonPressed(string name, string author, float version, string path, Vector2 position, string id)
    {
        var error = ChannelManager.Instance.LoadAndPlaceChannel(name, author, version, path, position, id);
        if (error == false)
        {
            var notification = ObjectHelper.Create<Notification>("Notification", Vector2.Zero, GetTree().CurrentScene.GetPath());
            notification.Message = Tr("notification_message_malicious_channel");
            notification.OneButton = true;
            notification.UpdateUI();
        }
        else
        {
            ChannelManager.SaveChannelError saveError = ChannelManager.Instance.SaveChannel(name, author, version, path, position, id);

            if (saveError == ChannelManager.SaveChannelError.ChannelExists)
            {
                var notification = ObjectHelper.Create<Notification>("Notification", Vector2.Zero, GetTree().CurrentScene.GetPath());
                notification.Message = Tr("notification_message_channel_exists");
                notification.OneButton = true;
                notification.UpdateUI();
                return false;
            }
            return true;
        }
        return true;
    }
}
