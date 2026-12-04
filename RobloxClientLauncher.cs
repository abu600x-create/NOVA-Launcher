using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace NovaRobloxLauncher;

/// <summary>
/// Starts the installed, official Roblox desktop client directly.
/// Deliberately does not use Windows URL protocol associations, because those
/// associations may be owned by a third-party launcher on the user's PC.
/// </summary>
internal static class RobloxClientLauncher
{
    public const string AppLaunchArguments = "--app";

    public static string? FindInstalledExecutable(string? localAppDataPath = null)
    {
        try
        {
            string localAppData = localAppDataPath
                ?? Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

            if (string.IsNullOrWhiteSpace(localAppData))
                return null;

            string versionsDirectory = Path.Combine(localAppData, "Roblox", "Versions");
            if (!Directory.Exists(versionsDirectory))
                return null;

            return Directory.EnumerateDirectories(versionsDirectory, "*", SearchOption.TopDirectoryOnly)
                .Select(directory => Path.Combine(directory, "RobloxPlayerBeta.exe"))
                .Where(File.Exists)
                .OrderByDescending(File.GetLastWriteTimeUtc)
                .FirstOrDefault();
        }
        catch (IOException)
        {
            return null;
        }
        catch (UnauthorizedAccessException)
        {
            return null;
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    public static ProcessStartInfo CreateStartInfo(string executablePath)
    {
        if (string.IsNullOrWhiteSpace(executablePath))
            throw new ArgumentException("Roblox executable path is empty.", nameof(executablePath));

        string fullPath = Path.GetFullPath(executablePath);
        if (!File.Exists(fullPath))
            throw new FileNotFoundException("The installed Roblox Player executable was not found.", fullPath);

        string workingDirectory = Path.GetDirectoryName(fullPath)
            ?? throw new InvalidOperationException("Could not determine the Roblox installation directory.");

        return new ProcessStartInfo
        {
            FileName = fullPath,
            Arguments = AppLaunchArguments,
            WorkingDirectory = workingDirectory,
            UseShellExecute = false,
            CreateNoWindow = false
        };
    }

    public static Process StartInstalledClient()
    {
        string? executable = FindInstalledExecutable();
        if (executable is null)
        {
            throw new FileNotFoundException(
                "The official Roblox Player was not found in the current user's LocalAppData\\Roblox\\Versions folder.");
        }

        return Process.Start(CreateStartInfo(executable))
            ?? throw new InvalidOperationException("Windows did not return a Roblox Player process handle.");
    }
}
