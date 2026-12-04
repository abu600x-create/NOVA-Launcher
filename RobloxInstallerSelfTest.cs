using System;
using System.Collections.Generic;
using System.IO;

namespace NovaRobloxLauncher;

internal static class RobloxInstallerSelfTest
{
    public static int Run()
    {
        var passed = new List<string>();
        var failed = new List<string>();
        Check(RobloxInstallerService.OfficialInstallerUri.Scheme == Uri.UriSchemeHttps,
            "Installer URL uses HTTPS", passed, failed);
        Check(RobloxInstallerService.OfficialInstallerUri.Host == "setup.rbxcdn.com",
            "Installer URL points to Roblox setup CDN", passed, failed);
        Check(RobloxInstallerService.IsAllowedInstallerUri(RobloxInstallerService.OfficialInstallerUri),
            "Official installer URL is allowed", passed, failed);
        Check(RobloxInstallerService.IsAllowedInstallerUri(new Uri("https://setup-ak.rbxcdn.com/RobloxPlayerInstaller.exe")),
            "Approved Roblox CDN redirect is allowed", passed, failed);
        Check(!RobloxInstallerService.IsAllowedInstallerUri(new Uri("http://setup.rbxcdn.com/RobloxPlayerInstaller.exe")),
            "Insecure HTTP installer URL is rejected", passed, failed);
        Check(!RobloxInstallerService.IsAllowedInstallerUri(new Uri("https://roblox-installer.example/RobloxPlayerInstaller.exe")),
            "Untrusted host is rejected", passed, failed);
        Check(RobloxInstallerService.IsPlausibleInstallerSize(1024 * 1024),
            "Plausible installer size is accepted", passed, failed);
        Check(!RobloxInstallerService.IsPlausibleInstallerSize(1024),
            "Tiny response is rejected", passed, failed);
        Check(!RobloxInstallerService.IsPlausibleInstallerSize(100L * 1024 * 1024),
            "Oversized response is rejected", passed, failed);
        Check(Path.GetFileName(RobloxInstallerService.GetDownloadDirectory()) == "Downloads",
            "Installer is staged inside NOVA Downloads folder", passed, failed);

        string reportPath = Path.Combine(Path.GetTempPath(), "NOVA-Roblox-Installer-Test.txt");
        var report = new List<string>
        {
            "NOVA official Roblox installer self-test",
            $"Passed: {passed.Count}",
            $"Failures: {failed.Count}",
            "No installer was downloaded or executed during this test.",
            ""
        };
        report.AddRange(passed.ConvertAll(item => "PASS  " + item));
        report.AddRange(failed.ConvertAll(item => "FAIL  " + item));
        File.WriteAllLines(reportPath, report);
        return failed.Count == 0 ? 0 : 1;
    }

    private static void Check(bool condition, string description, List<string> passed, List<string> failed)
    {
        if (condition) passed.Add(description);
        else failed.Add(description);
    }
}