using System;
using System.Drawing;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

internal sealed partial class MainForm
{
    private void ShowDashboard()
    {
        SetActiveNavigation(_homeNav);
        var (page, grid) = CreatePage(5, 76, 304, 156, 142, 72);
        AddPageControl(grid, BuildPageHeading("Добро пожаловать в NOVA", "Твой игровой центр. Без чужих лаунчеров и лишних действий."), 0, 12);
        AddPageControl(grid, BuildLaunchHero(), 1, 12);
        AddPageControl(grid, BuildInstallCard(), 2, 12);

        var featureRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1,
            BackColor = Color.Transparent, Margin = new Padding(6, 4, 6, 4), Padding = Padding.Empty
        };
        for (int i = 0; i < 3; i++) featureRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));
        featureRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        featureRow.Controls.Add(BuildFeatureTile("01", "ВНЕШНИЙ ВИД", "Темы, шрифты и курсор NOVA.", ShowAppearance, Color.FromArgb(153, 126, 255)), 0, 0);
        featureRow.Controls.Add(BuildFeatureTile("02", "ОПТИМИЗАЦИЯ", "Полезные и безопасные инструменты.", ShowPerformance, Color.FromArgb(93, 206, 173)), 1, 0);
        featureRow.Controls.Add(BuildFeatureTile("03", "СВОЙ ПРОЕКТ", "Независимый интерфейс NOVA.", ShowAbout, Color.FromArgb(100, 177, 255)), 2, 0);
        AddPageControl(grid, featureRow, 3, 12);
        AddPageControl(grid, BuildNoticeCard(
            "NOVA открывает Roblox - Windows напрямую по App ID или запускает старый Desktop Player напрямую как fallback. Она не вызывает Voidstrap и не модифицирует игровой клиент."), 4, 12);
        ShowPage(page);
    }

    private Control BuildLaunchHero()
    {
        var hero = new NovaGradientPanel
        {
            Dock = DockStyle.Fill, Margin = new Padding(8), Padding = new Padding(28, 22, 24, 20),
            Radius = 24, ColorA = Color.FromArgb(56, 43, 112), ColorB = Color.FromArgb(25, 82, 116),
            ReducedEffects = _settings.ReduceLauncherEffects
        };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
            BackColor = Color.Transparent, Margin = Padding.Empty, Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var copy = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5,
            BackColor = Color.Transparent, Margin = Padding.Empty, Padding = Padding.Empty
        };
        copy.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        copy.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        copy.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        copy.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        copy.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        copy.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        var eyebrow = MakeLabel("NOVA  /  YOUR GAME HUB", 8, FontStyle.Bold, Color.FromArgb(208, 197, 255));
        eyebrow.Dock = DockStyle.Fill;
        var title = MakeLabel("Время играть.", 28, FontStyle.Bold, Color.White);
        title.Dock = DockStyle.Fill;
        var description = MakeLabel(
            "Запускай Roblox в один клик. Если актуальное приложение ещё не установлено, NOVA откроет установку Roblox - Windows через Microsoft Store.",
            9.2f, FontStyle.Regular, Color.FromArgb(227, 233, 252));
        description.Dock = DockStyle.Fill;
        description.Padding = new Padding(0, 2, 16, 2);

        var actionRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 1,
            BackColor = Color.Transparent, Margin = Padding.Empty, Padding = Padding.Empty
        };
        actionRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        actionRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        _launchButton.Dock = DockStyle.Left;
        _launchButton.Width = 238;
        _launchButton.Margin = Padding.Empty;
        actionRow.Controls.Add(_launchButton, 0, 0);

        var feedbackStack = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
            BackColor = Color.Transparent, Margin = Padding.Empty, Padding = new Padding(0, 1, 12, 0)
        };
        feedbackStack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        feedbackStack.RowStyles.Add(new RowStyle(SizeType.Percent, 65));
        feedbackStack.RowStyles.Add(new RowStyle(SizeType.Percent, 35));
        _launchFeedback.Dock = DockStyle.Fill;
        _launchFeedback.ForeColor = Color.FromArgb(223, 229, 248);
        _installProgress.Dock = DockStyle.Fill;
        _installProgress.Margin = new Padding(0, 5, 0, 7);
        feedbackStack.Controls.Add(_launchFeedback, 0, 0);
        feedbackStack.Controls.Add(_installProgress, 0, 1);
        copy.Controls.Add(eyebrow, 0, 0);
        copy.Controls.Add(title, 0, 1);
        copy.Controls.Add(description, 0, 2);
        copy.Controls.Add(actionRow, 0, 3);
        copy.Controls.Add(feedbackStack, 0, 4);

        var artHost = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Margin = new Padding(8, 0, 0, 0) };
        var logo = new PictureBox
        {
            Image = AppAssets.BrandMark, SizeMode = PictureBoxSizeMode.Zoom, Size = new Size(190, 190),
            BackColor = Color.Transparent, Anchor = AnchorStyles.None
        };
        artHost.Controls.Add(logo);
        artHost.Resize += (_, _) =>
        {
            int size = Math.Max(104, Math.Min(206, Math.Min(artHost.ClientSize.Width - 8, artHost.ClientSize.Height - 8)));
            logo.Size = new Size(size, size);
            logo.Location = new Point(
                Math.Max(0, (artHost.ClientSize.Width - logo.Width) / 2),
                Math.Max(0, (artHost.ClientSize.Height - logo.Height) / 2));
        };
        layout.Controls.Add(copy, 0, 0);
        layout.Controls.Add(artHost, 1, 0);
        hero.Controls.Add(layout);
        return hero;
    }

    private Control BuildInstallCard()
    {
        var card = new NovaCard
        {
            Dock = DockStyle.Fill, Margin = new Padding(8), Padding = new Padding(20, 16, 20, 14),
            FillColor = SurfaceColor, BorderColor = BorderColor, Radius = 18
        };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
            BackColor = Color.Transparent, Margin = Padding.Empty, Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var details = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
            BackColor = Color.Transparent, Margin = Padding.Empty, Padding = Padding.Empty
        };
        details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        details.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
        details.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        details.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var tag = MakeLabel("ROBLOX - WINDOWS  /  INSTALLATION", 7.5f, FontStyle.Bold, MutedTextColor);
        tag.Dock = DockStyle.Fill;
        _installStatus.Dock = DockStyle.Fill;
        _installStatus.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        _installDetails.Dock = DockStyle.Fill;
        details.Controls.Add(tag, 0, 0);
        details.Controls.Add(_installStatus, 0, 1);
        details.Controls.Add(_installDetails, 0, 2);

        var actions = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
            BackColor = Color.Transparent, Margin = new Padding(14, 8, 0, 8), Padding = Padding.Empty
        };
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        actions.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        actions.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        var refresh = MakeSecondaryButton("ПРОВЕРИТЬ", 120, 34);
        refresh.Dock = DockStyle.Fill;
        refresh.Margin = new Padding(0, 0, 0, 5);
        refresh.Click += (_, _) => RefreshInstallationStatus(refreshStoreLookup: true);
        var website = MakeSecondaryButton("ОБНОВИТЬ", 120, 34);
        website.Dock = DockStyle.Fill;
        website.Margin = new Padding(0, 5, 0, 0);
        website.Click += (_, _) => OpenRobloxInstallPage();
        actions.Controls.Add(refresh, 0, 0);
        actions.Controls.Add(website, 0, 1);
        layout.Controls.Add(details, 0, 0);
        layout.Controls.Add(actions, 1, 0);
        card.Controls.Add(layout);
        return card;
    }

    private Control BuildFeatureTile(string number, string title, string description, Action action, Color accent)
    {
        var card = new NovaCard
        {
            Dock = DockStyle.Fill, Margin = new Padding(8), Padding = new Padding(15, 13, 14, 12),
            FillColor = SurfaceColor, BorderColor = BorderColor, Radius = 16
        };
        var stack = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4,
            BackColor = Color.Transparent, Margin = Padding.Empty, Padding = Padding.Empty
        };
        stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 17));
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
        stack.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        var tag = MakeLabel(number + "  /  NOVA MODULE", 7, FontStyle.Bold, accent);
        tag.Dock = DockStyle.Fill;
        var heading = MakeLabel(title, 9.5f, FontStyle.Bold, MainTextColor);
        heading.Dock = DockStyle.Fill;
        var body = MakeLabel(description, 7.9f, FontStyle.Regular, MutedTextColor);
        body.Dock = DockStyle.Fill;
        var open = MakeTextButton("ОТКРЫТЬ  →", 7.2f, 130);
        open.Dock = DockStyle.Fill;
        open.TextAlign = ContentAlignment.MiddleLeft;
        open.Click += (_, _) => action();
        stack.Controls.Add(tag, 0, 0);
        stack.Controls.Add(heading, 0, 1);
        stack.Controls.Add(body, 0, 2);
        stack.Controls.Add(open, 0, 3);
        card.Controls.Add(stack);
        return card;
    }
}