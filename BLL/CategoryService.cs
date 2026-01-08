using LibraryManagementSystem.DAL;
using LibraryManagementSystem.DAL.Entities;

namespace LibraryManagementSystem.BLL
{
    internal class CategoryService
    {
        private readonly CategoryRepository _repo = new();
        public void Add(Category c)
        {
            Validate(c);
            _repo.Add(c);
        }
        public void Update(Category c)
        {
            if (c.Id <= 0) throw new Exception("Invalid id.");
            Validate(c);
            _repo.Update(c);
        }
        public void Delete(int id)
        {
            if (id <= 0) throw new Exception("Invalid id.");
            _repo.Delete(id);
        }
        public Category GetById(int id)
        {
            if (id <= 0) throw new Exception("Invalid id.");
            return _repo.GetById(id) ?? throw new Exception("Category not found.");
        }
        public List<Category> GetAll() => _repo.GetAll();
        public List<Category> Search(string keyword) => _repo.Search(keyword);
        private void Validate(Category c)
        {
            if (string.IsNullOrWhiteSpace(c.Name)) throw new Exception("Name required.");
        }
    }
}
            
        
    

