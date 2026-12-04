using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

internal static class LayoutDiagnostics
{
    internal static void Inspect(Control parent, string prefix, List<string> errors)
    {
        foreach (Control child in parent.Controls)
        {
            bool horizontalOverflow = child.Left < 0 || child.Right > parent.ClientSize.Width + 1;
            bool parentCanScrollVertically = parent is ScrollableControl scrollable && scrollable.AutoScroll;
            bool verticalOverflow = !parentCanScrollVertically && (child.Top < 0 || child.Bottom > parent.ClientSize.Height + 1);
            if (horizontalOverflow || verticalOverflow)
            {
                errors.Add($"{prefix}{parent.GetType().Name} -> {child.GetType().Name} bounds={child.Bounds}, parent={parent.ClientSize}");
            }

            Inspect(child, prefix, errors);
        }
    }
}

internal sealed class NovaCard : Panel
{
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public int Radius { get; set; } = 18;

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Color FillColor { get; set; } = Color.FromArgb(17, 24, 39);

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Color BorderColor { get; set; } = Color.FromArgb(42, 54, 78);

    public NovaCard()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(Parent?.BackColor ?? Color.Transparent);
        using var path = MakePath();
        using var brush = new SolidBrush(FillColor);
        e.Graphics.FillPath(brush, path);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = MakePath();
        using var pen = new Pen(BorderColor, 1);
        e.Graphics.DrawPath(pen, path);
    }

    private GraphicsPath MakePath()
    {
        var bounds = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
        int diameter = Math.Min(Radius * 2, Math.Min(bounds.Width, bounds.Height));
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}

internal sealed class NovaGradientPanel : Panel
{
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public int Radius { get; set; } = 20;

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Color ColorA { get; set; } = Color.FromArgb(50, 42, 103);

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Color ColorB { get; set; } = Color.FromArgb(29, 75, 112);

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public bool ReducedEffects { get; set; }

    public NovaGradientPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = MakePath();
        if (ReducedEffects)
        {
            using var solid = new SolidBrush(Color.FromArgb(36, 47, 72));
            e.Graphics.FillPath(solid, path);
        }
        else if (ClientRectangle.Width > 0 && ClientRectangle.Height > 0)
        {
            using var brush = new LinearGradientBrush(ClientRectangle, ColorA, ColorB, 25f);
            e.Graphics.FillPath(brush, path);
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var path = MakePath();
        using var pen = new Pen(Color.FromArgb(80, 190, 185, 255), 1);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.DrawPath(pen, path);
    }

    private GraphicsPath MakePath()
    {
        var bounds = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
        int diameter = Math.Min(Radius * 2, Math.Min(bounds.Width, bounds.Height));
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}

internal sealed class LauncherMark : Panel
{
    public LauncherMark() { DoubleBuffered = true; ResizeRedraw = true; }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < 4 || Height < 4) return;
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = new GraphicsPath();
        int d = Math.Min(18, Math.Min(Width, Height));
        path.AddArc(0, 0, d, d, 180, 90);
        path.AddArc(Width - d, 0, d, d, 270, 90);
        path.AddArc(Width - d, Height - d, d, d, 0, 90);
        path.AddArc(0, Height - d, d, d, 90, 90);
        path.CloseFigure();
        using var brush = new LinearGradientBrush(ClientRectangle,
            Color.FromArgb(156, 124, 255), Color.FromArgb(83, 133, 255), 35f);
        e.Graphics.FillPath(brush, path);
        using var pen = new Pen(Color.FromArgb(235, 244, 243, 255), 2.4f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round
        };
        float left = Width * 0.28f;
        float right = Width * 0.72f;
        e.Graphics.DrawLine(pen, left, Height * 0.72f, left, Height * 0.28f);
        e.Graphics.DrawLine(pen, left, Height * 0.28f, right, Height * 0.72f);
        e.Graphics.DrawLine(pen, right, Height * 0.72f, right, Height * 0.28f);
    }
}

internal sealed class NovaPill : Panel
{
    private readonly string _text;
    private readonly Color _foreground;

    public NovaPill(string text, Color background, Color foreground)
    {
        _text = text;
        _foreground = foreground;
        BackColor = background;
        DoubleBuffered = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var path = new System.Drawing.Drawing2D.GraphicsPath();
        int d = Math.Min(Height, Width);
        path.AddArc(0, 0, d, d, 90, 180);
        path.AddArc(Width - d, 0, d, d, 270, 180);
        path.CloseFigure();
        using var brush = new SolidBrush(BackColor);
        e.Graphics.FillPath(brush, path);
        using var font = new Font("Segoe UI", 7.2f, FontStyle.Bold);
        TextRenderer.DrawText(e.Graphics, _text, font, ClientRectangle,
            _foreground, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }
}
