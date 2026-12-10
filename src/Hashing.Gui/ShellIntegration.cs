using Microsoft.Win32;

namespace Hashing.Gui;

/// <summary>
/// Adds #ashing to Windows Explorer, for the current user only (no administrator rights needed):
/// <list type="bullet">
/// <item>Right-click menu: a "Hash with #ashing" entry on every file, registered under
/// HKEY_CURRENT_USER\Software\Classes\*\shell. Explorer starts one copy of the app per selected file,
/// so this is meant for one file at a time. On Windows 11 the entry is under "Show more options".</item>
/// <item>"Send to" menu: a shortcut in the user's SendTo folder. Explorer passes every selected file to a
/// single copy of the app, which then opens the Multiple files tab.</item>
/// </list>
/// Both point at the current location of Hashing.exe; if the app is moved, adding them again updates them.
/// </summary>
internal static class ShellIntegration
{
    private const string VerbKey = @"Software\Classes\*\shell\Hashing";
    private const string MenuText = "Hash with #ashing";
    private const string ShortcutName = "#ashing.lnk";

    private static string ExecutablePath => Environment.ProcessPath ?? Application.ExecutablePath;

    private static string Command => $"\"{ExecutablePath}\" \"%1\"";

    private static string SendToShortcut =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.SendTo), ShortcutName);

    /// <summary>True when the right-click entry exists and points at this copy of the app.</summary>
    public static bool IsContextMenuInstalled()
    {
        using var command = Registry.CurrentUser.OpenSubKey(VerbKey + @"\command");
        return string.Equals(command?.GetValue(null) as string, Command, StringComparison.OrdinalIgnoreCase);
    }

    public static void InstallContextMenu()
    {
        using var verb = Registry.CurrentUser.CreateSubKey(VerbKey);
        verb.SetValue(null, MenuText);
        verb.SetValue("Icon", $"\"{ExecutablePath}\",0");
        using var command = verb.CreateSubKey("command");
        command.SetValue(null, Command);
    }

    public static void UninstallContextMenu() => Registry.CurrentUser.DeleteSubKeyTree(VerbKey, throwOnMissingSubKey: false);

    public static bool IsSendToInstalled() => File.Exists(SendToShortcut);

    /// <summary>Creates the shortcut with the Windows Script Host COM object, which every Windows version includes.</summary>
    public static void InstallSendTo()
    {
        var shellType = Type.GetTypeFromProgID("WScript.Shell")
            ?? throw new IOException("Windows Script Host is not available, so the shortcut cannot be created.");
        dynamic shell = Activator.CreateInstance(shellType)!;
        try
        {
            dynamic shortcut = shell.CreateShortcut(SendToShortcut);
            shortcut.TargetPath = ExecutablePath;
            shortcut.IconLocation = ExecutablePath + ",0";
            shortcut.Description = "Calculate MD5, SHA-1 and SHA-2 hashes";
            shortcut.Save();
        }
        finally
        {
            System.Runtime.InteropServices.Marshal.FinalReleaseComObject(shell);
        }
    }

    public static void UninstallSendTo()
    {
        if (File.Exists(SendToShortcut))
        {
            File.Delete(SendToShortcut);
        }
    }
}
