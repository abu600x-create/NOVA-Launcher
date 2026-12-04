using System;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

internal sealed class AssistantSettingsDialog : Form
{
    private readonly TextBox _apiKey = new()
    {
        Dock = DockStyle.Fill, UseSystemPasswordChar = true, BorderStyle = BorderStyle.FixedSingle,
        BackColor = Color.FromArgb(25, 33, 51), ForeColor = Color.White, Font = new Font("Segoe UI", 10)
    };

    public AssistantSettingsDialog()
    {
        Text = "NOVA AI settings";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        BackColor = MainForm.BackgroundColor;
        ForeColor = MainForm.MainTextColor;
        ClientSize = new Size(480, 284);
        Icon = AppAssets.GetWindowIcon();

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6,
            Padding = new Padding(22), BackColor = MainForm.BackgroundColor
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var title = new Label
        {
            Text = "ПОДКЛЮЧЕНИЕ NOVA AI", Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleLeft
        };
        var description = new Label
        {
            Text = "Вставь свой OpenAI API key. NOVA хранит его через Windows DPAPI — в открытом виде ключ в settings.json не записывается.",
            Dock = DockStyle.Fill, Font = new Font("Segoe UI", 8.5f),
            ForeColor = MainForm.MutedTextColor, TextAlign = ContentAlignment.MiddleLeft
        };
        _apiKey.PlaceholderText = AssistantCredentialStore.HasKey
            ? "Ключ уже сохранён. Введи новый, чтобы заменить."
            : "sk-...";
        var billing = new Label
        {
            Text = "Отправляется только текст чата. API usage оплачивается отдельно от ChatGPT.",
            Dock = DockStyle.Fill, Font = new Font("Segoe UI", 8),
            ForeColor = Color.FromArgb(139, 158, 190), TextAlign = ContentAlignment.MiddleLeft
        };

        var create = new LinkLabel
        {
            Text = "Создать API key на platform.openai.com",
            Dock = DockStyle.Fill, LinkColor = Color.FromArgb(183, 166, 255),
            ActiveLinkColor = Color.White, TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 8.5f)
        };
        create.LinkClicked += (_, _) =>
        {
            try { Process.Start(new ProcessStartInfo("https://platform.openai.com/api-keys") { UseShellExecute = true }); }
            catch { }
        };

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false, BackColor = Color.Transparent
        };
        var save = new Button
        {
            Text = "СОХРАНИТЬ", Width = 112, Height = 34, FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(226, 220, 255), ForeColor = Color.FromArgb(40, 35, 83),
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold)
        };
        save.FlatAppearance.BorderSize = 0;
        save.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(_apiKey.Text))
            {
                if (!AssistantCredentialStore.HasKey)
                {
                    MessageBox.Show("Сначала вставь API key.", "NOVA AI", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            try
            {
                AssistantCredentialStore.Save(_apiKey.Text);
                _apiKey.Clear();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось безопасно сохранить ключ.\n" + ex.Message,
                    "NOVA AI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };

        var remove = new Button
        {
            Text = "УДАЛИТЬ КЛЮЧ", Width = 112, Height = 34, FlatStyle = FlatStyle.Flat,
            BackColor = MainForm.SurfaceRaisedColor, ForeColor = MainForm.MutedTextColor,
            Font = new Font("Segoe UI", 8, FontStyle.Bold)
        };
        remove.FlatAppearance.BorderColor = MainForm.BorderColor;
        remove.Click += (_, _) =>
        {
            AssistantCredentialStore.Delete();
            _apiKey.Clear();
            _apiKey.PlaceholderText = "sk-...";
            DialogResult = DialogResult.OK;
            Close();
        };

        buttons.Controls.Add(save);
        buttons.Controls.Add(remove);
        layout.Controls.Add(title, 0, 0);
        layout.Controls.Add(description, 0, 1);
        layout.Controls.Add(_apiKey, 0, 2);
        layout.Controls.Add(billing, 0, 3);
        layout.Controls.Add(create, 0, 4);
        layout.Controls.Add(buttons, 0, 5);
        Controls.Add(layout);
    }
}