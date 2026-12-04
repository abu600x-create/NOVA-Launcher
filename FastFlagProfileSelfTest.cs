using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace NovaRobloxLauncher;

internal static class FastFlagProfileSelfTest
{
    public static int Run()
    {
        var passed = new List<string>();
        var failed = new List<string>();
        var flags = FastFlagProfileService.BuildProfile(
            new FastFlagProfileOptions("Vulkan", TextureQuality: 2, DisableDpiScaling: true, MsaaSamples: 4));

        Check(flags.ContainsKey("FFlagDebugGraphicsPreferVulkan"),
            "Builds a Vulkan preference profile", passed, failed);
        Check(flags.ContainsKey("DFFlagTextureQualityOverrideEnabled")
              && flags.ContainsKey("DFIntTextureQualityOverride"),
            "Uses the official texture quality flags", passed, failed);
        Check(flags.ContainsKey("FIntDebugForceMSAASamples"),
            "Uses the official MSAA flag", passed, failed);
        Check(flags.Keys.All(FastFlagProfileService.IsAllowed),
            "Every emitted setting is on Roblox's published Fast Flag allowlist", passed, failed);
        Check(!FastFlagProfileService.IsAllowed("DFIntTaskSchedulerTargetFps"),
            "Does not rely on the removed FPS unlock Fast Flag", passed, failed);

        string temp = Path.Combine(Path.GetTempPath(), "NOVA-FastFlag-Test-" + Guid.NewGuid().ToString("N"));
        string versionDirectory = Path.Combine(temp, "Roblox", "Versions", "test-version");
        string settings = Path.Combine(versionDirectory, "ClientSettings", "ClientAppSettings.json");
        string fakeExecutable = Path.Combine(versionDirectory, "RobloxPlayerBeta.exe");
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(settings)!);
            File.WriteAllText(settings, "{\"ExistingAllowedSetting\":true}");
            FastFlagProfileService.ApplyToClientSettings(
                settings, new FastFlagProfileOptions("Direct3D 11", TextureQuality: 1));
            using (JsonDocument doc = JsonDocument.Parse(File.ReadAllText(settings)))
            {
                Check(doc.RootElement.TryGetProperty("ExistingAllowedSetting", out _),
                    "Preserves unrelated pre-existing settings", passed, failed);
                Check(doc.RootElement.TryGetProperty("FFlagDebugGraphicsPreferD3D11", out _),
                    "Applies the selected allowed renderer flag", passed, failed);
            }
            Check(File.Exists(settings + ".nova-backup"),
                "Creates a one-time backup before applying settings", passed, failed);
            Check(FastFlagProfileService.RestoreOriginalSettings(fakeExecutable),
                "Restores the original ClientAppSettings.json", passed, failed);
            Check(File.ReadAllText(settings).Contains("ExistingAllowedSetting", StringComparison.Ordinal),
                "Restored settings contain the original content", passed, failed);
            Check(!File.Exists(settings + ".nova-backup"),
                "Removes NOVA backup after successful restore", passed, failed);
        }
        catch (Exception ex)
        {
            failed.Add("Temporary settings test exception: " + ex.Message);
        }
        finally
        {
            try { if (Directory.Exists(temp)) Directory.Delete(temp, recursive: true); }
            catch { }
        }

        string reportPath = Path.Combine(Path.GetTempPath(), "NOVA-FastFlag-Test.txt");
        var report = new List<string>
        {
            "NOVA allowlisted Fast Flag profile self-test",
            "Passed: " + passed.Count,
            "Failures: " + failed.Count,
            "Only temporary files were used; no Roblox client settings were changed.",
            ""
        };
        report.AddRange(passed.Select(x => "PASS  " + x));
        report.AddRange(failed.Select(x => "FAIL  " + x));
        File.WriteAllLines(reportPath, report);
        return failed.Count == 0 ? 0 : 1;
    }

    private static void Check(bool condition, string description, List<string> passed, List<string> failures)
    {
        if (condition) passed.Add(description);
        else failures.Add(description);
    }
}