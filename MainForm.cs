using System.Diagnostics;

namespace WorkLocationReminder;

public sealed partial class MainForm : Form
{
  private readonly AppSettings _settings;

  public MainForm()
  {
    InitializeComponent();
    _settings = SettingsStore.Load();
    txtFolderPath.Text = _settings.ReminderFolder;
    txtFormUrl.Text = _settings.FormUrl;

    btnTest.SplitMenuStrip.Items.Add("Show Test Notification", null, btnTest_Click!);
    btnTest.SplitMenuStrip.Items.Add("Show Missed Notification", null, btnTestMissed_Click!);
  }

  private void SaveSettings()
  {
    _settings.ReminderFolder = txtFolderPath.Text.Trim();
    _settings.FormUrl = txtFormUrl.Text.Trim();
    SettingsStore.Save(_settings);
    lblStatus.Text = "Settings saved.";
  }

  private void btnSave_Click(object sender, EventArgs e)
  {
    SaveSettings();
  }

  private void btnCheck_Click(object? sender, EventArgs e)
  {
    SaveSettings();

    try
    {
      if (string.IsNullOrWhiteSpace(_settings.ReminderFolder) || !Directory.Exists(_settings.ReminderFolder))
      {
        lblStatus.Text = "Folder not found. Configure the synced reminder folder in Settings.";
        return;
      }

      DateTimeOffset? received = ReminderCheck.CheckForReminder(_settings);

      if (received is not null)
      {
        lblStatus.Text = $"Reminder found: {received.Value.ToLocalTime():g}";
        return;
      }

      lblStatus.Text = $"Checked {DateTime.Now:t}; no reminders received in the last 24 hours.";
      return;
    }
    catch (IOException ex)
    {
      lblStatus.Text = $"Could not check the folder: {ex.Message}";
      ErrorReporter.Report(ex);
      return;
    }
    catch (UnauthorizedAccessException ex)
    {
      lblStatus.Text = $"Could not access the folder: {ex.Message}";
      ErrorReporter.Report(ex);
      return;
    }
  }

  private void btnTest_Click(object sender, EventArgs e)
  {
    ReminderForm reminder = new ReminderForm(DateTimeOffset.UtcNow, _settings, test: true);
    reminder.Show();
  }

  private void btnTestMissed_Click(object sender, EventArgs e)
  {
    ReminderForm reminder = new ReminderForm(DateTimeOffset.UtcNow, _settings);
    reminder.Show();
  }

  private void btnSync_Click(object sender, EventArgs e)
  {
    if (ReminderCheck.SyncOneDrive(_settings))
    {
      lblStatus.Text = "OneDrive sync started.";
    }
    else
    {
      lblStatus.Text = "OneDrive sync failed. Check the folder path and OneDrive status.";
    }
  }

  private void btnOpenErrors_Click(object sender, EventArgs e)
  {
    if (!new FileInfo(SettingsStore.LogPath).Exists)
    {
      File.Create(SettingsStore.LogPath).Dispose();
    }

    // Start the file in its default associated application
    Process.Start(new ProcessStartInfo
    {
      UseShellExecute = true,
      FileName = SettingsStore.LogPath
    });
  }
}