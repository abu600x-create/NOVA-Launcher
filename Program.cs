using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        if (args.Any(argument => string.Equals(argument, "--layout-self-test", StringComparison.OrdinalIgnoreCase)))
        {
            Environment.ExitCode = UiLayoutSelfTest.Run();
            return;
        }

        if (args.Any(argument => string.Equals(argument, "--roblox-launch-self-test", StringComparison.OrdinalIgnoreCase)))
        {
            Environment.ExitCode = RobloxLaunchSelfTest.Run();
            return;
        }

        if (args.Any(argument => string.Equals(argument, "--installer-self-test", StringComparison.OrdinalIgnoreCase)))
        {
            Environment.ExitCode = RobloxInstallerSelfTest.Run();
            return;
        }

        if (args.Any(argument => string.Equals(argument, "--assistant-self-test", StringComparison.OrdinalIgnoreCase)))
        {
            Environment.ExitCode = AssistantSelfTest.Run();
            return;
        }

        if (args.Any(argument => string.Equals(argument, "--fastflag-self-test", StringComparison.OrdinalIgnoreCase)))
        {
            Environment.ExitCode = FastFlagProfileSelfTest.Run();
            return;
        }

        using (var splash = new SplashForm())
            splash.ShowDialog();

        using var betaGate = new BetaGateForm();
        if (betaGate.ShowDialog() != DialogResult.OK)
            return;

        Application.Run(new MainForm(AppSettings.Load()));
    }
}

internal sealed class AppSettings
{
    public string FontFamily { get; set; } = "Segoe UI";
    public string CursorStyle { get; set; } = "Стандартный";
    public int FpsHint { get; set; } = 144;
    public bool ReduceLauncherEffects { get; set; }
    public bool CleanOldLogs { get; set; }
    public bool WinterThemeEnabled { get; set; }
    public string RendererPreference { get; set; } = "Авто";
    public int TextureQuality { get; set; } = 2;
    public bool DisableDpiScaling { get; set; }
    public int MsaaSamples { get; set; }

    private static string SettingsDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "NovaRobloxLauncher");

    private static string SettingsPath => Path.Combine(SettingsDirectory, "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (!File.Exists(SettingsPath))
                return new AppSettings();

            return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(SettingsPath))
                   ?? new AppSettings();
        }
        catch
        {
            return new AppSettings();
        }
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(SettingsDirectory);
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(this,
                new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось сохранить настройки.\n{ex.Message}",
                "NOVA Launcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}