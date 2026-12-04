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
        Check(RobloxInstallerService.IsValidProductId("9PMF91N3LZ3M"),
            "Current Roblox - Windows Store product ID is configured", passed, failed);
        Check(!RobloxInstallerService.IsValidProductId("9NBLGGGZM6WM"),
            "Legacy Roblox Store product ID is not selected", passed, failed);
        Check(RobloxInstallerService.StorePageUri.Scheme == Uri.UriSchemeHttps,
            "Microsoft Store listing uses HTTPS", passed, failed);
        Check(RobloxInstallerService.StoreProtocolUri.Scheme == "ms-windows-store",
            "Store activation uses the Microsoft Store protocol, not Roblox URL handlers", passed, failed);
        Check(RobloxInstallerService.BuildWingetArguments().Contains("--source msstore", StringComparison.Ordinal),
            "Installation uses the Microsoft Store winget source", passed, failed);
        Check(RobloxClientLauncher.IsValidStoreAppUserModelId("ROBLOXCORPORATION.ROBLOX_55nm5eh3cm0pr!App"),
            "Known Roblox Store app identity is accepted", passed, failed);
        Check(!RobloxClientLauncher.IsValidStoreAppUserModelId("SOMEOTHERAPP_123!App"),
            "Non-Roblox Store app identity is rejected", passed, failed);
        Check(RobloxClientLauncher.ParseStoreAppUserModelId("noise\r\nROBLOXCORPORATION.ROBLOX_55nm5eh3cm0pr!App\r\n")
              == "ROBLOXCORPORATION.ROBLOX_55nm5eh3cm0pr!App",
            "Start menu app identity can be parsed", passed, failed);

        string reportPath = Path.Combine(Path.GetTempPath(), "NOVA-Roblox-Installer-Test.txt");
        var report = new List<string>
        {
            "NOVA current Roblox - Windows Store installer self-test",
            $"Passed: {passed.Count}",
            $"Failures: {failed.Count}",
            "Microsoft Store was NOT opened and no app was installed during this test.",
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