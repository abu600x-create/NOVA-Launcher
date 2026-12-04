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
        Check(RobloxInstallerService.OfficialDownloadPage.Scheme == Uri.UriSchemeHttps,
            "Desktop installer uses HTTPS", passed, failed);
        Check(RobloxInstallerService.IsOfficialDownloadUri(RobloxInstallerService.OfficialDownloadPage),
            "Installer opens only the official Roblox download page", passed, failed);
        Check(!RobloxInstallerService.IsOfficialDownloadUri(new Uri("https://example.com/download")),
            "Rejects non-Roblox download hosts", passed, failed);
        Check(!RobloxInstallerService.IsOfficialDownloadUri(new Uri("http://www.roblox.com/download")),
            "Rejects an insecure HTTP download URL", passed, failed);
        Check(RobloxInstallerService.GetInstallInstructions().Contains("нажми Play", StringComparison.OrdinalIgnoreCase),
            "Explains the official web-based Desktop Player installation flow", passed, failed);

        string reportPath = Path.Combine(Path.GetTempPath(), "NOVA-Roblox-Installer-Test.txt");
        var report = new List<string>
        {
            "NOVA Roblox Desktop installer self-test",
            "Passed: " + passed.Count,
            "Failures: " + failed.Count,
            "No website was opened and no Roblox installer was downloaded during this test.",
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