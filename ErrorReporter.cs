namespace WorkLocationReminder;

internal static class ErrorReporter
{
  private static readonly object FileLock = new();

  public static void Report(Exception exception)
  {
    var logFailure = string.Empty;
    try
    {
      lock (FileLock)
      {
        File.AppendAllText(SettingsStore.LogPath, $"{DateTimeOffset.Now:O}{Environment.NewLine}{exception}{Environment.NewLine}{Environment.NewLine}");
      }
    }
    catch (Exception loggingException)
    {
      logFailure = $"{Environment.NewLine}{Environment.NewLine}The error could not be written to {SettingsStore.LogPath}: {loggingException.Message}";
    }

    if (!string.IsNullOrEmpty(logFailure))
    {
      MessageBox.Show($"An unexpected error occurred:{Environment.NewLine}{Environment.NewLine}{exception.Message}{logFailure}", "WorkLocationReminder error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
  }
}