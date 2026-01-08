using LibraryManagementSystem.DAL;
using LibraryManagementSystem.DAL.Entities;
namespace LibraryManagementSystem.BLL;

public class BookService
{
    private readonly BookRepository _bookRepo = new();
    private readonly CategoryRepository _catRepo = new();

    public void Add(Book b)
    {
        Validate(b, isUpdate: false);
        _bookRepo.Add(b);
    }
    public void Update(Book b)
    {
        if (b.Id <= 0) throw new Exception("Invalid id.");
        Validate(b, isUpdate: true);
        _bookRepo.Update(b);
    }
    public void Delete(int id)
    {
        if (id <= 0) throw new Exception("Invalid id.");
        _bookRepo.Delete(id);
    }
    public Book GetById(int id)
    {
        if (id <= 0) throw new Exception("Invalid id.");
        return _bookRepo.GetById(id) ?? throw new Exception("Book not found.");
    }
    public List<Book> GetAll() => _bookRepo.GetAll();
    public List<Book> Search(string keyword) => _bookRepo.Search(keyword);
    private void Validate(Book b, bool isUpdate)
    {
        if (string.IsNullOrWhiteSpace(b.Title)) throw new Exception("Title required.");
        if (string.IsNullOrWhiteSpace(b.Author)) throw new Exception("Author required.");
        if (string.IsNullOrWhiteSpace(b.ISBN)) throw new Exception("ISBN required.");

        string digits = new string(b.ISBN.Where(char.IsDigit).ToArray());
        if (digits.Length != 13) throw new Exception("ISBN must be 13 digits.");

        if (b.PublishedYear < 1500 || b.PublishedYear > DateTime.Now.Year)
            throw new Exception("Invalid year.");
        if (b.CategoryId <= 0) throw new Exception("Invalid category.");
        if (_catRepo.GetById(b.CategoryId) is null) throw new Exception("Category not found.");
    }
}
    
