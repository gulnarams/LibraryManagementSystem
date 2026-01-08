
namespace LibraryManagementSystem.DAL;

public static class FileStore
{
    public static string DataDir => Path.Combine(AppContext.BaseDirectory, "Data");
    public static string BooksFile => Path.Combine(DataDir, "books.txt");
    public static string CategoriesFile => Path.Combine(DataDir, "categories.txt");
    public static string MembersFile => Path.Combine(DataDir, "members.txt");

    public static void Ensure()
    { 
       Directory.CreateDirectory(DataDir);

        if (!File.Exists(BooksFile)) File.WriteAllText(BooksFile, "");
        if (!File.Exists(CategoriesFile)) File.WriteAllText(CategoriesFile, "");
        if (!File.Exists(MembersFile)) File.WriteAllText(MembersFile, "");

    }
    

}
