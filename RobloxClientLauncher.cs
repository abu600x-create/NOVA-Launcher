using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace NovaRobloxLauncher;

internal sealed record RobloxLaunchTarget(string ExecutablePath)
{
    public string DisplayName => "Roblox Desktop Player";
}

internal static class RobloxClientLauncher
{
    public const string AppLaunchArguments = "--app";

    public static RobloxLaunchTarget? FindInstalledTarget() =>
        FindInstalledExecutable() is { } path ? new RobloxLaunchTarget(path) : null;

    public static string? FindInstalledExecutable(string? localAppDataPath = null)
    {
        try
        {
            string localAppData = localAppDataPath
                ?? Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (string.IsNullOrWhiteSpace(localAppData)) return null;
            string versionsDirectory = Path.Combine(localAppData, "Roblox", "Versions");
            if (!Directory.Exists(versionsDirectory)) return null;
            return Directory.EnumerateDirectories(versionsDirectory, "*", SearchOption.TopDirectoryOnly)
                .Select(directory => Path.Combine(directory, "RobloxPlayerBeta.exe"))
                .Where(File.Exists)
                .OrderByDescending(File.GetLastWriteTimeUtc)
                .FirstOrDefault();
        }
        catch (IOException) { return null; }
        catch (UnauthorizedAccessException) { return null; }
        catch (ArgumentException) { return null; }
    }

    public static ProcessStartInfo CreateStartInfo(RobloxLaunchTarget target) =>
        CreateStartInfo(target.ExecutablePath);

    public static ProcessStartInfo CreateStartInfo(string executablePath)
    {
        if (string.IsNullOrWhiteSpace(executablePath))
            throw new ArgumentException("Roblox executable path is empty.", nameof(executablePath));
        string fullPath = Path.GetFullPath(executablePath);
        if (!File.Exists(fullPath))
            throw new FileNotFoundException("The installed Roblox Desktop Player was not found.", fullPath);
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
}