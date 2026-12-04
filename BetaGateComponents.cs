using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

internal sealed class GateCanvas : Panel
{
    public GateCanvas() { DoubleBuffered = true; ResizeRedraw = true; }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var background = new LinearGradientBrush(ClientRectangle,
            Color.FromArgb(8, 12, 22), Color.FromArgb(13, 16, 31), 25f))
            g.FillRectangle(background, ClientRectangle);

        using (var glow = new SolidBrush(Color.FromArgb(30, 116, 87, 220)))
            g.FillEllipse(glow, Width - 520, -260, 650, 650);
        using (var glow = new SolidBrush(Color.FromArgb(18, 54, 115, 220)))
            g.FillEllipse(glow, -320, Height - 270, 600, 600);

        using var dot = new SolidBrush(Color.FromArgb(24, 152, 167, 202));
        for (int x = 20; x < Width; x += 38)
            for (int y = 88; y < Height; y += 38)
                g.FillEllipse(dot, x, y, 1.5f, 1.5f);

        using var border = new Pen(Color.FromArgb(44, 104, 119, 152), 1);
        g.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
    }
}

internal sealed class GateCard : Panel
{
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public int Radius { get; set; } = 18;

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Color FillColor { get; set; } = Color.FromArgb(18, 25, 41);

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Color BorderColor { get; set; } = Color.FromArgb(45, 59, 83);

    public GateCard() { DoubleBuffered = true; ResizeRedraw = true; }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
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
        int d = Math.Min(Radius * 2, Math.Min(bounds.Width, bounds.Height));
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

internal sealed class NovaMark : Panel
{
    public NovaMark() { DoubleBuffered = true; ResizeRedraw = true; }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = new GraphicsPath();
        int d = Math.Min(20, Math.Min(Width, Height));
        path.AddArc(0, 0, d, d, 180, 90);
        path.AddArc(Width - d, 0, d, d, 270, 90);
        path.AddArc(Width - d, Height - d, d, d, 0, 90);
        path.AddArc(0, Height - d, d, d, 90, 90);
        path.CloseFigure();
        using var brush = new LinearGradientBrush(ClientRectangle,
            Color.FromArgb(156, 124, 255), Color.FromArgb(83, 133, 255), 35f);
        e.Graphics.FillPath(brush, path);
        using var pen = new Pen(Color.FromArgb(220, 241, 239, 255), 2.5f)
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

internal sealed class GateButton : Button
{
    private bool _hovered;

    public GateButton(string text)
    {
        Text = text;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = Color.Transparent;
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        Cursor = Cursors.Hand;
        UseVisualStyleBackColor = false;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        MouseEnter += (_, _) => { _hovered = true; Invalidate(); };
        MouseLeave += (_, _) => { _hovered = false; Invalidate(); };
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var bounds = new Rectangle(0, 0, Width - 1, Height - 1);
        using var path = new GraphicsPath();
        int d = Math.Min(24, Math.Min(bounds.Width, bounds.Height));
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        Color first = _hovered ? Color.FromArgb(177, 148, 255) : Color.FromArgb(151, 120, 255);
        Color second = _hovered ? Color.FromArgb(111, 156, 255) : Color.FromArgb(86, 132, 246);
        using var brush = new LinearGradientBrush(bounds, first, second, 0f);
        e.Graphics.FillPath(brush, path);
        TextRenderer.DrawText(e.Graphics, Text, Font, bounds, ForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}