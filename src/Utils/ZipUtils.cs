using Godot;
using System;

namespace Utils;

public static class ZipUtils
{
    public static T LoadResourceFromZip<T>(string zipPath, string filePath)
        where T : Resource
    {
        using var zip = new ZipReader();
        Error err = zip.Open(zipPath);

        if (err != Error.Ok)
        {
            GD.PrintErr($"Failed to open ZIP at '{zipPath}': {err}");
            return default; // Exit early; do NOT call Close() here
        }

        byte[] data = zip.ReadFile(filePath);

        string extension = System.IO.Path.GetExtension(filePath);
        string tempFolder = System.IO.Path.GetTempPath();
        string tempPath = $"{tempFolder}{Guid.NewGuid()}{extension}";

        using (var file = FileAccess.Open(tempPath, FileAccess.ModeFlags.Write))
        {
            file.StoreBuffer(data);
        }

        return ResourceLoader.Load<T>(tempPath);
    }
}
