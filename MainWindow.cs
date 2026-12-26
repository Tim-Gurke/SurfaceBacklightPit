using System.Runtime.InteropServices;
using System.Drawing;
using System.Windows.Forms;

namespace SurfaceLightPit;

internal sealed class MainWindow : Form
{
    private readonly Settings settings = Settings.Load();
    private readonly bool startHidden;
    private readonly TableLayoutPanel layout;
    private readonly CheckBox enabled = new(), startup = new(), pauseDisplay = new();
    private readonly ComboBox ac = new(), battery = new(), language = new();
    private readonly Label heading = new(), status = new(), power = new(), acLabel = new(), batteryLabel = new(), languageLabel = new(), hint = new();
    private readonly Button test = new(), scan = new(), hide = new();
    private readonly NotifyIcon tray = new();
    private readonly ToolStripMenuItem openItem = new(), pauseItem = new(), exitItem = new();
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 1000 };
    private static readonly int[] Modes = [0, 30, 60, 120, 300, -1];
    private bool initializing = true, quitting, locked, sleeping, busy, displayOff, displayKnown, finalPulse;
    private long nextPulse, previousIdle = -1;
    private int previousMode = int.MinValue;
    private IntPtr powerNotification;
    private static Guid ConsoleDisplayState = new("6fe69556-704a-47a0-8f24-c28d936fda47");
    private bool De => settings.Language == "de";
    private string T(string de, string en) => De ? de : en;

    internal MainWindow(bool startHidden)
    {
        this.startHidden = startHidden;
        Text = "SurfaceLightPit 0.1.1";
        Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? SystemIcons.Application;
        Font = new Font("Segoe UI", 10);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(520, 530);
        MinimumSize = new Size(420, 400);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 248, 251);
        ForeColor = Color.FromArgb(27, 38, 53);

        layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(22), ColumnCount = 2, RowCount = 10, AutoScroll = true };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54));
        for (int i = 0; i < 10; i++) layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        Controls.Add(layout);

        void Wide(Control c, int row)
        {
            layout.Controls.Add(c, 0, row);
            layout.SetColumnSpan(c, 2);
            c.Dock = DockStyle.Top;
            c.Margin = new Padding(0, 3, 0, 10);
        }
        heading.Font = new Font(Font.FontFamily, 21, FontStyle.Bold);
        heading.AutoSize = true;
        heading.Text = "SurfaceLightPit";
        Wide(heading, 0);
        status.AutoSize = false; status.Height = 76; status.Padding = new Padding(10);
        status.BackColor = Color.FromArgb(226, 238, 248);
        Wide(status, 1);
        power.AutoSize = true; Wide(power, 2);
        enabled.AutoSize = true; enabled.Checked = settings.Enabled; Wide(enabled, 3);
        void Pair(Label label, ComboBox box, int row)
        {
            label.AutoSize = true; label.Anchor = AnchorStyles.Left;
            label.Margin = new Padding(0, 5, 6, 12);
            box.DropDownStyle = ComboBoxStyle.DropDownList; box.Dock = DockStyle.Top;
            box.Margin = new Padding(0, 3, 0, 12);
            layout.Controls.Add(label, 0, row); layout.Controls.Add(box, 1, row);
        }
        Pair(acLabel, ac, 4); Pair(batteryLabel, battery, 5);
        var toggles = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        startup.AutoSize = pauseDisplay.AutoSize = true;
        startup.Checked = Settings.AutoStart;
        pauseDisplay.Checked = settings.PauseDisplay;
        toggles.Controls.Add(pauseDisplay); toggles.Controls.Add(startup); Wide(toggles, 6);
        Pair(languageLabel, language, 7);
        language.Items.AddRange(["Deutsch", "English"]);
        language.SelectedIndex = De ? 0 : 1;
        hint.AutoSize = true; hint.MaximumSize = new Size(475, 0);
        hint.ForeColor = Color.FromArgb(76, 91, 109); Wide(hint, 8);
        var buttons = new FlowLayoutPanel { AutoSize = true, WrapContents = true };
        foreach (var b in new[] { test, scan, hide })
        {
            b.AutoSize = true; b.Padding = new Padding(5, 4, 5, 4); b.Margin = new Padding(0, 0, 8, 0);
            buttons.Controls.Add(b);
        }
        test.BackColor = Color.FromArgb(32, 99, 164); test.ForeColor = Color.White; test.FlatStyle = FlatStyle.Flat;
        Wide(buttons, 9);
        var menu = new ContextMenuStrip();
        menu.Items.AddRange([openItem, pauseItem, new ToolStripSeparator(), exitItem]);
        tray.Icon = Icon; tray.Text = "SurfaceLightPit"; tray.ContextMenuStrip = menu; tray.Visible = true;
        tray.DoubleClick += (_, _) => ShowWindow();
        openItem.Click += (_, _) => ShowWindow();
        pauseItem.Click += (_, _) => enabled.Checked = !enabled.Checked;
        exitItem.Click += (_, _) => { quitting = true; Close(); };
        hide.Click += (_, _) => Hide();
        scan.Click += async (_, _) => await DeviceCommand(false);
        test.Click += async (_, _) => { if (!locked && !sleeping && !displayOff) await DeviceCommand(true); };
        enabled.CheckedChanged += (_, _) => SaveAndReset();
        ac.SelectedIndexChanged += (_, _) => SaveAndReset();
        battery.SelectedIndexChanged += (_, _) => SaveAndReset();
        pauseDisplay.CheckedChanged += (_, _) => SaveAndReset();
        startup.CheckedChanged += (_, _) =>
        {
            if (initializing) return;
            try { Settings.SetAutoStart(startup.Checked); }
            catch (Exception ex) { initializing = true; startup.Checked = Settings.AutoStart; initializing = false; MessageBox.Show(ex.Message, "SurfaceLightPit"); }
        };
        language.SelectedIndexChanged += (_, _) =>
        {
            if (initializing) return;
            settings.Language = language.SelectedIndex == 0 ? "de" : "en";
            ApplyLanguage(); SaveAndReset(); FitWindow();
        };
        ApplyLanguage();
        initializing = false;
        timer.Tick += async (_, _) => await TickAsync();
        Shown += async (_, _) =>
        {
            FitWindow();
            if (startHidden) Hide();
            await DeviceCommand(false);
            timer.Start();
        };
        FormClosing += (_, e) =>
        {
            if (!quitting && e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; Hide(); }
            else { quitting = true; timer.Stop(); tray.Visible = false; }
        };
        FormClosed += (_, _) => { timer.Dispose(); tray.Dispose(); menu.Dispose(); };
    }

    private void ApplyLanguage()
    {
        bool old = initializing; initializing = true;
        enabled.Text = T("Beleuchtungssteuerung aktivieren", "Enable backlight control");
        acLabel.Text = T("Netzbetrieb", "Plugged in");
        batteryLabel.Text = T("Akkubetrieb", "On battery");
        languageLabel.Text = T("Sprache", "Language");
        startup.Text = T("Mit Windows starten (Infobereich)", "Start with Windows (tray)");
        pauseDisplay.Text = T("Bei ausgeschaltetem Display pausieren", "Pause when display is off");
        hint.Text = T("Nachleuchtdauer ungefähr. Aktivität umfasst auch Maus und Touch. Das Type Cover schaltet nach dem letzten Befehl selbst ab.",
                      "Timeouts are approximate. Activity includes mouse and touch. The Type Cover turns itself off after the last command.");
        test.Text = T("Lichttest", "Test light");
        scan.Text = T("Gerät suchen", "Find device");
        hide.Text = T("Minimieren", "Hide");
        openItem.Text = T("Öffnen", "Open");
        exitItem.Text = T("Beenden", "Exit");
        foreach (var box in new[] { ac, battery })
        {
            box.Items.Clear();
            box.Items.AddRange([T("Windows-Standard", "Windows default"), "30 s", "60 s", "120 s", "5 min", T("Dauerhaft an", "Always on")]);
        }
        ac.SelectedIndex = Math.Max(0, Array.IndexOf(Modes, settings.Ac));
        battery.SelectedIndex = Math.Max(0, Array.IndexOf(Modes, settings.Battery));
        UpdatePauseText();
        SetStatus(T("Bereit – Type Cover wird geprüft", "Ready – checking Type Cover"));
        initializing = old;
    }

    private void UpdatePauseText() => pauseItem.Text = enabled.Checked ? T("Pausieren", "Pause") : T("Aktivieren", "Enable");
    private void SaveAndReset()
    {
        if (initializing) return;
        settings.Enabled = enabled.Checked;
        settings.Ac = Modes[Math.Max(0, ac.SelectedIndex)];
        settings.Battery = Modes[Math.Max(0, battery.SelectedIndex)];
        settings.PauseDisplay = pauseDisplay.Checked;
        UpdatePauseText();
        previousMode = int.MinValue;
        nextPulse = 0;
        try { settings.Save(); } catch (Exception ex) { MessageBox.Show(ex.Message, "SurfaceLightPit"); }
    }

    private void FitWindow()
    {
        // The layout is DPI-scaled by WinForms before Shown. Measure using
        // real pixel sizes instead of a fixed design-time window height.
        var area = Screen.FromControl(this).WorkingArea;
        int borderW = Width - ClientSize.Width, borderH = Height - ClientSize.Height;
        int maxW = Math.Max(1, area.Width - borderW - 20);
        int maxH = Math.Max(1, area.Height - borderH - 20);
        int preferredW = Math.Min(maxW, Math.Max(ClientSize.Width, (int)Math.Ceiling(520 * DeviceDpi / 96.0)));
        ClientSize = new Size(preferredW, Math.Min(ClientSize.Height, maxH));
        hint.MaximumSize = new Size(Math.Max(100, preferredW - layout.Padding.Horizontal - 12), 0);
        layout.PerformLayout();
        int measured = Math.Max(layout.GetPreferredSize(new Size(preferredW, 0)).Height,
            layout.GetRowHeights().Sum() + layout.Padding.Vertical);
        ClientSize = new Size(preferredW, Math.Min(maxH, measured + 14));
        layout.PerformLayout();
        if (Visible && !area.Contains(Bounds))
        {
            Location = new Point(Math.Max(area.Left, Math.Min(Left, area.Right - Width)),
                                 Math.Max(area.Top, Math.Min(Top, area.Bottom - Height)));
        }
    }

    private void ShowWindow()
    {
        Show(); WindowState = FormWindowState.Normal; FitWindow(); Activate();
    }

    private void SetStatus(string text)
    {
        status.Text = text;
        tray.Text = text.Length > 60 ? "SurfaceLightPit · " + text[..40] : text.Length == 0 ? "SurfaceLightPit" : text;
    }

    private async Task DeviceCommand(bool send)
    {
        if (busy || quitting) return;
        busy = true; test.Enabled = scan.Enabled = false;
        if (send) nextPulse = Environment.TickCount64 + 15000;
        try
        {
            var result = await Task.Run(() => SurfaceHid.Pulse(send));
            if (quitting || IsDisposed) return;
            if (result.Ok)
            {
                SetStatus(send ? T("Type Cover erkannt · Lichtbefehl OK", "Type Cover detected · light command OK")
                               : T("Kompatibles Type Cover erkannt (045E:09C0)", "Compatible Type Cover detected (045E:09C0)"));
            }
            else
            {
                SetStatus(T("Kein Lichtbefehl: ", "No light command: ") + result.Detail +
                          (result.Error == 0 ? "" : $" (Win32 {result.Error})") +
                          (result.Error == 5 ? T(" · ggf. als Administrator testen", " · try running as administrator") : ""));
                nextPulse = Environment.TickCount64 + 30000;
            }
        }
        catch (Exception ex) { if (!quitting) SetStatus(ex.Message); }
        finally { busy = false; if (!quitting) test.Enabled = scan.Enabled = true; }
    }

    private async Task TickAsync()
    {
        var line = SystemInformation.PowerStatus.PowerLineStatus;
        bool onAc = line == PowerLineStatus.Online;
        power.Text = line == PowerLineStatus.Unknown ? T("Stromquelle: unbekannt (Akkuprofil)", "Power: unknown (battery profile)") :
            onAc ? T("Stromquelle: Netzbetrieb", "Power: plugged in") : T("Stromquelle: Akku", "Power: battery");
        int mode = onAc ? settings.Ac : settings.Battery;
        if (mode != previousMode) { previousMode = mode; finalPulse = false; previousIdle = -1; nextPulse = 0; }
        if (!settings.Enabled || mode == 0 || locked || sleeping || (settings.PauseDisplay && displayKnown && displayOff))
            return;
        if (busy || quitting) return;
        long idle = IdleMilliseconds();
        if (idle < 0 && mode != -1) return;
        if (previousIdle >= 0 && idle + 300 < previousIdle) finalPulse = false;
        long oldIdle = previousIdle; previousIdle = idle;
        // The observed hardware grace period is ~20 s. Stop refreshing before
        // the desired deadline; issue one final refresh near that boundary.
        long cutoff = (mode - 20L) * 1000;
        bool regular = mode == -1 || idle < cutoff;
        bool final = mode > 0 && !finalPulse && oldIdle >= 0 && oldIdle < cutoff && idle >= cutoff && idle < cutoff + 2500;
        if (final)
        {
            finalPulse = true;
            if (Environment.TickCount64 + 500 < nextPulse - 12000) return;
            await DeviceCommand(true);
        }
        else if (regular && Environment.TickCount64 >= nextPulse) await DeviceCommand(true);
    }

    private static long IdleMilliseconds()
    {
        var info = new LastInput { Size = (uint)Marshal.SizeOf<LastInput>() };
        return GetLastInputInfo(ref info) ? unchecked((uint)Environment.TickCount - info.Time) : -1;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        powerNotification = RegisterPowerSettingNotification(Handle, ref ConsoleDisplayState, 0);
        WTSRegisterSessionNotification(Handle, 0);
    }
    protected override void OnHandleDestroyed(EventArgs e)
    {
        if (powerNotification != IntPtr.Zero) { UnregisterPowerSettingNotification(powerNotification); powerNotification = IntPtr.Zero; }
        WTSUnRegisterSessionNotification(Handle);
        base.OnHandleDestroyed(e);
    }
    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x02B1)
        {
            if (m.WParam.ToInt32() == 7) locked = true;
            if (m.WParam.ToInt32() == 8) { locked = false; nextPulse = 0; }
        }
        if (m.Msg == 0x218)
        {
            int code = m.WParam.ToInt32();
            if (code == 4) sleeping = true;
            if (code is 7 or 18) { sleeping = false; nextPulse = 0; }
            if (code == 0x8013 && m.LParam != IntPtr.Zero && Marshal.PtrToStructure<Guid>(m.LParam) == ConsoleDisplayState && Marshal.ReadInt32(m.LParam, 16) >= 4)
            {
                displayOff = Marshal.ReadInt32(m.LParam, 20) == 0;
                displayKnown = true;
                if (!displayOff) nextPulse = 0;
            }
        }
        base.WndProc(ref m);
    }
    [StructLayout(LayoutKind.Sequential)] private struct LastInput { public uint Size, Time; }
    [DllImport("user32.dll")] private static extern bool GetLastInputInfo(ref LastInput info);
    [DllImport("user32.dll")] private static extern IntPtr RegisterPowerSettingNotification(IntPtr window, ref Guid guid, uint flags);
    [DllImport("user32.dll")] private static extern bool UnregisterPowerSettingNotification(IntPtr handle);
    [DllImport("wtsapi32.dll")] private static extern bool WTSRegisterSessionNotification(IntPtr window, uint flags);
    [DllImport("wtsapi32.dll")] private static extern bool WTSUnRegisterSessionNotification(IntPtr window);
}
