using SurfaceBacklightPit;
static void Check(ProfileKind expected, bool ac, bool battery, int percent,
    bool low = true, int threshold = 60, bool energy = true, bool? saver = false)
{
    var actual = ProfileSelection.Select(ac, battery, percent, low, threshold, energy, saver);
    if (actual != expected) throw new Exception($"Expected {expected}, got {actual}");
}
Check(ProfileKind.Ac, true, false, 25);
Check(ProfileKind.Battery, false, true, 80);
Check(ProfileKind.Battery, false, true, 60);
Check(ProfileKind.LowBattery, false, true, 45);
Check(ProfileKind.EnergySaver, false, true, 25, saver: true);
Check(ProfileKind.EnergySaver, true, false, 100, saver: true);
Check(ProfileKind.LowBattery, false, true, 25, energy: false, saver: true);
Check(ProfileKind.LowBattery, false, true, 45, saver: null);
Check(ProfileKind.Battery, false, true, -1, saver: null);
Check(ProfileKind.Battery, false, true, 25, low: false);
Check(ProfileKind.Battery, false, false, 25);
Console.WriteLine("11 profile checks passed.");
