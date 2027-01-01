using System.Text.Json;

namespace WorkLocationReminder;

internal sealed class AppSettings
{
  public string ReminderFolder { get; set; } = string.Empty;
  public string FormUrl { get; set; } = string.Empty;
}

internal static class SettingsStore
{
  internal static readonly string LogPath = Path.Combine(AppContext.BaseDirectory, "errors.txt");
  private static readonly string SettingsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WorkLocationReminder", "settings.json");

  public static AppSettings Load()
  {
    try
    {
      if (File.Exists(SettingsPath))
      {
        return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(SettingsPath)) ?? new AppSettings();
      }
    }
    catch (JsonException ex)
    {
      ErrorReporter.Report(ex);
    }
    catch (IOException ex) 
    {
      ErrorReporter.Report(ex);
    }

    return new AppSettings();
  }

  public static void Save(AppSettings settings)
  {
    Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
    File.WriteAllText(SettingsPath, JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true }));
  }
}