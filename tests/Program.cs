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
