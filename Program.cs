namespace SurfaceLightPit;
internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        using var mutex = new Mutex(true, "Local\\SurfaceLightPit.SingleInstance", out bool first);
        if (!first) { MessageBox.Show("SurfaceLightPit is already running / läuft bereits."); return; }
        using var window = new MainWindow(args.Contains("--tray"));
        Application.Run(window);
        GC.KeepAlive(mutex);
    }
}
