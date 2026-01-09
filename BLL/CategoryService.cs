
using LibraryManagementSystem.DAL.Entities;
using LibraryManagementSystem.DAL.Repositories;

namespace LibraryManagementSystem.BLL
{
    internal class CategoryService
    {
        private readonly CategoryRepository _repo = new();

        public List<Category> GetAllCategories() => _repo.GetAll();
        public Category? GetCategoryById(int id) => _repo.GetById(id);
        public void AddCategory(Category c) => _repo.Add(c);
        public void UpdateCategory(Category c) => _repo.Update(c);
        public void DeleteCategory(int id) => _repo.Delete(id);

        public List<Category> SearchCategories(string keyword) => _repo.Search(keyword);
    }
}





