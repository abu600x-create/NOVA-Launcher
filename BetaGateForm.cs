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
internal sealed class BetaGateForm : Form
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
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1000, 640);
        MinimumSize = new Size(900, 580);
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

        var mark = new NovaMark { Location = new Point(42, 18), Size = new Size(36, 36) };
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
        eyebrow.Location = new Point(4, 68);
        eyebrow.AutoSize = true;

        var title = MakeLabel("Твоё игровое\nпространство.\nТвоя NOVA.", 32, FontStyle.Bold, Color.FromArgb(246, 247, 255));
        title.Location = new Point(0, 108);
        title.Size = new Size(420, 150);

        var description = MakeLabel(
            "Мы создаём собственный инструмент для Roblox —\nс отдельным интерфейсом, настройками и логикой.\nБез чужих оболочек и непонятных модификаций.",
            9.5f,
            FontStyle.Regular,
            Color.FromArgb(151, 165, 190));
        description.Location = new Point(3, 278);
        description.Size = new Size(410, 70);

        var chipOne = MakeChip("✦   ORIGINAL NOVA UI", 2, 382, 158);
        var chipTwo = MakeChip("⚡   QUICK ACCESS", 170, 382, 146);
        var chipThree = MakeChip("◈   SAFE TOOLING", 2, 428, 146);

        var projectLine = MakeLabel("BUILT FROM ZERO  /  NOVA PROJECT", 7.5f, FontStyle.Bold, Color.FromArgb(91, 108, 139));
        projectLine.Location = new Point(4, 510);
        projectLine.AutoSize = true;

        panel.Controls.Add(eyebrow);
        panel.Controls.Add(title);
        panel.Controls.Add(description);
        panel.Controls.Add(chipOne);
        panel.Controls.Add(chipTwo);
        panel.Controls.Add(chipThree);
        panel.Controls.Add(projectLine);
        return panel;
    }

    private Panel BuildAccessCardHost()
    {
        var host = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        var card = new GateCard
        {
            Size = new Size(414, 452),
            Anchor = AnchorStyles.None,
            Location = new Point(0, 0)
        };
        host.Controls.Add(card);

        void CenterCard()
        {
            card.Location = new Point(
                Math.Max(0, (host.ClientSize.Width - card.Width) / 2),
                Math.Max(0, (host.ClientSize.Height - card.Height) / 2));
        }
        host.Resize += (_, _) => CenterCard();
        Shown += (_, _) => CenterCard();

        var badge = MakeLabel("✦   BETA ACCESS", 8.5f, FontStyle.Bold, Color.FromArgb(193, 180, 255));
        badge.Location = new Point(34, 32);
        badge.AutoSize = true;

        var heading = MakeLabel("Добро пожаловать", 22, FontStyle.Bold, Color.FromArgb(244, 246, 255));
        heading.Location = new Point(32, 79);
        heading.AutoSize = true;

        var explanation = MakeLabel("Введи beta-ключ, чтобы продолжить.\nДоступ открыт участникам тестирования.", 9, FontStyle.Regular, Color.FromArgb(145, 159, 184));
        explanation.Location = new Point(35, 122);
        explanation.Size = new Size(340, 42);

        var keyCaption = MakeLabel("ACCESS KEY", 8, FontStyle.Bold, Color.FromArgb(174, 188, 213));
        keyCaption.Location = new Point(35, 190);
        keyCaption.AutoSize = true;

        var input = new GateCard
        {
            Location = new Point(32, 216),
            Size = new Size(350, 58),
            Radius = 12,
            FillColor = Color.FromArgb(11, 17, 29),
            BorderColor = Color.FromArgb(48, 62, 89)
        };

        _keyBox.BorderStyle = BorderStyle.None;
        _keyBox.BackColor = Color.FromArgb(11, 17, 29);
        _keyBox.ForeColor = Color.FromArgb(244, 246, 255);
        _keyBox.Font = new Font("Segoe UI", 12, FontStyle.Regular);
        _keyBox.UseSystemPasswordChar = true;
        _keyBox.Location = new Point(16, 18);
        _keyBox.Width = 244;
        _keyBox.TabIndex = 0;
        _keyBox.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ValidateKey();
            }
        };

        _revealButton = new Button
        {
            Text = "SHOW",
            Size = new Size(66, 30),
            Location = new Point(270, 13),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(11, 17, 29),
            ForeColor = Color.FromArgb(136, 151, 178),
            Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TabStop = false
        };
        _revealButton.FlatAppearance.BorderSize = 0;
        _revealButton.Click += (_, _) =>
        {
            _keyBox.UseSystemPasswordChar = !_keyBox.UseSystemPasswordChar;
            _revealButton.Text = _keyBox.UseSystemPasswordChar ? "SHOW" : "HIDE";
            _keyBox.Focus();
        };

        input.Controls.Add(_keyBox);
        input.Controls.Add(_revealButton);

        _continueButton = new GateButton("CONTINUE TO NOVA")
        {
            Location = new Point(32, 299),
            Size = new Size(350, 54),
            TabIndex = 1
        };
        _continueButton.Click += (_, _) => ValidateKey();

        _feedback.Text = "Требуется ключ раннего доступа.";
        _feedback.Location = new Point(35, 367);
        _feedback.Size = new Size(342, 25);
        _feedback.AutoSize = false;
        _feedback.Font = new Font("Segoe UI", 8.5f);
        _feedback.ForeColor = Color.FromArgb(145, 159, 184);
        _feedback.BackColor = Color.Transparent;

        var line = new Panel { Location = new Point(34, 407), Size = new Size(346, 1), BackColor = Color.FromArgb(42, 55, 78) };
        var footerLeft = MakeLabel("NOVA LABS", 7.5f, FontStyle.Bold, Color.FromArgb(115, 131, 158));
        footerLeft.Location = new Point(35, 424);
        footerLeft.AutoSize = true;
        var footerRight = MakeLabel("BUILD 0.2.0  /  BETA", 7.5f, FontStyle.Bold, Color.FromArgb(115, 131, 158));
        footerRight.Location = new Point(244, 424);
        footerRight.AutoSize = true;

        card.Controls.Add(badge);
        card.Controls.Add(heading);
        card.Controls.Add(explanation);
        card.Controls.Add(keyCaption);
        card.Controls.Add(input);
        card.Controls.Add(_continueButton);
        card.Controls.Add(_feedback);
        card.Controls.Add(line);
        card.Controls.Add(footerLeft);
        card.Controls.Add(footerRight);
        AcceptButton = _continueButton;

        host.Resize += (_, _) => CenterCard();
        return host;
    }

    private void ValidateKey()
    {
        byte[] entered = SHA256.HashData(Encoding.UTF8.GetBytes(_keyBox.Text));
        byte[] expected = Convert.FromHexString(BetaKeySha256);
        if (CryptographicOperations.FixedTimeEquals(entered, expected))
        {
            DialogResult = DialogResult.OK;
            Close();
            return;
        }

        _feedback.Text = "Ключ не подошёл. Проверь ввод и попробуй снова.";
        _feedback.ForeColor = Color.FromArgb(255, 112, 132);
        _keyBox.Clear();
        _keyBox.Focus();
    }

    private void DragWindow(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        ReleaseCapture();
        SendMessage(Handle, 0xA1, (nint)2, nint.Zero);
    }

    private static Label MakeLabel(string text, float size, FontStyle style, Color color)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            ForeColor = color,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", size, style),
            UseMnemonic = false
        };
    }

    private static Label MakeChip(string text, int x, int y, int width)
    {
        return new Label
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(width, 31),
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(190, 201, 224),
            BackColor = Color.FromArgb(24, 32, 51),
            Font = new Font("Segoe UI", 7.5f, FontStyle.Bold)
        };
    }
}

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
