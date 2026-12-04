using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

/// <summary>
/// A clearly separate, top-most NOVA companion window. It does not capture the
/// Roblox screen, read the game process, or modify Roblox.
/// </summary>
internal sealed class AssistantOverlayForm : Form
{
    private const int WmNclButtonDown = 0x00A1;
    private const int HtCaption = 0x0002;

    [DllImport("user32.dll")] private static extern bool ReleaseCapture();
    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr wParam, IntPtr lParam);

    private readonly AppSettings _settings;
    private Panel? _header;
    private readonly FlowLayoutPanel _messages = new()
    {
        Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false,
        AutoScroll = true, BackColor = Color.FromArgb(12, 17, 29), Padding = new Padding(12),
        Margin = Padding.Empty
    };
    private readonly TextBox _input = new()
    {
        Dock = DockStyle.Fill, Multiline = true, AcceptsReturn = true, MaxLength = 4000,
        BackColor = Color.FromArgb(25, 33, 51), ForeColor = Color.White,
        BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 9.5f),
        ScrollBars = ScrollBars.Vertical
    };
    private readonly Button _send = new()
    {
        Text = "ОТПРАВИТЬ", Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat,
        BackColor = Color.FromArgb(226, 220, 255), ForeColor = Color.FromArgb(40, 35, 83),
        Font = new Font("Segoe UI", 8, FontStyle.Bold), Cursor = Cursors.Hand
    };
    private readonly Label _status = new()
    {
        Text = "●  READY", AutoSize = true, ForeColor = Color.FromArgb(103, 221, 175),
        Font = new Font("Segoe UI", 7.5f, FontStyle.Bold), BackColor = Color.Transparent
    };
    private readonly Button _themeButton = new()
    {
        Text = "✦ AURORA", Width = 88, Height = 28, FlatStyle = FlatStyle.Flat,
        BackColor = Color.FromArgb(36, 54, 77), ForeColor = Color.FromArgb(191, 224, 255),
        Font = new Font("Segoe UI", 7.2f, FontStyle.Bold), Cursor = Cursors.Hand
    };
    private readonly Button _settingsButton = new()
    {
        Text = "⚙", Width = 34, Height = 28, FlatStyle = FlatStyle.Flat,
        BackColor = Color.FromArgb(36, 42, 63), ForeColor = Color.White,
        Font = new Font("Segoe UI Symbol", 11), Cursor = Cursors.Hand
    };
    private readonly List<AssistantChatMessage> _history = new();
    private readonly CancellationTokenSource _lifetime = new();
    private bool _isSending;
    private bool _frost;

    public AssistantOverlayForm(AppSettings settings)
    {
        _settings = settings;
        _frost = settings.WinterThemeEnabled;
        Text = "NOVA AI";
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        TopMost = true;
        DoubleBuffered = true;
        Size = new Size(390, 610);
        MinimumSize = new Size(340, 480);
        BackColor = Color.FromArgb(12, 17, 29);
        Icon = AppAssets.GetWindowIcon();

        var outer = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
            BackColor = BackColor, Padding = new Padding(1), Margin = Padding.Empty
        };
        outer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        outer.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        outer.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        outer.RowStyles.Add(new RowStyle(SizeType.Absolute, 116));

        var header = new Panel
        {
            Dock = DockStyle.Fill, BackColor = Color.FromArgb(34, 29, 66),
            Padding = new Padding(12, 8, 10, 8)
        };
        _header = header;
        var brand = new PictureBox
        {
            Image = AppAssets.BrandMark, SizeMode = PictureBoxSizeMode.Zoom,
            Size = new Size(40, 40), Location = new Point(10, 11), BackColor = Color.Transparent
        };
        var title = new Label
        {
            Text = "NOVA AI", Location = new Point(58, 8), Size = new Size(130, 23),
            ForeColor = Color.White, Font = new Font("Segoe UI", 12, FontStyle.Bold),
            BackColor = Color.Transparent
        };
        var subtitle = new Label
        {
            Text = "GAMING COMPANION", Location = new Point(59, 31), Size = new Size(130, 18),
            ForeColor = Color.FromArgb(186, 177, 229), Font = new Font("Segoe UI", 7, FontStyle.Bold),
            BackColor = Color.Transparent
        };
        var headerButtons = new FlowLayoutPanel
        {
            Dock = DockStyle.Right, Width = 160, FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false, BackColor = Color.Transparent, Padding = new Padding(0, 7, 0, 0)
        };
        var close = new Button
        {
            Text = "×", Width = 30, Height = 28, FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(55, 39, 62), ForeColor = Color.White,
            Font = new Font("Segoe UI", 13), Cursor = Cursors.Hand
        };
        close.Click += (_, _) => Hide();
        _settingsButton.Click += (_, _) => ConfigureApiKey();
        _themeButton.Click += (_, _) => ToggleFrost();
        headerButtons.Controls.Add(close);
        headerButtons.Controls.Add(_settingsButton);
        headerButtons.Controls.Add(_themeButton);
        header.Controls.Add(headerButtons);
        header.Controls.Add(subtitle);
        header.Controls.Add(title);
        header.Controls.Add(brand);
        header.MouseDown += DragWindow;
        brand.MouseDown += DragWindow;
        title.MouseDown += DragWindow;
        subtitle.MouseDown += DragWindow;

        var welcome = new Label
        {
            AutoSize = false, Dock = DockStyle.Top, Height = 66,
            Text = "Привет! Я NOVA AI. Помогу с настройками, идеями и вопросами по играм. Я не вижу экран Roblox — отправляй только то, что хочешь обсудить.",
            ForeColor = Color.FromArgb(197, 207, 226), Font = new Font("Segoe UI", 8.5f),
            Padding = new Padding(10), BackColor = Color.FromArgb(21, 28, 44)
        };
        _messages.Controls.Add(welcome);

        var statusPanel = new Panel
        {
            Height = 26, Dock = DockStyle.Top, BackColor = Color.FromArgb(15, 23, 38),
            Padding = new Padding(10, 4, 10, 4)
        };
        _status.Dock = DockStyle.Left;
        statusPanel.Controls.Add(_status);
        _messages.Controls.Add(statusPanel);
        _messages.Controls.SetChildIndex(statusPanel, 0);

        if (!AssistantCredentialStore.HasKey)
            AddMessage("assistant", "Для ответов через ИИ открой ⚙ и добавь собственный OpenAI API key. Ключ хранится зашифрованным на этом Windows-пользователе.");
        else
            _status.Text = "●  API KEY SAVED";

        var composer = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2,
            BackColor = Color.FromArgb(17, 24, 39), Padding = new Padding(10, 8, 10, 8)
        };
        composer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        composer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 94));
        composer.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        composer.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        _send.FlatAppearance.BorderSize = 0;
        _send.Click += async (_, _) => await SendMessageAsync();
        _input.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                await SendMessageAsync();
            }
        };
        composer.Controls.Add(_input, 0, 0);
        composer.Controls.Add(_send, 1, 0);
        var hint = new Label
        {
            Text = "ENTER — SEND   ·   SHIFT+ENTER — NEW LINE   ·   ESC — HIDE",
            Dock = DockStyle.Fill, ForeColor = Color.FromArgb(116, 132, 160),
            Font = new Font("Segoe UI", 6.5f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft
        };
        composer.Controls.Add(hint, 0, 1);
        composer.SetColumnSpan(hint, 2);

        outer.Controls.Add(header, 0, 0);
        outer.Controls.Add(_messages, 0, 1);
        outer.Controls.Add(composer, 0, 2);
        Controls.Add(outer);
        _messages.Resize += (_, _) => ResizeMessageBubbles();

        ApplyFrostTheme();
        FormClosing += (_, e) =>
        {
            _lifetime.Cancel();
            _lifetime.Dispose();
        };
        KeyPreview = true;
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape) Hide();
        };
    }

    public void ShowForGame()
    {
        Screen screen = Screen.FromPoint(Cursor.Position);
        Rectangle area = screen.WorkingArea;
        Location = new Point(Math.Max(area.Left + 8, area.Right - Width - 18), area.Top + 48);
        if (!Visible) Show();
        TopMost = true;
        BringToFront();
        Activate();
        _input.Focus();
    }

    private void DragWindow(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        ReleaseCapture();
        SendMessage(Handle, WmNclButtonDown, new IntPtr(HtCaption), IntPtr.Zero);
    }

    private void ConfigureApiKey()
    {
        using var dialog = new AssistantSettingsDialog();
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            _status.Text = AssistantCredentialStore.HasKey ? "●  API KEY SAVED" : "●  NO API KEY";
            if (!AssistantCredentialStore.HasKey)
                AddMessage("assistant", "Ключ удалён. Чтобы снова пользоваться ИИ, добавь новый через ⚙.");
        }
    }

    private void ToggleFrost()
    {
        _frost = !_frost;
        _settings.WinterThemeEnabled = _frost;
        _settings.Save();
        ApplyFrostTheme();
    }

    private void ApplyFrostTheme()
    {
        Color background = _frost ? Color.FromArgb(9, 20, 34) : Color.FromArgb(12, 17, 29);
        Color header = _frost ? Color.FromArgb(22, 53, 78) : Color.FromArgb(34, 29, 66);
        Color accent = _frost ? Color.FromArgb(193, 231, 255) : Color.FromArgb(226, 220, 255);
        Color accentText = _frost ? Color.FromArgb(25, 51, 72) : Color.FromArgb(40, 35, 83);
        BackColor = background;
        _messages.BackColor = background;
        if (_header is not null) _header.BackColor = header;
        _themeButton.Text = _frost ? "❄ FROST ON" : "✦ AURORA";
        _themeButton.BackColor = _frost ? Color.FromArgb(36, 54, 77) : Color.FromArgb(36, 42, 63);
        _themeButton.ForeColor = _frost ? Color.FromArgb(191, 224, 255) : Color.FromArgb(218, 198, 255);
        _send.BackColor = accent;
        _send.ForeColor = accentText;
        Invalidate(true);
    }

    private void AddMessage(string role, string content)
    {
        if (string.IsNullOrWhiteSpace(content) || IsDisposed) return;
        bool user = role == "user";
        var bubble = new Panel
        {
            Width = Math.Max(250, _messages.ClientSize.Width - 38),
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = user ? Color.FromArgb(44, 39, 76) : Color.FromArgb(22, 31, 48),
            Margin = new Padding(user ? 24 : 0, 5, user ? 0 : 24, 5),
            Padding = new Padding(10)
        };
        var label = new Label
        {
            AutoSize = true, MaximumSize = new Size(Math.Max(180, bubble.Width - 26), 0),
            Text = content, ForeColor = user ? Color.White : Color.FromArgb(214, 224, 242),
            Font = new Font("Segoe UI", 8.8f), BackColor = Color.Transparent
        };
        bubble.Controls.Add(label);
        _messages.Controls.Add(bubble);
        _messages.ScrollControlIntoView(bubble);
    }

    private void ResizeMessageBubbles()
    {
        int width = Math.Max(250, _messages.ClientSize.Width - 38);
        foreach (Control control in _messages.Controls)
        {
            if (control is Panel panel && panel.Controls.Count > 0 && panel.Controls[0] is Label label)
            {
                panel.Width = width;
                label.MaximumSize = new Size(Math.Max(180, width - 26), 0);
            }
        }
    }

    private async Task SendMessageAsync()
    {
        if (_isSending) return;
        string message = _input.Text.Trim();
        if (message.Length == 0) return;

        string? key = AssistantCredentialStore.Read();
        if (string.IsNullOrWhiteSpace(key))
        {
            AddMessage("assistant", "Сначала добавь OpenAI API key через кнопку ⚙. Без ключа я не могу подключиться к модели.");
            ConfigureApiKey();
            return;
        }

        _input.Clear();
        _history.Add(new AssistantChatMessage("user", message));
        AddMessage("user", message);
        _isSending = true;
        _send.Enabled = false;
        _send.Text = "…";
        _status.Text = "●  THINKING";
        try
        {
            string answer = await OpenAiAssistantClient.SendAsync(key, _history, _lifetime.Token);
            _history.Add(new AssistantChatMessage("assistant", answer));
            if (_history.Count > 16) _history.RemoveRange(0, _history.Count - 16);
            AddMessage("assistant", answer);
            _status.Text = "●  READY";
        }
        catch (OperationCanceledException)
        {
            if (!IsDisposed) _status.Text = "●  CANCELLED";
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                AddMessage("assistant", "Не удалось получить ответ от ИИ.\n" + ex.Message);
                _status.Text = "●  API ERROR";
            }
        }
        finally
        {
            if (!IsDisposed)
            {
                _isSending = false;
                _send.Enabled = true;
                _send.Text = "ОТПРАВИТЬ";
                _input.Focus();
            }
        }
    }
}