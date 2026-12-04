using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

/// <summary>
/// Original NOVA beta access screen. All visuals are drawn by this project;
/// no external launcher assets or third-party UI source is used.
/// </summary>
internal sealed partial class BetaGateForm : Form
{
    // This is a local beta gate, not server-side authentication.
    // A real production access system must validate keys on a server.
    private const string BetaKeySha256 = "639181FD63CBAD6E274ECD205B79F5C3E7C11971CAC617EE8BDDCAC6E79B20E7";

    private readonly TextBox _keyBox = new();
    private readonly Label _feedback = new();
    private GateButton _continueButton = null!;
    private Button _revealButton = null!;

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern nint SendMessage(nint hWnd, int msg, nint wParam, nint lParam);

    public BetaGateForm()
    {
        Text = "NOVA / Beta Access";
        Icon = AppAssets.GetWindowIcon();
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1000, 640);
        MinimumSize = new Size(960, 600);
        BackColor = Color.FromArgb(8, 11, 19);
        ForeColor = Color.FromArgb(241, 244, 255);
        Font = new Font("Segoe UI", 9.5f);
        KeyPreview = true;
        DoubleBuffered = true;

        var canvas = new GateCanvas { Dock = DockStyle.Fill };
        canvas.MouseDown += DragWindow;
        Controls.Add(canvas);

        var header = BuildHeader();
        var main = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Padding = new Padding(46, 22, 46, 30),
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty
        };
        main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
        main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        canvas.Controls.Add(main);
        canvas.Controls.Add(header);

        main.Controls.Add(BuildWelcomePanel(), 0, 0);
        main.Controls.Add(BuildAccessCardHost(), 1, 0);

        AcceptButton = _continueButton;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private Panel BuildHeader()
    {
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 72,
            BackColor = Color.Transparent
        };
        header.MouseDown += DragWindow;

        var mark = new PictureBox
        {
            Location = new Point(38, 13),
            Size = new Size(48, 48),
            Image = AppAssets.BrandMark,
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.Transparent
        };
        var wordmark = MakeLabel("NOVA", 13, FontStyle.Bold, Color.FromArgb(245, 247, 255));
        wordmark.Location = new Point(89, 15);
        wordmark.AutoSize = true;

        var subtitle = MakeLabel("ROBLOX TOOLKIT", 7.5f, FontStyle.Bold, Color.FromArgb(129, 144, 171));
        subtitle.Location = new Point(90, 38);
        subtitle.AutoSize = true;

        var environment = MakeLabel("●  PRIVATE BETA", 8, FontStyle.Bold, Color.FromArgb(91, 220, 170));
        environment.AutoSize = true;
        environment.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        environment.Location = new Point(Width - 196, 27);
        header.Resize += (_, _) => environment.Location = new Point(header.Width - 200, 27);

        var close = new Button
        {
            Text = "×",
            Size = new Size(38, 34),
            Location = new Point(header.Width - 54, 18),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(159, 171, 194),
            Font = new Font("Segoe UI", 17),
            Cursor = Cursors.Hand,
            TabStop = false
        };
        close.FlatAppearance.BorderSize = 0;
        close.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 34, 52);
        close.Click += (_, _) => Close();

        header.Controls.Add(mark);
        header.Controls.Add(wordmark);
        header.Controls.Add(subtitle);
        header.Controls.Add(environment);
        header.Controls.Add(close);
        return header;
    }

    private static Panel BuildWelcomePanel()
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

        var eyebrow = MakeLabel("A NEW WAY TO START", 8.5f, FontStyle.Bold, Color.FromArgb(184, 169, 255));
        eyebrow.Location = new Point(4, 42);
        eyebrow.AutoSize = true;

        var title = MakeLabel("Твоё игровое\nпространство.\nТвоя NOVA.", 32, FontStyle.Bold, Color.FromArgb(246, 247, 255));
        title.Location = new Point(0, 82);
        title.Size = new Size(420, 142);

        var description = MakeLabel(
            "Мы создаём собственный инструмент для Roblox —\nс отдельным интерфейсом, настройками и логикой.\nБез чужих оболочек и непонятных модификаций.",
            9.5f,
            FontStyle.Regular,
            Color.FromArgb(151, 165, 190));
        description.Location = new Point(3, 232);
        description.Size = new Size(410, 76);

        var chipOne = MakeChip("✦   ORIGINAL NOVA UI", 2, 326, 158);
        var chipTwo = MakeChip("⚡   QUICK ACCESS", 170, 326, 146);
        var chipThree = MakeChip("◈   SAFE TOOLING", 2, 366, 146);

        var projectLine = MakeLabel("BUILT FROM ZERO  /  NOVA PROJECT", 7.5f, FontStyle.Bold, Color.FromArgb(91, 108, 139));
        projectLine.AutoSize = true;
        projectLine.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        projectLine.Location = new Point(4, Math.Max(0, panel.ClientSize.Height - 24));
        panel.Resize += (_, _) => projectLine.Location = new Point(4, Math.Max(0, panel.ClientSize.Height - 24));

        panel.Controls.Add(eyebrow);
        panel.Controls.Add(title);
        panel.Controls.Add(description);
        panel.Controls.Add(chipOne);
        panel.Controls.Add(chipTwo);
        panel.Controls.Add(chipThree);
        panel.Controls.Add(projectLine);
        return panel;
    }

}