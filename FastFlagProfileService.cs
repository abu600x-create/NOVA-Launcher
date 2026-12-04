using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NovaRobloxLauncher;

internal sealed record FastFlagProfileOptions(
    string Renderer = "Авто",
    int TextureQuality = 2,
    bool DisableDpiScaling = false,
    int MsaaSamples = 0);

internal static class FastFlagProfileService
{
    // Public Roblox Fast Flag allowlist announced on September 29, 2025.
    private static readonly HashSet<string> OfficialAllowlist = new(StringComparer.Ordinal)
    {
        "DFIntCSGLevelOfDetailSwitchingDistanceL12",
        "DFIntCSGLevelOfDetailSwitchingDistanceL23",
        "DFIntCSGLevelOfDetailSwitchingDistanceL34",
        "FFlagHandleAltEnterFullscreenManually",
        "DFFlagTextureQualityOverrideEnabled",
        "DFIntTextureQualityOverride",
        "FIntDebugForceMSAASamples",
        "DFFlagDisableDPIScale",
        "FFlagDebugGraphicsPreferD3D11",
        "FFlagDebugSkyGray",
        "DFFlagDebugPauseVoxelizer",
        "DFIntDebugFRMQualityLevelOverride",
        "FIntFRMMaxGrassDistance",
        "FIntFRMMinGrassDistance",
        "FFlagDebugGraphicsPreferVulkan",
        "FFlagDebugGraphicsPreferOpenGL",
        "FIntGrassMovementReducedMotionFactor"
    };

    private static readonly string[] NovaManagedFlags =
    {
        "DFFlagTextureQualityOverrideEnabled",
        "DFIntTextureQualityOverride",
        "FIntDebugForceMSAASamples",
        "DFFlagDisableDPIScale",
        "FFlagDebugGraphicsPreferD3D11",
        "FFlagDebugGraphicsPreferVulkan",
        "FFlagDebugGraphicsPreferOpenGL"
    };

    public static IReadOnlyCollection<string> AllowedFlags => OfficialAllowlist;

    public static IReadOnlyDictionary<string, JsonElement> BuildProfile(FastFlagProfileOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (options.TextureQuality is < 1 or > 3)
            throw new ArgumentOutOfRangeException(nameof(options), "Texture quality must be between 1 and 3.");
        if (options.MsaaSamples is not (0 or 2 or 4 or 8))
            throw new ArgumentOutOfRangeException(nameof(options), "MSAA must be 0, 2, 4 or 8.");

        var flags = new Dictionary<string, JsonElement>(StringComparer.Ordinal)
        {
            ["DFFlagTextureQualityOverrideEnabled"] = JsonSerializer.SerializeToElement(true),
            ["DFIntTextureQualityOverride"] = JsonSerializer.SerializeToElement(options.TextureQuality),
            ["FIntDebugForceMSAASamples"] = JsonSerializer.SerializeToElement(options.MsaaSamples),
            ["DFFlagDisableDPIScale"] = JsonSerializer.SerializeToElement(options.DisableDpiScaling)
        };

        string? rendererFlag = options.Renderer switch
        {
            "Авто" => null,
            "Direct3D 11" => "FFlagDebugGraphicsPreferD3D11",
            "Vulkan" => "FFlagDebugGraphicsPreferVulkan",
            "OpenGL" => "FFlagDebugGraphicsPreferOpenGL",
            _ => throw new ArgumentException("Unknown renderer selection.", nameof(options))
        };

        foreach (string flag in new[]
        {
            "FFlagDebugGraphicsPreferD3D11",
            "FFlagDebugGraphicsPreferVulkan",
            "FFlagDebugGraphicsPreferOpenGL"
        })
        {
            if (flag == rendererFlag)
                flags[flag] = JsonSerializer.SerializeToElement(true);
        }

        foreach (string flag in flags.Keys)
        {
            if (!OfficialAllowlist.Contains(flag))
                throw new InvalidOperationException("NOVA attempted to use a Fast Flag outside Roblox's allowlist: " + flag);
        }
        return flags;
    }

    public static string GetClientSettingsPath(string executablePath)
    {
        string fullPath = Path.GetFullPath(executablePath);
        if (!Path.GetFileName(fullPath).Equals("RobloxPlayerBeta.exe", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Expected a RobloxPlayerBeta.exe path.", nameof(executablePath));
        string versionDirectory = Path.GetDirectoryName(fullPath)
            ?? throw new InvalidOperationException("Could not resolve the Roblox version folder.");
        return Path.Combine(versionDirectory, "ClientSettings", "ClientAppSettings.json");
    }

    public static void ApplyToInstalledClient(FastFlagProfileOptions options)
    {
        RobloxLaunchTarget target = RobloxClientLauncher.FindInstalledTarget()
            ?? throw new FileNotFoundException("Roblox Desktop Player is not installed.");
        ApplyToClientSettings(GetClientSettingsPath(target.ExecutablePath), options);
    }

    public static void ApplyToClientSettings(string settingsPath, FastFlagProfileOptions options)
    {
        string fullPath = Path.GetFullPath(settingsPath);
        string directory = Path.GetDirectoryName(fullPath)
            ?? throw new InvalidOperationException("Could not resolve ClientSettings directory.");
        Directory.CreateDirectory(directory);

        string backupPath = fullPath + ".nova-backup";
        string createdMarker = fullPath + ".nova-created";
        if (!File.Exists(backupPath) && !File.Exists(createdMarker))
        {
            if (File.Exists(fullPath))
                File.Copy(fullPath, backupPath, overwrite: false);
            else
                File.WriteAllText(createdMarker, "Created by NOVA. Restore removes this settings file.");
        }

        var merged = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        if (File.Exists(fullPath))
        {
            using JsonDocument existing = JsonDocument.Parse(File.ReadAllText(fullPath));
            if (existing.RootElement.ValueKind != JsonValueKind.Object)
                throw new InvalidDataException("ClientAppSettings.json must contain a JSON object.");
            foreach (JsonProperty property in existing.RootElement.EnumerateObject())
                merged[property.Name] = property.Value.Clone();
        }

        foreach (string managed in NovaManagedFlags) merged.Remove(managed);
        foreach (var item in BuildProfile(options)) merged[item.Key] = item.Value;

        string json = JsonSerializer.Serialize(merged, new JsonSerializerOptions
        {
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.Never
        });

        string temporaryPath = fullPath + ".nova-tmp";
        File.WriteAllText(temporaryPath, json);
        File.Move(temporaryPath, fullPath, overwrite: true);
    }

    public static bool RestoreOriginalSettings(string executablePath)
    {
        string settingsPath = GetClientSettingsPath(executablePath);
        string backupPath = settingsPath + ".nova-backup";
        string createdMarker = settingsPath + ".nova-created";

        if (File.Exists(backupPath))
        {
            File.Copy(backupPath, settingsPath, overwrite: true);
            File.Delete(backupPath);
            if (File.Exists(createdMarker)) File.Delete(createdMarker);
            return true;
        }

        if (File.Exists(createdMarker))
        {
            if (File.Exists(settingsPath)) File.Delete(settingsPath);
            File.Delete(createdMarker);
            return true;
        }
        return false;
    }

    public static bool IsAllowed(string flag) => OfficialAllowlist.Contains(flag);
}