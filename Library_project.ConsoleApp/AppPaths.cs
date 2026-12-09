
using System.IO;

internal static class AppPaths
{
    public static readonly string DataFolder =
        Path.Combine(AppContext.BaseDirectory, "Data");

    public static string Books => Path.Combine(DataFolder, "BooksData.txt");
    public static string Members => Path.Combine(DataFolder, "MembersData.txt");
}
