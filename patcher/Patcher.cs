// WordCraft Patcher: installs the newest patched WordCraft over the copy on this computer.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("WordCraft Patcher")]
[assembly: AssemblyProduct("WordCraft Patcher")]
[assembly: AssemblyVersion("1.0.0.0")]

public class Build
{
    public string Version, Msi, MsiSha256, ExeSha256;

    public static Build Parse(string json)
    {
        var d = new JavaScriptSerializer().Deserialize<Dictionary<string, string>>(json);
        var b = new Build { Version = d["version"], Msi = d["msi"], MsiSha256 = d["msiSha256"], ExeSha256 = d["exeSha256"] };
        if (!Regex.IsMatch(b.Version, @"^\d+\.\d+\.\d+$") || !Regex.IsMatch(b.Msi, @"^[A-Za-z0-9._-]+\.msi$")
            || !Regex.IsMatch(b.MsiSha256, "^[0-9a-f]{64}$") || !Regex.IsMatch(b.ExeSha256, "^[0-9a-f]{64}$"))
            throw new InvalidDataException("The description of the patched build is damaged.");
        return b;
    }
}

public enum Step { NotInstalled, UpToDate, InstalledIsNewer, Patch, Update }

public static class Logic
{
    public static Step Decide(Build b, string installedVersion, string installedSha)
    {
        if (installedVersion == null) return Step.NotInstalled;
        if (installedSha == b.ExeSha256) return Step.UpToDate;
        int c = Three(installedVersion).CompareTo(Three(b.Version));
        return c > 0 ? Step.InstalledIsNewer : c == 0 ? Step.Patch : Step.Update;
    }

    /// The first three numbers: Windows writes 0.22.0 as 0.22.0.0.
    public static Version Three(string v)
    {
        var m = Regex.Match(v ?? "", @"^(\d+)\.(\d+)\.(\d+)");
        return m.Success ? new Version(m.Value) : new Version(0, 0, 0);
    }

    public static string Sha(string path)
    {
        using (var s = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
        using (var h = SHA256.Create())
            return BitConverter.ToString(h.ComputeHash(s)).Replace("-", "").ToLowerInvariant();
    }
}

public class Problem : Exception { public Problem(string m) : base(m) { } }

public class PatcherForm : Form
{
    const string Source = "https://github.com/ptc-college/wordcraft-patched/releases/latest/download/";
    readonly Label head = new Label(), text = new Label();
    readonly ProgressBar bar = new ProgressBar();
    readonly Button go = new Button(), close = new Button();
    Build build;
    string exe;
    bool machine, busy;

    public PatcherForm()
    {
        Text = "WordCraft Patcher";
        Font = new Font("Segoe UI", 10f);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96, 96);
        ClientSize = new Size(500, 220);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;
        head.SetBounds(24, 20, 452, 32); head.Font = new Font("Segoe UI Semibold", 14f);
        text.SetBounds(24, 58, 452, 84);
        bar.SetBounds(24, 144, 452, 8); bar.Visible = false;
        go.SetBounds(276, 172, 96, 32); go.Visible = false; go.Click += delegate { Run(Install); };
        close.SetBounds(380, 172, 96, 32); close.Text = "Close"; close.Click += delegate { Close(); };
        Controls.AddRange(new Control[] { head, text, bar, go, close });
        AcceptButton = go; CancelButton = close;
        FormClosing += (s, e) => { if (busy) e.Cancel = true; };
        Shown += delegate { Run(Look); };
    }

    void Say(string h, string t, string button = null)
    {
        Invoke((Action)delegate
        {
            head.Text = h; text.Text = t;
            go.Visible = button != null; if (button != null) { go.Text = button; go.Focus(); }
        });
    }

    void Progress(int percent)
    {
        BeginInvoke((Action)delegate
        {
            bar.Style = percent < 0 ? ProgressBarStyle.Marquee : ProgressBarStyle.Continuous;
            if (percent >= 0) bar.Value = Math.Min(100, percent);
        });
    }

    void Run(Action work)
    {
        busy = true; close.Enabled = false; go.Visible = false; bar.Visible = true; bar.Style = ProgressBarStyle.Marquee;
        new Thread(() =>
        {
            try { work(); }
            catch (Problem p) { Say("Nothing was changed", p.Message, build == null ? null : "Try again"); }
            catch (Exception e) { Say("Something went wrong", e.Message, build == null ? null : "Try again"); }
            BeginInvoke((Action)delegate { busy = false; close.Enabled = true; bar.Visible = false; });
        }) { IsBackground = true }.Start();
    }

    /// Finds the installed copy where its installer recorded it.
    void Find()
    {
        exe = null;
        foreach (var hive in new[] { RegistryHive.CurrentUser, RegistryHive.LocalMachine })
            using (var root = RegistryKey.OpenBaseKey(hive, RegistryView.Registry64))
            using (var key = root.OpenSubKey(@"Software\WordCraft"))
            {
                var dir = key == null ? null : key.GetValue("InstallDir") as string;
                if (string.IsNullOrEmpty(dir)) continue;
                var path = Path.Combine(dir, "wordcraft.exe");
                if (!File.Exists(path)) continue;
                exe = path; machine = hive == RegistryHive.LocalMachine;
                return;
            }
    }

    void Look()
    {
        Say("Checking…", "Looking for your copy of WordCraft and the newest patched version.");
        Find();
        string json;
        try { using (var web = new WebClient()) json = web.DownloadString(Source + "latest.json"); }
        catch (WebException e)
        {
            var r = e.Response as HttpWebResponse;
            throw new Problem(r != null && r.StatusCode == HttpStatusCode.NotFound
                ? "There is no patched version to install yet."
                : "Could not reach GitHub. Check your internet connection and open the patcher again.");
        }
        build = Build.Parse(json);
        var have = exe == null ? null : FileVersionInfo.GetVersionInfo(exe).FileVersion;
        var mine = Logic.Three(have);
        switch (Logic.Decide(build, have, exe == null ? null : Logic.Sha(exe)))
        {
            case Step.NotInstalled:
                Say("WordCraft " + build.Version + " is ready", "WordCraft was not found on this computer. This installs the patched version.", "Install"); break;
            case Step.UpToDate:
                Say("You're up to date", "WordCraft " + build.Version + " is installed and patched, and there is no newer patched version."); break;
            case Step.InstalledIsNewer:
                Say("Nothing to install", "You have WordCraft " + mine + ". The newest patched version is " + build.Version
                    + ", which is older. Either the patched build isn't ready yet, or the changes don't fit your version."); break;
            case Step.Patch:
                Say("Patch WordCraft " + build.Version, "This replaces your copy with the patched one of the same version. Your settings and documents are not touched.", "Patch"); break;
            default:
                Say("Update to WordCraft " + build.Version, "You have " + mine + ". This installs the new version, already patched. Your settings and documents are not touched.", "Update"); break;
        }
    }

    void Install()
    {
        while (exe != null && Running())
        {
            var answer = (DialogResult)Invoke((Func<DialogResult>)(() => MessageBox.Show(this, "Save your work and close WordCraft, then choose OK.",
                Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Information)));
            if (answer != DialogResult.OK) throw new Problem("WordCraft is still open.");
        }
        var folder = Path.Combine(Path.GetTempPath(), "WordCraft Patcher");
        Directory.CreateDirectory(folder);
        var msi = Path.Combine(folder, build.Msi);
        Say("Downloading WordCraft " + build.Version, "");
        Download(Source + build.Msi, msi);
        if (Logic.Sha(msi) != build.MsiSha256) { File.Delete(msi); throw new Problem("The download was damaged. Try again."); }

        Say("Installing WordCraft " + build.Version, machine ? "Windows will ask for permission." : "");
        Progress(-1);
        // The properties WordCraft's own updater passes, and `amus`, which replaces files of the same version too.
        var log = Path.ChangeExtension(msi, ".log");
        var scope = machine ? "ALLUSERS=1" : "ALLUSERS=2 MSIINSTALLPERUSER=1";
        var info = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "msiexec.exe"),
            "/i \"" + msi + "\" /passive /norestart /l*v \"" + log + "\" " + scope + " REINSTALLMODE=amus") { UseShellExecute = false };
        int code;
        using (var p = Process.Start(info)) { p.WaitForExit(); code = p.ExitCode; }
        if (code == 1602) throw new Problem("The installation was cancelled.");
        if (code != 0 && code != 3010) throw new Exception("Windows Installer stopped with error " + code + ". Its log is " + log);
        Find();
        if (exe == null || Logic.Sha(exe) != build.ExeSha256)
            throw new Exception("The installer finished, but the patched WordCraft isn't in place. Its log is " + log);
        try { File.Delete(msi); } catch (IOException) { }
        Say("Done", "WordCraft " + build.Version + " is installed and patched.\n\nIf the ribbon is always open, press Ctrl+F1 in WordCraft once.");
    }

    bool Running()
    {
        foreach (var p in Process.GetProcessesByName("wordcraft"))
            using (p)
                try { if (string.Equals(p.MainModule.FileName, exe, StringComparison.OrdinalIgnoreCase)) return true; }
                catch (Exception) { return true; }
        return false;
    }

    void Download(string url, string to)
    {
        using (var web = new WebClient())
        using (var done = new ManualResetEvent(false))
        {
            Exception failed = null;
            web.DownloadProgressChanged += (s, e) => Progress(e.ProgressPercentage);
            web.DownloadFileCompleted += (s, e) => { failed = e.Error; done.Set(); };
            web.DownloadFileAsync(new Uri(url), to);
            done.WaitOne();
            if (failed != null) throw new Problem("The download did not finish: " + failed.Message);
        }
    }

    [STAThread]
    static void Main()
    {
        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new PatcherForm());
    }
}
