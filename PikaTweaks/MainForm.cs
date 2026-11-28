using Microsoft.Win32;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Text.Json;

namespace PikaTweaks;

public sealed class MainForm : Form
{
    private readonly Color bg = Color.FromArgb(8, 10, 18);
    private readonly Color sidebarColor = Color.FromArgb(13, 16, 28);
    private readonly Color cardColor = Color.FromArgb(20, 25, 40);
    private readonly Color purple = Color.FromArgb(171, 74, 255);
    private readonly Color cyan = Color.FromArgb(47, 218, 255);
    private readonly string dataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PikaTweaks");
    private readonly string backupFolder;
    private readonly FlowLayoutPanel content = new();
    private readonly Label pageTitle = new();
    private readonly Label pageSubtitle = new();
    private readonly Label status = new();
    private readonly TextBox search = new();
    private readonly ComboBox categoryFilter = new();
    private readonly List<CheckBox> tweakChecks = new();
    private readonly List<Tweak> catalog = BuildCatalog();
    private string currentPage = "Dashboard";

    private sealed record Tweak(string Name, string Category, string Description, string Key, string ValueName, object Value, RegistryValueKind Kind);
    private sealed record Backup(string Name, string Key, string ValueName, string Kind, bool Existed, string? TextValue, long? NumberValue, string? BinaryValue, string[]? MultiValue);

    public MainForm()
    {
        backupFolder = Path.Combine(dataFolder, "Backups");
        Directory.CreateDirectory(backupFolder);
        Text = "PikaTweaks 14.0 | Windows Performance Suite";
        Size = new Size(1320, 850);
        MinimumSize = new Size(1080, 700);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = bg;
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 9.5f);
        DoubleBuffered = true;

        var shell = new Panel { Dock = DockStyle.Fill, BackColor = bg };
        var nav = BuildSidebar();
        var main = new Panel { Dock = DockStyle.Fill, BackColor = bg, Padding = new Padding(28, 22, 28, 18) };
        var header = new Panel { Dock = DockStyle.Top, Height = 92, BackColor = bg };
        pageTitle.Font = new Font("Segoe UI", 23, FontStyle.Bold);
        pageTitle.ForeColor = Color.White;
        pageTitle.Location = new Point(0, 0);
        pageTitle.AutoSize = true;
        pageSubtitle.ForeColor = Color.FromArgb(157, 168, 190);
        pageSubtitle.Location = new Point(2, 48);
        pageSubtitle.AutoSize = true;
        header.Controls.Add(pageTitle);
        header.Controls.Add(pageSubtitle);

        content.Dock = DockStyle.Fill;
        content.FlowDirection = FlowDirection.TopDown;
        content.WrapContents = false;
        content.AutoScroll = true;
        content.Padding = new Padding(0, 8, 10, 20);

        status.Dock = DockStyle.Bottom;
        status.Height = 30;
        status.ForeColor = Color.FromArgb(157, 168, 190);
        status.TextAlign = ContentAlignment.MiddleLeft;
        status.Text = "● READY   Changes are opt-in and backed up before applying.";
        main.Controls.Add(content);
        main.Controls.Add(header);
        main.Controls.Add(status);
        shell.Controls.Add(main);
        shell.Controls.Add(nav);
        Controls.Add(shell);
        ShowDashboard();
    }

    private Panel BuildSidebar()
    {
        var p = new Panel { Dock = DockStyle.Left, Width = 235, BackColor = sidebarColor, Padding = new Padding(16, 18, 16, 14) };
        var brand = new Label { Text = "PIKA", AutoSize = true, Font = new Font("Segoe UI", 28, FontStyle.Bold), ForeColor = cyan, Location = new Point(18, 18) };
        var brand2 = new Label { Text = "TWEAKS  /  14.0", AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(194, 139, 255), Location = new Point(21, 60) };
        var line = new Panel { BackColor = Color.FromArgb(48, 54, 75), Height = 1, Width = 195, Location = new Point(18, 96) };
        p.Controls.Add(brand); p.Controls.Add(brand2); p.Controls.Add(line);
        var buttons = new FlowLayoutPanel { Location = new Point(12, 118), Size = new Size(210, 560), FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
        p.Controls.Add(buttons);
        AddNav(buttons, "⌂   Dashboard", ShowDashboard);
        AddNav(buttons, "⚡   Tweak Library", ShowTweaks);
        AddNav(buttons, "🎮   Gaming Profile", () => ApplyProfile("Competitive"));
        AddNav(buttons, "⚖   Balanced Profile", () => ApplyProfile("Balanced"));
        AddNav(buttons, "🧹   Cleanup Center", ShowCleanup);
        AddNav(buttons, "↶   Restore Center", ShowRestore);
        AddNav(buttons, "◉   System Overview", ShowSystem);
        AddNav(buttons, "⚙   Settings & Safety", ShowSettings);
        var foot = new Label { Text = "WINDOWS 11  •  X64\nPIKATWEAKS.COM", AutoSize = true, ForeColor = Color.FromArgb(104, 116, 140), Font = new Font("Segoe UI", 8, FontStyle.Bold), Location = new Point(20, 720) };
        p.Controls.Add(foot);
        return p;
    }

    private void AddNav(Control parent, string label, Action action)
    {
        var b = new Button { Text = label, Width = 190, Height = 43, Margin = new Padding(0, 3, 0, 4), FlatStyle = FlatStyle.Flat, BackColor = sidebarColor, ForeColor = Color.FromArgb(215, 222, 239), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 0, 0), Cursor = Cursors.Hand };
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 31, 57);
        b.Click += (_, _) => action();
        parent.Controls.Add(b);
    }

    private void SetPage(string title, string subtitle)
    {
        currentPage = title;
        pageTitle.Text = title;
        pageSubtitle.Text = subtitle;
        content.SuspendLayout();
        content.Controls.Clear();
        content.ResumeLayout();
    }

    private Panel Card(string title, string detail, int height = 108)
    {
        var p = new Panel { Width = Math.Max(700, content.ClientSize.Width - 35), Height = height, BackColor = cardColor, Margin = new Padding(0, 0, 0, 13), Padding = new Padding(17) };
        p.Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(45, 54, 79));
            e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            using var accent = new Pen(purple, 3);
            e.Graphics.DrawLine(accent, 1, 10, 1, p.Height - 10);
        };
        var t = new Label { Text = title, AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 11, FontStyle.Bold), Location = new Point(18, 13) };
        var d = new Label { Text = detail, AutoSize = false, ForeColor = Color.FromArgb(166, 177, 198), Location = new Point(18, 43), Size = new Size(p.Width - 45, height - 52) };
        p.Controls.Add(t); p.Controls.Add(d);
        content.Controls.Add(p);
        return p;
    }

    private Button ActionButton(Panel card, string label, Action action, int width = 145)
    {
        var b = new Button { Text = label, Size = new Size(width, 39), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(76, 39, 116), ForeColor = Color.White, Cursor = Cursors.Hand, Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(card.Width - width - 18, 32) };
        b.FlatAppearance.BorderColor = purple;
        b.FlatAppearance.MouseOverBackColor = Color.FromArgb(103, 53, 154);
        b.Click += (_, _) => action();
        card.Controls.Add(b);
        return b;
    }

    private void ShowDashboard()
    {
        SetPage("Dashboard", "YOUR WINDOWS PERFORMANCE CONTROL CENTER");
        var hero = Card("MAX FPS  •  LOWER BACKGROUND LOAD  •  MORE CONTROL", "A curated Windows tuning suite with reversible settings, profiles, cleanup tools and a restore center.", 135);
        ActionButton(hero, "OPEN TWEAK LIBRARY", ShowTweaks, 190);
        var info = GetSystemSummary();
        var stats = Card("YOUR SYSTEM", info, 105);
        ActionButton(stats, "VIEW DETAILS", ShowSystem);
        var backupCount = Directory.Exists(backupFolder) ? Directory.GetFiles(backupFolder, "*.json").Length : 0;
        var safety = Card("PROTECTION & RECOVERY", $"{catalog.Count} curated settings • {backupCount} saved backup entries • No Defender disabling or forced driver changes.", 105);
        ActionButton(safety, "RESTORE CENTER", ShowRestore);
        var quick = Card("QUICK ACTIONS", "Run a safe temporary-file cleanup or review available Windows settings.", 105);
        ActionButton(quick, "CLEANUP", ShowCleanup);
        var note = Card("IMPORTANT", "Performance gains depend on your PC and workload. PikaTweaks does not promise guaranteed FPS increases. Review each change before applying.", 90);
    }

    private void ShowTweaks()
    {
        SetPage("Tweak Library", "SEARCH, FILTER AND APPLY INDIVIDUAL REVERSIBLE WINDOWS SETTINGS");
        var tools = new Panel { Width = 850, Height = 54, BackColor = bg, Margin = new Padding(0, 0, 0, 10) };
        search.Width = 380; search.Location = new Point(0, 8); search.PlaceholderText = "Search tweaks...";
        search.TextChanged -= SearchChanged; search.TextChanged += SearchChanged;
        categoryFilter.DropDownStyle = ComboBoxStyle.DropDownList; categoryFilter.Width = 210; categoryFilter.Location = new Point(395, 8);
        categoryFilter.Items.Clear(); categoryFilter.Items.Add("All categories");
        foreach (var c in catalog.Select(x => x.Category).Distinct()) categoryFilter.Items.Add(c);
        categoryFilter.SelectedIndex = 0;
        categoryFilter.SelectedIndexChanged -= SearchChanged; categoryFilter.SelectedIndexChanged += SearchChanged;
        tools.Controls.Add(search); tools.Controls.Add(categoryFilter); content.Controls.Add(tools);
        var actions = Card("BATCH ACTIONS", "Select only the changes you understand. Every selected registry value is backed up before it is changed.", 90);
        ActionButton(actions, "APPLY SELECTED", ApplySelected, 160);
        RenderTweakRows();
    }

    private void SearchChanged(object? sender, EventArgs e) => RenderTweakRows();

    private void RenderTweakRows()
    {
        foreach (var c in tweakChecks.ToArray()) { if (c.Parent != null) c.Parent.Dispose(); }
        tweakChecks.Clear();
        if (currentPage != "Tweak Library") return;
        var q = search.Text.Trim();
        var cat = categoryFilter.SelectedItem?.ToString() ?? "All categories";
        foreach (var tweak in catalog.Where(t => (cat == "All categories" || t.Category == cat) && (q.Length == 0 || (t.Name + " " + t.Description + " " + t.Category).Contains(q, StringComparison.OrdinalIgnoreCase))))
        {
            var row = Card(tweak.Name, $"{tweak.Category}  •  {tweak.Description}", 96);
            var check = new CheckBox { Text = "SELECT", AutoSize = true, ForeColor = cyan, BackColor = cardColor, Location = new Point(row.Width - 105, 68), Anchor = AnchorStyles.Right | AnchorStyles.Bottom };
            tweakChecks.Add(check);
            row.Controls.Add(check);
            row.Tag = tweak;
        }
        status.Text = $"● {tweakChecks.Count} SETTINGS SHOWN   •   {catalog.Count} CURATED SETTINGS IN LIBRARY";
    }

    private void ApplySelected()
    {
        var selected = content.Controls.OfType<Panel>().Where(p => p.Tag is Tweak && p.Controls.OfType<CheckBox>().Any(c => c.Checked)).Select(p => (Tweak)p.Tag!).ToList();
        if (selected.Count == 0) { MessageBox.Show("Select at least one setting first.", "PikaTweaks"); return; }
        if (MessageBox.Show($"Apply {selected.Count} selected settings? Original values will be backed up first.", "Confirm changes", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        int ok = 0;
        foreach (var tweak in selected) try { ApplyOne(tweak); ok++; } catch (Exception ex) { MessageBox.Show($"{tweak.Name}\n{ex.Message}", "Setting failed", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        status.Text = $"● APPLIED {ok} OF {selected.Count} SETTINGS   •   BACKUPS SAVED";
        MessageBox.Show($"Applied {ok} of {selected.Count} selected settings.", "PikaTweaks");
    }

    private void ApplyOne(Tweak tweak)
    {
        using var key = Registry.CurrentUser.CreateSubKey(tweak.Key) ?? throw new InvalidOperationException("Registry key could not be opened.");
        bool exists = key.GetValueNames().Contains(tweak.ValueName, StringComparer.OrdinalIgnoreCase);
        object? original = exists ? key.GetValue(tweak.ValueName, null, RegistryValueOptions.DoNotExpandEnvironmentNames) : null;
        var kind = exists ? key.GetValueKind(tweak.ValueName) : RegistryValueKind.None;
        var backup = new Backup(tweak.Name, tweak.Key, tweak.ValueName, kind.ToString(), exists,
            original is string s ? s : null,
            original is int i ? i : original is long l ? l : null,
            original is byte[] bytes ? Convert.ToBase64String(bytes) : null,
            original is string[] multi ? multi : null);
        var file = Path.Combine(backupFolder, $"{DateTime.UtcNow:yyyyMMddHHmmssfff}_{Guid.NewGuid():N}.json");
        File.WriteAllText(file, JsonSerializer.Serialize(backup));
        key.SetValue(tweak.ValueName, tweak.Value, tweak.Kind);
    }

    private void ApplyProfile(string profile)
    {
        var names = profile == "Competitive"
            ? new[] { "Disable Game DVR capture", "Disable Game Bar startup panel", "Disable transparency effects", "Prefer visual performance" }
            : new[] { "Disable Game DVR capture", "Disable Game Bar startup panel" };
        var chosen = catalog.Where(t => names.Contains(t.Name)).ToList();
        if (MessageBox.Show($"Apply the {profile} profile ({chosen.Count} settings)? Each original value will be backed up.", "Apply profile", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        int ok = 0;
        foreach (var t in chosen) try { ApplyOne(t); ok++; } catch (Exception ex) { MessageBox.Show($"{t.Name}: {ex.Message}"); }
        status.Text = $"● {profile.ToUpperInvariant()} PROFILE   •   {ok}/{chosen.Count} APPLIED";
    }

    private void ShowCleanup()
    {
        SetPage("Cleanup Center", "CLEAN TEMPORARY FILES WITHOUT TOUCHING PERSONAL DOCUMENTS");
        var temp = Card("USER TEMP DIRECTORY", "Remove files from the current Windows user's TEMP folder. Files locked by Windows or applications are skipped.", 112);
        ActionButton(temp, "CLEAN TEMP", CleanTemp);
        var dns = Card("DNS RESOLVER CACHE", "Flush the Windows DNS cache. This does not change your DNS provider, IP settings or router configuration.", 112);
        ActionButton(dns, "FLUSH DNS", FlushDns);
        var caution = Card("WHAT THIS DOES NOT DO", "No Downloads/Documents cleanup, no browser password deletion, no registry cleaner, and no forced app removal.", 90);
    }

    private void CleanTemp()
    {
        if (MessageBox.Show("Delete the contents of your user TEMP folder? Files currently in use will be skipped.", "Confirm cleanup", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        int removed = 0, skipped = 0;
        var temp = Path.GetFullPath(Path.GetTempPath());
        foreach (var file in Directory.EnumerateFiles(temp)) try { File.Delete(file); removed++; } catch { skipped++; }
        foreach (var dir in Directory.EnumerateDirectories(temp)) try { Directory.Delete(dir, true); removed++; } catch { skipped++; }
        status.Text = $"● TEMP CLEANUP COMPLETE   •   {removed} REMOVED   •   {skipped} SKIPPED";
        MessageBox.Show($"Cleanup complete.\nRemoved: {removed}\nSkipped: {skipped}", "PikaTweaks");
    }

    private void FlushDns()
    {
        try
        {
            using var proc = Process.Start(new ProcessStartInfo("ipconfig.exe", "/flushdns") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true });
            string output = proc!.StandardOutput.ReadToEnd();
            string error = proc.StandardError.ReadToEnd();
            proc.WaitForExit();
            MessageBox.Show(proc.ExitCode == 0 ? output : error, "DNS cache result");
            status.Text = proc.ExitCode == 0 ? "● DNS CACHE FLUSHED" : "● DNS FLUSH FAILED";
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "DNS flush failed"); }
    }

    private void ShowRestore()
    {
        SetPage("Restore Center", "ROLL BACK CHANGES MADE BY PIKATWEAKS");
        var files = Directory.Exists(backupFolder) ? Directory.GetFiles(backupFolder, "*.json").OrderByDescending(File.GetLastWriteTimeUtc).ToArray() : Array.Empty<string>();
        var summary = Card("SAVED BACKUPS", $"{files.Length} backup entries found.\nFolder: {backupFolder}", 112);
        ActionButton(summary, "OPEN FOLDER", () => { Directory.CreateDirectory(backupFolder); Process.Start("explorer.exe", backupFolder); });
        var restore = Card("RESTORE ALL", "Restore every saved value in newest-first order. This returns Windows settings to their recorded prior values.", 112);
        ActionButton(restore, "RESTORE ALL", RestoreAll);
        var warning = Card("RESTORE NOTE", "Restoring backups may overwrite a later manual change to the same setting. Review what you changed before using Restore All.", 90);
    }

    private void RestoreAll()
    {
        var files = Directory.Exists(backupFolder) ? Directory.GetFiles(backupFolder, "*.json").OrderByDescending(File.GetLastWriteTimeUtc).ToArray() : Array.Empty<string>();
        if (files.Length == 0) { MessageBox.Show("No saved backups were found."); return; }
        if (MessageBox.Show($"Restore {files.Length} backup entries? This may overwrite newer manual changes.", "Confirm restore", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        int ok = 0, failed = 0;
        foreach (var file in files)
        {
            try { var b = JsonSerializer.Deserialize<Backup>(File.ReadAllText(file)) ?? throw new InvalidDataException("Invalid backup."); RestoreOne(b); ok++; }
            catch { failed++; }
        }
        status.Text = $"● RESTORE COMPLETE   •   {ok} RESTORED   •   {failed} FAILED";
        MessageBox.Show($"Restored: {ok}\nFailed: {failed}", "PikaTweaks Restore Center");
    }

    private void RestoreOne(Backup b)
    {
        using var key = Registry.CurrentUser.CreateSubKey(b.Key) ?? throw new InvalidOperationException("Registry key could not be opened.");
        if (!b.Existed) { key.DeleteValue(b.ValueName, false); return; }
        if (!Enum.TryParse<RegistryValueKind>(b.Kind, out var kind)) throw new InvalidDataException("Unknown registry value type.");
        object value = kind switch
        {
            RegistryValueKind.DWord => checked((int)(b.NumberValue ?? 0)),
            RegistryValueKind.QWord => b.NumberValue ?? 0L,
            RegistryValueKind.Binary => Convert.FromBase64String(b.BinaryValue ?? ""),
            RegistryValueKind.MultiString => b.MultiValue ?? Array.Empty<string>(),
            RegistryValueKind.String or RegistryValueKind.ExpandString => b.TextValue ?? "",
            _ => throw new InvalidDataException("Unsupported registry value type.")
        };
        key.SetValue(b.ValueName, value, kind);
    }

    private void ShowSystem()
    {
        SetPage("System Overview", "HARDWARE AND OPERATING SYSTEM INFORMATION");
        var c = Card("DEVICE DETAILS", GetSystemSummary(), 160);
        ActionButton(c, "COPY DETAILS", () => { Clipboard.SetText(GetSystemSummary()); status.Text = "● SYSTEM DETAILS COPIED"; });
        var windows = Card("WINDOWS", $"Edition: {Environment.OSVersion}\n64-bit OS: {Environment.Is64BitOperatingSystem}\n64-bit process: {Environment.Is64BitProcess}\nMachine: {Environment.MachineName}", 125);
    }

    private string GetSystemSummary() => $"Device: {Environment.MachineName}   •   OS: {Environment.OSVersion.VersionString}\nProcessor architecture: {RuntimeInformation.ProcessArchitecture}   •   Logical processors: {Environment.ProcessorCount}\n.NET: {Environment.Version}   •   User: {Environment.UserName}";

    private void ShowSettings()
    {
        SetPage("Settings & Safety", "TRANSPARENT, REVERSIBLE AND USER-CONTROLLED");
        var s = Card("BACKUP LOCATION", backupFolder, 100);
        ActionButton(s, "OPEN", () => { Directory.CreateDirectory(backupFolder); Process.Start("explorer.exe", backupFolder); });
        var safe = Card("SAFETY POLICY", "PikaTweaks does not disable Microsoft Defender, Windows Firewall, Windows Update, security protections or essential services. No automatic driver replacement.", 115);
        var restore = Card("BEFORE YOU APPLY", "Create a Windows restore point, close important applications and apply a few settings at a time. Restart only when Windows requests it.", 105);
        var about = Card("VERSION", "PikaTweaks 14.0.0 • Windows 11 • x64 • .NET 8 • Initial curated release", 85);
    }

    private static List<Tweak> BuildCatalog()
    {
        const string gameBar = @"Software\Microsoft\GameBar";
        const string gameDvr = @"Software\Microsoft\Windows\CurrentVersion\GameDVR";
        const string visual = @"Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects";
        const string themes = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
        const string explorer = @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced";
        const string desktop = @"Control Panel\Desktop";
        const string accessibility = @"Control Panel\Accessibility\StickyKeys";
        const string search = @"Software\Microsoft\Windows\CurrentVersion\Search";
        const string content = @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager";
        const string sys = @"Software\Microsoft\Windows\CurrentVersion\Policies\System";
        return new()
        {
            new("Disable Game DVR capture", "Gaming", "Turn off background game capture for the current user.", gameDvr, "AppCaptureEnabled", 0, RegistryValueKind.DWord),
            new("Disable Game Bar startup panel", "Gaming", "Hide the Game Bar startup panel.", gameBar, "ShowStartupPanel", 0, RegistryValueKind.DWord),
            new("Disable Game Bar tips", "Gaming", "Disable Game Bar tips for the current user.", gameBar, "ShowTips", 0, RegistryValueKind.DWord),
            new("Prefer visual performance", "Visuals", "Choose the Windows visual-effects performance preference.", visual, "VisualFXSetting", 2, RegistryValueKind.DWord),
            new("Disable transparency effects", "Visuals", "Turn off Windows transparency effects.", themes, "EnableTransparency", 0, RegistryValueKind.DWord),
            new("Disable taskbar animations", "Visuals", "Disable taskbar animations where supported.", explorer, "TaskbarAnimations", 0, RegistryValueKind.DWord),
            new("Show file extensions", "Explorer", "Show known file extensions in File Explorer.", explorer, "HideFileExt", 0, RegistryValueKind.DWord),
            new("Show hidden files", "Explorer", "Show hidden files in File Explorer.", explorer, "Hidden", 1, RegistryValueKind.DWord),
            new("Show full path in title bar", "Explorer", "Show the full folder path in Explorer title bars.", explorer, "FullPath", 1, RegistryValueKind.DWord),
            new("Disable thumbnail cache", "Explorer", "Disable thumbnail caching (may increase folder load time).", explorer, "DisableThumbnailCache", 1, RegistryValueKind.DWord),
            new("Reduce menu show delay", "Visuals", "Set menu show delay to 100 milliseconds.", desktop, "MenuShowDelay", "100", RegistryValueKind.String),
            new("Disable minimize animations", "Visuals", "Disable minimize and maximize animation preference.", desktop, "MinAnimate", "0", RegistryValueKind.String),
            new("Disable window fade", "Visuals", "Disable window fade animation preference.", desktop, "UserPreferencesMask", new byte[] { 0x90, 0x12, 0x03, 0x80, 0x10, 0x00, 0x00, 0x00 }, RegistryValueKind.Binary),
            new("Disable Sticky Keys shortcut", "Accessibility", "Turn off the Sticky Keys shortcut prompt setting.", accessibility, "Flags", "506", RegistryValueKind.String),
            new("Disable consumer suggestions", "Privacy", "Turn off suggested content and app suggestions.", content, "SubscribedContent-338388Enabled", 0, RegistryValueKind.DWord),
            new("Disable tailored experiences", "Privacy", "Turn off tailored experiences using diagnostic data.", content, "SubscribedContent-353理Enabled", 0, RegistryValueKind.DWord),
            new("Disable search highlights", "Search", "Turn off search highlights for the current user.", search, "BingSearchEnabled", 0, RegistryValueKind.DWord),
            new("Disable search box suggestions", "Search", "Disable search box suggestions where supported.", search, "SearchboxTaskbarMode", 0, RegistryValueKind.DWord),
            new("Disable lock screen tips", "Privacy", "Turn off Windows Spotlight tips on the lock screen.", content, "RotatingLockScreenOverlayEnabled", 0, RegistryValueKind.DWord),
            new("Disable app launch tracking", "Privacy", "Turn off app launch tracking for the current user.", explorer, "Start_TrackProgs", 0, RegistryValueKind.DWord),
            new("Disable recent documents tracking", "Privacy", "Turn off recent-document tracking in Start.", explorer, "Start_TrackDocs", 0, RegistryValueKind.DWord),
            new("Use classic context menu preference", "Explorer", "Set the legacy context-menu preference; sign out or restart Explorer to review.", @"Software\Classes\CLSID\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}\InprocServer32", "", "", RegistryValueKind.String),
            new("Disable background app preference", "Background", "Set the legacy background-app preference where supported.", @"Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications", "GlobalUserDisabled", 1, RegistryValueKind.DWord),
            new("Disable activity history publishing", "Privacy", "Disable activity history publishing for the current user.", sys, "PublishUserActivities", 0, RegistryValueKind.DWord)
        };
    }
}