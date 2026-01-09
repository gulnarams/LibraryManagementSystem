using LibraryManagementSystem.DAL.Entities;

namespace LibraryManagementSystem.DAL.Repositories;

public class CategoryRepository : IRepository<Category>
{
    // Sütun uzunluqları
    private const int ID_LEN = 5;
    private const int NAME_LEN = 30;
    private const int DESC_LEN = 50;
    private static int TotalLen => ID_LEN + NAME_LEN + DESC_LEN;
    public CategoryRepository() => DAL.FileStore.Ensure();
    public void Add(Category entity)
    {
        var all = GetAll();
        entity.Id = all.Count == 0 ? 1 : all.Max(x => x.Id) + 1;
        File.AppendAllLines(DAL.FileStore.CategoriesFile, new[] { ToLine(entity) });
    }
    public Category? GetById(int id) => GetAll().FirstOrDefault(x => x.Id == id);
    public List<Category> GetAll()
    {
        var lines = File.ReadAllLines(DAL.FileStore.CategoriesFile)
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Select(l => l.TrimEnd('\r', '\n'))
                .Where(l => l.Length >= TotalLen)
                .ToList();

        return lines.Select(FromLine).ToList();
    }
    public void Update(Category entity)
    {
        var all = GetAll();
        var idx = all.FindIndex(x => x.Id == entity.Id);
        if (idx < 0) throw new Exception("Category not found.");

        all[idx] = entity;
        File.WriteAllLines(DAL.FileStore.CategoriesFile, all.Select(ToLine));
    }
    public void Delete(int id)
    {
        var all = GetAll().Where(x => x.Id != id).ToList();
        File.WriteAllLines(DAL.FileStore.CategoriesFile, all.Select(ToLine));
    }
    public List<Category> Search(string keyword)
    {
        keyword = (keyword ?? "").Trim();
        if (keyword.Length == 0) return new();

        return GetAll().Where(c =>
        c.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
        c.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
    }
    private static Category FromLine(string line)
    {
        int pos = 0;

        int id = int.Parse(line.Substring(pos, ID_LEN)); pos += ID_LEN;
        string name = line.Substring(pos, NAME_LEN).Trim(); pos += NAME_LEN;
        string desc = line.Substring(pos, DESC_LEN).Trim();
        return new Category
        {
            Id = id,
            Name = name,
            Description = desc
        };
    }
    private static string ToLine(Category c)
    {
        return string.Concat(

               DAL.FixedWidth.L(c.Id, ID_LEN),
               DAL.FixedWidth.R(c.Name, NAME_LEN),
               DAL.FixedWidth.R(c.Description, DESC_LEN)
               );
    }
}

               
   


    


