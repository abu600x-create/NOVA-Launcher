using System;
using System.Diagnostics;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var betaGate = new BetaGateForm();
        if (betaGate.ShowDialog() != DialogResult.OK)
            return;
        Application.Run(new MainForm(AppSettings.Load()));
    }
}

internal sealed class AppSettings
{
    public string FontFamily { get; set; } = "Segoe UI";
    public string CursorStyle { get; set; } = "Стандартный";
    public int FpsHint { get; set; } = 144;
    public bool ReduceLauncherEffects { get; set; }
    public bool CleanOldLogs { get; set; }

    private static string SettingsDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "NovaRobloxLauncher");

    private static string SettingsPath => Path.Combine(SettingsDirectory, "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (!File.Exists(SettingsPath))
                return new AppSettings();

            return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(SettingsPath))
                   ?? new AppSettings();
        }
        catch
        {
            return new AppSettings();
        }
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(SettingsDirectory);
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(this,
                new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось сохранить настройки.\n{ex.Message}",
                "NOVA Launcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}

internal sealed class MainForm : Form
{
    private static readonly Color BackgroundColor = Color.FromArgb(13, 16, 25);
    private static readonly Color SurfaceColor = Color.FromArgb(21, 26, 39);
    private static readonly Color SurfaceLightColor = Color.FromArgb(29, 36, 53);
    private static readonly Color AccentColor = Color.FromArgb(117, 92, 255);
    private static readonly Color MainTextColor = Color.FromArgb(240, 242, 250);
    private static readonly Color MutedTextColor = Color.FromArgb(150, 160, 181);

    private readonly AppSettings _settings;
    private readonly Panel _pageHost = new() { Dock = DockStyle.Fill, BackColor = BackgroundColor };
    private readonly Button _homeNav;
    private readonly Button _appearanceNav;
    private readonly Button _performanceNav;
    private readonly Label _statusLabel;

    public MainForm(AppSettings settings)
    {
        _settings = settings;

        Text = "NOVA Launcher";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(980, 650);
        Size = new Size(1120, 740);
        BackColor = BackgroundColor;
        ForeColor = MainTextColor;
        Font = new Font("Segoe UI", 9.5f);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = BackgroundColor,
            ColumnCount = 2,
            RowCount = 2,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 224));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var topBar = BuildTopBar();
        var sidebar = BuildSidebar(out _homeNav, out _appearanceNav, out _performanceNav, out _statusLabel);

        layout.Controls.Add(topBar, 0, 0);
        layout.SetColumnSpan(topBar, 2);
        layout.Controls.Add(sidebar, 0, 1);
        layout.Controls.Add(_pageHost, 1, 1);
        Controls.Add(layout);

        _homeNav.Click += (_, _) => ShowDashboard();
        _appearanceNav.Click += (_, _) => ShowAppearance();
        _performanceNav.Click += (_, _) => ShowPerformance();

        ApplyAppearance();
        ShowDashboard();

        Shown += (_, _) =>
        {
            if (_settings.CleanOldLogs)
                CleanOldRobloxLogs(showResult: false);
        };

        FormClosing += (_, _) => _settings.Save();
    }

    private Panel BuildTopBar()
    {
        var bar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(17, 21, 33),
            Padding = new Padding(24, 0, 24, 0)
        };

        var logo = new Panel
        {
            Size = new Size(38, 38),
            Location = new Point(24, 17),
            BackColor = AccentColor
        };
        logo.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new LinearGradientBrush(logo.ClientRectangle,
                Color.FromArgb(143, 111, 255), Color.FromArgb(74, 115, 255), 35f);
            using var path = RoundedRect(new Rectangle(0, 0, logo.Width - 1, logo.Height - 1), 11);
            e.Graphics.FillPath(brush, path);
            using var font = new Font("Segoe UI", 16, FontStyle.Bold);
            TextRenderer.DrawText(e.Graphics, "N", font, logo.ClientRectangle,
                Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };

        var brand = MakeLabel("NOVA", 15, FontStyle.Bold, MainTextColor);
        brand.Location = new Point(73, 14);
        brand.AutoSize = true;
        var subtitle = MakeLabel("ROBLOX LAUNCHER  /  PROTOTYPE", 8.5f, FontStyle.Bold, MutedTextColor);
        subtitle.Location = new Point(74, 39);
        subtitle.AutoSize = true;

        var build = MakeLabel("BUILD 0.1.0", 8.5f, FontStyle.Bold, MutedTextColor);
        build.AutoSize = true;
        build.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        build.Location = new Point(Width - 150, 28);
        bar.Resize += (_, _) => build.Location = new Point(bar.Width - 140, 28);

        bar.Controls.Add(logo);
        bar.Controls.Add(brand);
        bar.Controls.Add(subtitle);
        bar.Controls.Add(build);
        return bar;
    }

    private Panel BuildSidebar(out Button home, out Button appearance, out Button performance, out Label status)
    {
        var sidebar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(17, 21, 33),
            Padding = new Padding(16, 24, 16, 18)
        };

        var section = MakeLabel("WORKSPACE", 8.5f, FontStyle.Bold, MutedTextColor);
        section.Location = new Point(18, 18);
        section.AutoSize = true;

        home = MakeNavButton("⌂     Главная", true);
        appearance = MakeNavButton("◈     Внешний вид", false);
        performance = MakeNavButton("⚡     Оптимизация", false);

        home.Location = new Point(12, 52);
        appearance.Location = new Point(12, 106);
        performance.Location = new Point(12, 160);

        var divider = new Panel
        {
            BackColor = Color.FromArgb(39, 46, 64),
            Height = 1,
            Location = new Point(16, 230),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };

        var statusLabel = MakeLabel("●  READY", 8.5f, FontStyle.Bold, Color.FromArgb(104, 214, 165));
        status = statusLabel;
        statusLabel.AutoSize = true;
        statusLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        statusLabel.Location = new Point(20, sidebar.Height - 43);
        sidebar.Resize += (_, _) => statusLabel.Location = new Point(20, sidebar.Height - 43);

        var version = MakeLabel("NOVA  •  EARLY BUILD", 8, FontStyle.Regular, MutedTextColor);
        version.AutoSize = true;
        version.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        version.Location = new Point(20, sidebar.Height - 23);
        sidebar.Resize += (_, _) => version.Location = new Point(20, sidebar.Height - 23);

        sidebar.Controls.Add(section);
        sidebar.Controls.Add(home);
        sidebar.Controls.Add(appearance);
        sidebar.Controls.Add(performance);
        sidebar.Controls.Add(divider);
        sidebar.Controls.Add(status);
        sidebar.Controls.Add(version);
        return sidebar;
    }

    private static Button MakeNavButton(string text, bool selected)
    {
        var button = new Button
        {
            Text = text,
            Size = new Size(180, 44),
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(13, 0, 0, 0),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = selected ? Color.FromArgb(44, 44, 75) : Color.Transparent,
            ForeColor = selected ? Color.White : MutedTextColor,
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 41, 60);
        return button;
    }

    private void SetActiveNavigation(Button active)
    {
        foreach (var button in new[] { _homeNav, _appearanceNav, _performanceNav })
        {
            bool selected = button == active;
            button.BackColor = selected ? Color.FromArgb(44, 44, 75) : Color.Transparent;
            button.ForeColor = selected ? Color.White : MutedTextColor;
        }
    }

    private void ShowDashboard()
    {
        SetActiveNavigation(_homeNav);
        _pageHost.Controls.Clear();

        var page = NewScrollablePage();
        page.Controls.Add(MakePageTitle("Добро пожаловать в NOVA", "Твой Roblox — твои настройки. Это первый прототип лаунчера."));

        var hero = new GradientPanel
        {
            Location = new Point(28, 104),
            Size = new Size(790, 218),
            Radius = 22,
            ReducedEffects = _settings.ReduceLauncherEffects,
            ColorA = Color.FromArgb(54, 46, 112),
            ColorB = Color.FromArgb(34, 75, 135),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        var heroTag = MakeLabel("YOUR GAME. YOUR RULES.", 8.5f, FontStyle.Bold, Color.FromArgb(203, 198, 255));
        heroTag.Location = new Point(28, 28);
        heroTag.AutoSize = true;
        var heroTitle = MakeLabel("Готов к игре?", 25, FontStyle.Bold, Color.White);
        heroTitle.Location = new Point(26, 62);
        heroTitle.AutoSize = true;
        var heroSub = MakeLabel("Запусти Roblox в один клик — без лишних модификаций клиента.", 9.5f, FontStyle.Regular, Color.FromArgb(224, 228, 255));
        heroSub.Location = new Point(29, 111);
        heroSub.AutoSize = true;
        var play = MakeAccentButton("ЗАПУСТИТЬ ROBLOX", 180, 44);
        play.Location = new Point(28, 150);
        play.Click += (_, _) => LaunchRoblox();
        hero.Controls.Add(heroTag);
        hero.Controls.Add(heroTitle);
        hero.Controls.Add(heroSub);
        hero.Controls.Add(play);
        page.Controls.Add(hero);

        var cardsTop = 344;
        var cardWidth = 250;
        var appearanceCard = BuildInfoCard("01  /  PERSONALIZE", "Внешний вид", "Выбери шрифт и курсор интерфейса лаунчера.", "Настроить", ShowAppearance);
        appearanceCard.Location = new Point(28, cardsTop);
        appearanceCard.Size = new Size(cardWidth, 142);
        page.Controls.Add(appearanceCard);

        var performanceCard = BuildInfoCard("02  /  PERFORMANCE", "Оптимизация", "Очистка старых логов и подсказка по FPS.", "Открыть", ShowPerformance);
        performanceCard.Location = new Point(292, cardsTop);
        performanceCard.Size = new Size(cardWidth, 142);
        page.Controls.Add(performanceCard);

        var safeCard = BuildInfoCard("03  /  SAFE BY DESIGN", "Безопасная основа", "Не внедряем DLL и не обходим защиту Roblox.", "Подробнее", ShowPerformance);
        safeCard.Location = new Point(556, cardsTop);
        safeCard.Size = new Size(cardWidth, 142);
        page.Controls.Add(safeCard);

        var foot = MakeLabel("NOVA не меняет игровые файлы. Настройки оформления применяются только к самому лаунчеру.", 8.5f, FontStyle.Regular, MutedTextColor);
        foot.Location = new Point(30, 510);
        foot.AutoSize = true;
        page.Controls.Add(foot);

        _pageHost.Controls.Add(page);
        ApplyAppearance();
    }

    private void ShowAppearance()
    {
        SetActiveNavigation(_appearanceNav);
        _pageHost.Controls.Clear();
        var page = NewScrollablePage();
        page.Controls.Add(MakePageTitle("Внешний вид", "Персонализируй интерфейс NOVA под себя."));

        var card = MakeCard(28, 104, 790, 300);
        card.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        card.Controls.Add(MakeLabel("ТИПОГРАФИКА", 8.5f, FontStyle.Bold, MutedTextColor, new Point(24, 22)));
        card.Controls.Add(MakeLabel("Шрифт интерфейса", 11, FontStyle.Bold, MainTextColor, new Point(24, 58)));
        card.Controls.Add(MakeLabel("Меняет текст и элементы внутри лаунчера.", 8.5f, FontStyle.Regular, MutedTextColor, new Point(24, 84)));

        var fontCombo = MakeCombo(new[] { "Segoe UI", "Arial", "Calibri", "Consolas", "Georgia", "Trebuchet MS" });
        fontCombo.Location = new Point(470, 57);
        fontCombo.Width = 270;
        fontCombo.SelectedItem = _settings.FontFamily;
        if (fontCombo.SelectedIndex < 0) fontCombo.SelectedIndex = 0;
        fontCombo.SelectedIndexChanged += (_, _) =>
        {
            _settings.FontFamily = Convert.ToString(fontCombo.SelectedItem) ?? "Segoe UI";
            ApplyAppearance();
            _settings.Save();
        };
        card.Controls.Add(fontCombo);

        card.Controls.Add(MakeLine(24, 126, 740));
        card.Controls.Add(MakeLabel("КУРСОР", 8.5f, FontStyle.Bold, MutedTextColor, new Point(24, 151)));
        card.Controls.Add(MakeLabel("Стиль курсора", 11, FontStyle.Bold, MainTextColor, new Point(24, 187)));
        card.Controls.Add(MakeLabel("Курсор применяется только в окне NOVA.", 8.5f, FontStyle.Regular, MutedTextColor, new Point(24, 213)));

        var cursorCombo = MakeCombo(new[] { "Стандартный", "Рука", "Прицел" });
        cursorCombo.Location = new Point(470, 186);
        cursorCombo.Width = 270;
        cursorCombo.SelectedItem = _settings.CursorStyle;
        if (cursorCombo.SelectedIndex < 0) cursorCombo.SelectedIndex = 0;
        cursorCombo.SelectedIndexChanged += (_, _) =>
        {
            _settings.CursorStyle = Convert.ToString(cursorCombo.SelectedItem) ?? "Стандартный";
            ApplyAppearance();
            _settings.Save();
        };
        card.Controls.Add(cursorCombo);

        var preview = MakeCard(28, 426, 790, 100);
        preview.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        preview.BackColor = Color.FromArgb(25, 32, 49);
        preview.Controls.Add(MakeLabel("ПРЕДПРОСМОТР", 8, FontStyle.Bold, MutedTextColor, new Point(20, 16)));
        preview.Controls.Add(MakeLabel("NOVA Launcher  •  Всё выглядит так, как нравится тебе.", 12, FontStyle.Bold, MainTextColor, new Point(20, 44)));
        page.Controls.Add(card);
        page.Controls.Add(preview);
        _pageHost.Controls.Add(page);
        ApplyAppearance();
    }

    private void ShowPerformance()
    {
        SetActiveNavigation(_performanceNav);
        _pageHost.Controls.Clear();
        var page = NewScrollablePage();
        page.Controls.Add(MakePageTitle("Оптимизация", "Полезные настройки без вмешательства во внутренности Roblox."));

        var fpsCard = MakeCard(28, 104, 790, 170);
        fpsCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        fpsCard.Controls.Add(MakeLabel("FPS / FRAME RATE", 8.5f, FontStyle.Bold, MutedTextColor, new Point(24, 20)));
        fpsCard.Controls.Add(MakeLabel("Желаемый лимит кадров", 11, FontStyle.Bold, MainTextColor, new Point(24, 57)));
        fpsCard.Controls.Add(MakeLabel("Это памятка для штатной настройки Roblox, а не внешний unlocker.", 8.5f, FontStyle.Regular, MutedTextColor, new Point(24, 83)));

        var fpsCombo = MakeCombo(new[] { "60 FPS", "120 FPS", "144 FPS", "240 FPS" });
        fpsCombo.Location = new Point(590, 55);
        fpsCombo.Width = 150;
        fpsCombo.SelectedItem = $"{_settings.FpsHint} FPS";
        if (fpsCombo.SelectedIndex < 0) fpsCombo.SelectedIndex = 2;
        fpsCombo.SelectedIndexChanged += (_, _) =>
        {
            var value = Convert.ToString(fpsCombo.SelectedItem) ?? "144 FPS";
            _settings.FpsHint = int.TryParse(value.Split(' ')[0], out int fps) ? fps : 144;
            _settings.Save();
        };
        fpsCard.Controls.Add(fpsCombo);

        var fpsNote = MakeLabel("В игре открой Esc → Settings → Maximum Frame Rate и выбери такое же значение. Доступные пункты зависят от версии клиента.", 8.5f, FontStyle.Regular, Color.FromArgb(195, 205, 225));
        fpsNote.Location = new Point(24, 119);
        fpsNote.Size = new Size(710, 36);
        fpsCard.Controls.Add(fpsNote);

        var cleanupCard = MakeCard(28, 294, 790, 194);
        cleanupCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cleanupCard.Controls.Add(MakeLabel("CLEANUP", 8.5f, FontStyle.Bold, MutedTextColor, new Point(24, 20)));
        cleanupCard.Controls.Add(MakeLabel("Обслуживание", 11, FontStyle.Bold, MainTextColor, new Point(24, 54)));
        cleanupCard.Controls.Add(MakeLabel("Удаляет только файлы логов Roblox старше 14 дней. Игровые файлы и аккаунт не затрагиваются.", 8.5f, FontStyle.Regular, MutedTextColor, new Point(24, 80)));

        var cleanButton = MakeSecondaryButton("ОЧИСТИТЬ СТАРЫЕ ЛОГИ", 210, 40);
        cleanButton.Location = new Point(24, 126);
        cleanButton.Click += (_, _) => CleanOldRobloxLogs(showResult: true);
        cleanupCard.Controls.Add(cleanButton);

        var optionsCard = MakeCard(28, 508, 790, 136);
        optionsCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        optionsCard.Controls.Add(MakeLabel("АВТОМАТИЗАЦИЯ", 8.5f, FontStyle.Bold, MutedTextColor, new Point(24, 16)));

        var cleanToggle = new CheckBox
        {
            Text = "Автоматически удалять логи старше 14 дней при запуске NOVA",
            Checked = _settings.CleanOldLogs,
            AutoSize = true,
            Location = new Point(24, 54),
            ForeColor = MainTextColor,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 9.5f),
            Cursor = Cursors.Hand
        };
        cleanToggle.CheckedChanged += (_, _) =>
        {
            _settings.CleanOldLogs = cleanToggle.Checked;
            _settings.Save();
        };

        var reduceToggle = new CheckBox
        {
            Text = "Убрать градиентный фон на главном экране NOVA",
            Checked = _settings.ReduceLauncherEffects,
            AutoSize = true,
            Location = new Point(24, 85),
            ForeColor = MainTextColor,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 9.5f),
            Cursor = Cursors.Hand
        };
        reduceToggle.CheckedChanged += (_, _) =>
        {
            _settings.ReduceLauncherEffects = reduceToggle.Checked;
            _settings.Save();
            _statusLabel.Text = reduceToggle.Checked ? "●  LOW EFFECTS" : "●  READY";
        };

        optionsCard.Controls.Add(cleanToggle);
        optionsCard.Controls.Add(reduceToggle);

        var disclaimer = MakeLabel("Важно: очистка логов и эффекты интерфейса не повышают FPS внутри игры сами по себе. Мы не патчим Roblox, не внедряем DLL и не меняем память процесса.", 8.5f, FontStyle.Regular, MutedTextColor);
        disclaimer.Location = new Point(30, 660);
        disclaimer.Size = new Size(770, 42);

        page.Controls.Add(fpsCard);
        page.Controls.Add(cleanupCard);
        page.Controls.Add(optionsCard);
        page.Controls.Add(disclaimer);
        _pageHost.Controls.Add(page);
        ApplyAppearance();
    }

    private void LaunchRoblox()
    {
        try
        {
            Process.Start(new ProcessStartInfo("roblox://") { UseShellExecute = true });
            _statusLabel.Text = "●  LAUNCH REQUESTED";
        }
        catch
        {
            try
            {
                Process.Start(new ProcessStartInfo("https://www.roblox.com/home") { UseShellExecute = true });
                _statusLabel.Text = "●  OPENED WEBSITE";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось открыть Roblox.\n{ex.Message}", "NOVA Launcher",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                _statusLabel.Text = "●  LAUNCH ERROR";
            }
        }
    }

    private void CleanOldRobloxLogs(bool showResult)
    {
        string logsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Roblox", "logs");

        if (!Directory.Exists(logsPath))
        {
            if (showResult)
                MessageBox.Show("Папка логов Roblox не найдена. Возможно, Roblox ещё не запускался.",
                    "NOVA Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        int deleted = 0;
        DateTime limit = DateTime.UtcNow.AddDays(-14);
        try
        {
            foreach (string file in Directory.EnumerateFiles(logsPath, "*", SearchOption.TopDirectoryOnly))
            {
                try
                {
                    if (File.GetLastWriteTimeUtc(file) < limit)
                    {
                        File.Delete(file);
                        deleted++;
                    }
                }
                catch
                {
                    // A locked log is skipped; the cleanup continues.
                }
            }

            if (showResult)
                MessageBox.Show($"Готово. Удалено старых файлов логов: {deleted}.", "NOVA Launcher",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            if (showResult)
                MessageBox.Show($"Не удалось завершить очистку.\n{ex.Message}", "NOVA Launcher",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ApplyAppearance()
    {
        string family = FontFamilyExists(_settings.FontFamily) ? _settings.FontFamily : "Segoe UI";
        ApplyFontToTree(this, family);

        Cursor cursor = _settings.CursorStyle switch
        {
            "Рука" => Cursors.Hand,
            "Прицел" => Cursors.Cross,
            _ => Cursors.Arrow
        };
        ApplyCursorToTree(this, cursor);
    }

    private static bool FontFamilyExists(string family)
    {
        try
        {
            using var font = new Font(family, 10);
            return string.Equals(font.Name, family, StringComparison.OrdinalIgnoreCase);
        }
        catch { return false; }
    }

    private static void ApplyFontToTree(Control root, string family)
    {
        foreach (Control child in root.Controls)
        {
            try
            {
                child.Font = new Font(family, child.Font.Size, child.Font.Style, GraphicsUnit.Point);
            }
            catch { }
            ApplyFontToTree(child, family);
        }
    }

    private static void ApplyCursorToTree(Control root, Cursor cursor)
    {
        root.Cursor = cursor;
        foreach (Control child in root.Controls)
            ApplyCursorToTree(child, cursor);
    }

    private static Panel NewScrollablePage() => new()
    {
        Dock = DockStyle.Fill,
        BackColor = BackgroundColor,
        AutoScroll = true,
        Padding = new Padding(0),
    };

    private static Panel MakePageTitle(string title, string subtitle)
    {
        var panel = new Panel { Location = new Point(28, 22), Size = new Size(790, 64), BackColor = Color.Transparent };
        var heading = MakeLabel(title, 21, FontStyle.Bold, MainTextColor);
        heading.Location = new Point(0, 0);
        heading.AutoSize = true;
        var sub = MakeLabel(subtitle, 8.8f, FontStyle.Regular, MutedTextColor);
        sub.Location = new Point(2, 39);
        sub.AutoSize = true;
        panel.Controls.Add(heading);
        panel.Controls.Add(sub);
        return panel;
    }

    private static Panel BuildInfoCard(string tag, string title, string description, string buttonText, Action action)
    {
        var card = MakeCard(0, 0, 250, 142);
        card.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        card.Controls.Add(MakeLabel(tag, 7.5f, FontStyle.Bold, MutedTextColor, new Point(17, 14)));
        card.Controls.Add(MakeLabel(title, 12, FontStyle.Bold, MainTextColor, new Point(17, 40)));
        var desc = MakeLabel(description, 8.2f, FontStyle.Regular, MutedTextColor);
        desc.Location = new Point(17, 67);
        desc.Size = new Size(215, 34);
        card.Controls.Add(desc);
        var button = MakeTextButton(buttonText + "  →", 9, 17);
        button.Location = new Point(13, 105);
        button.Click += (_, _) => action();
        card.Controls.Add(button);
        return card;
    }

    private static Panel MakeCard(int x, int y, int width, int height) => new()
    {
        Location = new Point(x, y),
        Size = new Size(width, height),
        BackColor = SurfaceColor,
        Padding = new Padding(0)
    };

    private static Label MakeLabel(string text, float size, FontStyle style, Color color, Point? location = null)
    {
        var label = new Label
        {
            Text = text,
            AutoSize = true,
            ForeColor = color,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", size, style),
            UseMnemonic = false
        };
        if (location.HasValue) label.Location = location.Value;
        return label;
    }

    private static ComboBox MakeCombo(string[] values)
    {
        var combo = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            BackColor = SurfaceLightColor,
            ForeColor = MainTextColor,
            Font = new Font("Segoe UI", 9.5f),
            IntegralHeight = false,
            Height = 34,
            Cursor = Cursors.Hand
        };
        combo.Items.AddRange(values);
        return combo;
    }

    private static Button MakeAccentButton(string text, int width, int height)
    {
        var button = new Button
        {
            Text = text,
            Size = new Size(width, height),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(244, 243, 255),
            ForeColor = Color.FromArgb(55, 48, 105),
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Color.White;
        return button;
    }

    private static Button MakeSecondaryButton(string text, int width, int height)
    {
        var button = new Button
        {
            Text = text,
            Size = new Size(width, height),
            FlatStyle = FlatStyle.Flat,
            BackColor = SurfaceLightColor,
            ForeColor = MainTextColor,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderColor = Color.FromArgb(57, 68, 91);
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 51, 72);
        return button;
    }

    private static Button MakeTextButton(string text, float fontSize, int width)
    {
        var button = new Button
        {
            Text = text,
            Size = new Size(width + 34, 28),
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(176, 160, 255),
            Font = new Font("Segoe UI", fontSize, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Padding = new Padding(3, 0, 0, 0)
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = SurfaceLightColor;
        return button;
    }

    private static Panel MakeLine(int x, int y, int width) => new()
    {
        Location = new Point(x, y),
        Size = new Size(width, 1),
        BackColor = Color.FromArgb(43, 51, 70)
    };

    private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
    {
        int diameter = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}

internal sealed class GradientPanel : Panel
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Radius { get; set; } = 18;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ColorA { get; set; } = Color.FromArgb(54, 46, 112);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ColorB { get; set; } = Color.FromArgb(34, 75, 135);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ReducedEffects { get; set; }

    public GradientPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), Radius);
        if (ReducedEffects)
        {
            using var solid = new SolidBrush(Color.FromArgb(39, 48, 77));
            e.Graphics.FillPath(solid, path);
        }
        else
        {
            using var brush = new LinearGradientBrush(ClientRectangle, ColorA, ColorB, 25f);
            e.Graphics.FillPath(brush, path);
        }
    }

    private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
    {
        int diameter = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
