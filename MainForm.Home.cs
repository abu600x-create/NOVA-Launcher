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
    private void ShowDashboard()
    {
        SetActiveNavigation(_homeNav);
        var (page, grid) = CreatePage(4, 72, 278, 174, 76);
        AddPageControl(grid, BuildPageHeading("Твой Roblox. Твоя NOVA.",
            "Собственный launch center — без чужих оболочек и модификаций клиента."), 0, 12);
        AddPageControl(grid, BuildLaunchHero(), 1, 8);
        AddPageControl(grid, BuildInstallCard(), 1, 4);
        AddPageControl(grid, BuildShortcutCard("ВНЕШНИЙ ВИД", "Настрой шрифт и курсор самого лаунчера.",
            "ОТКРЫТЬ НАСТРОЙКИ", ShowAppearance, Color.FromArgb(65, 53, 117)), 2, 6);
        AddPageControl(grid, BuildShortcutCard("ПРОИЗВОДИТЕЛЬНОСТЬ", "Управляй безопасными настройками NOVA.",
            "ПЕРЕЙТИ К НАСТРОЙКАМ", ShowPerformance, Color.FromArgb(35, 83, 91)), 2, 6, 6);
        AddPageControl(grid, BuildNoticeCard(
            "NOVA запускает официальный Roblox Player напрямую, минуя Windows URL-обработчики. Клиент не модифицируется."), 3, 12);
        ShowPage(page);
        RefreshInstallationStatus();
    }

    private Control BuildLaunchHero()
    {
        var hero = new NovaGradientPanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8),
            Padding = new Padding(26, 20, 24, 18),
            Radius = 22,
            ColorA = Color.FromArgb(50, 42, 103),
            ColorB = Color.FromArgb(29, 75, 112),
            ReducedEffects = _settings.ReduceLauncherEffects
        };

        var stack = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 1,
            RowCount = 4,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        stack.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));

        var eyebrow = MakeLabel("YOUR GAME  /  YOUR SPACE", 8, FontStyle.Bold, Color.FromArgb(203, 195, 255));
        eyebrow.Dock = DockStyle.Fill;
        var title = MakeLabel("Время играть.", 27, FontStyle.Bold, Color.White);
        title.Dock = DockStyle.Fill;
        var description = MakeLabel(
            "Один клик — и NOVA напрямую откроет официальный Roblox Player, не вызывая сторонние обработчики.",
            9.2f, FontStyle.Regular, Color.FromArgb(221, 229, 250));
        description.Dock = DockStyle.Fill;
        description.Padding = new Padding(0, 3, 12, 3);

        var actionRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        actionRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 222));
        actionRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        actionRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var launchHost = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        _launchButton.Dock = DockStyle.Fill;
        launchHost.Controls.Add(_launchButton);
        actionRow.Controls.Add(launchHost, 0, 0);
        _launchFeedback.Padding = new Padding(14, 0, 0, 0);
        actionRow.Controls.Add(_launchFeedback, 1, 0);

        stack.Controls.Add(eyebrow, 0, 0);
        stack.Controls.Add(title, 0, 1);
        stack.Controls.Add(description, 0, 2);
        stack.Controls.Add(actionRow, 0, 3);
        hero.Controls.Add(stack);
        return hero;
    }

    private Control BuildInstallCard()
    {
        var card = new NovaCard
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8),
            Padding = new Padding(20),
            FillColor = SurfaceColor,
            BorderColor = BorderColor,
            Radius = 20
        };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 1,
            RowCount = 5,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));

        var tag = MakeLabel("ROBLOX CLIENT", 8, FontStyle.Bold, MutedTextColor);
        tag.Dock = DockStyle.Fill;
        _installStatus.Dock = DockStyle.Fill;
        _installDetails.Dock = DockStyle.Fill;
        var separator = new Panel { Dock = DockStyle.Fill, Height = 1, BackColor = BorderColor };
        var actions = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        actions.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var refresh = MakeSecondaryButton("ПРОВЕРИТЬ", 88, 30);
        refresh.Dock = DockStyle.Fill;
        refresh.Margin = new Padding(0, 0, 4, 0);
        refresh.Click += (_, _) => RefreshInstallationStatus();
        var website = MakeSecondaryButton("УСТАНОВИТЬ", 82, 30);
        website.Dock = DockStyle.Fill;
        website.Margin = new Padding(4, 0, 0, 0);
        website.Click += (_, _) => OpenRobloxInstallPage();
        actions.Controls.Add(refresh, 0, 0);
        actions.Controls.Add(website, 1, 0);

        layout.Controls.Add(tag, 0, 0);
        layout.Controls.Add(_installStatus, 0, 1);
        layout.Controls.Add(_installDetails, 0, 2);
        layout.Controls.Add(separator, 0, 3);
        layout.Controls.Add(actions, 0, 4);
        card.Controls.Add(layout);
        return card;
    }

    private Control BuildShortcutCard(string tag, string title, string buttonText, Action action, Color accent)
    {
        var card = new NovaCard
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8),
            Padding = new Padding(20),
            FillColor = SurfaceColor,
            BorderColor = BorderColor,
            Radius = 18
        };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));

        var tagLabel = MakeLabel(tag, 7.5f, FontStyle.Bold, accent);
        tagLabel.Dock = DockStyle.Fill;
        var titleLabel = MakeLabel(title, 12.5f, FontStyle.Bold, MainTextColor);
        titleLabel.Dock = DockStyle.Fill;
        var description = MakeLabel(buttonText == "ОТКРЫТЬ НАСТРОЙКИ"
            ? "Шрифты, курсоры и предпросмотр интерфейса NOVA."
            : "Памятка FPS, безопасная очистка логов и параметры окна.",
            8.5f, FontStyle.Regular, MutedTextColor);
        description.Dock = DockStyle.Fill;
        var actionButton = MakeTextButton(buttonText + "  →", 8.2f, 230);
        actionButton.Dock = DockStyle.Fill;
        actionButton.TextAlign = ContentAlignment.MiddleLeft;
        actionButton.Click += (_, _) => action();

        layout.Controls.Add(tagLabel, 0, 0);
        layout.Controls.Add(titleLabel, 0, 1);
        layout.Controls.Add(description, 0, 2);
        layout.Controls.Add(actionButton, 0, 3);
        card.Controls.Add(layout);
        return card;
    }

    private Control BuildNoticeCard(string text)
    {
        var card = new NovaCard
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8),
            Padding = new Padding(18, 12, 18, 12),
            FillColor = Color.FromArgb(15, 23, 37),
            BorderColor = Color.FromArgb(36, 51, 74),
            Radius = 14
        };
        var label = MakeLabel("i", 12, FontStyle.Bold, Color.FromArgb(190, 176, 255));
        label.Dock = DockStyle.Left;
        label.Width = 26;
        var body = MakeLabel(text, 8.5f, FontStyle.Regular, MutedTextColor);
        body.Dock = DockStyle.Fill;
        body.Padding = new Padding(6, 0, 0, 0);
        card.Controls.Add(body);
        card.Controls.Add(label);
        return card;
    }

}