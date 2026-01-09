
using LibraryManagementSystem.DAL.Entities;
using LibraryManagementSystem.DAL.Repositories;
namespace LibraryManagementSystem.BLL;

public class BookService
{
    private readonly BookRepository _repo = new();

    public List<Book> GetAllBooks() => _repo.GetAll();
    public Book? GetBookById(int id) => _repo.GetById(id);
    public void AddBook(Book b) => _repo.Add(b);
    public void UpdateBook(Book b) => _repo.Update(b);
    public void DeleteBook(int id) => _repo.Delete(id);

    public List<Book> SearchBooks(string keyword) => _repo.Search(keyword);
    public List<Book> FilterByCategory(int categoryId)
        => _repo.GetAll().Where(b => b.CategoryId == categoryId).ToList();
}
        
    