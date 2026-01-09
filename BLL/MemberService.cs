
using LibraryManagementSystem.DAL.Entities;
using LibraryManagementSystem.DAL.Repositories;
namespace LibraryManagementSystem.BLL
{
    internal class MemberService
    {
        private readonly MemberRepository _repo = new();

        public List<Member> GetAllMembers() => _repo.GetAll();
        public Member? GetMemberById(int id) => _repo.GetById(id);
        public void AddMember(Member m) => _repo.Add(m);
        public void UpdateMember(Member m) => _repo.Update(m);
        public void DeleteMember(int id) => _repo.Delete(id);

        public List<Member> SearchMembers(string keyword) => _repo.Search(keyword);
    }
}
       