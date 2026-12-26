namespace SurfaceBacklightPit;
internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        using var mutex = new Mutex(true, "Local\\SurfaceLightPit.SingleInstance", out bool first);
        if (!first) { MessageBox.Show(Localization.T(Settings.Load().Language, "SurfaceBacklightPit läuft bereits.", "SurfaceBacklightPit is already running.")); return; }
        // WinForms requires setting the color mode before creating windows.
        // On unsupported Windows or high contrast, retain native accessible colors.
        if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000) && !SystemInformation.HighContrast)
        {
#pragma warning disable WFO5001 // WinForms .NET 10 color-mode API
            var mode = Settings.Load().Theme switch
            {
                "light" => SystemColorMode.Classic,
                "dark" => SystemColorMode.Dark,
                _ => SystemColorMode.System
            };
            Application.SetColorMode(mode);
#pragma warning restore WFO5001
        }
        using var window = new MainWindow(args.Contains("--tray"));
        Application.Run(window);
        GC.KeepAlive(mutex);
    }
}
