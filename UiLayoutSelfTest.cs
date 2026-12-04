using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

/// <summary>
/// Headless Windows Forms layout smoke test. It exercises every page at common
/// desktop sizes and writes a report consumed by the GitHub Actions workflow.
/// </summary>
internal static class UiLayoutSelfTest
{
    private static readonly Size[] MainWindowSizes =
    {
        new(960, 650),
        new(1024, 700),
        new(1280, 800),
        new(1600, 900),
        new(1920, 1080)
    };

    private static readonly Size[] GateClientSizes =
    {
        new(960, 600),
        new(1000, 640),
        new(1180, 760)
    };

    public static int Run()
    {
        var failures = new List<string>();
        var passed = new List<string>();

        try
        {
            using (var splash = new SplashForm())
            {
                if (splash.Icon is not null && AppAssets.BrandMark.Width >= 64 && AppAssets.BrandMark.Height >= 64)
                    passed.Add("NOVA splash and embedded brand icon");
                else
                    failures.Add("NOVA splash or embedded brand icon is missing.");
            }

            using (var gate = new BetaGateForm())
            {
                gate.Show();
                Application.DoEvents();
                foreach (Size size in GateClientSizes)
                {
                    gate.ClientSize = size;
                    ForceLayout(gate);
                    Application.DoEvents();
                    var found = new List<string>();
                    LayoutDiagnostics.Inspect(gate, $"BetaGate {size.Width}x{size.Height}: ", found);
                    if (found.Count == 0)
                        passed.Add($"BetaGate {size.Width}x{size.Height}");
                    else
                        failures.AddRange(found);
                }
            }

            using (var main = new MainForm(new AppSettings()))
            {
                main.Show();
                Application.DoEvents();
                string[] pages = { "home", "appearance", "home", "performance", "home", "about", "home" };
                foreach (Size size in MainWindowSizes)
                {
                    main.Size = size;
                    Application.DoEvents();
                    foreach (string page in pages)
                    {
                        main.NavigateForLayoutTest(page);
                        ForceLayout(main);
                        Application.DoEvents();
                        if (page == "home")
                        {
                            if (main.DashboardSharedControlsAvailable)
                                passed.Add($"Dashboard launch controls after navigation at {size.Width}x{size.Height}");
                            else
                                failures.Add($"Dashboard launch button or installation status controls were lost after navigation at {size.Width}x{size.Height}.");
                        }

                        var found = new List<string>();
                        LayoutDiagnostics.Inspect(main, $"Main {size.Width}x{size.Height} / {page}: ", found);
                        if (found.Count == 0)
                            passed.Add($"Main {size.Width}x{size.Height} / {page}");
                        else
                            failures.AddRange(found);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            failures.Add("Test harness exception: " + ex);
        }

        string reportPath = Path.Combine(Path.GetTempPath(), "NOVA-UI-Layout-Test.txt");
        var report = new List<string>
        {
            "NOVA Launcher UI layout self-test",
            $"Passed cases: {passed.Count}",
            $"Failures: {failures.Count}",
            ""
        };
        report.AddRange(passed.Select(item => "PASS  " + item));
        report.AddRange(failures.Select(item => "FAIL  " + item));
        File.WriteAllLines(reportPath, report);

        return failures.Count == 0 ? 0 : 1;
    }

    private static void ForceLayout(Control root)
    {
        if (!root.IsHandleCreated)
            root.CreateControl();

        root.PerformLayout();
        if (root is TableLayoutPanel table)
            table.PerformLayout();

        foreach (Control child in root.Controls)
            ForceLayout(child);
    }
}