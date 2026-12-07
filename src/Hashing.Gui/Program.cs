namespace Hashing.Gui;

internal static class Program
{
    /// <summary>
    /// Starts the app. Like version 1.5, one file on the command line opens the "Single file" tab with it,
    /// and several files open the "Multiple files" tab. This is how "Send To" and the right-click menu pass files.
    /// </summary>
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm(args));
    }
}
