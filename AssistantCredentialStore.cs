using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace NovaRobloxLauncher;

internal static class AssistantCredentialStore
{
    [StructLayout(LayoutKind.Sequential)]
    private struct DataBlob { public int Length; public IntPtr Data; }

    private const uint CryptProtectUiForbidden = 0x1;

    [DllImport("crypt32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool CryptProtectData(ref DataBlob input, string? description, IntPtr entropy,
        IntPtr reserved, IntPtr prompt, uint flags, out DataBlob output);

    [DllImport("crypt32.dll", SetLastError = true)]
    private static extern bool CryptUnprotectData(ref DataBlob input, IntPtr description, IntPtr entropy,
        IntPtr reserved, IntPtr prompt, uint flags, out DataBlob output);

    [DllImport("kernel32.dll")]
    private static extern IntPtr LocalFree(IntPtr memory);

    private static string KeyPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NOVA", "assistant.key");

    public static bool HasKey => File.Exists(KeyPath);

    public static void Save(string apiKey)
    {
        if (string.IsNullOrWhiteSpace(apiKey)) throw new ArgumentException("API key cannot be empty.", nameof(apiKey));
        if (!OperatingSystem.IsWindows()) throw new PlatformNotSupportedException("Windows DPAPI is required.");
        byte[] plain = Encoding.UTF8.GetBytes(apiKey.Trim());
        byte[]? protectedBytes = null;
        try
        {
            protectedBytes = Transform(plain, true);
            Directory.CreateDirectory(Path.GetDirectoryName(KeyPath)!);
            File.WriteAllBytes(KeyPath, protectedBytes);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(plain);
            if (protectedBytes is not null) CryptographicOperations.ZeroMemory(protectedBytes);
        }
    }

    public static string? Read()
    {
        if (!File.Exists(KeyPath) || !OperatingSystem.IsWindows()) return null;
        byte[] encrypted;
        try { encrypted = File.ReadAllBytes(KeyPath); }
        catch { return null; }
        byte[]? plain = null;
        try
        {
            plain = Transform(encrypted, false);
            return Encoding.UTF8.GetString(plain);
        }
        catch { return null; }
        finally
        {
            CryptographicOperations.ZeroMemory(encrypted);
            if (plain is not null) CryptographicOperations.ZeroMemory(plain);
        }
    }

    public static void Delete()
    {
        try { if (File.Exists(KeyPath)) File.Delete(KeyPath); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    private static byte[] Transform(byte[] input, bool protect)
    {
        IntPtr inputMemory = IntPtr.Zero;
        IntPtr outputMemory = IntPtr.Zero;
        try
        {
            inputMemory = Marshal.AllocHGlobal(input.Length);
            Marshal.Copy(input, 0, inputMemory, input.Length);
            var inputBlob = new DataBlob { Length = input.Length, Data = inputMemory };
            DataBlob outputBlob;
            bool ok = protect
                ? CryptProtectData(ref inputBlob, "NOVA Assistant API key", IntPtr.Zero, IntPtr.Zero,
                    IntPtr.Zero, CryptProtectUiForbidden, out outputBlob)
                : CryptUnprotectData(ref inputBlob, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero,
                    IntPtr.Zero, CryptProtectUiForbidden, out outputBlob);
            if (!ok) throw new Win32Exception(Marshal.GetLastWin32Error());
            outputMemory = outputBlob.Data;
            byte[] result = new byte[outputBlob.Length];
            Marshal.Copy(outputBlob.Data, result, 0, outputBlob.Length);
            return result;
        }
        finally
        {
            if (inputMemory != IntPtr.Zero) Marshal.FreeHGlobal(inputMemory);
            if (outputMemory != IntPtr.Zero) LocalFree(outputMemory);
        }
    }
}