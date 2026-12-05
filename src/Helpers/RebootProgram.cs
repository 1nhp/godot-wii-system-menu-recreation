using System;
using System.Diagnostics;
using Godot;

namespace Helpers;

public static class RebootProgram
{
    public static void Reboot()
    {
        string execPath = OS.GetExecutablePath();
        long pid = OS.CreateProcess(execPath, Array.Empty<string>());

        if (pid != -1)
        {
            Process.GetCurrentProcess().Kill();
        }
    }
}
