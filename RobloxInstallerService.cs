using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace NovaRobloxLauncher;

internal readonly record struct InstallerDownloadProgress(long BytesReceived, long? TotalBytes)
{
    public int Percentage => TotalBytes is > 0
        ? (int)Math.Clamp(BytesReceived * 100d / TotalBytes.Value, 0, 100)
        : 0;
}

internal static class RobloxInstallerService
{
    public static readonly Uri OfficialInstallerUri = new("https://setup.rbxcdn.com/RobloxPlayerInstaller.exe");
    private const long MaximumInstallerBytes = 80L * 1024 * 1024;
    private const long MinimumInstallerBytes = 256L * 1024;
    private static readonly string[] AllowedDownloadHosts =
    {
        "setup.rbxcdn.com", "setup-ak.rbxcdn.com", "setup-cfly.rbxcdn.com",
        "roblox-setup.cachefly.net", "s3.amazonaws.com"
    };

    private static readonly HttpClient Http = new(new HttpClientHandler
    {
        AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate
    }) { Timeout = TimeSpan.FromMinutes(8) };

    public static async Task<string> DownloadOfficialInstallerAsync(
        IProgress<InstallerDownloadProgress>? progress, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(GetDownloadDirectory());
        string destination = Path.Combine(GetDownloadDirectory(), "RobloxPlayerInstaller.exe");
        string partial = destination + ".download";
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, OfficialInstallerUri);
            using HttpResponseMessage response = await Http.SendAsync(
                request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            Uri? finalUri = response.RequestMessage?.RequestUri;
            if (finalUri is null || !IsAllowedInstallerUri(finalUri))
                throw new InvalidDataException("Roblox installer download redirected to an untrusted host.");

            long? totalBytes = response.Content.Headers.ContentLength;
            if (totalBytes > MaximumInstallerBytes)
                throw new InvalidDataException("The installer download exceeds the permitted size limit.");

            await using Stream input = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
            await using (var output = new FileStream(partial, FileMode.Create, FileAccess.Write, FileShare.None,
                128 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan))
            {
                byte[] buffer = new byte[128 * 1024];
                long received = 0;
                while (true)
                {
                    int count = await input.ReadAsync(buffer.AsMemory(0, buffer.Length), cancellationToken).ConfigureAwait(false);
                    if (count == 0) break;
                    received += count;
                    if (received > MaximumInstallerBytes)
                        throw new InvalidDataException("The installer download exceeds the permitted size limit.");
                    await output.WriteAsync(buffer.AsMemory(0, count), cancellationToken).ConfigureAwait(false);
                    progress?.Report(new InstallerDownloadProgress(received, totalBytes));
                }
                await output.FlushAsync(cancellationToken).ConfigureAwait(false);
            }

            long length = new FileInfo(partial).Length;
            if (!IsPlausibleInstallerSize(length))
                throw new InvalidDataException("The downloaded file size is outside the expected Roblox installer range.");

            using (var file = new FileStream(partial, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                byte[] signature = new byte[2];
                if (file.Read(signature, 0, 2) != 2 || signature[0] != (byte)'M' || signature[1] != (byte)'Z')
                    throw new InvalidDataException("The downloaded file is not a valid Windows executable.");
            }

            if (!AuthenticodeVerifier.IsTrustedRobloxInstaller(partial, out string signer))
                throw new InvalidDataException("The downloaded installer signature is invalid or the publisher is not Roblox Corporation.");

            File.Move(partial, destination, overwrite: true);
            return destination;
        }
        catch
        {
            TryDelete(partial);
            throw;
        }
    }

    public static bool IsAllowedInstallerUri(Uri uri) =>
        uri.Scheme == Uri.UriSchemeHttps && AllowedDownloadHosts.Contains(uri.Host, StringComparer.OrdinalIgnoreCase);

    public static bool IsPlausibleInstallerSize(long bytes) =>
        bytes >= MinimumInstallerBytes && bytes <= MaximumInstallerBytes;

    public static string GetDownloadDirectory() => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NOVA", "Downloads");

    private static void TryDelete(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); }
        catch { /* A partial download can be replaced on the next attempt. */ }
    }
}