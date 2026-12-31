using System.Runtime.InteropServices;
using System.Drawing;
using System.Windows.Forms;

namespace SurfaceBacklightPit;

internal sealed class MainWindow : Form
{
    private readonly Settings settings = Settings.Load();
    private readonly bool startHidden;
    private readonly TableLayoutPanel layout;
    private readonly CheckBox enabled = new(), startup = new(), pauseDisplay = new(), mouseActivity = new(), lowEnabled = new(), energyEnabled = new();
    private readonly ComboBox ac = new(), battery = new(), saver = new(), threshold = new(), energyDuration = new(), language = new(), theme = new();
    private readonly Label heading = new(), status = new(), power = new(), acLabel = new(), batteryLabel = new(), saverLabel = new(), thresholdLabel = new(), languageLabel = new(), hint = new(), energyLabel = new(), energyState = new(), profileLabel = new(), themeLabel = new();
    private readonly Button test = new(), scan = new(), hide = new(), diagnose = new();
    private SurfaceHid.Candidate? experimentalCover;
    private readonly NotifyIcon tray = new();
    private readonly ToolStripMenuItem openItem = new(), pauseItem = new(), exitItem = new();
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 1000 };
    private static readonly string[] ThemeModes = ["system", "light", "dark"];
    private static readonly int[] Modes = [0, 30, 40, 50, 60, 70, 80, 90, 100, 110, 120, 300, 600, -1];
    private static readonly int[] Thresholds = Enumerable.Range(1, 19).Select(i => i * 5).ToArray();
    private readonly Icon inactiveIcon = LoadIcon("SurfaceBacklightPit.ico"), activeIcon = LoadIcon("SurfaceBacklightPitActive.ico");
    private bool iconActive, keyboardTracking;
    private long lastKeyboardActivity = -1, testUntil;
    private bool initializing = true, quitting, locked, sleeping, busy, displayOff, displayKnown, finalPulse;
    private long nextPulse, previousIdle = -1;
    private int previousMode = int.MinValue;
    private IntPtr powerNotification, saverNotification;
    private bool? windowsSaver;
    private long startupReadyAt;
    // Windows 11 24H2 (build 26100) replaced the legacy battery-saver event.
    // winnt.h: ENERGY_SAVER_STATUS has OFF=0, STANDARD=1, HIGH_SAVINGS=2.
    private static readonly bool ModernSaver = OperatingSystem.IsWindowsVersionAtLeast(10, 0, 26100);
    private static Guid PowerSavingStatus = ModernSaver
        ? new("550e8400-e29b-41d4-a716-446655440000")
        : new("e00958c0-c213-4ace-ac77-fecced2eeea5");
    private static Guid ConsoleDisplayState = new("6fe69556-704a-47a0-8f24-c28d936fda47");
    private string T(string de, string en) => Localization.T(settings.Language, de, en);

    internal MainWindow(bool startHidden)
    {
        this.startHidden = startHidden;
        Text = "SurfaceBacklightPit 1.2.1";
        Icon = inactiveIcon;
        Font = new Font("Segoe UI", 10);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(590, 720);
        MinimumSize = new Size(420, 400);
        StartPosition = FormStartPosition.CenterScreen;
        bool highContrast = SystemInformation.HighContrast;
#pragma warning disable WFO5001 // WinForms .NET 10 color-mode API
        bool dark = !highContrast && OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000) && Application.IsDarkModeEnabled;
#pragma warning restore WFO5001
        if (!highContrast)
        {
            BackColor = dark ? Color.FromArgb(30, 32, 35) : Color.FromArgb(245, 248, 251);
            ForeColor = dark ? Color.FromArgb(242, 244, 247) : Color.FromArgb(27, 38, 53);
        }

        layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(22), ColumnCount = 2, RowCount = 18, AutoScroll = true };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54));
        for (int i = 0; i < 18; i++) layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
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
        heading.Text = "SurfaceBacklightPit";
        Wide(heading, 0);
        status.AutoSize = false; status.Height = 76; status.Padding = new Padding(10);
        status.BackColor = highContrast ? SystemColors.Control : dark ? Color.FromArgb(40, 58, 76) : Color.FromArgb(226, 238, 248);
        if (highContrast) status.ForeColor = SystemColors.ControlText;
        Wide(status, 1);
        power.AutoSize = true; Wide(power, 2);
        profileLabel.AutoSize = true; Wide(profileLabel, 3);
        enabled.AutoSize = true; enabled.Checked = settings.Enabled; Wide(enabled, 4);
        void Pair(Label label, ComboBox box, int row)
        {
            label.AutoSize = true; label.Anchor = AnchorStyles.Left;
            label.Margin = new Padding(0, 5, 6, 12);
            box.DropDownStyle = ComboBoxStyle.DropDownList; box.Dock = DockStyle.Top;
            box.Margin = new Padding(0, 3, 0, 12);
            if (dark)
            {
                box.BackColor = Color.FromArgb(43, 46, 50);
                box.ForeColor = ForeColor;
            }
            layout.Controls.Add(label, 0, row); layout.Controls.Add(box, 1, row);
        }
        Pair(acLabel, ac, 5); Pair(batteryLabel, battery, 6);
        lowEnabled.AutoSize = true; lowEnabled.Checked = settings.LowEnabled; Wide(lowEnabled, 7);
        threshold.Items.AddRange(Thresholds.Select(v => $"{v} %").Cast<object>().ToArray());
        Pair(thresholdLabel, threshold, 8); Pair(saverLabel, saver, 9);
        energyEnabled.AutoSize = true; energyEnabled.Checked = settings.EnergyEnabled; Wide(energyEnabled, 10);
        energyState.AutoSize = true; Wide(energyState, 11);
        Pair(energyLabel, energyDuration, 12);
        var toggles = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        startup.AutoSize = pauseDisplay.AutoSize = mouseActivity.AutoSize = true;
        mouseActivity.Checked = settings.IncludeMouse;
        startup.Checked = Settings.AutoStart;
        pauseDisplay.Checked = settings.PauseDisplay;
        toggles.Controls.Add(mouseActivity); toggles.Controls.Add(pauseDisplay); toggles.Controls.Add(startup); Wide(toggles, 13);
        Pair(languageLabel, language, 14);
        language.Items.AddRange(Localization.Names);
        language.SelectedIndex = Array.IndexOf(Localization.Codes, settings.Language);
        Pair(themeLabel, theme, 15);
        theme.Enabled = OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000) && !highContrast;
        hint.AutoSize = true; hint.MaximumSize = new Size(475, 0);
        if (!highContrast) hint.ForeColor = dark ? Color.FromArgb(183, 192, 204) : Color.FromArgb(76, 91, 109);
        Wide(hint, 16);
        var buttons = new FlowLayoutPanel { AutoSize = true, WrapContents = true };
        foreach (var b in new[] { test, scan, hide, diagnose })
        {
            b.AutoSize = true; b.Padding = new Padding(5, 4, 5, 4); b.Margin = new Padding(0, 0, 8, 0);
            buttons.Controls.Add(b);
        }
        if (!highContrast)
        {
            test.BackColor = Color.FromArgb(32, 99, 164); test.ForeColor = Color.White; test.FlatStyle = FlatStyle.Flat;
            if (dark)
            {
                foreach (var b in new[] { scan, hide, diagnose })
                {
                    b.BackColor = Color.FromArgb(43, 46, 50);
                    b.ForeColor = ForeColor;
                    b.FlatStyle = FlatStyle.Flat;
                    b.FlatAppearance.BorderColor = Color.FromArgb(96, 103, 113);
                }
            }
        }
        Wide(buttons, 17);
        var menu = new ContextMenuStrip();
        menu.Items.AddRange([openItem, pauseItem, new ToolStripSeparator(), exitItem]);
        tray.Icon = Icon; tray.Text = "SurfaceBacklightPit"; tray.ContextMenuStrip = menu; tray.Visible = true;
        tray.DoubleClick += (_, _) => ShowWindow();
        openItem.Click += (_, _) => ShowWindow();
        pauseItem.Click += (_, _) => enabled.Checked = !enabled.Checked;
        exitItem.Click += (_, _) => { quitting = true; Close(); };
        hide.Click += (_, _) => Hide();
        scan.Click += async (_, _) => await DeviceCommand(false);
        diagnose.Click += async (_, _) => await DiagnoseCover();
        test.Click += async (_, _) => await ToggleTest();
        enabled.CheckedChanged += (_, _) => SaveAndReset();
        ac.SelectedIndexChanged += (_, _) => SaveAndReset();
        battery.SelectedIndexChanged += (_, _) => SaveAndReset();
        saver.SelectedIndexChanged += (_, _) => SaveAndReset();
        threshold.SelectedIndexChanged += (_, _) => SaveAndReset();
        lowEnabled.CheckedChanged += (_, _) => SaveAndReset();
        energyEnabled.CheckedChanged += (_, _) => SaveAndReset();
        energyDuration.SelectedIndexChanged += (_, _) => SaveAndReset();
        pauseDisplay.CheckedChanged += (_, _) => SaveAndReset();
        mouseActivity.CheckedChanged += (_, _) => SaveAndReset();
        startup.CheckedChanged += (_, _) =>
        {
            if (initializing) return;
            try { Settings.SetAutoStart(startup.Checked); }
            catch (Exception ex) { initializing = true; startup.Checked = Settings.AutoStart; initializing = false; MessageBox.Show(ex.Message, "SurfaceBacklightPit"); }
        };
        language.SelectedIndexChanged += (_, _) =>
        {
            if (initializing) return;
            if (language.SelectedIndex < 0) return;
            settings.Language = Localization.Codes[language.SelectedIndex];
            ApplyLanguage(); SaveAndReset(); FitWindow();
        };
        theme.SelectedIndexChanged += (_, _) =>
        {
            if (initializing || theme.SelectedIndex < 0) return;
            string previous = settings.Theme;
            settings.Theme = ThemeModes[theme.SelectedIndex];
            try { SaveSettings(); }
            catch (Exception ex)
            {
                settings.Theme = previous;
                initializing = true;
                theme.SelectedIndex = Math.Max(0, Array.IndexOf(ThemeModes, previous));
                initializing = false;
                MessageBox.Show(ex.Message, "SurfaceBacklightPit");
            }
        };
        ApplyLanguage();
        initializing = false;
        timer.Tick += async (_, _) => await TickAsync();
        Shown += (_, _) =>
        {
            FitWindow();
            if (startHidden) Hide();
            startupReadyAt = Environment.TickCount64 + 5000;
            UpdatePowerProfile();
            timer.Start();
        };
        FormClosing += (_, e) =>
        {
            if (!quitting && e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; Hide(); }
            else { quitting = true; timer.Stop(); tray.Visible = false; }
        };
        FormClosed += (_, _) => { timer.Dispose(); tray.Dispose(); menu.Dispose(); inactiveIcon.Dispose(); activeIcon.Dispose(); };
    }

    private void ApplyLanguage()
    {
        bool old = initializing; initializing = true;
        enabled.Text = T("Beleuchtungssteuerung aktivieren", "Enable backlight control");
        acLabel.Text = T("Netzbetrieb", "Plugged in");
        batteryLabel.Text = T("Akkubetrieb", "On battery");
        lowEnabled.Text = T("Profil bei niedrigem Akkustand", "Low battery profile");
        thresholdLabel.Text = T("Akkustand bei oder unter", "Battery at or below");
        saverLabel.Text = T("Leuchtdauer bei niedrigem Akku", "Low battery duration");
        energyEnabled.Text = T("Windows-Energiesparmodus berücksichtigen", "Use Windows energy saver");
        energyLabel.Text = T("Leuchtdauer im Energiesparmodus", "Energy saver duration");
        languageLabel.Text = T("Sprache", "Language");
        themeLabel.Text = T("Darstellung (App-Neustart)", "Appearance (app restart)");
        theme.Items.Clear();
        theme.Items.AddRange([T("Systemdarstellung", "System default"), T("Hell", "Light"), T("Dunkel", "Dark")]);
        theme.SelectedIndex = Math.Max(0, Array.IndexOf(ThemeModes, settings.Theme));
        startup.Text = T("Mit Windows starten (Infobereich)", "Start with Windows (tray)");
        pauseDisplay.Text = T("Bei ausgeschaltetem Display pausieren", "Pause when display is off");
        mouseActivity.Text = T("Auch Maus und Touch aktivieren das Licht", "Mouse and touch also activate the light");
        hint.Text = T("Zeiten sind ungefähr. Das Niedrigakku-Profil gilt nur im Akkubetrieb. Der Lichttest endet nach 60 s oder per Schaltfläche.",
                      "Times are approximate. Low battery profile applies only on battery. The light test ends after 60 s or via the button.");
        UpdateTestText();
        scan.Text = T("Gerät suchen", "Find device");
        diagnose.Text = T("Cover-Diagnose", "Cover diagnosis");
        hide.Text = T("Minimieren", "Hide");
        openItem.Text = T("Öffnen", "Open");
        exitItem.Text = T("Beenden", "Exit");
        foreach (var box in new[] { ac, battery, saver, energyDuration })
        {
            box.Items.Clear();
            box.Items.AddRange(Modes.Select(v => v == 0 ? T("Windows-Standard", "Windows default") : v == -1 ? T("Dauerhaft an", "Always on") : v >= 300 ? $"{v / 60} min" : $"{v} s").Cast<object>().ToArray());
        }
        ac.SelectedIndex = Math.Max(0, Array.IndexOf(Modes, settings.Ac));
        battery.SelectedIndex = Math.Max(0, Array.IndexOf(Modes, settings.Battery));
        saver.SelectedIndex = Math.Max(0, Array.IndexOf(Modes, settings.Saver));
        threshold.SelectedIndex = Math.Max(0, Array.IndexOf(Thresholds, settings.LowThreshold));
        energyDuration.SelectedIndex = Math.Max(0, Array.IndexOf(Modes, settings.EnergyDuration));
        energyDuration.Enabled = energyEnabled.Checked;
        threshold.Enabled = saver.Enabled = lowEnabled.Checked;
        UpdatePauseText();
        if (initializing && string.IsNullOrEmpty(status.Text)) SetStatus(T("Bereit · Gerätesuche manuell starten", "Ready · find device manually"));
        UpdatePowerProfile();
        initializing = old;
    }

    private void UpdatePauseText() => pauseItem.Text = enabled.Checked ? T("Pausieren", "Pause") : T("Aktivieren", "Enable");
    private void SaveAndReset()
    {
        if (initializing) return;
        settings.Enabled = enabled.Checked;
        settings.Ac = Modes[Math.Max(0, ac.SelectedIndex)];
        settings.Battery = Modes[Math.Max(0, battery.SelectedIndex)];
        settings.Saver = Modes[Math.Max(0, saver.SelectedIndex)];
        settings.LowEnabled = lowEnabled.Checked;
        settings.EnergyEnabled = energyEnabled.Checked;
        settings.EnergyDuration = Modes[Math.Max(0, energyDuration.SelectedIndex)];
        energyDuration.Enabled = energyEnabled.Checked;
        UpdateSaverSubscription();
        UpdatePowerProfile();
        settings.LowThreshold = Thresholds[Math.Max(0, threshold.SelectedIndex)];
        threshold.Enabled = saver.Enabled = lowEnabled.Checked;
        settings.PauseDisplay = pauseDisplay.Checked;
        settings.IncludeMouse = mouseActivity.Checked;
        if (!settings.Enabled && testUntil > 0) StopTest();
        UpdateKeyboardTracking();
        UpdatePauseText();
        UpdateIcon();
        previousMode = int.MinValue;
        nextPulse = 0;
        try { SaveSettings(); } catch (Exception ex) { MessageBox.Show(ex.Message, "SurfaceBacklightPit"); }
    }

    private void FitWindow()
    {
        // The layout is DPI-scaled by WinForms before Shown. Measure using
        // real pixel sizes instead of a fixed design-time window height.
        var area = Screen.FromControl(this).WorkingArea;
        int borderW = Width - ClientSize.Width, borderH = Height - ClientSize.Height;
        int maxW = Math.Max(1, area.Width - borderW - 20);
        int maxH = Math.Max(1, area.Height - borderH - 20);
        int preferredW = Math.Min(maxW, Math.Max(ClientSize.Width, (int)Math.Ceiling(550 * DeviceDpi / 96.0)));
        ClientSize = new Size(preferredW, Math.Min(ClientSize.Height, maxH));
        hint.MaximumSize = new Size(Math.Max(100, preferredW - layout.Padding.Horizontal - 12), 0);
        power.MaximumSize = profileLabel.MaximumSize = energyState.MaximumSize = hint.MaximumSize;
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
        tray.Text = text.Length > 60 ? "SurfaceBacklightPit · " + text[..40] : text.Length == 0 ? "SurfaceBacklightPit" : text;
    }

    private async Task<bool> DeviceCommand(bool send)
    {
        if (busy || quitting) return false;
        busy = true; test.Enabled = scan.Enabled = diagnose.Enabled = false;
        var selected = experimentalCover;
        if (send) nextPulse = Environment.TickCount64 + 15000;
        try
        {
            var result = await Task.Run(() => selected == null ? SurfaceHid.Pulse(send) : SurfaceHid.ExperimentalPulse(selected, send));
            if (quitting || IsDisposed) return false;
            if (result.Ok)
            {
                if (selected != null)
                    SetStatus(T("Experimentelles Cover · ", "Experimental cover · ") + result.Detail + (send ? " · OK" : ""));
                else SetStatus(send ? T("Type Cover erkannt · Lichtbefehl OK", "Type Cover detected · light command OK")
                               : T("Kompatibles Type Cover erkannt (045E:09C0)", "Compatible Type Cover detected (045E:09C0)"));
            }
            else
            {
                if (selected != null) RevokeExperimental();
                SetStatus(T("Kein Lichtbefehl: ", "No light command: ") + result.Detail +
                          (result.Error == 0 ? "" : $" (Win32 {result.Error})") +
                          (result.Error == 5 ? T(" · ggf. als Administrator testen", " · try running as administrator") : ""));
                nextPulse = Environment.TickCount64 + 30000;
            }
            return result.Ok;
        }
        catch (Exception ex) { if (!quitting) { if (selected != null) RevokeExperimental(); SetStatus(ex.Message); } return false; }
        finally { busy = false; if (!quitting) test.Enabled = scan.Enabled = diagnose.Enabled = true; }
    }

    // Experimental assent and the enabled switch must not restore at startup.
    private void SaveSettings()
    {
        bool wasEnabled = settings.Enabled;
        if (experimentalCover != null) settings.Enabled = false;
        try { settings.Save(); }
        finally { settings.Enabled = wasEnabled; }
    }

    private void RevokeExperimental()
    {
        experimentalCover = null;
        if (testUntil > 0) StopTest();
        if (enabled.Checked) enabled.Checked = false;
    }

    private async Task DiagnoseCover()
    {
        if (busy || quitting) return;
        busy = true;
        test.Enabled = scan.Enabled = diagnose.Enabled = false;
        try
        {
            // Diagnostics do not send reports. Leave verified profiles alone
            // unless the user deliberately switches to experimental testing.
            if (experimentalCover != null) RevokeExperimental();
            string language = settings.Language;
            var diagnosis = await Task.Run(() => SurfaceHid.Diagnose(language));
            if (quitting || IsDisposed) return;
            var copy = MessageBox.Show(this, diagnosis.Report + "\n\n" +
                T("Bericht in die Zwischenablage kopieren?", "Copy the report to clipboard?"),
                T("Cover-Diagnose (nur lesend)", "Cover diagnosis (read-only)"),
                MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2);
            if (copy == DialogResult.Yes)
            {
                try { Clipboard.SetText(diagnosis.Report); }
                catch (Exception ex) { MessageBox.Show(this, ex.Message, "SurfaceBacklightPit"); }
            }
            if (diagnosis.Candidate is not { } candidate) return;
            if (MessageBox.Show(this, candidate.Identity.Label + "\n\n" +
                T("Experimentelles Cover: Die HID-Struktur passt, die Funktion ist aber nicht praktisch bestätigt. Speichere deine Arbeit. Möchtest du genau einen Lichtbefehl testen? Warte möglichst vor dem Bestätigen, bis die Tastaturbeleuchtung ausgegangen ist, und benutze eine externe Maus.",
                  "Experimental cover: The HID descriptor matches, but the hardware is unverified. Save your work. Do you want to send one light command? If possible, wait until the keyboard light is off and use an external mouse."),
                "SurfaceBacklightPit", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            // Do not accidentally enable ongoing control, even if a saved
            // verified-cover profile was enabled when the app started.
            RevokeExperimental();
            if (quitting || locked || sleeping || (displayKnown && displayOff)) return;
            var result = await Task.Run(() => SurfaceHid.ExperimentalPulse(candidate, true));
            if (quitting || IsDisposed) return;
            if (!result.Ok)
            {
                SetStatus(T("Kein Lichtbefehl: ", "No light command: ") + result.Detail + (result.Error == 0 ? "" : $" (Win32 {result.Error})"));
                return;
            }
            if (MessageBox.Show(this,
                T("Ist die Beleuchtung durch den Test angegangen, und arbeitet das Cover normal? Nur mit Ja wird die experimentelle Steuerung für diese Sitzung freigegeben. Danach kannst du sie manuell aktivieren.",
                  "Did the light turn on because of the test, and is the cover working normally? Only Yes allows experimental control for this session. You can then enable control manually."),
                "SurfaceBacklightPit", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                experimentalCover = candidate;
                SetStatus(T("Experimentelles Cover freigegeben · ", "Experimental cover approved · ") + candidate.Identity.Label);
            }
            else SetStatus(T("Experimenteller Test beendet · keine Freigabe", "Experimental test ended · not approved"));
        }
        catch (Exception ex) { if (!quitting) { if (experimentalCover != null) RevokeExperimental(); SetStatus(ex.Message); } }
        finally { busy = false; if (!quitting) test.Enabled = scan.Enabled = diagnose.Enabled = true; }
    }

    private static Icon LoadIcon(string name)
    {
        using var stream = typeof(MainWindow).Assembly.GetManifestResourceStream(name);
        if (stream == null) return (Icon)SystemIcons.Application.Clone();
        using var icon = new Icon(stream);
        return (Icon)icon.Clone();
    }

    private bool IsPaused => locked || sleeping || (settings.PauseDisplay && displayKnown && displayOff);

    private int EffectiveMode => ReadProfile(SystemInformation.PowerStatus).Duration;

    private (int Duration, ProfileKind Kind, int Percent) ReadProfile(PowerStatus state)
    {
        var line = state.PowerLineStatus;
        int percent = -1;
        if (line == PowerLineStatus.Offline)
        {
            var charge = state.BatteryChargeStatus;
            float fraction = state.BatteryLifePercent;
            if (charge != BatteryChargeStatus.Unknown && (charge & BatteryChargeStatus.NoSystemBattery) == 0 &&
                fraction >= 0 && fraction <= 1)
                percent = (int)Math.Round(fraction * 100);
        }
        var kind = ProfileSelection.Select(line == PowerLineStatus.Online, line == PowerLineStatus.Offline,
            percent, settings.LowEnabled, settings.LowThreshold, settings.EnergyEnabled, windowsSaver);
        int mode = kind switch
        {
            ProfileKind.EnergySaver => settings.EnergyDuration,
            ProfileKind.LowBattery => settings.Saver,
            ProfileKind.Ac => settings.Ac,
            _ => settings.Battery
        };
        return (mode, kind, percent);
    }

    private string DurationText(int value) => value == 0 ? T("Windows-Standard", "Windows default") :
        value == -1 ? T("Dauerhaft an", "Always on") : value >= 300 ? $"{value / 60} min" : $"{value} s";

    private int UpdatePowerProfile()
    {
        var state = SystemInformation.PowerStatus;
        var line = state.PowerLineStatus;
        power.Text = line == PowerLineStatus.Unknown ? T("Stromquelle: unbekannt (Akkuprofil)", "Power: unknown (battery profile)") :
            line == PowerLineStatus.Online ? T("Stromquelle: Netzbetrieb", "Power: plugged in") : T("Stromquelle: Akku", "Power: battery");
        var profile = ReadProfile(state);
        if (profile.Percent >= 0) power.Text += $" · {profile.Percent} %";
        var name = profile.Kind switch
        {
            ProfileKind.EnergySaver => T("Windows-Energiesparmodus", "Windows energy saver"),
            ProfileKind.LowBattery => T("Niedriger Akkustand", "Low battery"),
            ProfileKind.Ac => T("Netzbetrieb", "Plugged in"),
            _ => T("Akkubetrieb", "On battery")
        };
        profileLabel.Text = (settings.Enabled ? T("Aktives Profil: ", "Active profile: ") :
            T("Steuerung aus · Profil bei Aktivierung: ", "Control off · profile when enabled: ")) + name + " · " + DurationText(profile.Duration);
        energyState.Text = T("Windows-Energiesparmodus: ", "Windows energy saver: ") +
            (!settings.EnergyEnabled ? T("nicht berücksichtigt", "not used") :
             windowsSaver == true ? T("aktiv", "active") :
             windowsSaver == false ? T("inaktiv", "inactive") : T("Status unbekannt · Akkugrenze bleibt maßgeblich", "status unknown · battery threshold still applies"));
        return profile.Duration;
    }

    private void UpdateSaverSubscription()
    {
        if (!IsHandleCreated) return;
        if (settings.EnergyEnabled && saverNotification == IntPtr.Zero)
        {
            windowsSaver = null;
            saverNotification = RegisterPowerSettingNotification(Handle, ref PowerSavingStatus, 0);
        }
        else if (!settings.EnergyEnabled && saverNotification != IntPtr.Zero)
        {
            UnregisterPowerSettingNotification(saverNotification);
            saverNotification = IntPtr.Zero;
            windowsSaver = null;
        }
    }

    private void UpdateIcon()
    {
        // Indicates the state of software control, NOT a measured LED state.
        bool active = !IsPaused && (testUntil > Environment.TickCount64 || (settings.Enabled && EffectiveMode != 0));
        if (active == iconActive) return;
        iconActive = active;
        Icon = active ? activeIcon : inactiveIcon;
        tray.Icon = Icon;
    }

    private void UpdateTestText() => test.Text = testUntil > 0 ? T("Lichttest beenden", "Stop light test") : T("Lichttest starten", "Start light test");

    private void StopTest()
    {
        testUntil = 0;
        UpdateTestText();
        UpdateIcon();
        SetStatus(experimentalCover != null ? T("Experimentelles Cover freigegeben · ", "Experimental cover approved · ") + experimentalCover.Identity.Label : T("Lichttest beendet · Normalbetrieb", "Light test ended · normal operation"));
    }

    private async Task ToggleTest()
    {
        if (testUntil > 0) { StopTest(); return; }
        if (locked || sleeping || (displayKnown && displayOff)) return;
        testUntil = Environment.TickCount64 + 60000;
        UpdateTestText();
        UpdateIcon();
        if (!await DeviceCommand(true))
        {
            // Keep the failure diagnostic instead of overwriting it.
            testUntil = 0; UpdateTestText(); UpdateIcon();
        }
    }

    private async Task TickAsync()
    {
        int mode = UpdatePowerProfile();
        long now = Environment.TickCount64;
        if (testUntil > 0 && (now >= testUntil || IsPaused || (displayKnown && displayOff))) StopTest();
        UpdateIcon();
        if (mode != previousMode) { previousMode = mode; finalPulse = false; previousIdle = -1; if (testUntil == 0) nextPulse = 0; }
        if (busy || quitting || IsPaused || now < startupReadyAt) return;
        if (testUntil > 0)
        {
            if (now >= nextPulse && !await DeviceCommand(true)) { testUntil = 0; UpdateTestText(); UpdateIcon(); }
            return;
        }
        if (!settings.Enabled || mode == 0) return;
        long idle = settings.IncludeMouse ? IdleMilliseconds() :
            keyboardTracking && lastKeyboardActivity >= 0 ? now - lastKeyboardActivity : -1;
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
            if (now + 500 < nextPulse - 12000) return;
            await DeviceCommand(true);
        }
        else if (regular && now >= nextPulse) await DeviceCommand(true);
    }

    // Keyboard-only mode receives notifications for physical keyboard activity.
    // Read ONLY the RAWINPUTHEADER, never RAWKEYBOARD or any key code.
    private void UpdateKeyboardTracking()
    {
        if (!IsHandleCreated) return;
        bool wanted = settings.Enabled && !settings.IncludeMouse;
        if (wanted == keyboardTracking) return;
        var devices = new[] { new RawDevice { UsagePage = 1, Usage = 6,
            Flags = wanted ? 0x100u : 1u, Target = wanted ? Handle : IntPtr.Zero } };
        if (RegisterRawInputDevices(devices, 1, (uint)Marshal.SizeOf<RawDevice>()))
        {
            keyboardTracking = wanted; lastKeyboardActivity = -1;
        }
        else if (wanted)
        {
            SetStatus(T("Tastaturaktivität nicht verfügbar", "Keyboard activity unavailable") + $" (Win32 {Marshal.GetLastWin32Error()})");
        }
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
        UpdateSaverSubscription();
        UpdateKeyboardTracking();
    }
    protected override void OnHandleDestroyed(EventArgs e)
    {
        if (saverNotification != IntPtr.Zero) { UnregisterPowerSettingNotification(saverNotification); saverNotification = IntPtr.Zero; windowsSaver = null; }
        if (powerNotification != IntPtr.Zero) { UnregisterPowerSettingNotification(powerNotification); powerNotification = IntPtr.Zero; }
        if (keyboardTracking)
        {
            var devices = new[] { new RawDevice { UsagePage = 1, Usage = 6, Flags = 1u, Target = IntPtr.Zero } };
            RegisterRawInputDevices(devices, 1, (uint)Marshal.SizeOf<RawDevice>());
            keyboardTracking = false;
        }
        WTSUnRegisterSessionNotification(Handle);
        base.OnHandleDestroyed(e);
    }
    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x00FF && keyboardTracking && settings.Enabled && !settings.IncludeMouse && !IsPaused)
        {
            uint size = (uint)Marshal.SizeOf<RawHeader>();
            uint result = GetRawInputData(m.LParam, 0x10000005, out RawHeader header, ref size, size);
            if (result != uint.MaxValue && header.Type == 1) lastKeyboardActivity = Environment.TickCount64;
        }
        if (m.Msg == 0x02B1)
        {
            if (m.WParam.ToInt32() == 7) { locked = true; lastKeyboardActivity = -1; }
            if (m.WParam.ToInt32() == 8) { locked = false; nextPulse = 0; }
        }
        if (m.Msg == 0x218)
        {
            int code = m.WParam.ToInt32();
            if (code == 4) sleeping = true;
            if (code is 7 or 18) { sleeping = false; nextPulse = 0; }
            if (code == 0x8013 && m.LParam != IntPtr.Zero && settings.EnergyEnabled &&
                Marshal.PtrToStructure<Guid>(m.LParam) == PowerSavingStatus && Marshal.ReadInt32(m.LParam, 16) == 4)
            {
                int value = Marshal.ReadInt32(m.LParam, 20);
                windowsSaver = ProfileSelection.DecodeSaverStatus(value, ModernSaver);
                // The next UI timer tick applies the profile; no hardware call from WndProc.
            }
            if (code == 0x8013 && m.LParam != IntPtr.Zero && Marshal.PtrToStructure<Guid>(m.LParam) == ConsoleDisplayState && Marshal.ReadInt32(m.LParam, 16) >= 4)
            {
                displayOff = Marshal.ReadInt32(m.LParam, 20) == 0;
                displayKnown = true;
                if (!displayOff) nextPulse = 0;
            }
        }
        base.WndProc(ref m);
    }
    [StructLayout(LayoutKind.Sequential)] private struct RawDevice { public ushort UsagePage, Usage; public uint Flags; public IntPtr Target; }
    [StructLayout(LayoutKind.Sequential)] private struct RawHeader { public uint Type, Size; public IntPtr Device, WParam; }
    [DllImport("user32.dll", SetLastError=true)] private static extern bool RegisterRawInputDevices([In] RawDevice[] devices, uint count, uint size);
    [DllImport("user32.dll", SetLastError=true)] private static extern uint GetRawInputData(IntPtr input, uint command, out RawHeader header, ref uint size, uint headerSize);
    [StructLayout(LayoutKind.Sequential)] private struct LastInput { public uint Size, Time; }
    [DllImport("user32.dll")] private static extern bool GetLastInputInfo(ref LastInput info);
    [DllImport("user32.dll")] private static extern IntPtr RegisterPowerSettingNotification(IntPtr window, ref Guid guid, uint flags);
    [DllImport("user32.dll")] private static extern bool UnregisterPowerSettingNotification(IntPtr handle);
    [DllImport("wtsapi32.dll")] private static extern bool WTSRegisterSessionNotification(IntPtr window, uint flags);
    [DllImport("wtsapi32.dll")] private static extern bool WTSUnRegisterSessionNotification(IntPtr window);
}
