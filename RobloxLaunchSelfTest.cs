using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace NovaRobloxLauncher;

/// <summary>
/// Safe launcher test. It uses temporary placeholder files and validates the
/// executable discovery and ProcessStartInfo without starting Roblox.
/// </summary>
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
            if (string.Equals(found, newestExecutable, StringComparison.OrdinalIgnoreCase))
                passed.Add("Finds the newest installed RobloxPlayerBeta.exe");
            else
                failures.Add($"Newest client discovery mismatch. Expected '{newestExecutable}', got '{found ?? "null"}'.");

            ProcessStartInfo startInfo = RobloxClientLauncher.CreateStartInfo(newestExecutable);
            Check(startInfo.FileName == Path.GetFullPath(newestExecutable), "Uses the installed Roblox Player executable", passed, failures);
            Check(startInfo.Arguments == "--app", "Uses Roblox standalone app launch argument", passed, failures);
            Check(!startInfo.UseShellExecute, "Starts the executable directly without shell protocol handling", passed, failures);
            Check(startInfo.WorkingDirectory == Path.GetDirectoryName(Path.GetFullPath(newestExecutable)),
                "Uses the Roblox version directory as working directory", passed, failures);

            string missingRoot = Path.Combine(tempRoot, "missing-install");
            Directory.CreateDirectory(missingRoot);
            Check(RobloxClientLauncher.FindInstalledExecutable(missingRoot) is null,
                "Returns no client for a missing installation", passed, failures);

            bool rejectedMissingExecutable = false;
            try
            {
                RobloxClientLauncher.CreateStartInfo(Path.Combine(missingRoot, "RobloxPlayerBeta.exe"));
            }
            catch (FileNotFoundException)
            {
                rejectedMissingExecutable = true;
            }
            Check(rejectedMissingExecutable, "Rejects a missing executable instead of falling back to a URL handler", passed, failures);

            const string storeAppId = "ROBLOXCORPORATION.ROBLOX_55nm5eh3cm0pr!App";
            ProcessStartInfo storeStartInfo = RobloxClientLauncher.CreateStartInfo(new RobloxLaunchTarget(null, storeAppId));
            Check(storeStartInfo.FileName.EndsWith("explorer.exe", StringComparison.OrdinalIgnoreCase),
                "Starts the Store app through Windows Explorer app activation", passed, failures);
            Check(storeStartInfo.Arguments.Contains("shell:AppsFolder\\" + storeAppId, StringComparison.OrdinalIgnoreCase),
                "Targets the validated Roblox Store App User Model ID", passed, failures);
            Check(!storeStartInfo.Arguments.Contains("roblox://", StringComparison.OrdinalIgnoreCase),
                "Store app activation does not invoke a Roblox URL handler", passed, failures);
        }
        catch (Exception ex)
        {
            failures.Add("Test harness exception: " + ex);
        }
        finally
        {
            try
            {
                if (Directory.Exists(tempRoot))
                    Directory.Delete(tempRoot, recursive: true);
            }
            catch
            {
                // Temporary test cleanup is best effort.
            }
        }

        string reportPath = Path.Combine(Path.GetTempPath(), "NOVA-Roblox-Launch-Test.txt");
        var report = new List<string>
        {
            "NOVA direct Roblox launch self-test",
            $"Passed: {passed.Count}",
            $"Failures: {failures.Count}",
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
        if (condition)
            passed.Add(description);
        else
            failures.Add(description);
    }
}
