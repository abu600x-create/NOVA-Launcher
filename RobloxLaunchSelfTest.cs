using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace NovaRobloxLauncher;

/// <summary>Validates Desktop Player discovery and direct launch arguments without starting Roblox.</summary>
internal static class RobloxLaunchSelfTest
{
    public static int Run()
    {
        var passed = new List<string>();
        var failures = new List<string>();
        string tempRoot = Path.Combine(Path.GetTempPath(), "NOVA-Roblox-Launch-Test-" + Guid.NewGuid().ToString("N"));

        try
        {
            string versionsRoot = Path.Combine(tempRoot, "Roblox", "Versions");
            string oldVersion = Path.Combine(versionsRoot, "version-old");
            string newestVersion = Path.Combine(versionsRoot, "version-new");
            Directory.CreateDirectory(oldVersion);
            Directory.CreateDirectory(newestVersion);

            string oldExecutable = Path.Combine(oldVersion, "RobloxPlayerBeta.exe");
            string newestExecutable = Path.Combine(newestVersion, "RobloxPlayerBeta.exe");
            File.WriteAllBytes(oldExecutable, Array.Empty<byte>());
            File.WriteAllBytes(newestExecutable, Array.Empty<byte>());
            File.SetLastWriteTimeUtc(oldExecutable, DateTime.UtcNow.AddDays(-2));
            File.SetLastWriteTimeUtc(newestExecutable, DateTime.UtcNow);

            string? found = RobloxClientLauncher.FindInstalledExecutable(tempRoot);
            Check(string.Equals(found, newestExecutable, StringComparison.OrdinalIgnoreCase),
                "Finds the newest installed RobloxPlayerBeta.exe", passed, failures);

            ProcessStartInfo startInfo = RobloxClientLauncher.CreateStartInfo(newestExecutable);
            Check(startInfo.FileName == Path.GetFullPath(newestExecutable),
                "Uses the installed Roblox Desktop Player executable", passed, failures);
            Check(startInfo.Arguments == "--app",
                "Uses Roblox standalone app launch argument", passed, failures);
            Check(!startInfo.UseShellExecute,
                "Starts the executable directly instead of using a URL association", passed, failures);
            Check(startInfo.WorkingDirectory == Path.GetDirectoryName(Path.GetFullPath(newestExecutable)),
                "Uses the Roblox version directory as working directory", passed, failures);

            string missingRoot = Path.Combine(tempRoot, "missing-install");
            Directory.CreateDirectory(missingRoot);
            Check(RobloxClientLauncher.FindInstalledExecutable(missingRoot) is null,
                "Returns no client for a missing Desktop Player installation", passed, failures);

            bool rejectedMissingExecutable = false;
            try { RobloxClientLauncher.CreateStartInfo(Path.Combine(missingRoot, "RobloxPlayerBeta.exe")); }
            catch (FileNotFoundException) { rejectedMissingExecutable = true; }
            Check(rejectedMissingExecutable,
                "Rejects a missing executable instead of falling back to another launcher", passed, failures);
        }
        catch (Exception ex)
        {
            failures.Add("Test harness exception: " + ex);
        }
        finally
        {
            try { if (Directory.Exists(tempRoot)) Directory.Delete(tempRoot, recursive: true); }
            catch { }
        }

        string reportPath = Path.Combine(Path.GetTempPath(), "NOVA-Roblox-Launch-Test.txt");
        var report = new List<string>
        {
            "NOVA direct Roblox Desktop launch self-test",
            "Passed: " + passed.Count,
            "Failures: " + failures.Count,
            "Roblox was NOT launched during this test.",
            ""
        };
        report.AddRange(passed.Select(item => "PASS  " + item));
        report.AddRange(failures.Select(item => "FAIL  " + item));
        File.WriteAllLines(reportPath, report);
        return failures.Count == 0 ? 0 : 1;
    }

    private static void Check(bool condition, string description, List<string> passed, List<string> failures)
    {
        if (condition) passed.Add(description);
        else failures.Add(description);
    }
}