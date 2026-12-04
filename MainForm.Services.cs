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
    private void RefreshInstallationStatus()
    {
        string? executable = FindRobloxExecutable();
        if (executable is null)
        {
            _installStatus.Text = "Клиент не найден";
            _installStatus.ForeColor = WarningColor;
            _installDetails.Text = "Установленный RobloxPlayerBeta.exe не обнаружен в папке LocalAppData\\Roblox\\Versions.";
            return;
        }

        _installStatus.Text = "Клиент обнаружен";
        _installStatus.ForeColor = SuccessColor;
        try
        {
            var info = FileVersionInfo.GetVersionInfo(executable);
            string version = string.IsNullOrWhiteSpace(info.FileVersion) ? "версия не указана" : info.FileVersion;
            _installDetails.Text = $"Версия {version}\n{Path.GetFileName(Path.GetDirectoryName(executable))}";
        }
        catch
        {
            _installDetails.Text = "RobloxPlayerBeta.exe найден. Сведения о версии недоступны.";
        }
    }

    private static string? FindRobloxExecutable() => RobloxClientLauncher.FindInstalledExecutable();

    private void LaunchRoblox()
    {
        if (_launchPending)
            return;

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
            _launchFeedback.ForeColor = WarningColor;
            _launchFeedback.Text = "Официальный Roblox Player не найден. Установи Roblox и нажми «ПРОВЕРИТЬ».";
            _statusLabel.Text = "●  CLIENT NOT FOUND";
            MessageBox.Show(
                "NOVA не нашла официальный RobloxPlayerBeta.exe.\n\nУстанови Roblox с официальной страницы, затем вернись в NOVA и нажми «ПРОВЕРИТЬ».\n\nNOVA не будет передавать запуск сторонним программам через системные обработчики ссылок.",
                "NOVA Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            using Process process = Process.Start(RobloxClientLauncher.CreateStartInfo(executable))
                ?? throw new InvalidOperationException("Windows не вернула процесс Roblox Player.");

            _launchPending = true;
            _launchDeadlineUtc = DateTime.UtcNow.AddSeconds(35);
            _launchFeedback.ForeColor = Color.FromArgb(221, 229, 250);
            _launchFeedback.Text = "NOVA напрямую запускает официальный Roblox Player. Проверяем процесс...";
            _statusLabel.Text = "●  STARTING ROBLOX";
            _launchButton.Enabled = false;
            _launchTimer.Start();
        }
        catch (Exception ex)
        {
            _launchFeedback.ForeColor = Color.FromArgb(255, 150, 164);
            _launchFeedback.Text = "Не удалось напрямую запустить RobloxPlayerBeta.exe.";
            _statusLabel.Text = "●  LAUNCH ERROR";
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
            return;
        }

        if (DateTime.UtcNow >= _launchDeadlineUtc)
        {
            _launchTimer.Stop();
            _launchPending = false;
            _launchButton.Enabled = true;
            _launchFeedback.ForeColor = WarningColor;
            _launchFeedback.Text = "Процесс не обнаружен. Проверь установку Roblox или открой сайт.";
            _statusLabel.Text = "●  READY";
        }
    }

    private static bool IsRobloxRunning()
    {
        try
        {
            Process[] processes = Process.GetProcessesByName("RobloxPlayerBeta");
            foreach (Process process in processes)
            {
                using (process)
                {
                    if (!process.HasExited)
                        return true;
                }
            }
        }
        catch
        {
            // Process visibility may be restricted; the launch status remains unconfirmed.
        }
        return false;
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
            foreach (string file in Directory.EnumerateFiles(logsPath, "*.log", SearchOption.TopDirectoryOnly))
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
        try
        {
            Process.Start(new ProcessStartInfo("https://www.roblox.com/download") { UseShellExecute = true });
        }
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
        catch
        {
            return false;
        }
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
            catch
            {
                // A missing font or unsupported control falls back to its current font.
            }
            ApplyFontToTree(child, family);
        }
    }

    private static void ApplyCursorToTree(Control root, Cursor cursor)
    {
        root.Cursor = cursor;
        foreach (Control child in root.Controls)
            ApplyCursorToTree(child, cursor);
    }

    private static void UpdateGradientPanels(Control root, bool reduced)
    {
        if (root is NovaGradientPanel gradient)
        {
            gradient.ReducedEffects = reduced;
            gradient.Invalidate();
        }
        foreach (Control child in root.Controls)
            UpdateGradientPanels(child, reduced);
    }

    private static Label MakeLabel(string text, float size, FontStyle style, Color color)
    {
        return new Label
        {
            Text = text,
            AutoSize = false,
            ForeColor = color,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", size, style),
            UseMnemonic = false,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = Padding.Empty
        };
    }

    private static Panel MakePill(string text, Color fill, Color foreground)
    {
        var pill = new NovaCard
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(4, 0, 4, 0),
            Padding = new Padding(8, 2, 8, 2),
            FillColor = fill,
            BorderColor = fill,
            Radius = 10
        };
        var label = MakeLabel(text, 7, FontStyle.Bold, foreground);
        label.Dock = DockStyle.Fill;
        label.TextAlign = ContentAlignment.MiddleCenter;
        pill.Controls.Add(label);
        return pill;
    }

    private static ComboBox MakeCombo(string[] values)
    {
        var combo = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            BackColor = SurfaceRaisedColor,
            ForeColor = MainTextColor,
            Font = new Font("Segoe UI", 9),
            IntegralHeight = false,
            Height = 36,
            Cursor = Cursors.Hand,
            Margin = Padding.Empty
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
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false,
            Margin = Padding.Empty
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
            Text = text,
            Size = new Size(width, height),
            FlatStyle = FlatStyle.Flat,
            BackColor = SurfaceRaisedColor,
            ForeColor = MainTextColor,
            Font = new Font("Segoe UI", 8, FontStyle.Bold),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false,
            Margin = Padding.Empty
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
            Text = text,
            Size = new Size(width, 32),
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(183, 166, 255),
            Font = new Font("Segoe UI", fontSize, FontStyle.Bold),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false,
            Padding = new Padding(0),
            Margin = Padding.Empty
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = SurfaceHoverColor;
        return button;
    }

    internal void NavigateForLayoutTest(string page)
    {
        switch (page)
        {
            case "home": ShowDashboard(); break;
            case "appearance": ShowAppearance(); break;
            case "performance": ShowPerformance(); break;
            case "about": ShowAbout(); break;
            default: throw new ArgumentOutOfRangeException(nameof(page));
        }
    }

    internal IReadOnlyList<string> GetLayoutErrors(string label)
    {
        var errors = new List<string>();
        LayoutDiagnostics.Inspect(this, $"{label}: ", errors);
        return errors;
    }
}