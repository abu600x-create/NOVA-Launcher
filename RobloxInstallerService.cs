using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace NovaRobloxLauncher;

internal static class RobloxInstallerService
{
    public const string StoreProductId = "9PMF91N3LZ3M";
    public static readonly Uri StorePageUri = new("https://apps.microsoft.com/detail/9PMF91N3LZ3M");
    public static readonly Uri StoreProtocolUri = new("ms-windows-store://pdp/?ProductId=9PMF91N3LZ3M");

    public static string BuildWingetArguments() =>
        $"install --id {StoreProductId} --source msstore --exact --accept-package-agreements --accept-source-agreements";

    public static bool IsValidProductId(string? productId) =>
        string.Equals(productId, StoreProductId, StringComparison.OrdinalIgnoreCase);

    public static async Task InstallCurrentStoreAppAsync(IProgress<string>? progress, CancellationToken cancellationToken)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "winget.exe",
            Arguments = BuildWingetArguments(),
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        Process? process;
        try { process = Process.Start(startInfo); }
        catch (System.ComponentModel.Win32Exception)
        {
            OpenStorePage();
            progress?.Report("Microsoft Store открыт. Нажми «Установить» у приложения Roblox - Windows.");
            return;
        }

        if (process is null)
        {
            OpenStorePage();
            progress?.Report("Microsoft Store открыт. Нажми «Установить» у приложения Roblox - Windows.");
            return;
        }

        using (process)
        {
            Task<string> errorTask = process.StandardError.ReadToEndAsync(cancellationToken);
            Task outputTask = ForwardOutputAsync(process.StandardOutput, progress, cancellationToken);
            await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
            await outputTask.ConfigureAwait(false);
            string errors = await errorTask.ConfigureAwait(false);
            if (process.ExitCode != 0)
            {
                OpenStorePage();
                progress?.Report(string.IsNullOrWhiteSpace(errors)
                    ? "Microsoft Store открыт для установки Roblox - Windows."
                    : "Winget не завершил установку; Microsoft Store открыт для продолжения.");
            }
        }
    }

    public static void OpenStorePage()
    {
        try { Process.Start(new ProcessStartInfo(StoreProtocolUri.AbsoluteUri) { UseShellExecute = true }); }
        catch { Process.Start(new ProcessStartInfo(StorePageUri.AbsoluteUri) { UseShellExecute = true }); }
    }

    private static async Task ForwardOutputAsync(StreamReader reader, IProgress<string>? progress, CancellationToken token)
    {
        while (true)
        {
            token.ThrowIfCancellationRequested();
            string? line = await reader.ReadLineAsync(token).ConfigureAwait(false);
            if (line is null) break;
            if (!string.IsNullOrWhiteSpace(line)) progress?.Report(line.Trim());
        }
    }
}