using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

internal sealed partial class MainForm
{
    private void ShowAppearance()
    {
        SetActiveNavigation(_appearanceNav);
        var (page, grid) = CreatePage(5, 72, 236, 112, 78, 70);
        AddPageControl(grid, BuildPageHeading("Внешний вид", "Настрой интерфейс NOVA: типографику, курсор и визуальный стиль."), 0, 12);

        var card = new NovaCard
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8),
            Padding = new Padding(22),
            FillColor = SurfaceColor,
            BorderColor = BorderColor,
            Radius = 20
        };
        var settings = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 1,
            RowCount = 4,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        settings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        settings.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        settings.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        settings.RowStyles.Add(new RowStyle(SizeType.Absolute, 1));
        settings.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        var heading = MakeLabel("ПЕРСОНАЛИЗАЦИЯ", 8, FontStyle.Bold, MutedTextColor);
        heading.Dock = DockStyle.Fill;
        var fontCombo = MakeCombo(new[] { "Segoe UI", "Arial", "Calibri", "Consolas", "Georgia", "Trebuchet MS" });
        fontCombo.SelectedItem = _settings.FontFamily;
        if (fontCombo.SelectedIndex < 0) fontCombo.SelectedIndex = 0;
        fontCombo.SelectedIndexChanged += (_, _) =>
        {
            _settings.FontFamily = Convert.ToString(fontCombo.SelectedItem) ?? "Segoe UI";
            ApplyAppearance();
            _settings.Save();
        };

        var cursorCombo = MakeCombo(new[] { "Стандартный", "Рука", "Прицел" });
        cursorCombo.SelectedItem = _settings.CursorStyle;
        if (cursorCombo.SelectedIndex < 0) cursorCombo.SelectedIndex = 0;
        cursorCombo.SelectedIndexChanged += (_, _) =>
        {
            _settings.CursorStyle = Convert.ToString(cursorCombo.SelectedItem) ?? "Стандартный";
            ApplyAppearance();
            _settings.Save();
        };

        settings.Controls.Add(heading, 0, 0);
        settings.Controls.Add(BuildSettingRow("Шрифт NOVA", "Изменяет текст и элементы лаунчера.", fontCombo), 0, 1);
        settings.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = BorderColor, Margin = new Padding(0, 2, 0, 2) }, 0, 2);
        settings.Controls.Add(BuildSettingRow("Курсор NOVA", "Меняет указатель внутри окна лаунчера.", cursorCombo), 0, 3);
        card.Controls.Add(settings);

        AddPageControl(grid, card, 1, 12);
        AddPageControl(grid, BuildPreviewCard(), 2, 12);
        AddPageControl(grid, BuildNoticeCard("Эти настройки персонализируют NOVA. Roblox не поддерживает замену игровых шрифтов и курсоров внешним лаунчером; NOVA не патчит клиент и не внедряется в игру."), 3, 12);

        var themeCard = new NovaCard
        {
            Dock = DockStyle.Fill, Margin = new Padding(8), Padding = new Padding(14, 8, 14, 8),
            FillColor = SurfaceColor, BorderColor = BorderColor, Radius = 14
        };
        var themeText = MakeLabel("APP THEMES  /  Официальные темы внутри Roblox", 8.5f, FontStyle.Bold, MainTextColor);
        themeText.Dock = DockStyle.Fill;
        var officialThemes = MakeSecondaryButton("ОТКРЫТЬ ТЕМЫ ROBLOX", 210, 36);
        officialThemes.Dock = DockStyle.Right;
        officialThemes.Margin = new Padding(8);
        officialThemes.Click += (_, _) => OpenRobloxThemeSettings();
        themeCard.Controls.Add(themeText);
        themeCard.Controls.Add(officialThemes);
        AddPageControl(grid, themeCard, 4, 12);
        ShowPage(page);
        ApplyAppearance();
    }

    private Control BuildSettingRow(string title, string description, ComboBox combo)
    {
        var row = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 4, 0, 4),
            Padding = Padding.Empty
        };
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        row.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var textPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = new Padding(0, 5, 8, 5)
        };
        textPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        textPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        textPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        var titleLabel = MakeLabel(title, 10, FontStyle.Bold, MainTextColor);
        titleLabel.Dock = DockStyle.Fill;
        var descriptionLabel = MakeLabel(description, 8.2f, FontStyle.Regular, MutedTextColor);
        descriptionLabel.Dock = DockStyle.Fill;
        textPanel.Controls.Add(titleLabel, 0, 0);
        textPanel.Controls.Add(descriptionLabel, 0, 1);
        combo.Dock = DockStyle.Fill;
        combo.Margin = new Padding(8, 12, 0, 12);
        row.Controls.Add(textPanel, 0, 0);
        row.Controls.Add(combo, 1, 0);
        return row;
    }

    private Control BuildPreviewCard()
    {
        var card = new NovaCard
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8),
            Padding = new Padding(20),
            FillColor = SurfaceRaisedColor,
            BorderColor = BorderColor,
            Radius = 18
        };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var caption = MakeLabel("ПРЕДПРОСМОТР", 7.5f, FontStyle.Bold, MutedTextColor);
        caption.Dock = DockStyle.Fill;
        var sampleRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
            BackColor = Color.Transparent, Margin = Padding.Empty, Padding = Padding.Empty
        };
        sampleRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 64));
        sampleRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        sampleRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var mark = new PictureBox
        {
            Image = AppAssets.BrandMark, SizeMode = PictureBoxSizeMode.Zoom,
            Dock = DockStyle.Fill, BackColor = Color.Transparent, Margin = new Padding(0, 0, 12, 0)
        };
        var sample = MakeLabel("NOVA  •  твой интерфейс, твой стиль.", 14, FontStyle.Bold, MainTextColor);
        sample.Dock = DockStyle.Fill;
        sampleRow.Controls.Add(mark, 0, 0);
        sampleRow.Controls.Add(sample, 1, 0);
        layout.Controls.Add(caption, 0, 0);
        layout.Controls.Add(sampleRow, 0, 1);
        card.Controls.Add(layout);
        return card;
    }

    private void ShowPerformance()
    {
        SetActiveNavigation(_performanceNav);
        var (page, grid) = CreatePage(5, 72, 206, 174, 214, 72);
        AddPageControl(grid, BuildPageHeading("Оптимизация", "Профили рендерера и качества на официальном Roblox Fast Flag allowlist."), 0, 12);
        AddPageControl(grid, BuildFpsCard(), 1, 6);
        AddPageControl(grid, BuildCleanupCard(), 1, 6, 6);
        AddPageControl(grid, BuildAutomationCard(), 2, 12);
        AddPageControl(grid, BuildClientTuningCard(), 3, 12);
        AddPageControl(grid, BuildNoticeCard(
            "NOVA применяет только разрешённые Roblox флаги с резервной копией. Старый FPS unlock через внутренний флаг не используется; лимит FPS выбирается в меню Roblox."), 4, 12);
        ShowPage(page);
        ApplyAppearance();
    }

    private Control BuildFpsCard()
    {
        var card = CreateStandardCard();
        var stack = CreateVerticalStack(24, 40, 48, -1);
        var tag = MakeLabel("FRAME RATE", 7.5f, FontStyle.Bold, MutedTextColor);
        tag.Dock = DockStyle.Fill;
        var title = MakeLabel("Ориентир FPS", 13, FontStyle.Bold, MainTextColor);
        title.Dock = DockStyle.Fill;
        var description = MakeLabel("Сохраняет желаемый лимит. Применяется в игре: Esc → Settings → Maximum Frame Rate.", 8.2f, FontStyle.Regular, MutedTextColor);
        description.Dock = DockStyle.Fill;
        var fpsCombo = MakeCombo(new[] { "60 FPS", "120 FPS", "144 FPS", "240 FPS" });
        fpsCombo.SelectedItem = $"{_settings.FpsHint} FPS";
        if (fpsCombo.SelectedIndex < 0) fpsCombo.SelectedIndex = 2;
        fpsCombo.Dock = DockStyle.Left;
        fpsCombo.Width = 150;
        fpsCombo.SelectedIndexChanged += (_, _) =>
        {
            var value = Convert.ToString(fpsCombo.SelectedItem) ?? "144 FPS";
            _settings.FpsHint = int.TryParse(value.Split(' ')[0], out int fps) ? fps : 144;
            _settings.Save();
        };
        stack.Controls.Add(tag, 0, 0);
        stack.Controls.Add(title, 0, 1);
        stack.Controls.Add(description, 0, 2);
        stack.Controls.Add(fpsCombo, 0, 3);
        card.Controls.Add(stack);
        return card;
    }

    private Control BuildClientTuningCard()
    {
        var card = CreateStandardCard();
        var stack = CreateVerticalStack(24, 42, 42, 42, -1);
        var tag = MakeLabel("CLIENT PROFILE  /  OFFICIAL ALLOWLIST", 7.5f, FontStyle.Bold, MutedTextColor);
        tag.Dock = DockStyle.Fill;
        var title = MakeLabel("Графический профиль Roblox", 13, FontStyle.Bold, MainTextColor);
        title.Dock = DockStyle.Fill;

        var renderer = MakeCombo(new[] { "Авто", "Direct3D 11", "Vulkan", "OpenGL" });
        renderer.SelectedItem = _settings.RendererPreference;
        if (renderer.SelectedIndex < 0) renderer.SelectedIndex = 0;
        var quality = MakeCombo(new[] { "Текстуры: низкие", "Текстуры: средние", "Текстуры: высокие" });
        quality.SelectedIndex = Math.Clamp(_settings.TextureQuality - 1, 0, 2);

        var controls = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
            BackColor = Color.Transparent, Margin = Padding.Empty, Padding = Padding.Empty
        };
        controls.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        controls.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        controls.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        renderer.Dock = DockStyle.Fill;
        quality.Dock = DockStyle.Fill;
        controls.Controls.Add(renderer, 0, 0);
        controls.Controls.Add(quality, 1, 0);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false, BackColor = Color.Transparent, Margin = Padding.Empty
        };
        var apply = MakeSecondaryButton("ПРИМЕНИТЬ ПРОФИЛЬ", 178, 34);
        apply.Margin = new Padding(0, 0, 8, 0);
        apply.Click += (_, _) =>
        {
            try
            {
                _settings.RendererPreference = Convert.ToString(renderer.SelectedItem) ?? "Авто";
                _settings.TextureQuality = quality.SelectedIndex + 1;
                _settings.Save();
                FastFlagProfileService.ApplyToInstalledClient(new FastFlagProfileOptions(
                    _settings.RendererPreference, _settings.TextureQuality,
                    _settings.DisableDpiScaling, _settings.MsaaSamples));
                MessageBox.Show("Профиль сохранён. Roblox прочитает его при следующем запуске. Перезапусти Roblox, если он уже открыт.",
                    "NOVA", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось применить профиль. Проверь, установлен ли Roblox Desktop Player.\n\n" + ex.Message,
                    "NOVA", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };

        var restore = MakeSecondaryButton("ВОССТАНОВИТЬ", 138, 34);
        restore.Click += (_, _) =>
        {
            try
            {
                RobloxLaunchTarget? target = RobloxClientLauncher.FindInstalledTarget();
                if (target is null)
                {
                    MessageBox.Show("Roblox Desktop Player не найден.", "NOVA", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                bool restored = FastFlagProfileService.RestoreOriginalSettings(target.ExecutablePath);
                MessageBox.Show(restored ? "Исходные настройки Roblox восстановлены." : "Резервная копия NOVA не найдена.",
                    "NOVA", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось восстановить профиль.\n" + ex.Message,
                    "NOVA", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };
        actions.Controls.Add(apply);
        actions.Controls.Add(restore);

        var note = MakeLabel("Только официально разрешённые параметры. Перед изменением NOVA делает backup.",
            7.8f, FontStyle.Regular, MutedTextColor);
        note.Dock = DockStyle.Fill;

        stack.Controls.Add(tag, 0, 0);
        stack.Controls.Add(title, 0, 1);
        stack.Controls.Add(controls, 0, 2);
        stack.Controls.Add(actions, 0, 3);
        stack.Controls.Add(note, 0, 4);
        card.Controls.Add(stack);
        return card;
    }

    private Control BuildCleanupCard()
    {
        var card = CreateStandardCard();
        var stack = CreateVerticalStack(24, 40, 52, -1);
        var tag = MakeLabel("CLEANUP", 7.5f, FontStyle.Bold, MutedTextColor);
        tag.Dock = DockStyle.Fill;
        var title = MakeLabel("Старые логи Roblox", 13, FontStyle.Bold, MainTextColor);
        title.Dock = DockStyle.Fill;
        var description = MakeLabel("Удаляются только файлы логов старше 14 дней в папке Roblox\\logs.", 8.2f, FontStyle.Regular, MutedTextColor);
        description.Dock = DockStyle.Fill;
        var button = MakeSecondaryButton("ОЧИСТИТЬ ЛОГИ", 170, 36);
        button.Dock = DockStyle.Left;
        button.Width = 170;
        button.Click += (_, _) => CleanOldRobloxLogs(showResult: true);
        stack.Controls.Add(tag, 0, 0);
        stack.Controls.Add(title, 0, 1);
        stack.Controls.Add(description, 0, 2);
        stack.Controls.Add(button, 0, 3);
        card.Controls.Add(stack);
        return card;
    }

    private Control BuildAutomationCard()
    {
        var card = CreateStandardCard();
        var stack = CreateVerticalStack(24, 42, 42);
        var heading = MakeLabel("АВТОМАТИЗАЦИЯ", 7.5f, FontStyle.Bold, MutedTextColor);
        heading.Dock = DockStyle.Fill;

        var cleanToggle = new CheckBox
        {
            Text = "Автоматически удалять логи старше 14 дней при запуске NOVA",
            Checked = _settings.CleanOldLogs,
            AutoSize = false,
            Dock = DockStyle.Fill,
            ForeColor = MainTextColor,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 9),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0, 0, 0, 4)
        };
        cleanToggle.CheckedChanged += (_, _) =>
        {
            _settings.CleanOldLogs = cleanToggle.Checked;
            _settings.Save();
        };

        var reduceToggle = new CheckBox
        {
            Text = "Уменьшить визуальные эффекты самого лаунчера",
            Checked = _settings.ReduceLauncherEffects,
            AutoSize = false,
            Dock = DockStyle.Fill,
            ForeColor = MainTextColor,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 9),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = Padding.Empty
        };
        reduceToggle.CheckedChanged += (_, _) =>
        {
            _settings.ReduceLauncherEffects = reduceToggle.Checked;
            _settings.Save();
            _statusLabel.Text = reduceToggle.Checked ? "●  LOW EFFECTS" : "●  READY";
            foreach (Control control in _pageHost.Controls)
                UpdateGradientPanels(control, reduceToggle.Checked);
        };

        stack.Controls.Add(heading, 0, 0);
        stack.Controls.Add(cleanToggle, 0, 1);
        stack.Controls.Add(reduceToggle, 0, 2);
        card.Controls.Add(stack);
        return card;
    }

    private void ShowAbout()
    {
        SetActiveNavigation(_aboutNav);
        var (page, grid) = CreatePage(3, 72, 190, 150);
        AddPageControl(grid, BuildPageHeading("О NOVA", "Собственный проект. Собственный интерфейс. Свой путь."), 0, 12);

        var identity = new NovaGradientPanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8),
            Padding = new Padding(24),
            Radius = 20,
            ColorA = Color.FromArgb(45, 40, 91),
            ColorB = Color.FromArgb(26, 58, 82),
            ReducedEffects = _settings.ReduceLauncherEffects
        };
        var identityStack = CreateVerticalStack(30, 54, -1);
        var tag = MakeLabel("NOVA LAUNCHER  /  VERSION 0.6.0", 8, FontStyle.Bold, Color.FromArgb(202, 193, 255));
        tag.Dock = DockStyle.Fill;
        var title = MakeLabel("Создано самостоятельно.", 22, FontStyle.Bold, Color.White);
        title.Dock = DockStyle.Fill;
        var description = MakeLabel("NOVA использует собственные формы, компоненты и логику запуска. Проект не включает код или ресурсы Voidstrap.", 9, FontStyle.Regular, Color.FromArgb(213, 223, 245));
        description.Dock = DockStyle.Fill;
        identityStack.Controls.Add(tag, 0, 0);
        identityStack.Controls.Add(title, 0, 1);
        identityStack.Controls.Add(description, 0, 2);
        identity.Controls.Add(identityStack);
        AddPageControl(grid, identity, 1, 12);
        AddPageControl(grid, BuildNoticeCard(
            "Beta-доступ локальный и не является серверной авторизацией. Не используй его как защиту лицензий или пользовательских данных."), 2, 12);
        ShowPage(page);
    }

    private Control BuildPageHeading(string title, string subtitle)
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Margin = new Padding(8, 0, 8, 4) };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
        var heading = MakeLabel(title, 20, FontStyle.Bold, MainTextColor);
        heading.Dock = DockStyle.Fill;
        var sub = MakeLabel(subtitle, 8.5f, FontStyle.Regular, MutedTextColor);
        sub.Dock = DockStyle.Fill;
        layout.Controls.Add(heading, 0, 0);
        layout.Controls.Add(sub, 0, 1);
        panel.Controls.Add(layout);
        return panel;
    }

    private static (Panel Page, TableLayoutPanel Grid) CreatePage(int rowCount, params int[] rowHeights)
    {
        var page = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = BackgroundColor,
            AutoScroll = true,
            Padding = new Padding(22, 20, 22, 24),
            Margin = Padding.Empty
        };
        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.Transparent,
            ColumnCount = 12,
            RowCount = rowCount,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        for (int i = 0; i < 12; i++)
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 12f));
        for (int i = 0; i < rowCount; i++)
        {
            int height = i < rowHeights.Length ? rowHeights[i] : 120;
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
        }
        page.Controls.Add(grid);
        return (page, grid);
    }

    private static void AddPageControl(TableLayoutPanel grid, Control control, int row, int columnSpan, int column = 0)
    {
        control.Dock = DockStyle.Fill;
        grid.Controls.Add(control, column, row);
        if (columnSpan > 1)
            grid.SetColumnSpan(control, columnSpan);
    }

    private void ShowPage(Control page)
    {
        _pageHost.SuspendLayout();
        try
        {
            foreach (Control oldPage in _pageHost.Controls.Cast<Control>().ToArray())
            {
                // Shared launch/status controls must survive page disposal, but a
                // newly built dashboard may already have re-parented them. Detach
                // only when the old page is still their actual owner.
                DetachSharedControlIfOwnedBy(oldPage, _launchButton);
                DetachSharedControlIfOwnedBy(oldPage, _installStatus);
                DetachSharedControlIfOwnedBy(oldPage, _installDetails);
                DetachSharedControlIfOwnedBy(oldPage, _launchFeedback);
                DetachSharedControlIfOwnedBy(oldPage, _installProgress);

                _pageHost.Controls.Remove(oldPage);
                oldPage.Dispose();
            }

            _pageHost.Controls.Add(page);
        }
        finally
        {
            _pageHost.ResumeLayout(true);
        }

        ApplyAppearance();
    }

    private static void DetachSharedControlIfOwnedBy(Control page, Control sharedControl)
    {
        for (Control? current = sharedControl.Parent; current is not null; current = current.Parent)
        {
            if (!ReferenceEquals(current, page))
                continue;

            sharedControl.Parent?.Controls.Remove(sharedControl);
            return;
        }
    }

    private static NovaCard CreateStandardCard() => new()
    {
        Dock = DockStyle.Fill,
        Margin = new Padding(8),
        Padding = new Padding(20),
        FillColor = SurfaceColor,
        BorderColor = BorderColor,
        Radius = 18
    };

    private static TableLayoutPanel CreateVerticalStack(params int[] rowHeights)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = rowHeights.Length,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < rowHeights.Length; i++)
        {
            int height = rowHeights[i];
            panel.RowStyles.Add(height < 0
                ? new RowStyle(SizeType.Percent, 100)
                : new RowStyle(SizeType.Absolute, height));
        }
        return panel;
    }

}