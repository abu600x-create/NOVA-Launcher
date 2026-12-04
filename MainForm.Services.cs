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
    private void RefreshInstallationStatus(bool refreshStoreLookup = false)
    {
        RobloxLaunchTarget? target = RobloxClientLauncher.FindInstalledTarget(refreshStoreLookup);
        if (target is null)
        {
            _installStatus.Text = "Roblox - Windows не установлен";
            _installStatus.ForeColor = WarningColor;
            _installDetails.Text = "Нажми «УСТАНОВИТЬ ROBLOX» — NOVA установит актуальное приложение из Microsoft Store.";
            if (!_isInstalling && !_launchPending) _launchButton.Text = "УСТАНОВИТЬ ROBLOX";
            return;
        }
        if (target.IsStoreApp)
        {
            _installStatus.Text = "Roblox - Windows установлен";
            _installStatus.ForeColor = SuccessColor;
            _installDetails.Text = "Актуальный клиент Microsoft Store. Запуск выполняется напрямую через App ID, без внешнего URL-обработчика.";
        }
        else
        {
            _installStatus.Text = "Найден старый Desktop Player";
            _installStatus.ForeColor = WarningColor;
            _installDetails.Text = "Он ещё может запускаться напрямую. Roblox рекомендует перейти на Roblox - Windows из Microsoft Store.";
        }
        if (!_isInstalling && !_launchPending) _launchButton.Text = "ЗАПУСТИТЬ ROBLOX";
    }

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
        RobloxLaunchTarget? target = RobloxClientLauncher.FindInstalledTarget();
        if (target is null) { _ = InstallRobloxAsync(); return; }
        StartRobloxPlayer(target);
    }

    private async Task InstallRobloxAsync()
    {
        if (_isInstalling) return;
        _isInstalling = true;
        _installCancellation?.Dispose();
        _installCancellation = new CancellationTokenSource();
        CancellationToken token = _installCancellation.Token;
        _launchButton.Enabled = false;
        _launchButton.Text = "УСТАНОВКА...";
        _installProgress.Visible = true;
        _installProgress.Style = ProgressBarStyle.Marquee;
        _launchFeedback.ForeColor = Color.FromArgb(224, 231, 252);
        _launchFeedback.Text = "Открываю Microsoft Store и устанавливаю Roblox - Windows...";
        _statusLabel.Text = "●  INSTALLING ROBLOX";

        try
        {
            var progress = new Progress<string>(line =>
            {
                if (IsDisposed || !IsHandleCreated || string.IsNullOrWhiteSpace(line)) return;
                _launchFeedback.Text = line.Length > 120 ? line[..120] + "…" : line;
            });
            await RobloxInstallerService.InstallCurrentStoreAppAsync(progress, token);
            _launchFeedback.Text = "Microsoft Store запущен. Ожидаю установки Roblox - Windows...";
            _statusLabel.Text = "●  WAITING FOR STORE APP";

            DateTime deadline = DateTime.UtcNow.AddMinutes(8);
            DateTime nextStoreRefreshUtc = DateTime.MinValue;
            RobloxLaunchTarget? installedTarget = null;
            while (DateTime.UtcNow < deadline)
            {
                token.ThrowIfCancellationRequested();
                await Task.Delay(2000, token);
                bool refresh = DateTime.UtcNow >= nextStoreRefreshUtc;
                installedTarget = RobloxClientLauncher.FindInstalledTarget(refreshStoreLookup: refresh);
                if (refresh) nextStoreRefreshUtc = DateTime.UtcNow.AddSeconds(10);
                if (installedTarget?.IsStoreApp == true) break;
            }

            if (installedTarget?.IsStoreApp != true)
            {
                _launchFeedback.ForeColor = WarningColor;
                _launchFeedback.Text = "Заверши установку Roblox - Windows в Microsoft Store, затем нажми «ПРОВЕРИТЬ».";
                _statusLabel.Text = "●  STORE INSTALL PENDING";
                return;
            }

            RefreshInstallationStatus(refreshStoreLookup: true);
            _launchFeedback.ForeColor = SuccessColor;
            _launchFeedback.Text = "Roblox - Windows установлен. Запускаю его напрямую через NOVA...";
            StartRobloxPlayer(installedTarget);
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
                _launchFeedback.Text = "Не удалось установить Roblox - Windows через Microsoft Store.";
                _statusLabel.Text = "●  INSTALL ERROR";
                MessageBox.Show("NOVA не смогла завершить установку. Microsoft Store мог запросить вход или подтверждение.\\n\\n" + ex.Message,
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
                RefreshInstallationStatus(refreshStoreLookup: true);
            }
        }
    }

    private void StartRobloxPlayer(RobloxLaunchTarget target)
    {
        try
        {
            using Process process = Process.Start(RobloxClientLauncher.CreateStartInfo(target))
                ?? throw new InvalidOperationException("Windows не вернула процесс Roblox Player.");
            _launchPending = true;
            _launchDeadlineUtc = DateTime.UtcNow.AddSeconds(35);
            _launchFeedback.ForeColor = Color.FromArgb(221, 229, 250);
            _launchFeedback.Text = target.IsStoreApp
                ? "NOVA открыла Roblox - Windows напрямую через App ID. Проверяю процесс..."
                : "NOVA напрямую запускает Desktop Player без URL-обработчиков. Проверяю процесс...";
            _statusLabel.Text = "●  STARTING ROBLOX";
            _launchButton.Enabled = false;
            _launchButton.Text = "ЗАПУСК...";
            _launchTimer.Start();
        }
        catch (Exception ex)
        {
            _launchFeedback.ForeColor = Color.FromArgb(255, 150, 164);
            _launchFeedback.Text = "Не удалось напрямую запустить Roblox.";
            _statusLabel.Text = "●  LAUNCH ERROR";
            _launchButton.Enabled = true;
            MessageBox.Show($"NOVA не смогла открыть Roblox напрямую.\\n\\n{target.DisplayName}\\n\\n{ex.Message}",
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
            foreach (string processName in new[] { "RobloxPlayerBeta", "Roblox", "Windows10Universal" })
            {
                foreach (Process process in Process.GetProcessesByName(processName))
                {
                    using (process) { if (!process.HasExited) return true; }
                }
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
        RobloxInstallerService.OpenStorePage();
    }


    private void ShowAssistantOverlay()
    {
        if (_assistantOverlay is null || _assistantOverlay.IsDisposed)
        {
            _assistantOverlay = new AssistantOverlayForm(_settings);
            _assistantOverlay.FormClosed += (_, _) => _assistantOverlay = null;
        }
        _assistantOverlay.ShowForGame();
    }

    private void ToggleAssistantOverlay()
    {
        if (_assistantOverlay is { Visible: true })
        {
            _assistantOverlay.Hide();
            return;
        }
        ShowAssistantOverlay();
    }

    private void OpenRobloxThemeSettings()
    {
        RobloxLaunchTarget? target = RobloxClientLauncher.FindInstalledTarget(refreshStoreLookup: true);
        if (target is null)
        {
            MessageBox.Show("Сначала установи Roblox - Windows через главную страницу NOVA.",
                "NOVA Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            Process.Start(RobloxClientLauncher.CreateStartInfo(target));
            MessageBox.Show(
                "В Roblox открой More (…) → Settings → Device preferences → App Themes.\n\nНабор App Themes формируется самим Roblox и может зависеть от подписки Roblox Plus. NOVA не заменяет и не патчит меню игры.",
                "Официальные темы Roblox", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось открыть Roblox.\n" + ex.Message,
                "NOVA Launcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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