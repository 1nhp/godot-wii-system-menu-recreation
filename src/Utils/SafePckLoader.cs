// SafePckLoader Godot utility that uses modified version of PckReader utility to check
// the pck file for .gd .gdc .cs scripts it is not 100% bullet-proof and doesn't check
// .tscn .tres files currently.
// 2026 GlitchyZulfur4

using Godot;
using System;

namespace Utils;

public static class SafePckLoader
{
    public static bool Load(string pckPath = "user://texture_packs/480P.pck")
    {
        {
            var pckData = PckReader.Read(pckPath);

            // Iterate through the files in the pck
            foreach (PckFileEntry entry in pckData.Files)
            {
                if (entry.Size > 1 // Prevent script files without code for metadata references from being flagged
                    && (entry.Path.EndsWith(".gdc", StringComparison.OrdinalIgnoreCase)
                        || entry.Path.EndsWith(".gd", StringComparison.OrdinalIgnoreCase)
                        || entry.Path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase)
                        || entry.Path.EndsWith(".so", StringComparison.OrdinalIgnoreCase)
                        || entry.Path.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)
                        || entry.Path.EndsWith(".gdextension", StringComparison.OrdinalIgnoreCase)
                        || entry.Path.EndsWith(".dylib", StringComparison.OrdinalIgnoreCase)))
                {

                    GD.PushWarning($"Blocked pack '{pckPath}': contains script ({entry.Path}) and is malicious");
                    return false;
                }
            }
            ProjectSettings.LoadResourcePack(pckPath);
            return true;
        }
    }

    // Loading through zip is usually more secure due to easier access to files
    public static bool LoadZip(string zipPath = "")
    {
        var zipData = PckReader.ReadZip(zipPath);

        foreach (ZipFileEntry entry in zipData.Files)
        {
            if (entry.Size > 1 // Prevent script files without code for metadata references from being flagged
                && (entry.Path.EndsWith(".gdc", StringComparison.OrdinalIgnoreCase)
                    || entry.Path.EndsWith(".gd", StringComparison.OrdinalIgnoreCase)
                    || entry.Path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase)
                    || entry.Path.EndsWith(".so", StringComparison.OrdinalIgnoreCase)
                    || entry.Path.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)
                    || entry.Path.EndsWith(".gdextension", StringComparison.OrdinalIgnoreCase)
                    || entry.Path.EndsWith(".dylib", StringComparison.OrdinalIgnoreCase)))
            {
                GD.PushWarning($"Blocked pack '{zipPath}': contains script ({entry.Path}) and is malicious");
                return false;
            }

            if (!string.IsNullOrEmpty(entry.FileContent) &&
                (entry.FileContent.Contains("GDScript") || entry.FileContent.Contains("func "))) // Note: GDScript uses "func ", not "_func"
            {
                GD.PushWarning($"Blocked pack '{zipPath}': and its scene files contains script ({entry.Path}) and is malicious");
                return false;
            }
        }

        ProjectSettings.LoadResourcePack(zipPath);
        return true;
    }
}
