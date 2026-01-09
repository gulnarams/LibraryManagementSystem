using LibraryManagementSystem.DAL.Entities;


namespace LibraryManagementSystem.DAL.Repositories;

public class BookRepository : IRepository<Book>
{
    // Formata əsasən

    private const int ID_LEN = 5;
    private const int TITLE_LEN = 30;
    private const int AUTHOR_LEN = 25;
    private const int ISBN_LEN = 13;
    private const int YEAR_LEN = 4;
    private const int CATID_LEN = 5;
    private const int AVAIL_LEN = 1;

    private static int TotalLen => ID_LEN + TITLE_LEN + AUTHOR_LEN + ISBN_LEN + YEAR_LEN + CATID_LEN + AVAIL_LEN;
    public BookRepository() => DAL.FileStore.Ensure();
    public void Add(Book entity)
    {
        var all = GetAll();
        entity.Id = all.Count == 0 ? 1 : all.Max(x => x.Id) + 1;
        File.AppendAllLines(DAL.FileStore.BooksFile, new[] { ToLine(entity) });
    }
    public Book? GetById(int id) => GetAll().FirstOrDefault(x => x.Id ==id);
    public List<Book> GetAll()
    {
        var lines = File.ReadAllLines(DAL.FileStore.BooksFile)
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Select(l => l.TrimEnd('\r', '\n'))
                .Where(l => l.Length >= TotalLen)
                .ToList();

        return lines.Select(FromLine).ToList();
    }
    public void Update(Book entity)
    {
        var all = GetAll();
        var idx = all.FindIndex(x => x.Id == entity.Id);
        if (idx < 0) throw new Exception("Book not found.");

        all[idx] = entity;
        File.WriteAllLines(DAL.FileStore.BooksFile, all.Select(ToLine));
    }
    public void Delete(int id)
    {
        var all = GetAll().Where(x => x.Id != id).ToList();
        File.WriteAllLines(DAL.FileStore.BooksFile, all.Select(ToLine));
    }
    public List<Book> Search(string keyword)
    {
        keyword = (keyword ?? "").Trim();
        if (keyword.Length == 0) return new List<Book>();

        return GetAll().Where(b =>
        b.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
        b.Author.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
        b.ISBN.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
        b.CategoryId.ToString().Contains(keyword)).ToList();
        }
        private static Book FromLine(string line)
    {
        // Substring ilə oxumaq üçün
        int pos = 0;

        int id = int.Parse(line.Substring(pos, ID_LEN)); pos += ID_LEN;
        string title = line.Substring(pos, TITLE_LEN).Trim(); pos += TITLE_LEN;
        string author = line.Substring(pos, AUTHOR_LEN).Trim(); pos += AUTHOR_LEN;
        string isbn = line.Substring(pos, ISBN_LEN).Trim(); pos += ISBN_LEN;
        int year = int.Parse(line.Substring(pos, YEAR_LEN)); pos += YEAR_LEN;
        int catId = int.Parse(line.Substring(pos, CATID_LEN)); pos += CATID_LEN;
        bool avail = line.Substring(pos, AVAIL_LEN) == "1";

        return new Book
        {
            Id = id,
            Title = title,
            Author = author,
            ISBN = isbn,
            PublishedYear = year,
            CategoryId = catId,
            IsAvailable = avail
        };
    }
    private static string ToLine(Book b)
    {
        return
            FixedWidth.L(b.Id, ID_LEN) +
            FixedWidth.R(b.Title, TITLE_LEN) +
            FixedWidth.R(b.Author, AUTHOR_LEN) +
            FixedWidth.R(b.ISBN, ISBN_LEN) +
            FixedWidth.L(b.PublishedYear, YEAR_LEN) +
            FixedWidth.L(b.CategoryId, CATID_LEN) +
            FixedWidth.Bool01(b.IsAvailable);
            
    }
    }









        

