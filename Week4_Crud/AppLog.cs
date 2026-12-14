using System.Reflection;

// Appends one line per event: time, level, version, message.
// Never pass a password, salt or hash to this class.
static class AppLog
{
    public static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "ProductInventory", "app.log");

    public static void Write(string level, string message)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            string version = Assembly.GetEntryAssembly()?
                .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
                .InformationalVersion ?? "unknown";
            File.AppendAllText(FilePath,
                $"{DateTime.Now:s} [{level}] v{version} {message}{Environment.NewLine}");
        }
        catch (IOException)
        {
            // Logging must never crash the app
        }
        catch (UnauthorizedAccessException)
        {
            // Logging must never crash the app
        }
    }
}
