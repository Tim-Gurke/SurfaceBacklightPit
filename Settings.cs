using System.Text.Json;
using System.Runtime.InteropServices;

namespace SurfaceBacklightPit;
internal sealed class Settings
{
    public Settings() { }
    public bool Enabled { get; set; }
    public int Ac { get; set; } = 60;
    public int Battery { get; set; } = 30;
    public int Saver { get; set; } = 0;
    public bool LowEnabled { get; set; } = true;
    public int LowThreshold { get; set; } = 30;
    public bool PauseDisplay { get; set; } = true;
    public bool IncludeMouse { get; set; } = true;
    public string Language { get; set; } = Localization.Normalize(System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
    private static string DirectoryPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SurfaceBacklightPit");
    private static string FilePath => Path.Combine(DirectoryPath, "settings.json");
    public static Settings Load()
    {
        try
        {
            var s = JsonSerializer.Deserialize<Settings>(File.ReadAllText(FilePath)) ?? new();
            s.Ac = Valid(s.Ac) ? s.Ac : 0;
            s.Battery = Valid(s.Battery) ? s.Battery : 0;
            s.Saver = Valid(s.Saver) ? s.Saver : 0;
            if (s.LowThreshold < 5 || s.LowThreshold > 95 || s.LowThreshold % 5 != 0) s.LowThreshold = 30;
            s.Language = Localization.Normalize(s.Language);
            return s;
        }
        catch { return new(); }
    }
    private static bool Valid(int v) => v is -1 or 0 or 300 or 600 || (v >= 30 && v <= 120 && v % 10 == 0);
    public void Save()
    {
        Directory.CreateDirectory(DirectoryPath);
        File.WriteAllText(FilePath + ".tmp", JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(FilePath + ".tmp", FilePath, true);
    }
    private static string Shortcut => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup), "SurfaceBacklightPit.lnk");
    public static bool AutoStart => File.Exists(Shortcut);
    public static void SetAutoStart(bool on)
    {
        if (!on) { File.Delete(Shortcut); return; }
        var type = Type.GetTypeFromProgID("WScript.Shell") ?? throw new InvalidOperationException("WScript.Shell unavailable");
        dynamic shell = Activator.CreateInstance(type)!;
        dynamic link = shell.CreateShortcut(Shortcut);
        try
        {
            link.TargetPath = Application.ExecutablePath;
            link.Arguments = "--tray";
            link.WorkingDirectory = Path.GetDirectoryName(Application.ExecutablePath);
            link.Description = "SurfaceBacklightPit";
            link.Save();
        }
        finally
        {
            Marshal.FinalReleaseComObject(link);
            Marshal.FinalReleaseComObject(shell);
        }
    }
}
