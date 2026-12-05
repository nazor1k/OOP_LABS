using System.IO;

namespace Lab15App;

public static class AppPaths
{
    public static string GetDatabasePath()
    {
        string localData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string appFolder = Path.Combine(localData, "NbuRatesApp");

        Directory.CreateDirectory(appFolder);

        return Path.Combine(appFolder, "oop-data.db");
    }
}
