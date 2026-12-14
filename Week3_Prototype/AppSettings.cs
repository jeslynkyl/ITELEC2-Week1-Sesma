namespace Week3_Prototype;

// Saves one setting (the last user name) in the user's own AppData folder
static class AppSettings
{
    public static string Folder => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "ProductInventory");

    private static string FilePath => Path.Combine(Folder, "settings.txt");

    public static Result SaveLastUser(string username)
    {
        try
        {
            Directory.CreateDirectory(Folder);
            File.WriteAllText(FilePath, username);
            return Result.Success("Setting saved.");
        }
        catch (UnauthorizedAccessException)
        {
            return Result.Fail("Your user name could not be remembered: no permission to save.");
        }
        catch (IOException)
        {
            return Result.Fail("Your user name could not be remembered: the file could not be saved.");
        }
    }

    public static Result LoadLastUser(out string username)
    {
        username = "";
        try
        {
            if (File.Exists(FilePath))
                username = File.ReadAllText(FilePath).Trim();
            return Result.Success("");
        }
        catch (UnauthorizedAccessException)
        {
            return Result.Fail("The saved user name could not be read: no permission.");
        }
        catch (IOException)
        {
            return Result.Fail("The saved user name could not be read.");
        }
    }
}
