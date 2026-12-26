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
    public bool EnergyEnabled { get; set; }
    public int EnergyDuration { get; set; } = 0;
    public bool LowEnabled { get; set; } = true;
    public int LowThreshold { get; set; } = 30;
    public bool PauseDisplay { get; set; } = true;
    public bool IncludeMouse { get; set; } = true;
    public string Theme { get; set; } = "system";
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
            s.EnergyDuration = Valid(s.EnergyDuration) ? s.EnergyDuration : 0;
            if (s.LowThreshold < 5 || s.LowThreshold > 95 || s.LowThreshold % 5 != 0) s.LowThreshold = 30;
            s.Language = Localization.Normalize(s.Language);
            s.Theme = s.Theme is "system" or "light" or "dark" ? s.Theme : "system";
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
    public static bool AutoStart
    {
        get
        {
            if (!File.Exists(Shortcut)) return false;
            object? shell = null, link = null;
            try
            {
                var type = Type.GetTypeFromProgID("WScript.Shell");
                if (type == null) return false;
                shell = Activator.CreateInstance(type);
                link = ((dynamic)shell!).CreateShortcut(Shortcut);
                string target = ((dynamic)link).TargetPath;
                return string.Equals(target, Application.ExecutablePath, StringComparison.OrdinalIgnoreCase);
            }
            catch { return false; }
            finally
            {
                if (link != null) Marshal.FinalReleaseComObject(link);
                if (shell != null) Marshal.FinalReleaseComObject(shell);
            }
        }
    }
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
