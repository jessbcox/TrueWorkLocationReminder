using System.Globalization;
using System.Text;

namespace WorkLocationReminder
{
  internal static class ReminderCheck
  {
    public static DateTimeOffset? CheckForReminder(AppSettings? settings = null, bool useTimer = false)
    {
      List<TimeSpan> retryDelays = [TimeSpan.FromSeconds(0)];
      DateTimeOffset now = DateTimeOffset.UtcNow;
      DateTimeOffset cutoff = now.AddHours(-24);
      DateTimeOffset? newestReminder = null;

      if (settings == null)
      {
        settings = SettingsStore.Load();
      }

      if (useTimer)
      {
        SyncOneDrive(settings);

        retryDelays.AddRange(
        [
          TimeSpan.FromSeconds(15),
          TimeSpan.FromSeconds(30),
          TimeSpan.FromSeconds(60)
        ]);
      }

      foreach (var delay in retryDelays)
      {
        Thread.Sleep(delay);

        foreach (var file in Directory.EnumerateFiles(settings.ReminderFolder, "reminder-*.txt"))
        {
          try
          {
            var contents = File.ReadAllText(file, Encoding.UTF8).Trim();
            if (DateTimeOffset.TryParse(contents, CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var received)
                && received >= cutoff && received <= now
                && (newestReminder is null || received > newestReminder.Value))
            {
              newestReminder = received;
            }
          }
          catch (IOException ex)
          {
            ErrorReporter.Report(ex);
          }
          catch (UnauthorizedAccessException ex)
          {
            ErrorReporter.Report(ex);
          }
        }

        if (newestReminder is not null)
        {
          break;
        }
      }

      if (newestReminder is not null)
      {
        ReminderForm reminder = new ReminderForm(newestReminder.Value, settings, useTimer);
        
        if (useTimer)
        {
          Application.Run(reminder);
        }
        else
        {
          reminder.Show();
        }
      }

      return newestReminder;
    }

    public static bool SyncOneDrive(AppSettings settings)
    {
      string file = Path.Combine(settings.ReminderFolder, "ForceSync.txt");

      try
      {
        using (var writer = new StreamWriter(file, true))
        {
          writer.WriteLine("TriggerSync");
        }

        File.Delete(file);

        return true;
      }
      catch (IOException ex)
      {
        ErrorReporter.Report(ex);
      }
      catch (UnauthorizedAccessException ex)
      {
        ErrorReporter.Report(ex);
      }

      return false;
    }
  }
}