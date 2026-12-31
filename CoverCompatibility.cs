using System.Text.RegularExpressions;

namespace SurfaceBacklightPit;

internal static class CoverCompatibility
{
    // Hardware identities, not proof of working backlight control.
    internal static readonly string[] ExperimentalIds = ["07DC", "07DD", "07E2", "07E3", "07E4", "07E8", "09C2"];
    internal record Identity(string Pid, string Collection)
    {
        internal string Label => $"045E:{Pid} / {Collection}";
        internal bool Experimental => ExperimentalIds.Contains(Pid, StringComparer.Ordinal);
    }

    private static readonly Regex DevicePath = new(
        @"^\\\\\?\\hid#vid_045e&pid_([0-9a-f]{4})(?:&mi_[0-9a-f]{2})?(?:&col([0-9a-f]{2}))?#",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    internal static Identity? Identify(string path)
    {
        var match = DevicePath.Match(path);
        if (!match.Success) return null;
        string pid = match.Groups[1].Value.ToUpperInvariant();
        if (pid != "09C0" && !ExperimentalIds.Contains(pid, StringComparer.Ordinal)) return null;
        return new(pid, match.Groups[2].Success ? "COL" + match.Groups[2].Value.ToUpperInvariant() : "no COL");
    }

    internal static byte[] ExpectedReport()
    {
        var report = new byte[61];
        report[0] = 0x24; report[1] = 0xFF; report[2] = 0x00; report[3] = 0xFF; report[4] = 0x01;
        return report;
    }
    internal static bool MatchesReport(byte[] report) => report.SequenceEqual(ExpectedReport());
}
