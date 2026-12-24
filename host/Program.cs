// Ben Note — tiny Windows host (WebView2). No bundled browser: uses the Edge WebView2 runtime.
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

static class Program
{
    [DllImport("user32.dll")]
    static extern bool SetProcessDPIAware();
    static Form form;
    static WebView2 wv;
    static int delaySeconds = 0;

    [STAThread]
    static void Main(string[] args)
    {
        try { SetProcessDPIAware(); } catch { }
        string noteArg = "";
        foreach (string a in args)
        {
            if (a.StartsWith("--delay=")) int.TryParse(a.Substring(8), out delaySeconds);
            else if (a.StartsWith("--note=")) noteArg = a.Substring(7);
        }

        string baseDir = AppDomain.CurrentDomain.BaseDirectory;
        string appDir = Path.Combine(baseDir, "app");
        string url = new Uri(Path.Combine(appDir, "index.html")).AbsoluteUri;
        if (noteArg.Length > 0) url += "?note=" + Uri.EscapeDataString(noteArg);

        string dataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Ben Note", "WebView2");
        Directory.CreateDirectory(dataDir);
        string settingsDir = Path.GetDirectoryName(dataDir);
        string settingsFile = Path.Combine(settingsDir, "window.txt");

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        form = new Form();
        form.Text = "Ben Note";
        form.Width = 1440;
        form.Height = 900;
        form.MinimumSize = new Size(900, 600);
        form.StartPosition = FormStartPosition.CenterScreen;
        form.BackColor = Color.FromArgb(245, 239, 223);
        try { form.Icon = new Icon(Path.Combine(appDir, "assets", "icon.ico")); } catch { }

        // restore window size/state from previous session
        try
        {
            if (File.Exists(settingsFile))
            {
                string[] ls = File.ReadAllLines(settingsFile);
                if (ls.Length >= 5)
                {
                    int rw, rh, rx, ry, rst;
                    if (int.TryParse(ls[0], out rw) && int.TryParse(ls[1], out rh) &&
                        int.TryParse(ls[2], out rx) && int.TryParse(ls[3], out ry) && int.TryParse(ls[4], out rst))
                    {
                        if (rw < 900) rw = 900;
                        if (rh < 600) rh = 600;
                        form.Width = rw;
                        form.Height = rh;
                        form.StartPosition = FormStartPosition.Manual;
                        form.Location = new Point(rx, ry);
                        if (rst == 2) form.WindowState = FormWindowState.Maximized;
                    }
                }
            }
        }
        catch { }

        wv = new WebView2();
        wv.Dock = DockStyle.Fill;
        wv.DefaultBackgroundColor = Color.FromArgb(245, 239, 223);
        form.Controls.Add(wv);

        if (delaySeconds > 0)
        {
            form.ShowInTaskbar = false;
            form.Opacity = 0;
        }

        form.Shown += async (s, e) =>
        {
            try
            {
                CoreWebView2EnvironmentOptions opt = new CoreWebView2EnvironmentOptions(
                    "--disable-background-networking --disable-sync " +
                    "--no-first-run --disable-breakpad --disable-crash-reporter --disable-component-update " +
                    "--renderer-process-limit=1 --js-flags=--max-old-space-size=64 " +
                    "--disable-features=msEdgeTranslate,msWebOOUI,msPdfOOUI,msSmartScreenProtection,OptimizationGuideModelDownloading");
                CoreWebView2Environment env = await CoreWebView2Environment.CreateAsync(null, dataDir, opt);
                await wv.EnsureCoreWebView2Async(env);

                try { wv.CoreWebView2.MemoryUsageTargetLevel = CoreWebView2MemoryUsageTargetLevel.Low; } catch { }

                CoreWebView2Settings st = wv.CoreWebView2.Settings;
                st.AreDefaultContextMenusEnabled = false;
                st.AreDevToolsEnabled = false;
                st.IsStatusBarEnabled = false;
                st.IsZoomControlEnabled = false;

                wv.CoreWebView2.PermissionRequested += (s2, e2) =>
                {
                    if (e2.PermissionKind == CoreWebView2PermissionKind.Microphone)
                    {
                        e2.State = CoreWebView2PermissionState.Allow;
                    }
                };

                wv.CoreWebView2.NewWindowRequested += (s2, e2) =>
                {
                    e2.Handled = true;
                    try { Process.Start(e2.Uri); } catch { }
                };
                wv.CoreWebView2.DownloadStarting += (s2, e2) =>
                {
                    using (SaveFileDialog dlg = new SaveFileDialog())
                    {
                        dlg.FileName = "ben-note-backup.json";
                        dlg.Filter = "JSON (*.json)|*.json";
                        if (dlg.ShowDialog(form) == DialogResult.OK) e2.ResultFilePath = dlg.FileName;
                        else e2.Cancel = true;
                    }
                };

                wv.Source = new Uri(url);

                if (delaySeconds > 0)
                {
                    Timer t = new Timer();
                    t.Interval = delaySeconds * 1000;
                    t.Tick += (s2, e2) =>
                    {
                        t.Stop();
                        form.ShowInTaskbar = true;
                        form.Opacity = 1;
                        form.Activate();
                        form.WindowState = FormWindowState.Normal;
                    };
                    t.Start();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذر تشغيل Ben Note:\n" + ex.Message, "Ben Note", MessageBoxButtons.OK, MessageBoxIcon.Error);
                form.Close();
            }
        };

        form.FormClosing += (s, e) =>
        {
            try
            {
                Directory.CreateDirectory(settingsDir);
                Rectangle b = form.WindowState == FormWindowState.Normal ? form.Bounds : form.RestoreBounds;
                int st = form.WindowState == FormWindowState.Maximized ? 2 : 0;
                if (b.Width < 900) b.Width = 900;
                if (b.Height < 600) b.Height = 600;
                File.WriteAllText(settingsFile, b.Width + "\n" + b.Height + "\n" + b.X + "\n" + b.Y + "\n" + st);
            }
            catch { }
        };

        Application.Run(form);
    }
}
