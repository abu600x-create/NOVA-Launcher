using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace NovaRobloxLauncher;

internal sealed record RobloxLaunchTarget(string? ExecutablePath, string? AppUserModelId)
{
    public bool IsStoreApp => !string.IsNullOrWhiteSpace(AppUserModelId);
    public string DisplayName => IsStoreApp ? "Roblox - Windows" : "Roblox Desktop Player";
}

internal static class RobloxClientLauncher
{
    public const string AppLaunchArguments = "--app";
    private static bool _storeAppLookupCompleted;
    private static string? _cachedStoreAppUserModelId;

    public static RobloxLaunchTarget? FindInstalledTarget(bool refreshStoreLookup = false)
    {
        if (refreshStoreLookup)
        {
            _storeAppLookupCompleted = false;
            _cachedStoreAppUserModelId = null;
        }
        string? storeAppId = FindStoreAppUserModelId();
        if (storeAppId is not null) return new RobloxLaunchTarget(null, storeAppId);
        string? executable = FindInstalledExecutable();
        return executable is null ? null : new RobloxLaunchTarget(executable, null);
    }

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

    public static string? ParseStoreAppUserModelId(string? output)
    {
        if (string.IsNullOrWhiteSpace(output)) return null;
        foreach (string line in output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
        {
            string candidate = line.Trim();
            if (IsValidStoreAppUserModelId(candidate)) return candidate;
        }
        return null;
    }

    public static bool IsValidStoreAppUserModelId(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return false;
        return value.StartsWith("ROBLOXCORPORATION.ROBLOX_", StringComparison.OrdinalIgnoreCase)
            && value.EndsWith("!App", StringComparison.OrdinalIgnoreCase)
            && Regex.IsMatch(value, "^[A-Za-z0-9._!-]+$");
    }

    public static ProcessStartInfo CreateStartInfo(RobloxLaunchTarget target)
    {
        if (target.IsStoreApp)
        {
            string appId = target.AppUserModelId!;
            if (!IsValidStoreAppUserModelId(appId))
                throw new ArgumentException("Roblox Store application identity is not valid.", nameof(target));
            string explorer = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe");
            if (!File.Exists(explorer)) explorer = "explorer.exe";
            return new ProcessStartInfo
            {
                FileName = explorer,
                Arguments = $"shell:AppsFolder\\{appId}",
                UseShellExecute = false,
                CreateNoWindow = true
            };
        }
        return CreateStartInfo(target.ExecutablePath
            ?? throw new ArgumentException("Roblox Desktop Player path is missing.", nameof(target)));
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
            FileName = fullPath, Arguments = AppLaunchArguments, WorkingDirectory = workingDirectory,
            UseShellExecute = false, CreateNoWindow = false
        };
    }

    private static string? FindStoreAppUserModelId()
    {
        if (_storeAppLookupCompleted) return _cachedStoreAppUserModelId;
        _storeAppLookupCompleted = true;
        if (!OperatingSystem.IsWindows()) return null;
        try
        {
            string powershell = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.System),
                "WindowsPowerShell", "v1.0", "powershell.exe");
            if (!File.Exists(powershell)) powershell = "powershell.exe";
            const string script = "Get-StartApps | Where-Object { $_.AppID -like 'ROBLOXCORPORATION.ROBLOX_*!App' } | Select-Object -First 1 -ExpandProperty AppID";
            var startInfo = new ProcessStartInfo
            {
                FileName = powershell,
                Arguments = "-NoProfile -NonInteractive -Command \"" + script + "\"",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true
            };
            using Process? process = Process.Start(startInfo);
            if (process is null || !process.WaitForExit(3500))
            {
                try { process?.Kill(entireProcessTree: true); } catch { }
                return null;
            }
            _cachedStoreAppUserModelId = ParseStoreAppUserModelId(process.StandardOutput.ReadToEnd());
            return _cachedStoreAppUserModelId;
        }
        catch { return null; }
    }
}