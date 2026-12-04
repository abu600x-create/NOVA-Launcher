using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

internal sealed class SplashForm : Form
{
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 24 };
    private readonly Panel _progressFill = new();
    private int _elapsed;

    public SplashForm()
    {
        Text = "NOVA";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        ShowInTaskbar = false;
        ClientSize = new Size(560, 340);
        BackColor = Color.FromArgb(8, 11, 20);
        Icon = AppAssets.GetWindowIcon();
        Opacity = 0;
        DoubleBuffered = true;

        var canvas = new SplashCanvas { Dock = DockStyle.Fill };
        Controls.Add(canvas);
        canvas.Controls.Add(new PictureBox
        {
            Image = AppAssets.BrandMark,
            SizeMode = PictureBoxSizeMode.Zoom,
            Size = new Size(142, 142),
            Location = new Point(209, 34),
            BackColor = Color.Transparent
        });

        var title = new Label
        {
            Text = "NOVA", Font = new Font("Segoe UI", 24, FontStyle.Bold),
            ForeColor = Color.FromArgb(247, 248, 255), BackColor = Color.Transparent,
            AutoSize = true, Location = new Point(0, 187)
        };
        title.Left = (ClientSize.Width - TextRenderer.MeasureText(title.Text, title.Font).Width) / 2;
        canvas.Controls.Add(title);

        var subtitle = new Label
        {
            Text = "YOUR GAME. YOUR SPACE.", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(154, 166, 194), BackColor = Color.Transparent,
            AutoSize = true, Location = new Point(0, 229)
        };
        subtitle.Left = (ClientSize.Width - TextRenderer.MeasureText(subtitle.Text, subtitle.Font).Width) / 2;
        canvas.Controls.Add(subtitle);

        var track = new Panel { Location = new Point(118, 282), Size = new Size(324, 4), BackColor = Color.FromArgb(34, 43, 65) };
        _progressFill.Dock = DockStyle.Left;
        _progressFill.Width = 8;
        _progressFill.BackColor = Color.FromArgb(154, 126, 255);
        track.Controls.Add(_progressFill);
        canvas.Controls.Add(track);

        var footer = new Label
        {
            Text = "INITIALIZING NOVA", Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(100, 117, 146), BackColor = Color.Transparent,
            AutoSize = true, Location = new Point(0, 301)
        };
        footer.Left = (ClientSize.Width - TextRenderer.MeasureText(footer.Text, footer.Font).Width) / 2;
        canvas.Controls.Add(footer);

        Shown += (_, _) => _timer.Start();
        _timer.Tick += (_, _) =>
        {
            _elapsed += _timer.Interval;
            if (Opacity < 1) Opacity = Math.Min(1, Opacity + 0.12);
            _progressFill.Width = Math.Min(324, 8 + (int)(316 * Math.Min(1, _elapsed / 900f)));
            if (_elapsed >= 1320) { _timer.Stop(); Close(); }
        };
        FormClosed += (_, _) => _timer.Dispose();
    }

    private sealed class SplashCanvas : Panel
    {
        public SplashCanvas() { DoubleBuffered = true; ResizeRedraw = true; }
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var glow = new SolidBrush(Color.FromArgb(18, 106, 77, 220));
            e.Graphics.FillEllipse(glow, new Rectangle(80, 8, Width - 160, 280));
            using var border = new Pen(Color.FromArgb(48, 113, 99, 211), 1);
            e.Graphics.DrawRectangle(border, new Rectangle(0, 0, Width - 1, Height - 1));
        }
    }
}