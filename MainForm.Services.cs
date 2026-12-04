using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

internal sealed partial class MainForm
{
    private void RefreshInstallationStatus()
    {
        string? executable = FindRobloxExecutable();
        if (executable is null)
        {
            _installStatus.Text = "Roblox Player не установлен";
            _installStatus.ForeColor = WarningColor;
            _installDetails.Text = "Нажми «УСТАНОВИТЬ ROBLOX» — NOVA скачает официальный установщик с сайта Roblox.";
            if (!_isInstalling && !_launchPending) _launchButton.Text = "УСТАНОВИТЬ ROBLOX";
            return;
        }

        _installStatus.Text = "Roblox Player установлен";
        _installStatus.ForeColor = SuccessColor;
        try
        {
            var info = FileVersionInfo.GetVersionInfo(executable);
            string version = string.IsNullOrWhiteSpace(info.FileVersion) ? "версия не указана" : info.FileVersion;
            _installDetails.Text = $"Версия {version}  ·  {Path.GetFileName(Path.GetDirectoryName(executable))}";
        }
        catch { _installDetails.Text = "RobloxPlayerBeta.exe найден. Сведения о версии недоступны."; }
        if (!_isInstalling && !_launchPending) _launchButton.Text = "ЗАПУСТИТЬ ROBLOX";
    }

    private static string? FindRobloxExecutable() => RobloxClientLauncher.FindInstalledExecutable();

    private void LaunchRoblox()
    {
        if (_isInstalling || _launchPending) return;
        if (IsRobloxRunning())
        {
            _launchFeedback.ForeColor = SuccessColor;
            _launchFeedback.Text = "Roblox уже запущен. Можно переключиться в игру.";
            _statusLabel.Text = "●  ROBLOX RUNNING";
            return;
        }

        string? executable = FindRobloxExecutable();
        if (executable is null)
        {
            _ = InstallRobloxAsync();
            return;
        }
        StartRobloxPlayer(executable);
    }

    private async Task InstallRobloxAsync()
    {
        if (_isInstalling) return;
        _isInstalling = true;
        _installCancellation?.Dispose();
        _installCancellation = new CancellationTokenSource();
        CancellationToken token = _installCancellation.Token;
        _launchButton.Enabled = false;
        _launchButton.Text = "ПОДГОТОВКА...";
        _installProgress.Visible = true;
        _installProgress.Style = ProgressBarStyle.Continuous;
        _installProgress.Value = 0;
        _launchFeedback.ForeColor = Color.FromArgb(224, 231, 252);
        _launchFeedback.Text = "Подключаюсь к официальному серверу Roblox...";
        _statusLabel.Text = "●  DOWNLOADING PLAYER";

        try
        {
            var progress = new Progress<InstallerDownloadProgress>(value =>
            {
                if (IsDisposed || !IsHandleCreated) return;
                if (value.TotalBytes is > 0)
                {
                    _installProgress.Style = ProgressBarStyle.Continuous;
                    _installProgress.Value = Math.Clamp(value.Percentage, 0, 100);
                    _launchFeedback.Text = $"Скачиваю официальный установщик Roblox... {value.Percentage}%  ({FormatBytes(value.BytesReceived)} / {FormatBytes(value.TotalBytes.Value)})";
                }
                else
                {
                    _installProgress.Style = ProgressBarStyle.Marquee;
                    _launchFeedback.Text = $"Скачиваю официальный установщик Roblox... {FormatBytes(value.BytesReceived)}";
                }
            });

            string installerPath = await RobloxInstallerService.DownloadOfficialInstallerAsync(progress, token);
            token.ThrowIfCancellationRequested();

            _installProgress.Style = ProgressBarStyle.Marquee;
            _launchFeedback.ForeColor = SuccessColor;
            _launchFeedback.Text = "Подпись Roblox Corporation проверена. Запускаю установщик...";
            _statusLabel.Text = "●  INSTALLER VERIFIED";

            using Process installerProcess = Process.Start(new ProcessStartInfo
            {
                FileName = installerPath,
                UseShellExecute = true,
                WorkingDirectory = Path.GetDirectoryName(installerPath) ?? RobloxInstallerService.GetDownloadDirectory()
            }) ?? throw new InvalidOperationException("Windows не смогла открыть установщик Roblox.");

            _launchFeedback.ForeColor = Color.FromArgb(224, 231, 252);
            _launchFeedback.Text = "Открылся официальный установщик Roblox. Заверши установку — NOVA обнаружит Player автоматически.";
            _statusLabel.Text = "●  INSTALLING PLAYER";

            DateTime deadline = DateTime.UtcNow.AddMinutes(6);
            string? installedExecutable = null;
            while (DateTime.UtcNow < deadline)
            {
                token.ThrowIfCancellationRequested();
                await Task.Delay(1800, token);
                installedExecutable = FindRobloxExecutable();
                if (installedExecutable is not null)
                {
                    await Task.Delay(1800, token);
                    installedExecutable = FindRobloxExecutable();
                    if (installedExecutable is not null) break;
                }
            }

            if (installedExecutable is null)
            {
                _launchFeedback.ForeColor = WarningColor;
                _launchFeedback.Text = "Установщик открыт. Заверши установку и нажми «ПРОВЕРИТЬ» ещё раз.";
                _statusLabel.Text = "●  INSTALLATION PENDING";
                return;
            }

            RefreshInstallationStatus();
            _launchFeedback.ForeColor = SuccessColor;
            _launchFeedback.Text = "Roblox Player установлен. Запускаю его напрямую через NOVA...";
            StartRobloxPlayer(installedExecutable);
        }
        catch (OperationCanceledException)
        {
            if (!IsDisposed && !Disposing)
            {
                _launchFeedback.ForeColor = WarningColor;
                _launchFeedback.Text = "Установка отменена.";
                _statusLabel.Text = "●  INSTALL CANCELLED";
            }
        }
        catch (Exception ex)
        {
            if (!IsDisposed && !Disposing)
            {
                _launchFeedback.ForeColor = Color.FromArgb(255, 143, 159);
                _launchFeedback.Text = "Не удалось скачать или проверить установщик Roblox.";
                _statusLabel.Text = "●  INSTALL ERROR";
                MessageBox.Show(
                    "NOVA остановила установку, потому что не смогла безопасно проверить официальный установщик Roblox.\n\n" + ex.Message,
                    "NOVA Launcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        finally
        {
            _isInstalling = false;
            _installCancellation?.Dispose();
            _installCancellation = null;
            if (!IsDisposed && !Disposing)
            {
                _installProgress.Visible = false;
                _installProgress.Style = ProgressBarStyle.Continuous;
                if (!_launchPending) _launchButton.Enabled = true;
                RefreshInstallationStatus();
            }
        }
    }

    private void StartRobloxPlayer(string executable)
    {
        try
        {
            using Process process = Process.Start(RobloxClientLauncher.CreateStartInfo(executable))
                ?? throw new InvalidOperationException("Windows не вернула процесс Roblox Player.");
            _launchPending = true;
            _launchDeadlineUtc = DateTime.UtcNow.AddSeconds(35);
            _launchFeedback.ForeColor = Color.FromArgb(221, 229, 250);
            _launchFeedback.Text = "NOVA напрямую запускает официальный Roblox Player. Проверяю процесс...";
            _statusLabel.Text = "●  STARTING ROBLOX";
            _launchButton.Enabled = false;
            _launchButton.Text = "ЗАПУСК...";
            _launchTimer.Start();
        }
        catch (Exception ex)
        {
            _launchFeedback.ForeColor = Color.FromArgb(255, 150, 164);
            _launchFeedback.Text = "Не удалось напрямую запустить RobloxPlayerBeta.exe.";
            _statusLabel.Text = "●  LAUNCH ERROR";
            _launchButton.Enabled = true;
            MessageBox.Show(
                $"NOVA не смогла запустить официальный Roblox Player напрямую.\n\nФайл: {executable}\n\n{ex.Message}",
                "NOVA Launcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void LaunchTimerTick(object? sender, EventArgs e)
    {
        if (IsRobloxRunning())
        {
            _launchTimer.Stop();
            _launchPending = false;
            _launchButton.Enabled = true;
            _launchFeedback.ForeColor = SuccessColor;
            _launchFeedback.Text = "Процесс Roblox обнаружен. Приятной игры!";
            _statusLabel.Text = "●  ROBLOX RUNNING";
            _launchButton.Text = "ЗАПУСТИТЬ ЕЩЁ РАЗ";
            return;
        }

        if (DateTime.UtcNow >= _launchDeadlineUtc)
        {
            _launchTimer.Stop();
            _launchPending = false;
            _launchButton.Enabled = true;
            _launchFeedback.ForeColor = WarningColor;
            _launchFeedback.Text = "Roblox не ответил за отведённое время. Проверь установку и попробуй снова.";
            _statusLabel.Text = "●  READY";
            _launchButton.Text = "ЗАПУСТИТЬ ROBLOX";
        }
    }

    private static bool IsRobloxRunning()
    {
        try
        {
            Process[] processes = Process.GetProcessesByName("RobloxPlayerBeta");
            foreach (Process process in processes)
            {
                using (process) { if (!process.HasExited) return true; }
            }
        }
        catch { /* Process visibility may be restricted; launch status remains unconfirmed. */ }
        return false;
    }

    private void CleanOldRobloxLogs(bool showResult)
    {
        string logsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Roblox", "logs");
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
            foreach (string file in Directory.EnumerateFiles(logsPath, "*.log", SearchOption.TopDirectoryOnly))
            {
                try
                {
                    if (File.GetLastWriteTimeUtc(file) < limit) { File.Delete(file); deleted++; }
                }
                catch { /* A locked log is skipped; the cleanup continues. */ }
            }
            if (showResult)
                MessageBox.Show($"Готово. Удалено старых .log-файлов: {deleted}.", "NOVA Launcher",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            if (showResult)
                MessageBox.Show($"Не удалось завершить очистку.\n{ex.Message}", "NOVA Launcher",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void OpenRobloxInstallPage()
    {
        try { Process.Start(new ProcessStartInfo("https://www.roblox.com/download") { UseShellExecute = true }); }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось открыть страницу установки Roblox.\n{ex.Message}", "NOVA Launcher",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                if (!string.Equals(child.Font.Name, family, StringComparison.OrdinalIgnoreCase))
                    child.Font = new Font(family, child.Font.Size, child.Font.Style, GraphicsUnit.Point);
            }
            catch { /* Missing fonts fall back to each control's current font. */ }
            ApplyFontToTree(child, family);
        }
    }

    private static void ApplyCursorToTree(Control root, Cursor cursor)
    {
        root.Cursor = cursor;
        foreach (Control child in root.Controls) ApplyCursorToTree(child, cursor);
    }

    private static void UpdateGradientPanels(Control root, bool reduced)
    {
        if (root is NovaGradientPanel gradient)
        {
            gradient.ReducedEffects = reduced;
            gradient.Invalidate();
        }
        foreach (Control child in root.Controls) UpdateGradientPanels(child, reduced);
    }

    private static string FormatBytes(long bytes)
    {
        string[] units = { "B", "KB", "MB", "GB" };
        double value = bytes;
        int unit = 0;
        while (value >= 1024 && unit < units.Length - 1) { value /= 1024; unit++; }
        return $"{value:0.0} {units[unit]}";
    }

    private static Label MakeLabel(string text, float size, FontStyle style, Color color) => new()
    {
        Text = text, AutoSize = false, ForeColor = color, BackColor = Color.Transparent,
        Font = new Font("Segoe UI", size, style), UseMnemonic = false,
        TextAlign = ContentAlignment.MiddleLeft, Margin = Padding.Empty
    };

    private static ComboBox MakeCombo(string[] values)
    {
        var combo = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat,
            BackColor = SurfaceRaisedColor, ForeColor = MainTextColor,
            Font = new Font("Segoe UI", 9), IntegralHeight = false, Height = 36,
            Cursor = Cursors.Hand, Margin = Padding.Empty
        };
        combo.Items.AddRange(values);
        return combo;
    }

    private static Button MakeAccentButton(string text, int width, int height)
    {
        var button = new Button
        {
            Text = text, Size = new Size(width, height), FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(243, 241, 255), ForeColor = Color.FromArgb(48, 41, 98),
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false, Margin = Padding.Empty
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Color.White;
        button.FlatAppearance.MouseDownBackColor = Color.FromArgb(223, 219, 255);
        return button;
    }

    private static Button MakeSecondaryButton(string text, int width, int height)
    {
        var button = new Button
        {
            Text = text, Size = new Size(width, height), FlatStyle = FlatStyle.Flat,
            BackColor = SurfaceRaisedColor, ForeColor = MainTextColor,
            Font = new Font("Segoe UI", 8, FontStyle.Bold), Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false, Margin = Padding.Empty
        };
        button.FlatAppearance.BorderColor = BorderColor;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.MouseOverBackColor = SurfaceHoverColor;
        return button;
    }

    private static Button MakeTextButton(string text, float fontSize, int width)
    {
        var button = new Button
        {
            Text = text, Size = new Size(width, 32), FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(183, 166, 255), Font = new Font("Segoe UI", fontSize, FontStyle.Bold),
            Cursor = Cursors.Hand, UseVisualStyleBackColor = false,
            Padding = Padding.Empty, Margin = Padding.Empty
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = SurfaceHoverColor;
        return button;
    }

    private Control BuildNoticeCard(string text)
    {
        var card = new NovaCard
        {
            Dock = DockStyle.Fill, Margin = new Padding(8), Padding = new Padding(16, 10, 16, 10),
            FillColor = Color.FromArgb(13, 21, 34), BorderColor = Color.FromArgb(37, 51, 76), Radius = 14
        };
        var label = MakeLabel("i", 11, FontStyle.Bold, Color.FromArgb(190, 176, 255));
        label.Dock = DockStyle.Left;
        label.Width = 28;
        var body = MakeLabel(text, 8.2f, FontStyle.Regular, MutedTextColor);
        body.Dock = DockStyle.Fill;
        body.Padding = new Padding(4, 0, 0, 0);
        card.Controls.Add(body);
        card.Controls.Add(label);
        return card;
    }
}