# NOVA LAUNCHER — ПОЛНЫЙ КОНТЕКСТНЫЙ ПРОМТ ДЛЯ ПЕРЕДАЧИ ДРУГОМУ ИИ

Обновлено: 2026-12-04
Проект: NOVA Launcher 0.1.0
GitHub: https://github.com/abu600x-create/NOVA-Launcher
Владелец: abu600x-create
Ветка: main
Стек: C# / .NET 10 / Windows Forms / win-x64 single-file EXE
Язык общения: русский

ИНСТРУКЦИЯ СЛЕДУЮЩЕМУ ИИ: продолжай именно существующий NOVA Launcher, не начинай проект с нуля. Перед изменениями изучи этот файл и исходники. После каждого ответа пользователю обновляй этот контекст: история разговора, решения, точный GitHub/Actions статус и полное содержимое каждого файла. Не утверждай, что EXE готов, пока GitHub Actions не завершился успешно и сам artifact не скачан и не проверен.

## 1. ЦЕЛЬ ПРОЕКТА

Пользователь хочет собственный Roblox launcher/bootstrapper под названием NOVA Launcher, ориентированный по функциональности на Voidstrap: красивый Windows EXE, анимированный loader, шрифты, курсоры, темы, FPS-related настройки, оптимизация и удобный запуск Roblox. Технологии — C#/.NET, исходник .cs, компиляция на Windows через dotnet publish либо GitHub Actions Windows runner.

Текущая версия — ранний прототип 0.1.0 на Windows Forms. Не переписывай его без необходимости; улучшай постепенно.

## 2. ПОЛНАЯ ИСТОРИЯ ПРОЕКТНОЙ ЧАСТИ ДИАЛОГА

### Пользовательское сообщение 1 — первоначальная идея

Оригинальный запрос:

> давай сделаем свой аунер для роблокс, там можно будет выбрать шрифт курсор,анлок фпс оптимизация,и тд короче функции примерноо какк в voidstrap делать будем exe расивый лоадер ерез /net компияцию и .cs давай 1 проотип именно код не зип

Смысл: сделать свой Roblox launcher как Voidstrap по направлению возможностей, выбрать шрифт/курсор, FPS/оптимизацию, красивый loader и EXE. Первый результат — именно C# код, не ZIP.

### Ответ ассистента 1 — первый прототип

Ассистент выбрал C# + .NET Windows Forms. Перед разработкой проверил Roblox Fast Flags: локальные Fast Flags ограничены официальным allowlist, поэтому не стал использовать старые неофициальные FPS-флаги. В прототипе FPS — подсказка к штатной настройке Roblox Maximum Frame Rate; настройка шрифта и курсора пока действует только в окне NOVA, не на игровом клиенте.

Созданы Program.cs и NovaRobloxLauncher.csproj. Были заявлены тёмный интерфейс, запуск Roblox, выбор шрифта/курсора, базовая FPS-подсказка, очистка старых логов, сохранение настроек.

### Пользовательское сообщение 2 — требования к процессу, restore и передаче контекста

Оригинал:

> и не надо ресторе делать,и самаЯ обязательная чатьс после каждоого сообщение пиши контекстный промт за весь чат ну сучай лимита,дам другой ии она наччнет РОВНО с этого моомента в промт должно входить коды файлов и тд,и если ты можешь создай репозицию на итхабе,так ече будет сама будешь exe делать

Требования:
- Не просить пользователя выполнять отдельный dotnet restore; локальный BAT должен запускать единый dotnet publish.
- После каждого ответа давать большой контекстный промт по всей проектной части разговора.
- Контекст обязательно должен содержать историю, решения и полный код всех файлов.
- Самостоятельно получать реальный EXE, по возможности через GitHub Actions Windows runner.
- По возможности создать и вести GitHub repo.

Ассистент подготовил BuildNOVA.bat, .github/workflows/build-windows.yml, README.md, .gitignore, расширенный NOVA_CONTEXT_PROMPT.md. Было объяснено, что dotnet publish может внутренне сделать implicit restore на чистом проекте; отдельной команды restore в BAT нет. Среда Linux, локально WinForms EXE собрать нельзя.

### Пользовательское сообщение 3 — все файлы и GitHub-статус

Оригинал:

> дай скачат ьвсе файлы,и ты подкллчилась к гитхаб? и в контекст промт деай громным ой итхаб и ВСЯ история ата вся и ккаждый код

Пользователь попросил ссылки на все файлы, фактическое подтверждение подключения GitHub и большой контекст со всей историей и каждым кодом.

Ассистент проверил GitHub connector: авторизованный логин abu600x-create. На тот момент новый репозиторий ещё не существовал. Были выданы отдельные ссылки на файлы и большой handoff контекст.

### Пользовательское сообщение 4 — создать GitHub и дать ZIP

Оригинал:

> ВСНЕ СООЗДАЙ ГИТХАБ,И СДЕЛАЙ ТАМ И ДАЙ ССЫЛУ НА ВЕСЬ ИЗП

Пользователь попросил самостоятельно создать репозиторий, загрузить весь проект и дать ссылку на ZIP. Тогда get_repo для abu600x-create/NOVA-Launcher вернул 404; в доступном наборе GitHub-инструментов не было create_repository. Ассистент честно сообщил, что не может сам создать repo в этот момент и попросил пользователя создать пустой репозиторий.

### Пользовательское сообщение 5 — repo создан пользователем

Оригинал был написан с неправильной раскладкой:

> DCT CJJPLFK HTGJ NOVA-Launcher NTGTHM CLTRKFQ

Расшифровка:

> ВСЕ СОЗДАЛ РЕПО NOVA-Launcher ТЕПЕРЬ СДЕЛАЙ

Ассистент повторно вызвал get_repo и успешно нашёл новый public repo abu600x-create/NOVA-Launcher, после чего последовательно загрузил все основные файлы. Никакие другие репозитории аккаунта не менялись.

### Последнее пользовательское сообщение — выполнить загрузку

Пользователь подтвердил, что repo создан, и попросил доделать работу. Ассистент начал загрузку файлов и запуск Actions.

## 3. ПРЕДПОЧТЕНИЯ ПОЛЬЗОВАТЕЛЯ

1. Всегда общаться по-русски.
2. Быть честным: не говорить, что код работает/EXE готов, если это не проверено.
3. Не добавлять отдельный dotnet restore как шаг для пользователя. dotnet publish запускается один раз; .NET SDK может делать implicit restore внутри publish — не добавлять --no-restore в чистый проект, если assets отсутствуют.
4. После каждого ответа обязателен большой актуальный NOVA_CONTEXT_PROMPT.md со всей историей и полным содержимым каждого файла. Давать ссылку на него.
5. Пользователь сначала попросил код без ZIP, затем явно попросил полный ZIP — для полного комплекта предоставлять ZIP плюс прямые ссылки/ссылку на repo.
6. Пользователь ожидает, что ассистент сам проверит GitHub Actions, скачает реальный EXE artifact после успешной сборки и даст ссылку.
7. Не затрагивать прочие репозитории пользователя.
8. Не запрашивать GitHub PAT, пароль или иные credentials; коннектор уже авторизован.
9. Продолжать текущую архитектуру, улучшать пошагово.

## 4. GITHUB — ПОДТВЕРЖДЁННОЕ СОСТОЯНИЕ

GitHub connector подключён и авторизован под аккаунтом abu600x-create.

- Репозиторий: https://github.com/abu600x-create/NOVA-Launcher
- Visibility: public
- Repository ID: 1483477140
- Default branch: main
- Подключение имеет push/admin permissions к этому репозиторию.

### Файлы и коммиты

| Файл | Commit |
|---|---|
| README.md | 3759eca5c58df45e25619e7ba2c662f3d3776769 |
| NovaRobloxLauncher.csproj | b8c522fa5f994a87dc09be4b38432b2f0c6e844b |
| .gitignore | 726d6b47522deee37ad971ae88365c1d43cf91a1 |
| BuildNOVA.bat | 867880a9d3cbcc70b3cfdbec5305dfb7287cd494 |
| .github/workflows/build-windows.yml | a152368443d5fa959c0162a0a1fe2269c90d7017 |
| Program.cs первоначальная версия | ffaf7ecb34c1e779345449c0ae870fa159b6db |
| Program.cs с исправлениями компиляции | 918c993d0598b104ab96ff31f1df78e8f4daf791 |

Последний blob SHA Program.cs после исправления: 5b410b6a0379daf197e64baea8d7a119b378cfb6.

Repo и push доступны. Другие репозитории пользователя не затрагивались.

## 5. GITHUB ACTIONS — ТЕКУЩИЕ ЗАПУСКИ

Workflow: Build NOVA Launcher (Windows).

- Run 1: ID 47335018064, commit a152368..., conclusion failure. Он стартовал на промежуточном коммите, когда Program.cs ещё не был загружен — не считать доказательством ошибок приложения.
- Run 2: ID 47335152472, commit ffaf7ec..., conclusion failure. В логах найдены реальные ошибки:
  - CS1628: out-параметр status захватывался в lambda в BuildSidebar.
  - WFO1000: свойства Radius, ColorA, ColorB, ReducedEffects компонента GradientPanel не задавали designer serialization behavior.
- Исправления отправлены новым коммитом 918c993d0598b104ab96ff31f1df78e8f4daf791.
- Run 3, ID 47335379354, commit 918c993d0598b104ab96ff31f1df78e8f4daf791, завершился SUCCESS. Его artifact ID 15842030367 был скачан и проверен.
- Run 4, ID 47335551801, commit 5b04898c7035feb99593ca03432f01b6ba5d8ff1 (загрузка полного handoff-файла), завершился SUCCESS. Artifact ID 15840768096.
- Run 5, ID 47335845344, commit 19bd150921e9ba3a0e9796f6213eb3dc63649f41 (обновлённый контекст с точным статусом сборки), завершился SUCCESS. Ссылка: https://github.com/abu600x-create/NOVA-Launcher/actions/runs/47335845344. Artifact ID 15842071048, name NOVA-Launcher-win-x64, размер ZIP 51,667,914 bytes, GitHub digest sha256:4a8c8fb75cb7f9ea2bc5a98e3efcf008d16c3fac4afbf2c1307f1a25a42ed83e.
- Свежий artifact run 5 скачан и распакован. Внутри NOVA Launcher.exe, формат PE32+ Windows GUI x86-64, размер 51,667,766 bytes, SHA-256 a7c532c2dd0d6f4e756daf9cfed61a41a476c691aa2e60bb763885ce6a515f75.

Сборка подтверждена успешно; EXE реально скачан и проверен.

## 6. ЧТО ИСПРАВЛЕНО В PROGRAM.CS ПОСЛЕ ПЕРВОЙ СБОРКИ

### Ошибка CS1628

В BuildSidebar было:
- status = MakeLabel(...);
- resize lambda обращалась к status.Location, а status — out-параметр.

Исправлено на локальную переменную statusLabel, назначенную в status; lambda обращается к statusLabel.

### Ошибки WFO1000

Добавлен using System.ComponentModel;. На публичные свойства класса GradientPanel добавлен атрибут DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), чтобы Windows Forms analyzer не требовал serialization metadata для runtime-only properties:
- Radius
- ColorA
- ColorB
- ReducedEffects

Не удалять эти атрибуты без причины: исправление должно пройти .NET 10 WinForms analyzer.

## 7. ТЕКУЩИЕ ВОЗМОЖНОСТИ ПРОТОТИПА 0.1.0

- Тёмный Windows Forms интерфейс NOVA.
- Верхняя brand bar, sidebar navigation.
- Страницы Dashboard, Appearance, Performance/Optimization.
- Выбор шрифта окна NOVA.
- Выбор системного курсора окна NOVA (обычный, рука, прицел).
- Запуск Roblox через roblox://, fallback на https://www.roblox.com/home.
- FPS-предпочтение: 60/120/144/240 и подсказка открыть штатную настройку Roblox Esc → Settings → Maximum Frame Rate. Это не FPS unlocker.
- Очистка только Roblox log-файлов старше 14 дней в %LocalAppData%\\Roblox\\logs.
- Опциональная автоматическая очистка таких логов при запуске.
- Опция уменьшения визуальных эффектов главной страницы NOVA.
- Настройки сохраняются в %AppData%\\NovaRobloxLauncher\\settings.json.

## 8. БЕЗОПАСНОСТЬ И ОГРАНИЧЕНИЯ

- Не возвращать устаревшие Fast Flag hacks в качестве FPS unlocker: Roblox ограничил локальные Fast Flags официальным allowlist. Перепроверять текущие правила Roblox перед изменениями.
- FpsHint только preference/reminder. Не обещать, что сама настройка NOVA увеличивает FPS.
- Выбор шрифта/курсора пока меняет NOVA UI, не игровой клиент Roblox.
- Не внедрять DLL, не патчить Roblox-клиент, не менять память процесса и не обходить античит/защиту.
- Не делать разрушительную очистку. Сейчас удаляются только старые логи Roblox старше 14 дней.
- Не требовать администратора без необходимости.

## 9. СТРУКТУРА РЕПОЗИТОРИЯ

NOVA-Launcher/
├── Program.cs
├── NovaRobloxLauncher.csproj
├── BuildNOVA.bat
├── README.md
├── .gitignore
├── NOVA_CONTEXT_PROMPT.md
└── .github/
    └── workflows/
        └── build-windows.yml

## 10. СБОРКА

### Локально на Windows
Требуется .NET 10 SDK. Запустить BuildNOVA.bat. Он делает один dotnet publish (без отдельного ручного restore) и выводит self-contained single-file EXE в publish\\NOVA Launcher.exe.

На чистом проекте dotnet publish сам может восстановить packages/assets автоматически. Это нормальная работа SDK, не отдельное действие пользователя.

### Через GitHub Actions
Workflow на windows-latest:
1. checkout;
2. setup .NET 10;
3. dotnet publish win-x64, self-contained, PublishSingleFile;
4. upload artifact NOVA-Launcher-win-x64.

Перед выдачей EXE проверить run conclusion success, artifact name/id, скачать artifact, открыть ZIP и подтвердить наличие NOVA Launcher.exe.

## 11. ЧТО СЛЕДУЕТ СДЕЛАТЬ ПРЯМО СЕЙЧАС

1. Поддерживать локальный NOVA_CONTEXT_PROMPT.md и ZIP в актуальном состоянии после каждого ответа.
2. Следующую разработку вести от текущего рабочего состояния; Run 5 успешно собрал актуальный Windows x64 EXE, artifact скачан и проверен.
3. Следующий этап разработки: улучшить внешний вид/loader, настроить темы, курсоры и шрифты NOVA, затем расширить безопасные функции оптимизации.

## 12. ПРАВИЛО КАЖДОГО СЛЕДУЮЩЕГО ОТВЕТА

В конце каждого ответа обязательно дать ссылку на свежий NOVA_CONTEXT_PROMPT.md. Внутри него всегда должны быть:
- полная проектная история диалога (включая исходные пользовательские сообщения и итоги ответов ассистента);
- все текущие решения и требования;
- точный GitHub / commit / Actions / artifact статус;
- полный актуальный исходный код каждого файла, а не только описания;
- новые ошибки и точные исправления;
- следующий шаг для продолжения с того же момента.

Не вставлять в контекст credentials, secrets или GitHub tokens.

---

## 13. ПОЛНОЕ АКТУАЛЬНОЕ СОДЕРЖИМОЕ ФАЙЛОВ РЕПОЗИТОРИЯ

Ниже — полное содержимое всех текущих исходных/конфигурационных файлов из GitHub branch main, полученное через GitHub file fetch при формировании этого файла. Эти блоки — источник истины для продолжения проекта.


### FILE: Program.cs

```csharp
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
```

### FILE: NovaRobloxLauncher.csproj

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <EnableWindowsTargeting>true</EnableWindowsTargeting>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <AssemblyName>NOVA Launcher</AssemblyName>
    <RootNamespace>NovaRobloxLauncher</RootNamespace>
  </PropertyGroup>
</Project>
```

### FILE: BuildNOVA.bat

```bat
@echo off
setlocal
cd /d "%~dp0"

echo ========================================
echo        NOVA Launcher - Windows build
echo ========================================
echo.

dotnet publish ".\NovaRobloxLauncher.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o ".\publish"
if errorlevel 1 (
    echo.
    echo Build failed. Install the .NET 10 SDK and try again.
    pause
    exit /b 1
)

echo.
echo Build complete: %~dp0publish\NOVA Launcher.exe
pause
```

### FILE: .github/workflows/build-windows.yml

```yaml
name: Build NOVA Launcher (Windows)

on:
  push:
    branches: [ main ]
  workflow_dispatch:

permissions:
  contents: read

jobs:
  publish:
    runs-on: windows-latest
    steps:
      - name: Checkout source
        uses: actions/checkout@v4

      - name: Install .NET 10 SDK
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: 10.0.x

      - name: Publish single-file Windows executable
        shell: pwsh
        run: >-
          dotnet publish ./NovaRobloxLauncher.csproj
          --configuration Release
          --runtime win-x64
          --self-contained true
          -p:PublishSingleFile=true
          -p:IncludeNativeLibrariesForSelfExtract=true
          -p:EnableCompressionInSingleFile=true
          --output ./artifacts

      - name: Upload executable
        uses: actions/upload-artifact@v4
        with:
          name: NOVA-Launcher-win-x64
          path: ./artifacts/NOVA Launcher.exe
          if-no-files-found: error
          compression-level: 0
```

### FILE: README.md

```markdown
# NOVA Launcher

Early Windows Forms prototype of a Roblox launcher, built with C# and .NET 10.

## Current prototype

- Dark NOVA desktop UI with Home, Appearance, and Optimization pages.
- Launcher font selection and launcher cursor selection.
- Roblox launch via the `roblox://` protocol, with website fallback.
- FPS preference note that points users to Roblox's own Maximum Frame Rate setting.
- Optional cleanup of Roblox log files older than 14 days.
- Local JSON settings stored under `%AppData%\NovaRobloxLauncher\settings.json`.

The prototype does not patch Roblox, inject DLLs, modify game memory, or bypass Roblox protections. The current FPS selector is a reminder/preference only; it does not unlock or force an FPS limit. Launcher font/cursor settings affect NOVA itself, not the Roblox game window.

## Build on Windows

Install the .NET 10 SDK, then double-click `BuildNOVA.bat`.

The script invokes one `dotnet publish` command. There is no separate `dotnet restore` step. On a clean project, the .NET SDK may perform its normal implicit dependency/framework restore as part of `dotnet publish`.

Output:

```text
publish\NOVA Launcher.exe
```

## Build with GitHub Actions

The workflow at `.github/workflows/build-windows.yml` builds a self-contained, single-file Windows x64 executable on pushes to `main` and on manual workflow dispatch. The executable is uploaded as the `NOVA-Launcher-win-x64` workflow artifact.

## Project files

- `Program.cs` — application source.
- `NovaRobloxLauncher.csproj` — .NET project configuration.
- `BuildNOVA.bat` — local Windows build helper.
- `.github/workflows/build-windows.yml` — automated Windows build.
```

### FILE: .gitignore

```text
**/bin/
**/obj/
/publish/
/artifacts/
.vs/
*.user
*.suo
```

---

## 14. ПОСЛЕДНЯЯ ЗАПИСЬ ДЛЯ HANDOFF

Текущий ответ ассистента: пользователь сообщил, что репозиторий создан. Ассистент подтвердил repository и начал загрузку. В main успешно отправлены все шесть файлов; Program.cs затем исправлен отдельным коммитом 918c993d0598b104ab96ff31f1df78e8f4daf791. Ошибки предыдущего run 2 зафиксированы и устранены. Run 3 ожидает проверки. Не останавливайся на сообщении об ошибке: прочитай логи, внеси корректировки и добейся успешной сборки, пока это возможно.


---

# 15. НОВОЕ ТРЕБОВАНИЕ ПОЛЬЗОВАТЕЛЯ — BAT ДЛЯ GITHUB

Пользователь попросил: «дай мне батник котоырй создадит репо гитхаб и ты оттуда сдеаешь».

Смысл: дать готовый Windows .bat, который пользователь запускает в папке проекта. BAT проверяет Git и GitHub CLI, открывает безопасную браузерную авторизацию gh auth login --web при необходимости, показывает username, спрашивает название репозитория и public/private, отображает список файлов перед публикацией, затем создаёт репозиторий или подключается к уже существующему и отправляет commit/push. Никаких PAT/паролей в BAT нет; принудительного push нет; список файлов нужно проверить на секреты до подтверждения.

ВАЖНО: для текущего проекта NOVA репозиторий уже существует и доступен: https://github.com/abu600x-create/NOVA-Launcher. Пользователь уже создал его сам, а GitHub connector имеет доступ к нему. Этот BAT — универсальный инструмент для создания/публикации репозитория из выбранной папки в будущем. При выборе имени NOVA-Launcher он обнаружит существующий repo и попробует push, а не создаст дубликат.

Файл CreateGitHubRepo.bat загружен в root репозитория, commit 87e5a52d7e1b035609fc4be1011d333c3dd23192.
Workflow обновлён через commit 644d9df7f55ea9e01e4ca17543a18457899f3a1d: push, содержащий только NOVA_CONTEXT_PROMPT.md, не запускает лишнюю Windows-сборку (paths-ignore для NOVA_CONTEXT_PROMPT.md).

## 15.1 ПОЛНЫЙ КОД CreateGitHubRepo.bat

АКТУАЛЬНЫЙ КОД после исправления отсутствующего GitHub CLI. Именно эта версия находится в GitHub branch main.

```bat
@echo off
setlocal EnableExtensions
cd /d "%~dp0"

cls
echo ================================================
echo       GITHUB REPOSITORY CREATOR
echo ================================================
echo.
echo Folder: %CD%
echo This script creates a GitHub repository or pushes this folder
echo to an existing repository, after showing you the files first.
echo.

where git >nul 2>&1
if errorlevel 1 (
    echo ERROR: Git for Windows is not installed.
    echo Install it from: https://git-scm.com/download/win
    echo Then reopen this window and run this BAT again.
    pause
    exit /b 1
)

where gh >nul 2>&1
if errorlevel 1 (
    echo GitHub CLI is not installed. Trying to install it automatically...
    echo.
    where winget >nul 2>&1
    if errorlevel 1 (
        echo ERROR: Windows Package Manager ^(winget^) is not available.
        echo Install GitHub CLI manually from:
        echo https://cli.github.com/
        echo Then reopen this window and run this BAT again.
        pause
        exit /b 1
    )

    winget install --id GitHub.cli --exact --source winget --accept-package-agreements --accept-source-agreements
    if errorlevel 1 (
        echo.
        echo WARNING: Automatic installation did not complete successfully.
        echo You can install GitHub CLI manually from:
        echo https://cli.github.com/
        pause
        exit /b 1
    )

    rem Refresh PATH for this BAT process; winget usually updates only new terminals.
    if exist "%ProgramFiles%\GitHub CLI\gh.exe" set "PATH=%ProgramFiles%\GitHub CLI;%PATH%"
    if exist "%LOCALAPPDATA%\Programs\GitHub CLI\gh.exe" set "PATH=%LOCALAPPDATA%\Programs\GitHub CLI;%PATH%"
)

where gh >nul 2>&1
if errorlevel 1 (
    echo.
    echo GitHub CLI was installed, but this window cannot find gh.exe yet.
    echo Close this window, open a new one, and run this BAT again.
    echo If it still fails, install manually from https://cli.github.com/
    pause
    exit /b 1
)

gh auth status >nul 2>&1
if errorlevel 1 (
    echo GitHub CLI is not signed in. Starting secure browser login...
    gh auth login --hostname github.com --git-protocol https --web
    if errorlevel 1 (
        echo ERROR: GitHub browser login did not complete.
        pause
        exit /b 1
    )
)

gh auth setup-git >nul 2>&1
if errorlevel 1 (
    echo WARNING: Could not configure Git credential helper automatically.
    echo Git push may ask you to authenticate.
)

set "GH_USER="
set "GH_ID="
for /f "delims=" %%A in ('gh api user --jq .login 2^>nul') do set "GH_USER=%%A"
for /f "delims=" %%A in ('gh api user --jq .id 2^>nul') do set "GH_ID=%%A"
if not defined GH_USER (
    echo ERROR: Could not read the signed-in GitHub username.
    pause
    exit /b 1
)

echo.
echo Signed in to GitHub as: %GH_USER%
echo.
set "REPO_NAME=NOVA-Launcher"
set /p "REPO_NAME=Repository name [NOVA-Launcher]: "
if not defined REPO_NAME set "REPO_NAME=NOVA-Launcher"
if not "%REPO_NAME:\=%"=="%REPO_NAME%" goto InvalidRepoName
if not "%REPO_NAME:/=%"=="%REPO_NAME%" goto InvalidRepoName

set "VISIBILITY_FLAG=--public"
set /p "VISIBILITY=Visibility (public/private) [public]: "
if /I "%VISIBILITY%"=="private" set "VISIBILITY_FLAG=--private"
if /I not "%VISIBILITY%"=="" if /I not "%VISIBILITY%"=="public" if /I not "%VISIBILITY%"=="private" goto InvalidVisibility

set "DESCRIPTION=NOVA project repository"
set /p "DESCRIPTION=Repository description [NOVA project repository]: "
if not defined DESCRIPTION set "DESCRIPTION=NOVA project repository"

set "FULL_REPO=%GH_USER%/%REPO_NAME%"
set "TARGET_URL=https://github.com/%FULL_REPO%.git"
echo.
echo Target repository: https://github.com/%FULL_REPO%
echo Local folder:      %CD%
echo.

if not exist ".git" (
    git init
    if errorlevel 1 (
        echo ERROR: Could not initialise Git in this folder.
        pause
        exit /b 1
    )
)

git branch -M main
if errorlevel 1 (
    echo ERROR: Could not set the local branch to main.
    pause
    exit /b 1
)

for /f "delims=" %%A in ('git config user.name 2^>nul') do set "GIT_AUTHOR=%%A"
if not defined GIT_AUTHOR git config user.name "%GH_USER%"
for /f "delims=" %%A in ('git config user.email 2^>nul') do set "GIT_EMAIL=%%A"
if not defined GIT_EMAIL git config user.email "%GH_ID%+%GH_USER%@users.noreply.github.com"

echo Staging files in this folder...
git add -A
if errorlevel 1 (
    echo ERROR: git add failed.
    pause
    exit /b 1
)

echo.
echo Files staged for upload:
git status --short
echo.
echo IMPORTANT: Make sure the list does not contain passwords, API tokens,
echo private keys, .env files, or other confidential information.
set "CONFIRM_FILES="
set /p "CONFIRM_FILES=Publish these files to GitHub? Type Y to continue: "
if /I not "%CONFIRM_FILES%"=="Y" (
    echo Cancelled. Nothing was pushed to GitHub. Staged files remain local.
    pause
    exit /b 0
)

git diff --cached --quiet
if errorlevel 1 (
    git commit -m "Publish project files"
    if errorlevel 1 (
        echo ERROR: Git commit failed.
        pause
        exit /b 1
    )
) else (
    git rev-parse --verify HEAD >nul 2>&1
    if errorlevel 1 (
        echo ERROR: There are no files to commit. Add project files and try again.
        pause
        exit /b 1
    )
)

gh repo view "%FULL_REPO%" --json name --jq .name >nul 2>&1
if errorlevel 1 (
    echo Creating GitHub repository...
    gh repo create "%REPO_NAME%" %VISIBILITY_FLAG% --description "%DESCRIPTION%"
    if errorlevel 1 (
        echo ERROR: GitHub repository creation failed.
        echo Check the GitHub CLI message above. No force-push was attempted.
        pause
        exit /b 1
    )
) else (
    echo Repository already exists. It will be used.
)

git remote get-url origin >nul 2>&1
if errorlevel 1 (
    git remote add origin "%TARGET_URL%"
) else (
    git remote get-url origin | findstr /I /X /C:"%TARGET_URL%" >nul
    if errorlevel 1 (
        echo.
        echo An origin remote is already configured:
        git remote get-url origin
        echo Target origin: %TARGET_URL%
        choice /C YN /N /M "Replace origin with the target repository? (Y/N): "
        if errorlevel 2 (
            echo Cancelled. The existing remote was not changed.
            pause
            exit /b 0
        )
        git remote set-url origin "%TARGET_URL%"
    )
)
if errorlevel 1 (
    echo ERROR: Could not configure the origin remote.
    pause
    exit /b 1
)

echo.
echo Pushing main branch to GitHub...
git push -u origin main
if errorlevel 1 (
    echo ERROR: Push failed. The remote may contain unrelated commits.
    echo This script intentionally does not force-push or overwrite remote history.
    pause
    exit /b 1
)

echo.
echo ================================================
echo SUCCESS! Repository is ready:
echo https://github.com/%FULL_REPO%
echo ================================================
echo.
echo Send this repository URL in ChatGPT. The assistant can inspect it if it is
echo public or the connected GitHub account has permission to access it.
echo.
pause
exit /b 0

:InvalidRepoName
echo ERROR: Use only a repository name, without slashes or folder paths.
pause
exit /b 1

:InvalidVisibility
echo ERROR: Visibility must be public or private.
pause
exit /b 1
```

## 15.2 ТЕКУЩАЯ ВЕРСИЯ GITHUB WORKFLOW

Файл .github/workflows/build-windows.yml (полное содержимое):

```yaml
name: Build NOVA Launcher (Windows)

on:
  push:
    branches: [ main ]
    paths-ignore:
      - 'NOVA_CONTEXT_PROMPT.md'
  workflow_dispatch:

permissions:
  contents: read

jobs:
  publish:
    runs-on: windows-latest
    steps:
      - name: Checkout source
        uses: actions/checkout@v4

      - name: Install .NET 10 SDK
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: 10.0.x

      - name: Publish single-file Windows executable
        shell: pwsh
        run: >-
          dotnet publish ./NovaRobloxLauncher.csproj
          --configuration Release
          --runtime win-x64
          --self-contained true
          -p:PublishSingleFile=true
          -p:IncludeNativeLibrariesForSelfExtract=true
          -p:EnableCompressionInSingleFile=true
          --output ./artifacts

      - name: Upload executable
        uses: actions/upload-artifact@v4
        with:
          name: NOVA-Launcher-win-x64
          path: ./artifacts/NOVA Launcher.exe
          if-no-files-found: error
          compression-level: 0
```

## 15.3 ТЕКУЩИЙ GITHUB ACTIONS СТАТУС

- Repo: https://github.com/abu600x-create/NOVA-Launcher (public).
- CreateGitHubRepo.bat загружен в root репозитория.
- Workflow исключает handoff-only изменения из триггера сборки.
- Run 7: ID 47337007327, commit 87e5a52d7e1b035609fc4be1011d333c3dd23192; при последней проверке in_progress.
- Run 8: ID 47337038449, commit 644d9df7f55ea9e01e4ca17543a18457899f3a1d; при последней проверке in_progress.
- Последняя подтверждённая сборка приложения до этих helper-only изменений: run 6 ID 47336276280, success, artifact ID 15841807772. EXE скачан и проверен как PE32+ Windows GUI x86-64.
- Следующий ИИ должен перепроверить run 7/8 и при необходимости скачать последний artifact. Не утверждать что эти запуски успешны, пока не проверены.

## 15.4 НОВОЕ ПРАВИЛО ДЛЯ CreateGitHubRepo.bat

Положить BAT в корень локальной папки проекта и запустить. Требуются Git for Windows и GitHub CLI (gh). Если gh не авторизован, скрипт запускает интерактивный web login в браузере. Пользователь видит GitHub account, вводит имя репозитория и visibility, видит staged file list и подтверждает публикацию. Скрипт создаёт репозиторий если его нет; если он уже есть — подключает origin и push-ит main. Если remote имеет несвязанные commits, обычный push завершится ошибкой, force-push не выполняется. Пользователь должен сообщить ассистенту полученный GitHub URL. Работа с private repo возможна, только если текущая GitHub-интеграция имеет доступ к нему.


## 15.5 ФИНАЛЬНЫЙ СТАТУС ПОСЛЕ ЗАГРУЗКИ BAT И WORKFLOW

Последняя повторная проверка от 2026-12-04:

- Run 7, ID 47337007327, commit 87e5a52d7e1b035609fc4be1011d333c3dd23192 (добавление CreateGitHubRepo.bat), завершился success.
- Run 8, ID 47337038449, commit 644d9df7f55ea9e01e4ca17543a18457899f3a1d (обновление workflow paths-ignore), завершился success.
- Artifact run 8: ID 15840274238, name NOVA-Launcher-win-x64, size 51,667,912 bytes, GitHub digest sha256:502154b4ddeef4ce3e32d53127dd25e256e5bee08cb37ce8335e810b1b4ef3aa.
- Artifact скачан и проверен: NOVA Launcher.exe является PE32+ executable for MS Windows 6.00 (GUI), x86-64, размер 51,667,764 bytes, SHA-256 1a30f1b1e31533a043d8321d331817318009b2b2c1a4d7276e6d7e627330dade.
- Изменения BAT/workflow успешно проходят сборку.
- NOVA_CONTEXT_PROMPT.md настроен как paths-ignore для push workflow, поэтому обновление контекста само по себе не запускает ещё одну сборку.

У пользователя есть ссылка на отдельный файл CreateGitHubRepo.bat. Для текущей NOVA repo батник не нужен — repo уже создан и ассистент имеет к нему доступ.

## 15.6 ИСПРАВЛЕНИЕ ОШИБКИ «GitHub CLI is not installed»

Пользователь запустил CreateGitHubRepo.bat и получил вывод:

```text
ERROR: GitHub CLI is not installed.
Install it with: winget install --id GitHub.cli -e
Then close and reopen this window and run this BAT again.
```

Причина: Git был установлен/доступен, но GitHub CLI (`gh`) на ПК пользователя отсутствовал.

Исправление отправлено в GitHub:
- File: CreateGitHubRepo.bat
- Commit: 52eee90874fa94fdaeda8fc605f1d708ccb14cb4
- GitHub file: https://github.com/abu600x-create/NOVA-Launcher/blob/main/CreateGitHubRepo.bat

Теперь BAT автоматически проверяет `winget` и пробует выполнить:
`winget install --id GitHub.cli --exact --source winget --accept-package-agreements --accept-source-agreements`.
После установки скрипт обновляет PATH для текущего BAT-процесса, проверяет наличие gh.exe и только затем запускает браузерную авторизацию `gh auth login --web`. Если winget недоступен, выводит ссылку https://cli.github.com/ и завершает работу. Если после установки gh.exe ещё не появился в PATH, предлагает открыть новое окно и повторить запуск.

Дополнительно исправлено сравнение git origin: вместо FOR-переменной с `%VAR%` внутри скобочного блока применяется `git remote get-url origin | findstr`, чтобы не сравнивать неинициализированную переменную. В success-сообщении исправлена опечатка `necho` на `echo`.

Безопасность: скрипт продолжает показывать staged-файлы перед публикацией и требует явное подтверждение `Y`; никаких GitHub PAT или паролей в BAT нет; force-push не делается. Пользователь должен убедиться, что в списке нет секретов/`.env`/ключей. Для установки может потребоваться подтверждение UAC или Store/winget prompt.

ВАЖНО: этот скрипт предназначен для Windows. Я не могу выполнить его на компьютере пользователя; предложенное исправление не подтверждено на его ПК до повторного запуска.

## 15.7 ТЕКУЩИЙ СТАТУС ПОСЛЕ ИСПРАВЛЕНИЯ

- Repo: https://github.com/abu600x-create/NOVA-Launcher
- Latest BAT commit: 52eee90874fa94fdaeda8fc605f1d708ccb14cb4
- Workflow config still has paths-ignore for NOVA_CONTEXT_PROMPT.md.
- A push changing CreateGitHubRepo.bat triggers a new Windows build. Check the newest Actions run after this commit; do not assume success until verified.
- Last confirmed Windows executable before the BAT-only update: run 8, ID 47337038449, SUCCESS, artifact ID 15840274238. The BAT change does not alter Program.cs or compiled app code, but the next Actions run should still be checked.

Последний пользовательский запрос: он прислал сообщение ошибки об отсутствии GitHub CLI. Следующее действие ассистента: сообщить, что BAT исправлен и теперь пробует установить gh автоматически. Дать прямую ссылку на новый BAT и обновлённый полный handoff-файл. Попросить запустить новый BAT; если winget начнёт установку, подтвердить её. Если появится новая ошибка — попросить прислать полный текст.

## 15.8 ПОСЛЕДНЕЕ ИСПРАВЛЕНИЕ BAT ПО СООБЩЕНИЮ ПОЛЬЗОВАТЕЛЯ

Пользователь запустил предыдущий CreateGitHubRepo.bat и получил ошибку `ERROR: GitHub CLI is not installed`, так как на компьютере отсутствовала команда gh.

Новая версия загружена в GitHub коммитом `523a66ed9a92a623a050d59df3eef7988e4b9bac`.

Теперь BAT:
- проверяет Git и GitHub CLI;
- если gh отсутствует, проверяет winget и запускает автоматическую установку `winget install --id GitHub.cli --exact --source winget --accept-package-agreements --accept-source-agreements`;
- обновляет PATH внутри текущего BAT-процесса для стандартных мест установки GitHub CLI;
- перепроверяет `where gh`; если CLI ещё не доступен, предлагает перезапустить терминал или открыть https://cli.github.com/;
- запускает безопасную авторизацию через браузер `gh auth login --hostname github.com --git-protocol https --web`;
- показывает список файлов до публикации и требует отдельное подтверждение `Y`;
- не передаёт force-push и не перезаписывает историю удалённого репозитория.

Дополнительно исправлены две проблемы Batch: подтверждение изменения remote origin переведено на `choice /C YN` (чтобы не было ошибки раннего раскрытия `%VARIABLE%` внутри скобочного блока); при создании нового репозитория сначала используется `gh repo create`, после чего отдельно настраивается origin и выполняется обычный `git push`.

Тестирование на компьютере пользователя ещё не выполнено. Скрипт обновлён, но пользователь должен скачать новую версию и запустить её. Если winget/установка заблокированы политикой Windows, вручную установить GitHub CLI с https://cli.github.com/ и запустить BAT снова.

Последний пользовательский запрос: прислал сообщение об отсутствии GitHub CLI. Ассистент подготовил исправленный BAT и загрузил его в repo. Следующий ответ должен дать ссылку на скачивание нового BAT, сообщить о попытке автоустановки и дать обходной ручной вариант. Контекстный файл в конце ответа обязателен.

## 15.9 ПОСЛЕДНЯЯ ПРОВЕРКА ПОСЛЕ BAT FIX — RUN 10

- Последний BAT fix commit: `523a66ed9a92a623a050d59df3eef7988e4b9bac`.
- GitHub Actions run 10: ID `47337764343`, completed, conclusion `success`. URL: https://github.com/abu600x-create/NOVA-Launcher/actions/runs/47337764343.
- Artifact ID: `15842685398`, name `NOVA-Launcher-win-x64`, ZIP size `51,667,918` bytes, GitHub digest `sha256:30674e7193f5c4de5de94f8b8af444f2a95f07f71281b2d5196a939a2e6951f3`.
- Artifact downloaded and unpacked. `NOVA Launcher.exe` size `51,667,770` bytes, format `PE32+ executable for MS Windows 6.00 (GUI), x86-64`, SHA-256 `5638546752286a07631115db64044ee2b3907326bea5b7a3cc0d2c6567ca7be8`.
- The updated BAT file is at repo root: https://github.com/abu600x-create/NOVA-Launcher/blob/main/CreateGitHubRepo.bat. It automatically attempts winget install of GitHub CLI if `gh` is missing, then browser login.
- This does not prove execution on the user's PC. User must download/run new BAT; if installation is blocked, install GitHub CLI manually from https://cli.github.com/ and rerun.

## 15.10 LAST USER MESSAGE / ASSISTANT ACTION

User pasted the old BAT console output saying GitHub CLI was not installed. Assistant rewrote CreateGitHubRepo.bat so it now installs GitHub CLI automatically through winget when available, verifies the executable/path, opens web authentication, displays staged files and asks for explicit confirmation before pushing. If winget is absent or install doesn't put gh.exe on PATH, the BAT prints the manual installation link. Assistant fixed a batch delayed-expansion issue by replacing interactive remote prompts with `choice /C YN`; no force-push is used. New BAT was uploaded in commit `523a66ed9a92a623a050d59df3eef7988e4b9bac`, and the Windows Actions run 10 success + artifact verification are recorded above.

Next response: give the user the new downloadable CreateGitHubRepo.bat file, state that it now tries to install GitHub CLI automatically, and give manual fallback command `winget install --id GitHub.cli -e` or https://cli.github.com/. Be explicit that the BAT has not yet been run on the user's PC. Also link this updated NOVA_CONTEXT_PROMPT.md.

## 15.11 ПОСЛЕДНИЙ ВОПРОС ПОЛЬЗОВАТЕЛЯ — ПОДСКАЗКА К ПОЛЮ REPOSITORY NAME

Пользователь прислал строку приглашения из BAT:

```text
Repository name [NOVA-Launcher]:
```

Ассистент объяснил: нажать Enter, чтобы принять имя по умолчанию `NOVA-Launcher`. На следующем запросе visibility нажать Enter, чтобы оставить `public`; описание также можно оставить по умолчанию нажатием Enter. Перед вводом `Y` нужно проверить staged file list на `.env`, пароли, API-токены, приватные ключи и прочие секреты.

Важный контекст: репозиторий `abu600x-create/NOVA-Launcher` уже существует. BAT должен обнаружить его через `gh repo view`, использовать как существующий repo, настроить `origin` при необходимости (после подтверждения, если он отличается), затем сделать обычный `git push -u origin main`. Он не создаёт дубликат. Если push сообщит о несвязанной удалённой истории, не использовать force-push; остановиться и разобрать конфликт.

Текущий ответ ассистента: нажать Enter на `Repository name [NOVA-Launcher]:`, затем Enter для public и описания, проверить файлы и подтвердить `Y`.

### ВАЖНОЕ УТОЧНЕНИЕ К ПОДСКАЗКЕ В 15.11

После объяснения о нажатии Enter ассистент уточнил потенциальную опасность: если пользователь запускает BAT в распакованной из ZIP папке текущего NOVA проекта, лучше отменить выполнение Ctrl+C. ZIP не содержит `.git` history; BAT сделает `git init` и первый локальный commit, а удалённый `abu600x-create/NOVA-Launcher` уже содержит собственную историю. Обычный `git push` может быть отклонён как non-fast-forward/unrelated history. Не использовать force-push.

Правильные действия:
- Для уже подключённого NOVA Launcher не запускать creator BAT; ассистент уже может работать с GitHub repo через коннектор.
- Для совершенно другого нового проекта — запустить BAT в корневой папке этого проекта и ввести желаемое уникальное имя repo (не использовать `NOVA-Launcher`, так как оно уже занято); затем выбрать public/private, проверить список staged files и только потом подтвердить `Y`.
- Если пользователь хочет связать существующую локальную папку NOVA с текущим удалённым репозиторием, сначала нужно клонировать remote или безопасно синхронизировать историю; не советовать force-push.

## 15.12 ПРОВЕРКА ПОСЛЕ СООБЩЕНИЯ «ЩАС ПРОВЕРЬ»

GitHub repo был проверен повторно:
- `abu600x-create/NOVA-Launcher` существует, public, default branch `main`; GitHub connector по-прежнему имеет admin/push permission.
- В корне присутствуют: `.github/`, `.gitignore`, `BuildNOVA.bat`, `CreateGitHubRepo.bat`, `NOVA_CONTEXT_PROMPT.md`, `NovaRobloxLauncher.csproj`, `Program.cs`, `README.md`.
- Последний коммит на момент проверки: `b03f01401665eb218a50a3f095c1b500d43c70fa`, дата `2026-12-04T12:53:14Z`, сообщение `Clarify existing repository and unrelated history safety note`.
- Предыдущие коммиты после BAT исправления — `17ac31c` (инструкция Enter для default repo name), `1d222c4` (зафиксирован успешный run 10), `ec624e2` (контекст с новой версией BAT), `523a66e` (исправленная BAT).
- Последний известный GitHub Actions run 10, ID `47337764343`, commit `523a66ed9a92a623a050d59df3eef7988e4b9bac`, `completed/success`. Artifact ID `15842685398`, скачан и проверен ранее.
- Run 9, ID `47337657969`, также `completed/success`.
- После commit `523a66e` новых коммитов от BAT-пользователя не видно: latest commit остаётся `b03f014` с сообщением нашего контекстного апдейта. Следовательно, на GitHub не появилось подтверждения, что локальный BAT завершил push. Это не позволяет узнать, что сейчас происходит на экране/компьютере пользователя.
- Репозиторий не сломан и не изменён внешним push; его текущие файлы на месте.

Важная интерпретация: если BAT запущен в распакованной ZIP-копии текущего NOVA проекта, его локальная git history не связана с удалённой историей. Не советовать нажимать `Y` и не force-push. Лучше нажать Ctrl+C и работать над текущим NOVA через уже подключённый GitHub connector. BAT предназначен прежде всего для новой отдельной папки/нового проекта с новым именем repo. Если пользователь всё же подтвердит, что это новый проект и получит ошибку — попросить полный текст ошибки.

## 15.13 ПОСЛЕДНЯЯ ПРОВЕРКА И ЗАПРОС ПОЛЬЗОВАТЕЛЯ «ВСЁ ДЕЛАЙ И ДАЙ ZIP»

Пользователь после предыдущей проверки написал: «все деай тода и дай ссылку на зип». Ассистент понимает это как просьбу закончить подготовку текущего NOVA проекта, собрать свежий полный архив с актуальными файлами, контекстом и проверенным EXE, а не создавать новый репозиторий: `abu600x-create/NOVA-Launcher` уже существует и подключён.

Повторная проверка GitHub в текущем ходе:
- Repo `abu600x-create/NOVA-Launcher`, public, default branch `main`, admin/push permission подтверждены.
- В root существуют `.github/`, `.gitignore`, `BuildNOVA.bat`, `CreateGitHubRepo.bat`, `NOVA_CONTEXT_PROMPT.md`, `NovaRobloxLauncher.csproj`, `Program.cs`, `README.md`.
- Последний коммит на момент проверки: `ae1ac7c4f6e872c5be5e46be33e2cc825a60f14e`, commit message `Record latest GitHub status check after user ran repository helper`.
- GitHub Actions run 10 ID `47337764343` — `completed/success`, commit `523a66ed9a92a623a050d59df3eef7988e4b9bac`. Run 9 и run 8 также завершились success.
- Artifact run 10 ID `15842685398`, size `51,667,918` bytes, digest `sha256:30674e7193f5c4de5de94f8b8af444f2a95f07f71281b2d5196a939a2e6951f3`. `NOVA Launcher.exe` size `51,667,770` bytes, PE32+ Windows GUI x86-64, SHA256 `5638546752286a07631115db64044ee2b3907326bea5b7a3cc0d2c6567ca7be8`.
- Последняя подтверждённая загрузка файлов от пользователя через BAT не появилась: GitHub commits после BAT commit `523a66e` — только изменения/обновления контекстного файла от ассистента. Значит, ассистент не видит результата локального BAT на ПК пользователя.
- Локальный полный ZIP следует пересобрать из текущей папки проекта, включив `.cs`, `.csproj`, `CreateGitHubRepo.bat` (обновлённый, с auto-install `gh`), `BuildNOVA.bat`, workflow, README, gitignore, полный handoff prompt и проверенный `publish/NOVA Launcher.exe`.

Важно: если пользователь запускал CreateGitHubRepo.bat внутри распакованной ZIP-копии текущего NOVA, BAT не должен форсировать push в существующий repo: у локальной ZIP-копии нет его `.git` истории. Для текущего NOVA не запускать creator BAT; ассистент уже может изменять GitHub через коннектор. Если BAT используют для нового независимого проекта, выбирать новое имя репозитория.

Последнее действие ассистента: проверить GitHub файлы/коммиты/Actions, подготовить свежий `NOVA-Launcher-Complete.zip`, обновить локальный handoff prompt и дать пользователю ссылку на ZIP. EXE готовый — его допустимо включить в архив, так как run 10 success и artifact был скачан и проверен.

## 15.14 ФИНАЛЬНЫЙ ПОЛНЫЙ ZIP-ПАКЕТ

В текущем ходе создан локальный архив `/mnt/data/NOVA-Launcher-Complete.zip` (доступен пользователю как sandbox file link). Архив включает 9 актуальных файлов/компонентов:
1. `Program.cs`
2. `NovaRobloxLauncher.csproj`
3. `BuildNOVA.bat`
4. `CreateGitHubRepo.bat`
5. `README.md`
6. `.gitignore`
7. `.github/workflows/build-windows.yml`
8. `NOVA_CONTEXT_PROMPT.md` с полной историей и всеми кодами
9. `publish/NOVA Launcher.exe` — настоящий Windows x64 single-file executable.

В архиве структура начинается с каталога `NOVA-Launcher/`. Проверка ZIP прошла: все обязательные файлы присутствуют, `ZipFile.testzip()` не выявил повреждения данных. EXE SHA256: `5638546752286a07631115db64044ee2b3907326bea5b7a3cc0d2c6567ca7be8`, размер 51,667,770 bytes; он совпадает с артефактом GitHub Actions run 10, conclusion success.

Скрипт `CreateGitHubRepo.bat` в архиве имеет 7,227 characters и совпадает с полным BAT-кодом в разделе 15.1 этого контекста. Он пытается установить GitHub CLI через winget, если gh отсутствует. Для уже существующего NOVA repo этот creator BAT повторно запускать не надо; GitHub подключён и ассистент может напрямую обновлять репозиторий.

Последний подтверждённый кодовый build: GitHub Actions run 10 (`47337764343`) — success. Последующий коммит `b8f0c557259428e77c4baf0ffe80d8e047c890af` меняет только контекстный файл; workflow игнорирует `NOVA_CONTEXT_PROMPT.md` при автоматическом push trigger, поэтому новый EXE не пересобирался и это не требуется, поскольку `Program.cs`/проект не менялись.


# 16. НОВЫЙ САМОСТОЯТЕЛЬНЫЙ NOVA BETA GATE — ОБНОВЛЕНИЕ 2026-12-04

## Пользовательский запрос и решения
Пользователь пожаловался, что UI выглядит криво и похож на шаблон/чужой лаунчер, отдельно потребовал не использовать файлы Voidstrap, а делать собственные файлы и собственную механику; при запуске должно быть красивое окно входа, где нужно ввести пароль BETA.
В репозитории до этой работы не обнаружены сторонние бинарники, картинки или исходники Voidstrap; прежний UI был слишком шаблонным. Добавлен самостоятельный стартовый экран, который программно рисует собственную графику через WinForms/GDI+.

## Изменённые файлы
1. Новый `BetaGateForm.cs`: собственный тёмный градиентный экран, точечная текстура, мягкое свечение, монограмма NOVA, двухколоночная композиция, карточка входа, градиентная кнопка и чипы. Сторонние графические файлы и UI framework не используются.
2. `Program.cs`: до запуска MainForm показывается BetaGateForm. Закрытие окна/ESC или неверный результат закрывает приложение; MainForm запускается только при DialogResult.OK.
3. `README.md`: документирует собственный UI и локальный beta gate, а также текущие функции/ограничения.
4. Размер окна gate: 1000x640, минимальный 960x600, чтобы карточка не обрезалась.

## Логика ключа
Точный ключ: `BETA`, заглавными буквами, чувствителен к регистру. SHA-256: `639181FD63CBAD6E274ECD205B79F5C3E7C11971CAC617EE8BDDCAC6E79B20E7`. Сравнение через CryptographicOperations.FixedTimeEquals. Поле по умолчанию скрывает символы, SHOW/HIDE временно меняет видимость, ENTER отправляет, неверный ключ даёт ошибку и очищает поле.
ВАЖНО: это локальная beta-заглушка внутри EXE, не серверная авторизация и не защищённая лицензия. Хэш можно извлечь/обойти при анализе бинарника. Для настоящего доступа позже необходима серверная проверка без секретов в клиенте.

## GitHub commits и успешная сборка
Repo `abu600x-create/NOVA-Launcher`, branch `main`.
- `8cba652ecbf899580f99768a857d93061499f4ef` — startup gate вызов в Program.cs.
- `61e468a4c186de86ec074567e26dd360aa722084` — новый BetaGateForm.cs.
- `480781d0d0bf4b6f27c7ad52161eaf8138f514d3` — правка русского заголовка.
- `80bf36b0843a5ece1e292b0c48a6c3c47b0ca395` — README.
- `dc092ad7442c03921ded3ff8f78f2adc3b557c1f` — минимальный размер окна.
GitHub Actions run #15, ID `47340607208`, head commit `dc092ad7442c03921ded3ff8f78f2adc3b557c1f`, completed/success, все шаги publish/upload успешны. URL: https://github.com/abu600x-create/NOVA-Launcher/actions/runs/47340607208.
Артефакт ID `15843347884`, `NOVA-Launcher-win-x64`, ZIP 51,672,638 bytes, digest `sha256:cd73bde1fd4ae794ab0cf67203390f7a57999d731718bbeff4a7b0c202021456`. EXE size 51,672,490 bytes, SHA-256 `cb3edc67d5cf8528cdbc14b0f205ae7d31f1a8e625ad4dea094723a6aff354a1`; проверено распознавание PE32+ Windows GUI x86-64.
Промежуточный run #11 падал только потому, что Program.cs был закоммичен раньше нового класса BetaGateForm (CS0246). После добавления класса сборка #15 успешна. Не считать промежуточный commit текущим нерабочим состоянием.
Windows build подтверждён, но фактическое открытие UI на ПК пользователя не проверялось.

## Полный текущий исходный код Program.cs
```csharp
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
```

## Полный текущий исходный код BetaGateForm.cs
```csharp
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
```

## README.md текущей версии
```markdown
# NOVA Launcher

NOVA Launcher — самостоятельный Windows-проект на C# / .NET 10 WinForms. Интерфейс, логика и графические компоненты принадлежат этому проекту; сторонние файлы, ресурсы и исходный код Voidstrap не используются.

## Beta access

При каждом запуске сначала появляется собственный экран входа NOVA. Для открытия лаунчера введите beta-ключ:

```text
BETA
```

Экран входа скрывает вводимый ключ, позволяет временно показать его и выводит понятное сообщение при неверном значении. Проверка выполняется локально внутри приложения. Это лёгкий beta-gate, а не защищённая серверная авторизация: не используйте его как систему лицензирования или защиты секретных данных.

## Текущие функции

- запуск Roblox через штатный `roblox://` URI;
- выбор шрифта и курсора только для окна NOVA;
- сохранение настроек пользователя в `%AppData%\NovaRobloxLauncher\settings.json`;
- памятка по выбору лимита FPS в меню Roblox;
- очистка только файлов логов Roblox старше 14 дней;
- собственный визуальный экран beta-доступа и собственные WinForms-компоненты.

NOVA не внедряет DLL, не меняет память процесса, не патчит клиент Roblox и не обходит защиту. Пункт FPS — только ориентир для штатного меню игры, не FPS unlocker.

## Сборка

На Windows с .NET 10 SDK запустите:

```bat
BuildNOVA.bat
```

Или используйте GitHub Actions: **Actions → Build NOVA Launcher (Windows)**. Артефакт сборки — `NOVA-Launcher-win-x64`.
```

## NovaRobloxLauncher.csproj
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <EnableWindowsTargeting>true</EnableWindowsTargeting>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <AssemblyName>NOVA Launcher</AssemblyName>
    <RootNamespace>NovaRobloxLauncher</RootNamespace>
  </PropertyGroup>
</Project>
```

## Следующие задачи и ограничения
- Эта итерация сделала собственный beta-login screen. Главный MainForm после успешного ввода по-прежнему старый экран NOVA; НЕ утверждать, что весь dashboard уже полностью передизайнен. Следующая большая задача — заново спроектировать главную панель и механику NOVA с нуля, не копируя Voidstrap.
- Не утверждать, что программа проверена на компьютере пользователя; подтверждены build/artifact, PE format and SHA.
- Не позиционировать локальный ключ BETA как реальную авторизацию.
- Сохранить безопасный scope Roblox: не внедрять DLL, не патчить клиент/память, не обходить античит; FPS только памятка по штатной настройке.
- Для дальнейших изменений исходников обновить GitHub, дождаться успешной Windows Actions сборки, скачать артефакт, заменить локальный publish EXE, обновить ZIP и handoff prompt.

## 17. ПЕРЕДАЧА КОНТЕКСТА И ПРОВЕРКА СОСТОЯНИЯ — 2026-12-04

### Что произошло в текущем чате
Пользователь загрузил полный handoff-файл проекта `Вставленный текст(2).txt` (3046 строк, 189683 bytes). Файл прочитан полностью, включая конец с beta-gate, полными исходниками и ZIP/EXE status. Отдельной новой функции или изменения кода в этом сообщении не запрошено. Проект не пересоздавался, C#-код не менялся.

### Независимая проверка GitHub
Репозиторий `abu600x-create/NOVA-Launcher` найден через GitHub connector:
- Repository ID: `1483477140`
- Visibility: public
- Default branch: `main`
- У подключённого аккаунта есть права admin/maintain/push.
- Репозиторий доступен: https://github.com/abu600x-create/NOVA-Launcher

Текущие blob SHA файлов, прочитанных непосредственно из `main`:
- `Program.cs`: `50a1dc358ebc15efb662ae0eed032da8cb5d7746`
- `BetaGateForm.cs`: `47f5bda80ef4d5b43e1372377533a824cd3fdb60`
- `NovaRobloxLauncher.csproj`: `b16854320e183c4f10194d5ab69cfee18024fafd`
- `BuildNOVA.bat`: `bf0b067cdb41bb399ab0527bc154868e837ef9c5`
- `CreateGitHubRepo.bat`: `ac0efcee848ce863a25557acfa4b57f78e11265a`
- `README.md`: `d651c102e57153d0f3ef884c1a69587241ee590d`
- `.gitignore`: `030bbe3d6098f6ded123916955bc4cc17d309818`
- `.github/workflows/build-windows.yml`: `d5e26c45e67bd6f668df98936fcbf8fdc2a0580a`

Blob SHA `Program.cs`, `BetaGateForm.cs` и `README.md` совпадают со значениями, указанными в предыдущем разделе 16.5 handoff-файла. Это подтверждает, что зафиксированные beta-gate исходники соответствуют текущему GitHub `main`.

### Последняя подтверждённая Windows-сборка
- GitHub Actions run #15: `47340607208`
- Head commit: `dc092ad7442c03921ded3ff8f78f2adc3b557c1f`
- Conclusion: `success`
- URL: https://github.com/abu600x-create/NOVA-Launcher/actions/runs/47340607208
- Artifact ID: `15843347884`
- Artifact: `NOVA-Launcher-win-x64`
- Размер artifact ZIP: `51672638` bytes
- SHA-256 digest artifact ZIP: `cd73bde1fd4ae794ab0cf67203390f7a57999d731718bbeff4a7b0c202021456`
- EXE из artifact, согласно проверке предыдущего этапа: `NOVA Launcher.exe`, 51672490 bytes, SHA-256 `cb3edc67d5cf8528cdbc14b0f205ae7d31f1a8e625ad4dea094723a6aff354a1`, PE32+ Windows GUI x86-64.
- Artifact по состоянию на текущую проверку не expired.
- Это подтверждает Windows build и существование artifact, но не полноценный интерактивный runtime-тест на Windows ПК пользователя.

### Текущие решения и ограничения
- Последняя функциональная версия остаётся прототипом с собственным экраном beta-входа. Введённый локально ключ: `BETA` (case-sensitive).
- Beta gate — только локальный gate, не полноценная серверная авторизация/система лицензирования.
- После успешного входа открывается прежняя главная панель; её полноценный самостоятельный редизайн остаётся следующей большой задачей.
- NOVA должна иметь собственные UI, графику и механику; не копировать код, ресурсы, изображения или оболочку Voidstrap.
- Не внедрять DLL, не патчить Roblox, не изменять память процесса, не обходить античит. FPS пункт — только памятка для штатной настройки Roblox.
- Очистка остаётся ограниченной старыми Roblox log-файлами старше 14 дней.
- Отдельный ручной `dotnet restore` не добавлять. Сборку запускать через `BuildNOVA.bat` или GitHub Actions.
- В workflow есть `paths-ignore` для `NOVA_CONTEXT_PROMPT.md`; context-only commit не требует новой Windows-сборки.
- В текущем чате доступна полная копия handoff-файла, а кодовые исходники доступны в GitHub. Новая кодовая задача в текущем сообщении не ставилась, поэтому source files и EXE не изменялись.
- Перед следующим изменением сначала получить актуальные исходники из `main`, изучить текущую реализацию, затем менять только необходимое; после изменения дождаться новой успешной Windows Actions сборки и проверить artifact.

