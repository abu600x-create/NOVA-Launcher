using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

internal sealed partial class BetaGateForm
{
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
            // Keep the card inside the available column on compact windows.
            // Its content fits within 382 px, so a 395 px card retains a safe margin.
            card.Width = Math.Min(414, Math.Max(390, host.ClientSize.Width - 16));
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
        var footerRight = MakeLabel("BUILD 0.4.0  /  BETA", 7.5f, FontStyle.Bold, Color.FromArgb(115, 131, 158));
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