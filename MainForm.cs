using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

/// <summary>
/// Original NOVA launch center. The layout is built from responsive WinForms
/// containers; no Voidstrap code, images, themes, or UI resources are used.
/// </summary>
internal sealed partial class MainForm : Form
{
    private static readonly Color BackgroundColor = Color.FromArgb(9, 12, 21);
    private static readonly Color SidebarColor = Color.FromArgb(12, 17, 29);
    private static readonly Color SurfaceColor = Color.FromArgb(17, 24, 39);
    private static readonly Color SurfaceRaisedColor = Color.FromArgb(23, 31, 49);
    private static readonly Color SurfaceHoverColor = Color.FromArgb(34, 43, 65);
    private static readonly Color AccentColor = Color.FromArgb(143, 111, 255);
    private static readonly Color MainTextColor = Color.FromArgb(242, 245, 255);
    private static readonly Color MutedTextColor = Color.FromArgb(145, 159, 184);
    private static readonly Color BorderColor = Color.FromArgb(42, 54, 78);
    private static readonly Color SuccessColor = Color.FromArgb(103, 221, 175);
    private static readonly Color WarningColor = Color.FromArgb(255, 190, 107);

    private readonly AppSettings _settings;
    private readonly Panel _pageHost = new()
    {
        Dock = DockStyle.Fill,
        BackColor = BackgroundColor,
        Margin = Padding.Empty
    };
    private readonly Button _homeNav;
    private readonly Button _appearanceNav;
    private readonly Button _performanceNav;
    private readonly Button _aboutNav;
    private readonly Label _statusLabel;
    private readonly Label _installStatus = new()
    {
        Dock = DockStyle.Fill,
        AutoSize = false,
        TextAlign = ContentAlignment.MiddleLeft,
        Font = new Font("Segoe UI", 11, FontStyle.Bold),
        ForeColor = MainTextColor,
        BackColor = Color.Transparent
    };
    private readonly Label _installDetails = new()
    {
        Dock = DockStyle.Fill,
        AutoSize = false,
        TextAlign = ContentAlignment.TopLeft,
        Font = new Font("Segoe UI", 8.5f),
        ForeColor = MutedTextColor,
        BackColor = Color.Transparent
    };
    private readonly Label _launchFeedback = new()
    {
        Dock = DockStyle.Fill,
        AutoSize = false,
        TextAlign = ContentAlignment.MiddleLeft,
        Font = new Font("Segoe UI", 8.5f),
        ForeColor = Color.FromArgb(194, 204, 225),
        BackColor = Color.Transparent,
        Text = "NOVA готова. Запуск передаётся штатному приложению Roblox."
    };
    private readonly Button _launchButton;
    private readonly System.Windows.Forms.Timer _launchTimer = new() { Interval = 1000 };
    private DateTime _launchDeadlineUtc;
    private bool _launchPending;

    public MainForm(AppSettings settings)
    {
        _settings = settings;

        Text = "NOVA Launcher";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(960, 650);
        Size = new Size(1280, 820);
        BackColor = BackgroundColor;
        ForeColor = MainTextColor;
        Font = new Font("Segoe UI", 9.5f);
        AutoScaleMode = AutoScaleMode.Dpi;
        DoubleBuffered = true;

        _launchButton = MakeAccentButton("ЗАПУСТИТЬ ROBLOX", 210, 46);
        _launchButton.Click += (_, _) => LaunchRoblox();

        var shell = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = BackgroundColor,
            ColumnCount = 2,
            RowCount = 2,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 224));
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        shell.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var topBar = BuildTopBar();
        var sidebar = BuildSidebar(out _homeNav, out _appearanceNav, out _performanceNav,
            out _aboutNav, out _statusLabel);

        shell.Controls.Add(topBar, 0, 0);
        shell.SetColumnSpan(topBar, 2);
        shell.Controls.Add(sidebar, 0, 1);
        shell.Controls.Add(_pageHost, 1, 1);
        Controls.Add(shell);

        _homeNav.Click += (_, _) => ShowDashboard();
        _appearanceNav.Click += (_, _) => ShowAppearance();
        _performanceNav.Click += (_, _) => ShowPerformance();
        _aboutNav.Click += (_, _) => ShowAbout();

        _launchTimer.Tick += LaunchTimerTick;
        FormClosing += (_, _) =>
        {
            _launchTimer.Stop();
            _launchTimer.Dispose();
            _settings.Save();
        };
        Shown += (_, _) =>
        {
            RefreshInstallationStatus();
            if (_settings.CleanOldLogs)
                CleanOldRobloxLogs(showResult: false);
        };

        ApplyAppearance();
        ShowDashboard();
    }

    private Panel BuildTopBar()
    {
        var bar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(13, 18, 31),
            Padding = new Padding(22, 0, 24, 0),
            Margin = Padding.Empty
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var brand = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 17, 0, 0),
            Margin = Padding.Empty
        };
        brand.Controls.Add(new NovaMark { Size = new Size(40, 40), Margin = new Padding(0, 0, 12, 0) });

        var brandText = new Panel { Size = new Size(240, 44), BackColor = Color.Transparent, Margin = Padding.Empty };
        var brandName = MakeLabel("NOVA", 15, FontStyle.Bold, MainTextColor);
        brandName.Dock = DockStyle.Top;
        brandName.Height = 23;
        var brandSubtitle = MakeLabel("ROBLOX LAUNCH CENTER", 7.5f, FontStyle.Bold, MutedTextColor);
        brandSubtitle.Dock = DockStyle.Top;
        brandSubtitle.Height = 18;
        brandText.Controls.Add(brandSubtitle);
        brandText.Controls.Add(brandName);
        brand.Controls.Add(brandText);

        var tags = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(4, 0, 0, 0),
            Padding = new Padding(0, 18, 0, 16)
        };
        tags.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
        tags.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
        tags.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        tags.Controls.Add(MakePill("ORIGINAL NOVA UI", Color.FromArgb(45, 38, 78), Color.FromArgb(205, 190, 255)), 0, 0);
        tags.Controls.Add(MakePill("BETA 0.2.0", Color.FromArgb(28, 61, 58), SuccessColor), 1, 0);

        layout.Controls.Add(brand, 0, 0);
        layout.Controls.Add(tags, 1, 0);
        bar.Controls.Add(layout);
        return bar;
    }

    private Panel BuildSidebar(out Button home, out Button appearance, out Button performance,
        out Button about, out Label status)
    {
        var sidebar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = SidebarColor,
            Padding = new Padding(14, 22, 14, 16),
            Margin = Padding.Empty
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 1,
            RowCount = 7,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));

        var section = MakeLabel("WORKSPACE", 8, FontStyle.Bold, MutedTextColor);
        section.Dock = DockStyle.Fill;
        section.Padding = new Padding(10, 0, 0, 0);
        layout.Controls.Add(section, 0, 0);

        home = MakeNavButton("⌂", "Главная");
        appearance = MakeNavButton("◈", "Внешний вид");
        performance = MakeNavButton("ϟ", "Оптимизация");
        about = MakeNavButton("ⓘ", "О NOVA");
        layout.Controls.Add(home, 0, 1);
        layout.Controls.Add(appearance, 0, 2);
        layout.Controls.Add(performance, 0, 3);
        layout.Controls.Add(about, 0, 4);

        var footer = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        var separator = new Panel
        {
            Dock = DockStyle.Top,
            Height = 1,
            BackColor = BorderColor,
            Margin = new Padding(0, 0, 0, 9)
        };
        status = MakeLabel("●  READY", 8, FontStyle.Bold, SuccessColor);
        status.Dock = DockStyle.Fill;
        status.Padding = new Padding(8, 0, 0, 0);
        footer.Controls.Add(status);
        footer.Controls.Add(separator);
        layout.Controls.Add(footer, 0, 6);

        var spacer = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        layout.Controls.Add(spacer, 0, 5);

        sidebar.Controls.Add(layout);
        return sidebar;
    }

    private static Button MakeNavButton(string icon, string text)
    {
        var button = new Button
        {
            Text = $"{icon}    {text}",
            Dock = DockStyle.Fill,
            Height = 44,
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(13, 0, 8, 0),
            Margin = new Padding(0, 2, 0, 2),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = Color.Transparent,
            ForeColor = MutedTextColor,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = SurfaceHoverColor;
        return button;
    }

    private void SetActiveNavigation(Button active)
    {
        foreach (var button in new[] { _homeNav, _appearanceNav, _performanceNav, _aboutNav })
        {
            bool selected = button == active;
            button.BackColor = selected ? Color.FromArgb(48, 42, 82) : Color.Transparent;
            button.ForeColor = selected ? Color.White : MutedTextColor;
        }
    }

}