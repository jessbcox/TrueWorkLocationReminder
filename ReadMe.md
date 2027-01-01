# WorkLocationReminder

WorkLocationReminder checks a locally synced OneDrive folder for reminder files created by a Power Automate flow. At launch it checks immediately and makes up to three bounded retry checks (15 seconds after the first check, then 30 seconds and 60 seconds after subsequent checks) to allow OneDrive to synchronize. It repeats that short retry sequence after Windows resumes, stopping early if a reminder is found. It does not continuously poll the folder. You can also check manually at any time.

A Windows Scheduled Task is used to trigger the application at 8:46 AM on weekdays as well as at user log-on and workstation unlock.

A file is considered a reminder when its name matches `reminder-*.txt`, its contents parse as an ISO 8601 timestamp, and that timestamp is within the previous 24 hours. An explicit UTC marker or offset is honored; a timestamp without an offset is interpreted as UTC. File creation time is not used. Malformed files are ignored. If a check finds multiple matching files, one window is shown for the newest timestamp.

The 9:00 AM deadline is evaluated in Central Time, including daylight-saving transitions. Before the deadline, the reminder includes **Open Form** and **Dismiss**. After the deadline, it shows the missed-reminder message and only **Dismiss**; if the received date was a previous Central Time calendar day, that date is included. The window stays open until dismissed, stays above normal application windows, and appears in the taskbar. No notification sound is played.

### Jump to:

* [Power Automate Flow](#power-automate-flow)
* [WinForms Application](#winforms-application)
* [Windows Scheduled Task](#windows-scheduled-task)


---


## Power Automate Flow

The WorkLocationReminder application uses a Power Automate cloud flow to detect reminder emails and create notification files in OneDrive.

This allows the application to detect reminders even when the computer was turned off or asleep when the email arrived.

### Prerequisites

* A Microsoft 365 account with access to Outlook.
* Access to Power Automate.
* OneDrive for Business configured to sync files locally.
* A local folder named WorkLocationReminder within your synced OneDrive directory.

### Create the OneDrive Folder

1. Open your locally synced OneDrive for Business directory.
2. Create a folder named WorkLocationReminder.
3. Allow OneDrive to synchronize the folder.

The Power Automate flow will create notification files in this folder.

### Create an Automated Cloud Flow

1. Navigate to [Power Automate](https://make.powerautomate.com/).
2. Select Create → Automated cloud flow.
3. Enter the flow name: `Work Location Reminder`
4. Search for and select the trigger: `Office 365 Outlook → When a new email arrives (V3)`
5. Select Create.

### Configure the Email Trigger

Configure the trigger with the following values:

|      Field     |                        Value                        |
|:---------------|:----------------------------------------------------|
| Folder         | Inbox                                               |
| From           | IT Automate (use the sender's actual email address) |
| Subject Filter | Roll-Call Reminder                                  |

The trigger monitors incoming emails matching these criteria.

**Note:** The Subject Filter performs text matching rather than requiring an exact subject match. An additional condition is needed to ensure that only the intended reminder email triggers the application.

### Add an Exact Subject Condition

1. Select the + button beneath the email trigger.
2. Select Add an action.
3. Search for Condition under Control.
4. Configure the condition:

|    Field    |                       Value                      |
|:------------|:-------------------------------------------------|
| Left value  | Subject (dynamic content from the email trigger) |
| Operator    | is equal to                                      |
| Right value | Roll-Call Reminder                               |

5. Remove any additional empty condition rows.

This creates two branches:

* **True:** The email subject matches exactly.
* **False:** The email does not match and no action is taken.

Leave the False branch empty.

### Add the OneDrive Create File Action

Inside the True branch:

1. Select + → Add an action.
2. Search for Create file.
3. Select OneDrive for Business → Create file.

Configure the action as follows:

|     Field    |           Value           |
|:-------------|:--------------------------|
| Folder Path  | /WorkLocationReminder     |
| File Name    | Expression provided below |
| File Content | Expression provided below |

#### **File Name Expression**

Select the **Expression (fx)** option in the File Name field and enter:

```text
concat('reminder-', formatDateTime(triggerOutputs()?['body/receivedDateTime'], 'yyyy-MM-dd-HHmmss'), '.txt')
```

This generates a unique filename based on the email's received timestamp.

Example: `reminder-2026-12-09-144500.txt`

Using timestamp-based filenames prevents subsequent reminder emails from conflicting with an existing file named reminder.txt.

#### **File Content Expression**

Select the **Expression (fx)** option in the File Content field and enter:

```text
string(triggerOutputs()?['body/receivedDateTime'])
```

This converts the email's received timestamp into a string that can be written to a text file.

Example file contents: `2026-12-09T14:45:00Z`

The timestamp is stored in ISO 8601 format.

The Z indicates UTC. The C# application should convert the timestamp to local time when determining whether the reminder is still relevant.

**Important:** Inserting the Received Time dynamic content directly into the File Content field may cause a validation error because the field expects string/binary content. Using the `string()` expression resolves this issue.

### Save and Test the Flow

1. Select Save.
2. Select Test in the upper-right corner.
3. Choose Manually.
4. Send a new email matching the configured sender and subject. For testing, the sender filter can temporarily be changed to an email address you control.
5. Wait for Power Automate to process the email.
6. Open the WorkLocationReminder folder in OneDrive.
7. Verify that a new .txt file was created.
8. Open the file and confirm that it contains a valid timestamp.

If the sender or subject filters were modified for testing, restore their original values afterward.

### Verify Local OneDrive Synchronization

After the flow successfully creates a file:

1. Open File Explorer.
2. Navigate to the locally synced WorkLocationReminder folder.
3. Verify that the new reminder file appears.
4. Confirm that its contents match the file created by Power Automate.

### How the Integration Works

The complete notification process is:

1. An automated reminder email arrives in Outlook.
2. Power Automate checks the sender and subject.
3. If the email matches, Power Automate creates a timestamped text file in OneDrive.
4. OneDrive synchronizes the file to the computer.
5. Windows Task Scheduler launches the Work Location Reminder application.
6. The application checks the synchronized folder for recent reminder files.
7. If a qualifying reminder exists, the application displays a notification.

Because Power Automate runs in the cloud, the email can be processed even when the user's computer is offline.

The notification appears when the application subsequently runs and detects the synchronized file.

### Additional Notes

* The flow does not modify, move, or delete the original email.
* Each matching email creates a separate reminder file.
* Reminder files can be retained for troubleshooting or periodically deleted.
* The flow does not track whether the Microsoft Form was completed.
* Power Automate and OneDrive must remain connected to the user's Microsoft 365 account.


---


## Winforms Application

The WorkLocationReminder application is a Windows Forms application that checks for reminder files in the locally synced OneDrive folder and displays a notification window when a valid reminder is found.

To start checking for reminders without opening the configuration window, run the application with the `-r` flag.

### Configure the app

1. Run `WorkLocationReminder.exe` (or launch the project from Visual Studio).
2. In the main window, enter the full local path to the OneDrive-synced `WorkLocationReminder` folder. For example, choose the actual local folder shown by OneDrive on your computer; no OneDrive path or Windows user name is assumed by the application.
3. Enter the complete Microsoft Forms URL, including `https://`.
4. Select **Save Settings**. Settings are saved in `%AppData%\WorkLocationReminder\settings.json` for the current Windows user. The folder and URL can be changed in the main window at any time.

Keep the application running when you want it to check files. To run it automatically after signing in, use a normal per-user Windows startup shortcut if desired; the application does not modify Windows startup settings itself.

### Test and manually check

- Select **Show Test Notification** to open a reminder immediately. It uses the current Central Time and does not read the folder or send an email. Before 9:00 AM it includes **Open Form**; after 9:00 AM it shows the missed version.
- Select **Check Now** to save the current settings and scan the configured folder immediately. The status line reports whether a recent reminder was found or whether the folder could not be checked.
- Dismissed reminders are not recorded permanently. A later check can show the same reminder again, but only one reminder window can be open at a time.

### Errors

Unexpected fatal errors are shown in a dialog and appended to `errors.txt` in the same directory as the executable. The log is not overwritten; each entry includes its date/time, exception details, and stack trace. Run/publish the application from a directory the current user can write to so the error log can be created or appended.

### Build and publish

The project targets .NET 11 Windows Forms and does not require additional NuGet packages. From a Developer PowerShell/Command Prompt or terminal with the .NET 11 SDK installed, change to the project directory and run:

```text
dotnet build -c Release
```

To publish a single-file, self-contained 64-bit Windows executable (no separate .NET runtime installation required):

```text
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```

The published files are placed under `bin\Release\<.NetVersion-OSVersion>\win-x64\publish\`. Run `WorkLocationReminder.exe` from that folder. Keep the executable in a user-writable location if you want fatal-error logging to `errors.txt` to work without administrator permissions.


---


## Windows Scheduled Task

The WorkLocationReminder application should be triggered by a Windows Scheduled Task to run automatically at:

* 8:46 AM Central Time on weekdays (Monday through Friday).
* At user logon
* At workstation unlock

### Create the Scheduled Task

1. Open Task Scheduler (search for "Task Scheduler" in the Windows Start menu).
2. Right click on the `Task Scheduler Library` and select `Create Task`

#### **General Tab**

Set the following settings:

* `Name:` => `Work Location Reminder`
* Ensure the user account is set to the current user.
* `Run only when user is logged on`
* `Run with highest privileges` => `unchecked`
* `Hidden` => `unchecked`

#### **Triggers Tab**

Click the `New...` button to begin creating the following triggers:

**Daily Trigger:**

* `Begin the task:` => `On a schedule`
* `Settings` => `Weekly`
* `Start` => *[current date]* `8:46:00 AM`
* `Recur every:` => `1` weeks *[sic]*
* `on:` => `Mon, Tue, Wed, Thu, Fri`
* `Enabled` => `checked`

**Log on Trigger:**

* `Begin the task:` => `At log on`
* `Settings` => `Specific user`
* `Enabled` => `checked`

**Workstation Unlock Trigger:**

* `Begin the task:` => `On workstation unlock`
* `Settings` => `Specific user`
* `Enabled` => `checked`

#### **Actions Tab**

Click the `New...` button and set the following settings:

* `Action:` => `Start a program`
* `Program/script:` => Browse to the location of `WorkLocationReminder.exe` (or enter the full path).
* `Add arguments (optional):` => `-r`
* `Start in (optional):` => Leave blank.

#### **Conditions Tab**

Ensure that all checkboxes are unchecked.

#### **Settings Tab**

Set the following settings:

* `Allow task to be run on demand` => `checked`
* `Stop the task if it runs longer than:` => `checked` and set to `1 hour`
* `If the running task does not end when requested, force it to stop` => `checked`

Click **OK** to save the task.