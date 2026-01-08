
using System.Text.RegularExpressions;
using LibraryManagementSystem.DAL;
using LibraryManagementSystem.DAL.Entities;
namespace LibraryManagementSystem.BLL
{
    internal class MemberService
    {
        private readonly MemberRepository _repo = new();
        private static readonly Regex EmailRx = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        public void Add(Member m)
        {
            Validate(m);
            _repo.Add(m);
        }
        public void Update(Member m)
        {
            if (m.Id <= 0) throw new Exception("Invalid id.");
            Validate(m);
            _repo.Update(m);
        }
        public void Delete(int id)
        {
            if (id <= 0) throw new Exception("Invalid id.");
            _repo.Delete(id);
        }
        public Member GetById(int id)
        {
            if (id <= 0) throw new Exception("Invalid id.");
            return _repo.GetById(id) ?? throw new Exception("Member not found.");
        }
        public List<Member> GetAll() => _repo.GetAll();
        public List<Member> Search(string keyword) => _repo.Search(keyword);
        private void Validate(Member m)
        {
            if (string.IsNullOrWhiteSpace(m.FullName)) throw new Exception("Full name required.");
            if (string.IsNullOrWhiteSpace(m.Email)) throw new Exception("Email required.");
            if (!EmailRx.IsMatch(m.Email)) throw new Exception("Invalid email format.");
            if (string.IsNullOrWhiteSpace(m.PhoneNumber)) throw new Exception("Phone number required.");
            if (m.MembershipDate > DateTime.Now) throw new Exception("Invalid membership date.");
        }

    }
}
