using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace NovaRobloxLauncher;

internal static class AuthenticodeVerifier
{
    private static readonly Guid GenericVerifyV2 = new("00AAC56B-CD44-11D0-8CC2-00C04FC295EE");
    private const uint UiChoiceNone = 2;
    private const uint UnionChoiceFile = 1;
    private const uint StateActionVerify = 1;
    private const uint StateActionClose = 2;

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct WinTrustFileInfo
    {
        public uint Size;
        public IntPtr FilePath;
        public IntPtr FileHandle;
        public IntPtr KnownSubject;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct WinTrustData
    {
        public uint Size;
        public IntPtr PolicyCallbackData;
        public IntPtr SipClientData;
        public uint UiChoice;
        public uint RevocationChecks;
        public uint UnionChoice;
        public IntPtr FileInfo;
        public uint StateAction;
        public IntPtr StateData;
        public IntPtr UrlReference;
        public uint ProviderFlags;
        public uint UiContext;
        public IntPtr SignatureSettings;
    }

    [DllImport("wintrust.dll", ExactSpelling = true, PreserveSig = true, CharSet = CharSet.Unicode)]
    private static extern int WinVerifyTrust(IntPtr hwnd, [MarshalAs(UnmanagedType.LPStruct)] Guid actionId, ref WinTrustData trustData);

    public static bool IsTrustedRobloxInstaller(string filePath, out string signer)
    {
        signer = string.Empty;
        if (!OperatingSystem.IsWindows()) return false;
        IntPtr pathPointer = IntPtr.Zero;
        IntPtr fileInfoPointer = IntPtr.Zero;
        WinTrustData data = new()
        {
            Size = (uint)Marshal.SizeOf<WinTrustData>(),
            UiChoice = UiChoiceNone,
            RevocationChecks = 0,
            UnionChoice = UnionChoiceFile,
            StateAction = StateActionVerify,
            ProviderFlags = 0x00000080 // WTD_REVOCATION_CHECK_CHAIN_EXCLUDE_ROOT
        };

        try
        {
            pathPointer = Marshal.StringToCoTaskMemUni(filePath);
            var fileInfo = new WinTrustFileInfo
            {
                Size = (uint)Marshal.SizeOf<WinTrustFileInfo>(),
                FilePath = pathPointer
            };
            fileInfoPointer = Marshal.AllocHGlobal(Marshal.SizeOf<WinTrustFileInfo>());
            Marshal.StructureToPtr(fileInfo, fileInfoPointer, false);
            data.FileInfo = fileInfoPointer;

            if (WinVerifyTrust(IntPtr.Zero, GenericVerifyV2, ref data) != 0) return false;
            using X509Certificate2 certificate = X509CertificateLoader.LoadCertificateFromFile(filePath);
            signer = certificate.GetNameInfo(X509NameType.SimpleName, false);
            return signer.Contains("Roblox", StringComparison.OrdinalIgnoreCase)
                && signer.Contains("Corporation", StringComparison.OrdinalIgnoreCase);
        }
        catch { return false; }
        finally
        {
            if (data.StateData != IntPtr.Zero)
            {
                data.StateAction = StateActionClose;
                WinVerifyTrust(IntPtr.Zero, GenericVerifyV2, ref data);
            }
            if (fileInfoPointer != IntPtr.Zero) Marshal.FreeHGlobal(fileInfoPointer);
            if (pathPointer != IntPtr.Zero) Marshal.FreeCoTaskMem(pathPointer);
        }
    }
}