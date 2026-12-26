namespace SurfaceBacklightPit;

internal enum ProfileKind { Ac, Battery, LowBattery, EnergySaver }
internal static class ProfileSelection
{
    internal static ProfileKind Select(bool ac, bool onBattery, int percent, bool lowEnabled,
        int threshold, bool energyEnabled, bool? windowsSaver)
    {
        if (energyEnabled && windowsSaver == true) return ProfileKind.EnergySaver;
        if (ac) return ProfileKind.Ac;
        if (onBattery && lowEnabled && percent >= 0 && percent < threshold) return ProfileKind.LowBattery;
        return ProfileKind.Battery;
    }
}
