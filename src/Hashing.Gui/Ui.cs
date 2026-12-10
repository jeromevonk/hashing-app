using System.Reflection;

namespace Hashing.Gui;

/// <summary>Colors, images and small helpers shared by the forms.</summary>
internal static class Ui
{
    public const string Website = "https://hashingapp.github.io/";
    public const string DonatePage = "https://hashingapp.github.io/#donate";

    /// <summary>Light green of the hash buttons in version 1.5.</summary>
    public static readonly Color ActionGreen = Color.FromArgb(192, 255, 192);

    /// <summary>Light yellow of the save and copy buttons in version 1.5.</summary>
    public static readonly Color OutputYellow = Color.FromArgb(255, 255, 192);

    public static string Version =>
        Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0]
        ?? Application.ProductVersion;

    public static Icon AppIcon => new(Resource("app.ico"));

    public static Image CopyImage => Image.FromStream(Resource("copy.bmp"));

    public static Image PasteImage => Image.FromStream(Resource("paste.bmp"));

    public static Image CancelImage => Image.FromStream(Resource("cancel.png"));

    private static Stream Resource(string name) =>
        Assembly.GetExecutingAssembly().GetManifestResourceStream("Hashing.Gui." + name)
        ?? throw new InvalidOperationException($"Missing embedded resource {name}.");

    /// <summary>
    /// Copies text to the clipboard. Retries a few times because the clipboard may be briefly locked by another program.
    /// </summary>
    public static bool TryCopy(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return false;
        }

        try
        {
            Clipboard.SetDataObject(text, copy: true, retryTimes: 3, retryDelay: 100);
            return true;
        }
        catch (System.Runtime.InteropServices.ExternalException)
        {
            return false;
        }
    }

    /// <summary>Reads text from the clipboard, or null.</summary>
    public static string? ClipboardText()
    {
        try
        {
            return Clipboard.ContainsText() ? Clipboard.GetText() : null;
        }
        catch (System.Runtime.InteropServices.ExternalException)
        {
            return null;
        }
    }

    /// <summary>Opens a web page or a file with its default program.</summary>
    public static void Open(string target)
    {
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(target) { UseShellExecute = true });
        }
        catch (System.ComponentModel.Win32Exception)
        {
            // Nothing sensible to do if no program is associated.
        }
    }

    /// <summary>Plain-language description of a file error.</summary>
    public static string Describe(Exception ex) => ex switch
    {
        FileNotFoundException or DirectoryNotFoundException => "File not found",
        UnauthorizedAccessException => "Access denied",
        IOException io when io.HResult == unchecked((int)0x80070020) => "The file is in use by another program",
        _ => ex.Message,
    };

    public static void Info(IWin32Window owner, string title, string message) =>
        MessageBox.Show(owner, message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Error(IWin32Window owner, string title, string message) =>
        MessageBox.Show(owner, message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
}
