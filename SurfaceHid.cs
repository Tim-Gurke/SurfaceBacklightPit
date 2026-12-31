using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace SurfaceBacklightPit;

internal static class SurfaceHid
{
    private const int HidSuccess = 0x110000;
    private static readonly Guid HidGuid = new("4d1e55b2-f16f-11cf-88cb-001111000030");
    internal record Result(bool Ok, string Detail, int Error = 0);

    // Only the VID/PID and report layout verified on the Surface Pro (2017).
    // No registry writes, firmware updates, or arbitrary HID commands.
    internal static Result Pulse(bool send)
    {
        Guid guid = HidGuid;
        IntPtr set = SetupDiGetClassDevs(ref guid, IntPtr.Zero, IntPtr.Zero, 0x12);
        if (set == new IntPtr(-1)) return new(false, "SetupAPI", Marshal.GetLastWin32Error());
        try
        {
            Result failure = new(false, "045E:09C0 not found");
            for (uint index = 0; ; index++)
            {
                var data = new InterfaceData { Size = Marshal.SizeOf<InterfaceData>() };
                if (!SetupDiEnumDeviceInterfaces(set, IntPtr.Zero, ref guid, index, ref data)) break;
                SetupDiGetDeviceInterfaceDetail(set, ref data, IntPtr.Zero, 0, out uint size, IntPtr.Zero);
                if (size < 8 || size > 65536) continue;
                IntPtr detail = Marshal.AllocHGlobal((int)size);
                string? path = null;
                try
                {
                    Marshal.WriteInt32(detail, IntPtr.Size == 8 ? 8 : 6);
                    if (SetupDiGetDeviceInterfaceDetail(set, ref data, detail, size, out _, IntPtr.Zero))
                        path = Marshal.PtrToStringUni(IntPtr.Add(detail, 4));
                }
                finally { Marshal.FreeHGlobal(detail); }
                if (path == null || !path.Contains("vid_045e&pid_09c0&col0a#", StringComparison.OrdinalIgnoreCase)) continue;
                using var handle = CreateFile(path, send ? 0xC0000000u : 0u, 3, IntPtr.Zero, 3, 0, IntPtr.Zero);
                if (handle.IsInvalid) { failure = new(false, "CreateFile", Marshal.GetLastWin32Error()); continue; }
                if (!Compatible(handle, out string diagnostic)) { failure = new(false, diagnostic); continue; }
                if (!send) return new(true, "045E:09C0 / FF05:0050");
                byte[] report = new byte[61];
                report[0] = 0x24;
                report[1] = 0xFF;
                report[2] = 0x00;
                report[3] = 0xFF;
                report[4] = 0x01;
                if (HidD_SetFeature(handle, report, report.Length)) return new(true, "045E:09C0 / 24");
                failure = new(false, "HidD_SetFeature", Marshal.GetLastWin32Error());
            }
            return failure;
        }
        finally { SetupDiDestroyDeviceInfoList(set); }
    }

    private static bool Compatible(SafeFileHandle h, out string diagnostic)
    {
        diagnostic = "HidD_GetPreparsedData";
        if (!HidD_GetPreparsedData(h, out IntPtr p)) return false;
        IntPtr caps = Marshal.AllocHGlobal(64);
        try
        {
            int capStatus = HidP_GetCaps(p, caps);
            if (capStatus != HidSuccess) { diagnostic = $"HidP_GetCaps 0x{capStatus:X8}"; return false; }
            ushort length = (ushort)Marshal.ReadInt16(caps, 8);
            ushort count = (ushort)Marshal.ReadInt16(caps, 60);
            diagnostic = $"HID: {(ushort)Marshal.ReadInt16(caps, 2):X4}:{(ushort)Marshal.ReadInt16(caps, 0):X4}, bytes={length}, values={count}";
            if (length != 61 || count == 0 || count > 256) return false;

            // Match the exact feature fields observed in the successful read-only
            // PowerShell probe, not the descriptor's optional range representation.
            IntPtr values = Marshal.AllocHGlobal(count * 72);
            try
            {
                int valueStatus = HidP_GetValueCaps(2, values, ref count, p);
                if (valueStatus != HidSuccess) { diagnostic += $" / GetValueCaps 0x{valueStatus:X8}"; return false; }
                for (int i = 0; i < count; i++)
                {
                    IntPtr v = IntPtr.Add(values, i * 72);
                    ushort page = (ushort)Marshal.ReadInt16(v, 0);
                    byte id = Marshal.ReadByte(v, 2);
                    if (page != 0xFF05 || id != 0x24) continue;
                    ushort usage = (ushort)Marshal.ReadInt16(v, 56);
                    ushort bits = (ushort)Marshal.ReadInt16(v, 18);
                    ushort reportCount = (ushort)Marshal.ReadInt16(v, 20);
                    bool isRange = Marshal.ReadByte(v, 12) != 0;
                    diagnostic += $" / 24:{usage:X4}, {bits}x{reportCount}, range={isRange}";
                    // Range.UsageMin and NotRange.Usage occupy the same field.
                    // Even when the descriptor encodes it as a range, require
                    // the observed usage, size and single value.
                    if (usage == 0x86 && bits == 32 && reportCount == 1) return true;
                }
                return false;
            }
            finally { Marshal.FreeHGlobal(values); }
        }
        finally { Marshal.FreeHGlobal(caps); HidD_FreePreparsedData(p); }
    }

    // The verified 09C0 Pulse path above remains unchanged. This path is separate,
    // is never called at startup, and never opens a write handle during diagnosis.
    internal record Candidate(string Path, CoverCompatibility.Identity Identity);
    internal record Diagnosis(string Report, Candidate? Candidate);

    internal static Diagnosis Diagnose(string language = "en")
    {
        string R(string text, params object[] args) => ReportLocalization.Format(language, text, args);
        var lines = new List<string> { "SurfaceBacklightPit 1.2.1 — " + R("Type Cover diagnosis (read-only)") };
        var matches = new List<Candidate>();
        bool finished = EnumerateKnown((path, identity) =>
        {
            string label = $"045E:{identity.Pid} / {(identity.Collection == "no COL" ? R("no COL") : identity.Collection)}";
            using var handle = CreateFile(path, 0, 3, IntPtr.Zero, 3, 0, IntPtr.Zero);
            if (handle.IsInvalid)
            {
                int error = Marshal.GetLastWin32Error();
                lines.Add($"{label}: {R("open failed ({0})", error)}");
                return;
            }
            if (!identity.Experimental)
            {
                if (identity.Collection == "COL0A")
                {
                    bool ok = Compatible(handle, out string knownDetail);
                    lines.Add($"{label}: {R("verified model")} / {(ok ? R("descriptor accepted") : ReportLocalization.LegacyDetail(language, knownDetail))}");
                }
                else lines.Add($"{label}: {R("verified ID, other collection (not used)")}");
                return;
            }
            bool valid = ExactLayout(handle, out string detail, language);
            lines.Add($"{label}: {detail}");
            if (valid) matches.Add(new(path, identity));
        }, out string failure, language);
        if (!finished) lines.Add(failure);
        if (lines.Count == 1) lines.Add(R("No known classic Type Cover HID collection found."));
        // Refuse ambiguous candidates or incomplete enumeration. A known ID is not a hardware test.
        Candidate? candidate = finished && matches.Count == 1 ? matches[0] : null;
        if (matches.Count > 1) lines.Add(R("Multiple matching experimental collections; no write allowed."));
        lines.Add(R(candidate != null ? "One experimental descriptor match; not hardware-verified." : "No experimental collection approved."));
        lines.Add(R("No feature reports were sent. No serial numbers or device paths included."));
        return new(string.Join(Environment.NewLine, lines), candidate);
    }

    private static bool EnumerateKnown(Action<string, CoverCompatibility.Identity> visit, out string failure, string language)
    {
        string R(string text, params object[] args) => ReportLocalization.Format(language, text, args);
        failure = "";
        Guid guid = HidGuid;
        IntPtr set = SetupDiGetClassDevs(ref guid, IntPtr.Zero, IntPtr.Zero, 0x12);
        if (set == new IntPtr(-1)) { failure = "SetupAPI: " + Marshal.GetLastWin32Error(); return false; }
        try
        {
            for (uint index = 0; ; index++)
            {
                var data = new InterfaceData { Size = Marshal.SizeOf<InterfaceData>() };
                if (!SetupDiEnumDeviceInterfaces(set, IntPtr.Zero, ref guid, index, ref data))
                {
                    int error = Marshal.GetLastWin32Error();
                    if (error == 259) return true; // ERROR_NO_MORE_ITEMS
                    failure = R("Enumeration failed: {0}", error);
                    return false;
                }
                SetupDiGetDeviceInterfaceDetail(set, ref data, IntPtr.Zero, 0, out uint size, IntPtr.Zero);
                if (size < 8 || size > 65536) { failure = R("Invalid interface size"); return false; }
                IntPtr detail = Marshal.AllocHGlobal((int)size);
                try
                {
                    Marshal.WriteInt32(detail, IntPtr.Size == 8 ? 8 : 6);
                    if (!SetupDiGetDeviceInterfaceDetail(set, ref data, detail, size, out _, IntPtr.Zero))
                    {
                        int error = Marshal.GetLastWin32Error();
                        failure = R("Interface detail failed: {0}", error);
                        return false;
                    }
                    string? path = Marshal.PtrToStringUni(IntPtr.Add(detail, 4));
                    if (path != null && CoverCompatibility.Identify(path) is { } identity)
                        visit(path, identity);
                }
                finally { Marshal.FreeHGlobal(detail); }
            }
        }
        finally { SetupDiDestroyDeviceInfoList(set); }
    }

    // Require the entire known top-level identity, one matching 32-bit value,
    // AND ask Windows to construct the report in memory and compare every byte.
    // Descriptor agreement reduces risk, but cannot prove firmware semantics.
    private static bool ExactLayout(SafeFileHandle h, out string detail, string language = "en")
    {
        string R(string text, params object[] args) => ReportLocalization.Format(language, text, args);
        detail = R("HidD_GetPreparsedData failed");
        if (!HidD_GetPreparsedData(h, out IntPtr p)) return false;
        IntPtr caps = Marshal.AllocHGlobal(64);
        try
        {
            int status = HidP_GetCaps(p, caps);
            if (status != HidSuccess) { detail = $"HidP_GetCaps 0x{status:X8}"; return false; }
            ushort page = (ushort)Marshal.ReadInt16(caps, 2), usage = (ushort)Marshal.ReadInt16(caps, 0);
            ushort length = (ushort)Marshal.ReadInt16(caps, 8), count = (ushort)Marshal.ReadInt16(caps, 60);
            detail = R("HID {0:X4}:{1:X4}, feature bytes={2}, values={3}", page, usage, length, count);
            if (page != 0xFF05 || usage != 0x0050 || length != 61 || count == 0 || count > 256)
            { detail += " — " + R("descriptor mismatch"); return false; }
            IntPtr values = Marshal.AllocHGlobal(count * 72);
            try
            {
                status = HidP_GetValueCaps(2, values, ref count, p);
                if (status != HidSuccess || count > 256) { detail += " — " + R("value caps 0x{0:X8}", status); return false; }
                int matches = 0, reportFields = 0;
                ushort link = 0;
                for (int i = 0; i < count; i++)
                {
                    IntPtr v = IntPtr.Add(values, i * 72);
                    if (Marshal.ReadByte(v, 2) != 0x24) continue;
                    reportFields++;
                    ushort valuePage = (ushort)Marshal.ReadInt16(v, 0);
                    ushort valueUsage = (ushort)Marshal.ReadInt16(v, 56);
                    ushort bits = (ushort)Marshal.ReadInt16(v, 18);
                    ushort reportCount = (ushort)Marshal.ReadInt16(v, 20);
                    bool isRange = Marshal.ReadByte(v, 12) != 0;
                    if (valuePage != 0xFF05 || valueUsage != 0x86 || bits != 32 || reportCount != 1 ||
                        (isRange && (ushort)Marshal.ReadInt16(v, 58) != 0x86)) continue;
                    matches++;
                    link = (ushort)Marshal.ReadInt16(v, 6);
                }
                if (matches != 1 || reportFields != 1)
                { detail += " — " + R("report 24 fields={0}, matches={1}", reportFields, matches); return false; }
                // Refuse a report with buttons as well. If the device has feature
                // buttons on any report, conservatively decline until reviewed.
                if (Marshal.ReadInt16(caps, 58) != 0)
                { detail += " — " + R("feature buttons present"); return false; }
                byte[] report = new byte[length];
                status = HidP_InitializeReportForID(2, 0x24, p, report, length);
                if (status != HidSuccess)
                { detail += " — " + R("report init 0x{0:X8}", status); return false; }
                status = HidP_SetUsageValue(2, 0xFF05, link, 0x0086, 0x01FF00FF, p, report, length);
                if (status != HidSuccess || !CoverCompatibility.MatchesReport(report))
                { detail += " — " + R("report encoding mismatch (0x{0:X8})", status); return false; }
                detail += " — " + R("exact report match (not hardware-tested)");
                return true;
            }
            finally { Marshal.FreeHGlobal(values); }
        }
        finally { Marshal.FreeHGlobal(caps); HidD_FreePreparsedData(p); }
    }

    // Only the session-approved collection may be used. Re-enumerate and
    // validate again before every write; never fall back to another device.
    internal static Result ExperimentalPulse(Candidate approved, bool send)
    {
        var fresh = Diagnose().Candidate;
        if (fresh == null || !string.Equals(fresh.Path, approved.Path, StringComparison.OrdinalIgnoreCase))
            return new(false, "Experimental cover disconnected, ambiguous or descriptor changed");
        using var handle = CreateFile(approved.Path, send ? 0xC0000000u : 0u, 3, IntPtr.Zero, 3, 0, IntPtr.Zero);
        if (handle.IsInvalid) return new(false, "Experimental CreateFile", Marshal.GetLastWin32Error());
        if (!ExactLayout(handle, out string detail)) return new(false, detail);
        if (!send) return new(true, approved.Identity.Label + " / experimental");
        byte[] report = CoverCompatibility.ExpectedReport();
        return HidD_SetFeature(handle, report, report.Length)
            ? new(true, approved.Identity.Label + " / experimental")
            : new(false, "Experimental HidD_SetFeature", Marshal.GetLastWin32Error());
    }

    [DllImport("hid.dll")] private static extern int HidP_InitializeReportForID(int type, byte reportId, IntPtr p, [Out] byte[] report, uint length);
    [DllImport("hid.dll")] private static extern int HidP_SetUsageValue(int type, ushort page, ushort link, ushort usage, uint value, IntPtr p, [In, Out] byte[] report, uint length);

    [StructLayout(LayoutKind.Sequential)]
    private struct InterfaceData { public int Size; public Guid Guid; public int Flags; public IntPtr Reserved; }
    [DllImport("setupapi.dll", EntryPoint="SetupDiGetClassDevsW", SetLastError=true)]
    private static extern IntPtr SetupDiGetClassDevs(ref Guid guid, IntPtr enumerator, IntPtr parent, uint flags);
    [DllImport("setupapi.dll", SetLastError=true)]
    private static extern bool SetupDiEnumDeviceInterfaces(IntPtr set, IntPtr dev, ref Guid guid, uint index, ref InterfaceData data);
    [DllImport("setupapi.dll", EntryPoint="SetupDiGetDeviceInterfaceDetailW", SetLastError=true)]
    private static extern bool SetupDiGetDeviceInterfaceDetail(IntPtr set, ref InterfaceData data, IntPtr detail, uint size, out uint needed, IntPtr device);
    [DllImport("setupapi.dll")] private static extern bool SetupDiDestroyDeviceInfoList(IntPtr set);
    [DllImport("kernel32.dll", EntryPoint="CreateFileW", CharSet=CharSet.Unicode, SetLastError=true)]
    private static extern SafeFileHandle CreateFile(string path, uint access, uint share, IntPtr security, uint creation, uint flags, IntPtr template);
    [DllImport("hid.dll")] [return: MarshalAs(UnmanagedType.U1)]
    private static extern bool HidD_GetPreparsedData(SafeFileHandle h, out IntPtr p);
    [DllImport("hid.dll")] [return: MarshalAs(UnmanagedType.U1)]
    private static extern bool HidD_FreePreparsedData(IntPtr p);
    [DllImport("hid.dll")] private static extern int HidP_GetCaps(IntPtr p, IntPtr caps);
    [DllImport("hid.dll")] private static extern int HidP_GetValueCaps(int type, IntPtr values, ref ushort count, IntPtr p);
    [DllImport("hid.dll", SetLastError=true)] [return: MarshalAs(UnmanagedType.U1)]
    private static extern bool HidD_SetFeature(SafeFileHandle h, [In] byte[] b, int n);
}
