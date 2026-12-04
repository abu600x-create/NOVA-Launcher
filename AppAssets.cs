using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

internal static class AppAssets
{
    private const string BrandIconResource = "NovaRobloxLauncher.Assets.NOVA.ico";
    private static Image? _brandMark;

    public static Image BrandMark
    {
        get
        {
            if (_brandMark is not null) return _brandMark;
            using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(BrandIconResource)
                ?? throw new InvalidOperationException($"Embedded NOVA brand asset '{BrandIconResource}' was not found.");
            using var icon = new Icon(stream);
            _brandMark = icon.ToBitmap();
            return _brandMark;
        }
    }

    public static Icon GetWindowIcon()
    {
        try
        {
            Icon? icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            return icon ?? SystemIcons.Application;
        }
        catch { return SystemIcons.Application; }
    }
}