namespace WorkLocationReminder;

static class Program
{
  [STAThread]
  static void Main(string[] args)
  {
    ApplicationConfiguration.Initialize();
    Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
    Application.ThreadException += (_, e) => ErrorReporter.Report(e.Exception);
    AppDomain.CurrentDomain.UnhandledException += (_, e) =>
    {
      var exception = e.ExceptionObject as Exception ?? new Exception(e.ExceptionObject?.ToString() ?? "Unknown fatal error.");
      ErrorReporter.Report(exception);
    };

    if (args.Any() && string.Compare(args[0], "-r", StringComparison.CurrentCultureIgnoreCase) == 0)
    {
      Run();
    }
    else
    {
      Application.Run(new MainForm());
    }
  }

  private static void Run()
  {
    ReminderCheck.CheckForReminder(useTimer: true);
  }
}