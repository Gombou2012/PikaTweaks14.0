using Microsoft.Win32;
using System.Diagnostics;
using System.Text.Json;

namespace PikaTweaks;

public sealed class MainForm : Form
{
    private readonly Color background = Color.FromArgb(8, 10, 18);
    private readonly Color panel = Color.FromArgb(19, 23, 36);
    private readonly Color purple = Color.FromArgb(171, 74, 255);
    private readonly FlowLayoutPanel body = new();
    private readonly Label status = new();
    private readonly string backupFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "PikaTweaks", "Backups");

    private sealed record Tweak(string Name, string Description, string Key, string Value, int EnabledValue);
    private sealed record Backup(string Name, string Key, string ValueName, string? OriginalValue, string Kind, bool Existed);

    private readonly List<Tweak> tweaks = new()
    {
        new("Disable Game DVR capture", "Turns off background game capture for the current Windows user.", @"Software\Microsoft\Windows\CurrentVersion\GameDVR", "AppCaptureEnabled", 0),
        new("Disable Game Bar startup panel", "Hides the Game Bar startup panel for the current user.", @"Software\Microsoft\GameBar", "ShowStartupPanel", 0),
        new("Prefer visual performance", "Selects the Windows visual-effects performance preference.", @"Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects", "VisualFXSetting", 2),
        new("Disable transparency effects", "Turns off Windows transparency effects for the current user.", @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "EnableTransparency", 0),
        new("Disable background apps preference", "Sets the legacy background-app preference where supported.", @"Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications", "GlobalUserDisabled", 1)
    };

    public MainForm()
    {
        Text = "PikaTweaks 14.0";
        Size = new Size(1180, 760);
        MinimumSize = new Size(950, 620);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = background;
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10);

        var sidebar = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = Color.FromArgb(13, 16, 27), Padding = new Padding(14) };
        var logo = new Label { Text = "PIKA\nTWEAKS", Dock = DockStyle.Top, Height = 100, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 23, FontStyle.Bold), ForeColor = Color.FromArgb(47, 218, 255) };
        sidebar.Controls.Add(logo);

        var nav = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(0, 18, 0, 0) };
        sidebar.Controls.Add(nav);
        AddNav(nav, "Dashboard", ShowDashboard);
        AddNav(nav, "Windows Tweaks", ShowTweaks);
        AddNav(nav, "Cleanup", ShowCleanup);
        AddNav(nav, "Restore Center", ShowRestore);
        AddNav(nav, "About", ShowAbout);

        var footer = new Label { Text = "WINDOWS 11 • VERSION 14.0", Dock = DockStyle.Bottom, Height = 36, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.Gray, Font = new Font("Segoe UI", 8, FontStyle.Bold) };
        sidebar.Controls.Add(footer);

        var main = new Panel { Dock = DockStyle.Fill, BackColor = background, Padding = new Padding(26) };
        status.Dock = DockStyle.Top;
        status.Height = 34;
        status.ForeColor = Color.LightGray;
        status.Text = "Ready • Settings are opt-in and backed up before applying";
        body.Dock = DockStyle.Fill;
        body.FlowDirection = FlowDirection.TopDown;
        body.WrapContents = false;
        body.AutoScroll = true;
        main.Controls.Add(body);
        main.Controls.Add(status);
        Controls.Add(main);
        Controls.Add(sidebar);
        ShowDashboard();
    }

    private void AddNav(Control parent, string title, Action action)
    {
        var button = new Button { Text = title, Width = 185, Height = 44, Margin = new Padding(0, 5, 0, 5), FlatStyle = FlatStyle.Flat, BackColor = panel, ForeColor = Color.White, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0), Cursor = Cursors.Hand };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 34, 68);
        button.Click += (_, _) => action();
        parent.Controls.Add(button);
    }

    private void Reset(string title, string intro)
    {
        body.Controls.Clear();
        body.Controls.Add(new Label { Text = title, AutoSize = true, Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = Color.White, Margin = new Padding(0, 0, 0, 8) });
        body.Controls.Add(new Label { Text = intro, Width = 850, Height = 55, ForeColor = Color.Silver, Margin = new Padding(0, 0, 0, 8) });
    }

    private void AddCard(string title, string description, string buttonText, Action action)
    {
        var card = new Panel { Width = 850, Height = 105, BackColor = panel, Padding = new Padding(15), Margin = new Padding(0, 7, 0, 7) };
        card.Controls.Add(new Label { Text = title, AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 11, FontStyle.Bold), Location = new Point(15, 12) });
        card.Controls.Add(new Label { Text = description, AutoSize = false, Width = 610, Height = 48, ForeColor = Color.Silver, Location = new Point(15, 43) });
        var button = new Button { Text = buttonText, Location = new Point(690, 30), Size = new Size(135, 42), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(83, 39, 130), ForeColor = Color.White };
        button.FlatAppearance.BorderColor = purple;
        button.Click += (_, _) => action();
        card.Controls.Add(button);
        body.Controls.Add(card);
    }

    private void ShowDashboard()
    {
        Reset("PikaTweaks 14.0", "MAX FPS • LOWER BACKGROUND LOAD • WINDOWS CONTROL");
        AddCard("Windows Tweaks", "Review optional Windows settings. Every registry change is backed up before it is applied.", "OPEN TWEAKS", ShowTweaks);
        AddCard("Cleanup", "Remove files from your current user's TEMP folder. Files in use are skipped.", "OPEN CLEANUP", ShowCleanup);
        AddCard("Restore Center", "Restore original registry values saved by PikaTweaks.", "OPEN RESTORE", ShowRestore);
        AddCard("About", "Safety-first Windows 11 utility. No Defender disabling or driver replacement.", "ABOUT", ShowAbout);
    }

    private void ShowTweaks()
    {
        Reset("Windows Tweaks", "Choose individual settings. These affect the current user and can be undone using the saved backup.");
        foreach (var tweak in tweaks)
            AddCard(tweak.Name, tweak.Description, "APPLY", () => ApplyTweak(tweak));
        AddCard("Restore a tweak", "Restore the latest saved original value for a selected tweak from the Restore Center.", "RESTORE", ShowRestore);
    }

    private void ShowCleanup()
    {
        Reset("Cleanup", "Only the current user's temporary folder is targeted. Personal documents and Downloads are not touched.");
        AddCard("Clean user TEMP", "Delete files and folders inside your %TEMP% directory. Items currently in use are skipped.", "CLEAN TEMP", CleanTemp);
        AddCard("Flush DNS cache", "Clear the Windows DNS resolver cache without changing network settings.", "FLUSH DNS", FlushDns);
    }

    private void ShowRestore()
    {
        Reset("Restore Center", "Original registry values are stored under LocalAppData\\PikaTweaks\\Backups.");
        AddCard("Restore all backups", "Restore all saved entries. If multiple backups exist for one setting, older entries may restore earlier states.", "RESTORE ALL", RestoreAll);
        AddCard("Open backup folder", backupFolder, "OPEN FOLDER", () => { Directory.CreateDirectory(backupFolder); Process.Start("explorer.exe", backupFolder); });
    }

    private void ShowAbout()
    {
        Reset("About PikaTweaks", "PikaTweaks 14.0 • Windows 11 • .NET 8");
        AddCard("Safety", "No hidden service, no driver replacement, no security-feature disabling, and no automatic registry cleaning.", "OK", () => { });
        AddCard("Before optimizing", "Create a Windows restore point and save your work before changing system settings.", "GOT IT", () => { });
    }

    private void ApplyTweak(Tweak tweak)
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(tweak.Key) ?? throw new InvalidOperationException("Could not open registry key.");
            bool existed = key.GetValueNames().Contains(tweak.Value);
            object? original = existed ? key.GetValue(tweak.Value, null, RegistryValueOptions.DoNotExpandEnvironmentNames) : null;
            var kind = existed ? key.GetValueKind(tweak.Value).ToString() : RegistryValueKind.DWord.ToString();
            Directory.CreateDirectory(backupFolder);
            var backup = new Backup(tweak.Name, tweak.Key, tweak.Value, original?.ToString(), kind, existed);
            var file = Path.Combine(backupFolder, $"{SafeName(tweak.Name)}_{DateTime.Now:yyyyMMdd_HHmmss_fff}.json");
            File.WriteAllText(file, JsonSerializer.Serialize(backup));
            key.SetValue(tweak.Value, tweak.EnabledValue, RegistryValueKind.DWord);
            status.Text = $"Applied and backed up: {tweak.Name}";
            MessageBox.Show("Setting applied. The original value has been backed up.", "PikaTweaks", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Apply failed", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private void RestoreAll()
    {
        if (!Directory.Exists(backupFolder)) { MessageBox.Show("No backups found."); return; }
        var backups = Directory.GetFiles(backupFolder, "*.json").OrderByDescending(File.GetLastWriteTimeUtc).ToArray();
        int restored = 0;
        foreach (var file in backups)
        {
            try { RestoreBackup(JsonSerializer.Deserialize<Backup>(File.ReadAllText(file))!); restored++; }
            catch { }
        }
        status.Text = $"Restored {restored} backup entries.";
        MessageBox.Show($"Processed {restored} backup entries.", "PikaTweaks Restore Center");
    }

    private void RestoreBackup(Backup backup)
    {
        using var key = Registry.CurrentUser.CreateSubKey(backup.Key) ?? throw new InvalidOperationException("Could not open registry key.");
        if (!backup.Existed) { key.DeleteValue(backup.ValueName, false); return; }
        var kind = Enum.TryParse(backup.Kind, out RegistryValueKind parsed) ? parsed : RegistryValueKind.String;
        object value = kind switch
        {
            RegistryValueKind.DWord => int.TryParse(backup.OriginalValue, out var i) ? i : 0,
            RegistryValueKind.QWord => long.TryParse(backup.OriginalValue, out var l) ? l : 0L,
            RegistryValueKind.Binary => Convert.FromBase64String(backup.OriginalValue ?? ""),
            RegistryValueKind.MultiString => (backup.OriginalValue ?? "").Split('|'),
            _ => backup.OriginalValue ?? ""
        };
        key.SetValue(backup.ValueName, value, kind);
    }

    private void CleanTemp()
    {
        if (MessageBox.Show("Delete contents of your user TEMP folder? Files in use will be skipped.", "Confirm cleanup", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        int removed = 0;
        string temp = Path.GetTempPath();
        foreach (var file in Directory.EnumerateFiles(temp)) try { File.Delete(file); removed++; } catch { }
        foreach (var dir in Directory.EnumerateDirectories(temp)) try { Directory.Delete(dir, true); removed++; } catch { }
        status.Text = $"Cleanup finished • {removed} items removed";
    }

    private void FlushDns()
    {
        try
        {
            using var process = Process.Start(new ProcessStartInfo("ipconfig.exe", "/flushdns") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true });
            string output = process!.StandardOutput.ReadToEnd();
            process.WaitForExit();
            MessageBox.Show(output, "DNS cache");
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "DNS flush failed"); }
    }

    private static string SafeName(string name) => string.Concat(name.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
}
