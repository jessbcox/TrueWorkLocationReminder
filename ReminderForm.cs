using Microsoft.VisualBasic.FileIO;
using System.Diagnostics;

namespace WorkLocationReminder;

public sealed partial class ReminderForm : Form
{
  private static readonly TimeZoneInfo CentralTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time");
  private readonly AppSettings _settings;
  private readonly bool _test;

  protected override void OnShown(EventArgs e)
  {
    base.OnShown(e);

    BeginInvoke(new Action(() =>
    {
      TopMost = false;
      TopMost = true;

      BringToFront();
      Activate();
    }));
  }

  internal ReminderForm(DateTimeOffset receivedUtc, AppSettings settings, bool forceOnTop = false, bool test = false)
  {
    _test = test;
    var receivedCentral = TimeZoneInfo.ConvertTime(receivedUtc, CentralTimeZone);
    var nowCentral = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, CentralTimeZone);
    var missedDeadline = !_test && nowCentral.TimeOfDay >= new TimeSpan(9, 0, 0);

    InitializeComponent();

    _settings = settings;
    Text = missedDeadline ? "Missed Work Location Reminder" : "Work Location Reminder";
    ClientSize = new Size(720, missedDeadline ? 300 : 320);
    lblTitle.Text = missedDeadline ? "MISSED WORK LOCATION REMINDER" : "WORK LOCATION REMINDER";
    lblMessage.Text = missedDeadline
        ? "You received a reminder to submit your work location, but the 9:00 AM deadline has passed."
        : "You haven't submitted your work location for today!\r\n\r\nDeadline: 9:00 AM";

    if (missedDeadline && receivedCentral.Date < nowCentral.Date)
    {
      lblMessage.Text += $"\r\n\r\nReminder received: {receivedCentral:MMMM d, yyyy}";
    }

    if (missedDeadline)
    {
      Button btnClear = new Button
      {
        AutoSize = btnOpen.AutoSize,
        DialogResult = btnOpen.DialogResult,
        Location = btnOpen.Location,
        Name = "btnClear",
        Padding = btnOpen.Padding,
        Size = btnOpen.Size,
        TabIndex = btnOpen.TabIndex,
        Text = "Clear Reminders",
        TextAlign = btnOpen.TextAlign
      };
      btnClear.Click += btnClear_Click!;
      pnlButtons.Controls.Remove(btnOpen);
      pnlButtons.Controls.Add(btnClear);
    }
    else
    {
      btnOpen.SplitMenuStrip.Items.Add("Open Form", null, btnOpen_Click!);
      btnOpen.SplitMenuStrip.Items.Add("Open Form and Clear Reminders", null, btnOpenClear_Click!);
    }
  }

  private void btnClear_Click(object sender, EventArgs e)
  {
    if (_test)
    {
      MessageBox.Show("This is a test reminder. No reminders will be cleared.", "Test Reminder", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
    else
    {
      ClearReminders();
    }

    Close();
  }

  private void btnOpen_Click(object sender, EventArgs e)
  {
    OpenForm();
  }

  private void btnOpenClear_Click(object sender, EventArgs e)
  {
    if (_test)
    {
      MessageBox.Show("This is a test reminder. No reminders will be cleared.", "Test Reminder", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
    else
    {
      ClearReminders();
    }

    OpenForm();
  }

  private void btnDismiss_Click(object sender, EventArgs e)
  {
    Close();
  }

  private void ClearReminders()
  {
    foreach (var file in Directory.EnumerateFiles(_settings.ReminderFolder, "reminder-*.txt"))
    {
      try
      {
        FileSystem.DeleteFile(file, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
        File.Delete(file);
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
  }

  private void OpenForm()
  {
    if (!Uri.TryCreate(_settings.FormUrl, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp))
    {
      MessageBox.Show("Enter a valid Microsoft Forms URL in the main window settings first.", "Form URL not configured", MessageBoxButtons.OK, MessageBoxIcon.Information);
      return;
    }

    try
    {
      Process.Start(new ProcessStartInfo(uri.ToString()) { UseShellExecute = true });

      Close();
    }
    catch (Exception ex)
    {
      ErrorReporter.Report(ex);
      MessageBox.Show($"Could not open the form.\r\n\r\n{ex.Message}", "Unable to open form", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
  }
}