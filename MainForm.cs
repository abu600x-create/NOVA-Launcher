using System;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

/// <summary>Original NOVA desktop shell. No third-party launcher UI or resources are used.</summary>
internal sealed partial class MainForm : Form
{
    internal static readonly Color BackgroundColor = Color.FromArgb(8, 12, 22);
    internal static readonly Color SidebarColor = Color.FromArgb(10, 15, 27);
    internal static readonly Color SurfaceColor = Color.FromArgb(17, 24, 39);
    internal static readonly Color SurfaceRaisedColor = Color.FromArgb(23, 31, 49);
    internal static readonly Color SurfaceHoverColor = Color.FromArgb(33, 43, 65);
    internal static readonly Color AccentColor = Color.FromArgb(151, 119, 255);
    internal static readonly Color MainTextColor = Color.FromArgb(244, 246, 255);
    internal static readonly Color MutedTextColor = Color.FromArgb(148, 162, 188);
    internal static readonly Color BorderColor = Color.FromArgb(39, 52, 76);
    internal static readonly Color SuccessColor = Color.FromArgb(101, 222, 174);
    internal static readonly Color WarningColor = Color.FromArgb(255, 190, 107);

    private readonly AppSettings _settings;
    private readonly Panel _pageHost = new() { Dock = DockStyle.Fill, BackColor = BackgroundColor, Margin = Padding.Empty };
    private readonly Button _homeNav;
    private readonly Button _appearanceNav;
    private readonly Button _performanceNav;
    private readonly Button _aboutNav;
    private readonly Label _statusLabel;
    private readonly Label _installStatus = new()
    {
        Dock = DockStyle.Fill, AutoSize = false, TextAlign = ContentAlignment.MiddleLeft,
        Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = MainTextColor, BackColor = Color.Transparent
    };
    private readonly Label _installDetails = new()
    {
        Dock = DockStyle.Fill, AutoSize = false, TextAlign = ContentAlignment.TopLeft,
        Font = new Font("Segoe UI", 8.5f), ForeColor = MutedTextColor, BackColor = Color.Transparent
    };
    private readonly Label _launchFeedback = new()
    {
        Dock = DockStyle.Fill, AutoSize = false, TextAlign = ContentAlignment.MiddleLeft,
        Font = new Font("Segoe UI", 8.5f), ForeColor = Color.FromArgb(194, 204, 225),
        BackColor = Color.Transparent, Text = "NOVA готова. Проверяю установку Roblox Player."
    };
    private readonly Button _launchButton;
    private readonly ProgressBar _installProgress = new()
    {
        Dock = DockStyle.Fill, Style = ProgressBarStyle.Continuous, Visible = false,
        Minimum = 0, Maximum = 100, Height = 6
    };
    private readonly System.Windows.Forms.Timer _launchTimer = new() { Interval = 1000 };
    private DateTime _launchDeadlineUtc;
    private bool _launchPending;
    private bool _isInstalling;
    private CancellationTokenSource? _installCancellation;
    private AssistantOverlayForm? _assistantOverlay;
    private bool _assistantHotkeyRegistered;

    private const int AssistantHotkeyId = 0x4E4F;
    private const int WmHotkey = 0x0312;
    private const uint ModControl = 0x0002;
    private const uint ModShift = 0x0004;
    private const uint VkSpace = 0x20;

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr window, int id, uint modifiers, uint virtualKey);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr window, int id);

    public MainForm(AppSettings settings)
    {
        _settings = settings;
        Text = "NOVA Launcher";
        Icon = AppAssets.GetWindowIcon();
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(960, 650);
        Size = new Size(1320, 860);
        BackColor = BackgroundColor;
        ForeColor = MainTextColor;
        Font = new Font("Segoe UI", 9.5f);
        AutoScaleMode = AutoScaleMode.Dpi;
        DoubleBuffered = true;

        _launchButton = MakeAccentButton("ЗАПУСТИТЬ ROBLOX", 230, 48);
        _launchButton.Dock = DockStyle.Fill;
        _launchButton.Click += (_, _) => LaunchRoblox();

        var shell = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, BackColor = BackgroundColor, ColumnCount = 2,
            RowCount = 1, Margin = Padding.Empty, Padding = Padding.Empty
        };
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 236));
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var sidebar = BuildSidebar(out _homeNav, out _appearanceNav, out _performanceNav,
            out _aboutNav, out _statusLabel);
        var workspace = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, BackColor = BackgroundColor, ColumnCount = 1,
            RowCount = 2, Margin = Padding.Empty, Padding = Padding.Empty
        };
        workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        workspace.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        workspace.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        workspace.Controls.Add(BuildTopBar(), 0, 0);
        workspace.Controls.Add(_pageHost, 0, 1);
        shell.Controls.Add(sidebar, 0, 0);
        shell.Controls.Add(workspace, 1, 0);
        Controls.Add(shell);

        _homeNav.Click += (_, _) => ShowDashboard();
        _appearanceNav.Click += (_, _) => ShowAppearance();
        _performanceNav.Click += (_, _) => ShowPerformance();
        _aboutNav.Click += (_, _) => ShowAbout();

        _launchTimer.Tick += LaunchTimerTick;
        FormClosing += (_, _) =>
        {
            _installCancellation?.Cancel();
            _assistantOverlay?.Close();
            _assistantOverlay = null;
            _launchTimer.Stop();
            _launchTimer.Dispose();
            _settings.Save();
        };
        Shown += (_, _) =>
        {
            RefreshInstallationStatus();
            if (_settings.CleanOldLogs) CleanOldRobloxLogs(showResult: false);
        };
        ApplyAppearance();
        ShowDashboard();
    }


    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        _assistantHotkeyRegistered = RegisterHotKey(
            Handle, AssistantHotkeyId, ModControl | ModShift, VkSpace);
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        if (_assistantHotkeyRegistered)
        {
            UnregisterHotKey(Handle, AssistantHotkeyId);
            _assistantHotkeyRegistered = false;
        }
        base.OnHandleDestroyed(e);
    }

    protected override void WndProc(ref Message message)
    {
        if (message.Msg == WmHotkey && message.WParam.ToInt32() == AssistantHotkeyId)
        {
            ToggleAssistantOverlay();
            return;
        }
        base.WndProc(ref message);
    }

    private Panel BuildTopBar()
    {
        var bar = new Panel
        {
            Dock = DockStyle.Fill, BackColor = Color.FromArgb(12, 18, 31),
            Padding = new Padding(30, 0, 28, 0), Margin = Padding.Empty
        };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
            BackColor = Color.Transparent, Margin = Padding.Empty, Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var intro = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
            BackColor = Color.Transparent, Margin = Padding.Empty, Padding = new Padding(0, 14, 0, 12)
        };
        intro.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        intro.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
        intro.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
        var title = MakeLabel("LAUNCH CENTER", 10, FontStyle.Bold, MainTextColor);
        title.Dock = DockStyle.Fill;
        var subtitle = MakeLabel("ТВОЯ ИГРА. ТВОИ ПРАВИЛА.", 7.5f, FontStyle.Bold, MutedTextColor);
        subtitle.Dock = DockStyle.Fill;
        intro.Controls.Add(title, 0, 0);
        intro.Controls.Add(subtitle, 0, 1);

        var right = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false,
            BackColor = Color.Transparent, Padding = new Padding(0, 22, 0, 18), Margin = Padding.Empty
        };
        var assistantButton = MakeSecondaryButton("NOVA AI  ↗", 104, 30);
        assistantButton.Margin = new Padding(6, 0, 0, 0);
        assistantButton.Click += (_, _) => ShowAssistantOverlay();
        right.Controls.Add(assistantButton);
        right.Controls.Add(MakePill("BETA 0.6.0", Color.FromArgb(43, 35, 75), Color.FromArgb(210, 194, 255)));
        right.Controls.Add(MakePill("●  LAUNCHER READY", Color.FromArgb(24, 55, 49), SuccessColor));
        layout.Controls.Add(intro, 0, 0);
        layout.Controls.Add(right, 1, 0);
        bar.Controls.Add(layout);
        return bar;
    }

    private Panel BuildSidebar(out Button home, out Button appearance, out Button performance,
        out Button about, out Label status)
    {
        var sidebar = new Panel
        {
            Dock = DockStyle.Fill, BackColor = SidebarColor,
            Padding = new Padding(16, 20, 16, 16), Margin = Padding.Empty
        };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 9,
            BackColor = Color.Transparent, Margin = Padding.Empty, Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 1));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));

        var brand = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
            BackColor = Color.Transparent, Margin = new Padding(2, 0, 0, 0), Padding = Padding.Empty
        };
        brand.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 62));
        brand.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        brand.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var logo = new PictureBox
        {
            Image = AppAssets.BrandMark, SizeMode = PictureBoxSizeMode.Zoom,
            Dock = DockStyle.Fill, BackColor = Color.Transparent, Margin = new Padding(0, 4, 8, 4)
        };
        var brandText = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
            BackColor = Color.Transparent, Margin = Padding.Empty, Padding = new Padding(0, 13, 0, 10)
        };
        brandText.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        brandText.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
        brandText.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
        var name = MakeLabel("NOVA", 17, FontStyle.Bold, MainTextColor);
        name.Dock = DockStyle.Fill;
        var tagline = MakeLabel("GAME LAUNCHER", 7, FontStyle.Bold, MutedTextColor);
        tagline.Dock = DockStyle.Fill;
        brandText.Controls.Add(name, 0, 0);
        brandText.Controls.Add(tagline, 0, 1);
        brand.Controls.Add(logo, 0, 0);
        brand.Controls.Add(brandText, 1, 0);
        layout.Controls.Add(brand, 0, 0);

        layout.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = BorderColor, Margin = new Padding(2, 0, 2, 0) }, 0, 1);
        var section = MakeLabel("РАБОЧЕЕ ПРОСТРАНСТВО", 7, FontStyle.Bold, MutedTextColor);
        section.Dock = DockStyle.Fill;
        section.TextAlign = ContentAlignment.MiddleLeft;
        section.Padding = new Padding(8, 0, 0, 0);
        layout.Controls.Add(section, 0, 2);

        home = MakeNavButton("⌂", "Обзор");
        appearance = MakeNavButton("◈", "Внешний вид");
        performance = MakeNavButton("ϟ", "Оптимизация");
        about = MakeNavButton("ⓘ", "О проекте");
        layout.Controls.Add(home, 0, 3);
        layout.Controls.Add(appearance, 0, 4);
        layout.Controls.Add(performance, 0, 5);
        layout.Controls.Add(about, 0, 6);

        var footer = new NovaCard
        {
            Dock = DockStyle.Fill, Radius = 14, FillColor = Color.FromArgb(16, 25, 38),
            BorderColor = BorderColor, Padding = new Padding(12, 9, 12, 7), Margin = new Padding(0, 4, 0, 0)
        };
        var footerLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
            BackColor = Color.Transparent, Margin = Padding.Empty, Padding = Padding.Empty
        };
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        footerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        footerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        status = MakeLabel("●  READY", 8, FontStyle.Bold, SuccessColor);
        status.Dock = DockStyle.Fill;
        var footerText = MakeLabel("NOVA DESKTOP  /  0.6.0", 6.8f, FontStyle.Bold, MutedTextColor);
        footerText.Dock = DockStyle.Fill;
        footerLayout.Controls.Add(status, 0, 0);
        footerLayout.Controls.Add(footerText, 0, 1);
        footer.Controls.Add(footerLayout);
        layout.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent }, 0, 7);
        layout.Controls.Add(footer, 0, 8);
        sidebar.Controls.Add(layout);
        return sidebar;
    }

    private static Button MakeNavButton(string icon, string text)
    {
        var button = new Button
        {
            Text = $"{icon}    {text}", Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 8, 0),
            Margin = new Padding(0, 2, 0, 2), Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
            BackColor = Color.Transparent, ForeColor = MutedTextColor, Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false, TabStop = false
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = SurfaceHoverColor;
        return button;
    }

    private static Control MakePill(string text, Color background, Color foreground) =>
        new NovaPill(text, background, foreground) { Size = new Size(124, 30), Margin = new Padding(6, 0, 0, 0) };

    private void SetActiveNavigation(Button active)
    {
        foreach (var button in new[] { _homeNav, _appearanceNav, _performanceNav, _aboutNav })
        {
            bool selected = button == active;
            button.BackColor = selected ? Color.FromArgb(48, 39, 82) : Color.Transparent;
            button.ForeColor = selected ? Color.White : MutedTextColor;
            button.FlatAppearance.BorderColor = AccentColor;
            button.FlatAppearance.BorderSize = selected ? 1 : 0;
            button.FlatAppearance.MouseOverBackColor = selected
                ? Color.FromArgb(56, 45, 98)
                : SurfaceHoverColor;
        }
    }

    internal bool DashboardSharedControlsAvailable =>
        IsInPageHost(_launchButton) &&
        IsInPageHost(_installStatus) &&
        IsInPageHost(_installDetails) &&
        IsInPageHost(_launchFeedback) &&
        IsInPageHost(_installProgress);

    private bool IsInPageHost(Control control)
    {
        if (control.IsDisposed) return false;

        for (Control? current = control; current is not null; current = current.Parent)
        {
            if (ReferenceEquals(current, _pageHost))
                return true;
        }

        return false;
    }

    internal void NavigateForLayoutTest(string page)
    {
        switch (page)
        {
            case "home": ShowDashboard(); break;
            case "appearance": ShowAppearance(); break;
            case "performance": ShowPerformance(); break;
            case "about": ShowAbout(); break;
            default: throw new ArgumentOutOfRangeException(nameof(page));
        }
    }
}