using SurfaceBacklightPit;
static void Check(ProfileKind expected, bool ac, bool battery, int percent,
    bool low = true, int threshold = 60, bool energy = true, bool? saver = false)
{
    var actual = ProfileSelection.Select(ac, battery, percent, low, threshold, energy, saver);
    if (actual != expected) throw new Exception($"Expected {expected}, got {actual}");
}
Check(ProfileKind.Ac, true, false, 25);
Check(ProfileKind.Battery, false, true, 80);
Check(ProfileKind.LowBattery, false, true, 60);
Check(ProfileKind.LowBattery, false, true, 45);
Check(ProfileKind.EnergySaver, false, true, 25, saver: true);
Check(ProfileKind.EnergySaver, true, false, 100, saver: true);
Check(ProfileKind.LowBattery, false, true, 25, energy: false, saver: true);
Check(ProfileKind.LowBattery, false, true, 45, saver: null);
Check(ProfileKind.Battery, false, true, -1, saver: null);
Check(ProfileKind.Battery, false, true, 25, low: false);
Check(ProfileKind.Battery, false, false, 25);
static void CheckSaver(int value, bool modern, bool? expected)
{
    var actual = ProfileSelection.DecodeSaverStatus(value, modern);
    if (actual != expected) throw new Exception($"Saver value {value}, modern={modern}: expected {expected}, got {actual}");
}
CheckSaver(0, false, false);
CheckSaver(1, false, true);
CheckSaver(2, false, null);
CheckSaver(0, true, false);
CheckSaver(1, true, true);
CheckSaver(2, true, true);
CheckSaver(3, true, null);
CheckSaver(-1, false, null);
Check(ProfileKind.EnergySaver, false, true, 47, low: false, saver: ProfileSelection.DecodeSaverStatus(2, true));
Check(ProfileKind.Battery, false, true, 47, low: false, saver: ProfileSelection.DecodeSaverStatus(0, true));
Check(ProfileKind.Battery, false, true, 41, threshold: 40);
Check(ProfileKind.LowBattery, false, true, 40, threshold: 40);
Check(ProfileKind.LowBattery, false, true, 39, threshold: 40);
Check(ProfileKind.Ac, true, false, 39, threshold: 40);
Console.WriteLine("25 profile, threshold and energy-saver checks passed.");


static void Assert(bool condition, string label)
{
    if (!condition) throw new Exception("Cover check failed: " + label);
}
var verified = CoverCompatibility.Identify(@"\\?\hid#vid_045e&pid_09c0&col0a#private-instance");
Assert(verified is { Experimental: false, Collection: "COL0A" }, "verified cover");
foreach (string pid in CoverCompatibility.ExperimentalIds)
{
    var identity = CoverCompatibility.Identify($@"\\?\HID#VID_045E&PID_{pid}&MI_00&COL0B#instance");
    Assert(identity is { Experimental: true, Collection: "COL0B" } && identity.Pid == pid, pid);
}
Assert(CoverCompatibility.Identify(@"\\?\hid#vid_045e&pid_005d&col01#instance") == null, "new generation");
Assert(CoverCompatibility.Identify(@"\\?\hid#vid_1234&pid_07e8&col0a#instance") == null, "other vendor");
Assert(CoverCompatibility.Identify(@"prefix\\?\hid#vid_045e&pid_07e8&col0a#instance") == null, "bad prefix");
Assert(CoverCompatibility.Identify(@"\\?\hid#vid_045e&pid_07e80&col0a#instance") == null, "bad PID");
var expected = CoverCompatibility.ExpectedReport();
Assert(expected.Length == 61 && expected.Take(5).SequenceEqual(new byte[] { 0x24, 0xFF, 0, 0xFF, 1 }) && expected.Skip(5).All(b => b == 0), "expected bytes");
Assert(CoverCompatibility.MatchesReport(expected), "matching payload");
expected[5] = 1;
Assert(!CoverCompatibility.MatchesReport(expected), "wrong padding");
Assert(!CoverCompatibility.MatchesReport(new byte[60]), "wrong length");
Console.WriteLine("16 cover identification and report checks passed (no hardware I/O).");

var reportLanguages = new[] { "de", "en", "fr", "es", "hi" };
foreach (var lang in reportLanguages)
{
    foreach (string key in ReportLocalization.Keys)
    {
        // Every format string must be well-formed and accept its numeric arguments.
        string rendered = ReportLocalization.Format(lang, key, 0xFF05, 0x0050, 61, 10);
        Assert(!string.IsNullOrWhiteSpace(rendered) && !rendered.Contains("{0"), $"report {lang}: {key}");
    }
    string hid = ReportLocalization.Format(lang, "HID {0:X4}:{1:X4}, feature bytes={2}, values={3}", 0xFF05, 0x0050, 61, 10);
    Assert(hid.Contains("FF05:0050") && hid.Contains("61") && hid.Contains("10"), "HID values " + lang);
    string error = ReportLocalization.Format(lang, "report encoding mismatch (0x{0:X8})", 0x110000);
    Assert(error.Contains("0x00110000"), "error code " + lang);
}
Assert(ReportLocalization.Format("de", "Type Cover diagnosis (read-only)") == "Type-Cover-Diagnose (nur lesend)", "German report title");
Assert(ReportLocalization.Format("de", "descriptor accepted") == "HID-Deskriptor akzeptiert", "German success");
Assert(ReportLocalization.Format("fr", "No experimental collection approved.") == "Aucune collection expérimentale autorisée.", "French status");
Assert(ReportLocalization.Format("es", "No experimental collection approved.") == "Ninguna colección experimental autorizada.", "Spanish status");
Assert(ReportLocalization.Format("hi", "No experimental collection approved.") == "कोई प्रायोगिक कलेक्शन स्वीकृत नहीं है।", "Hindi status");
Assert(ReportLocalization.Format("en", "descriptor accepted") == "descriptor accepted", "English unchanged");
Assert(ReportLocalization.Format("unknown", "descriptor accepted") == "descriptor accepted", "unknown language fallback");
Assert(ReportLocalization.LegacyDetail("de", "HID: FF05:0050, bytes=61, values=10, range=True") == "HID: FF05:0050, Bytes=61, Werte=10, Bereich=True", "legacy labels retain values");
Console.WriteLine($"{ReportLocalization.Keys.Count * reportLanguages.Length + 18} report localization checks passed (5 languages).");
