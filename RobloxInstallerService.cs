using System;
using System.Diagnostics;

namespace NovaRobloxLauncher;

/// <summary>Opens the official Roblox browser flow for the Windows Desktop Player.</summary>
internal static class RobloxInstallerService
{
    public static readonly Uri OfficialDownloadPage = new("https://www.roblox.com/download");

    public static bool IsOfficialDownloadUri(Uri uri) =>
        uri.Scheme == Uri.UriSchemeHttps
        && uri.Host.Equals("www.roblox.com", StringComparison.OrdinalIgnoreCase)
        && uri.AbsolutePath.StartsWith("/download", StringComparison.OrdinalIgnoreCase);

    public static void OpenOfficialDownloadPage()
    {
        if (!IsOfficialDownloadUri(OfficialDownloadPage))
            throw new InvalidOperationException("The Roblox download URL did not pass validation.");
        Process.Start(new ProcessStartInfo(OfficialDownloadPage.AbsoluteUri) { UseShellExecute = true });
    }

    public static string GetInstallInstructions() =>
        "На официальном сайте Roblox войди в аккаунт, открой любую игру и нажми Play. " +
        "Браузер предложит установить официальный Roblox Player. После установки вернись в NOVA и нажми «ПРОВЕРИТЬ».";
}