using LibraryManagementSystem.DAL.Entities;

namespace LibraryManagementSystem.DAL;

internal class MemberRepository : IRepository<Member>
{
    private const int ID_LEN = 5;
    private const int NAME_LEN = 30;
    private const int EMAIL_LEN = 30;
    private const int PHONE_LEN = 15;
    private const int DATE_LEN = 10;
    private const int ACTIVE_LEN = 1;
    private static int TotalLen => ID_LEN + NAME_LEN + EMAIL_LEN + PHONE_LEN + DATE_LEN + ACTIVE_LEN;
    public MemberRepository() => FileStore.Ensure();
    public void Add(Member entity)
    {
        var all = GetAll();
        entity.Id = all.Count == 0 ? 1 : all.Max(x => x.Id) + 1;
        File.AppendAllLines(FileStore.MembersFile, new[] { ToLine(entity) });
    }
    public List<Member> GetAll()
    {
        var lines = File.ReadAllLines(FileStore.MembersFile)
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Select(l => l.TrimEnd('\r', '\n'))
                .Where(l => l.Length >= TotalLen);
        return lines.Select(FromLine).ToList();
    }
    public Member? GetById(int id) => GetAll().FirstOrDefault(x => x.Id == id);
    public void Update(Member entity)
    {
        var all = GetAll();
        var idx = all.FindIndex(x => x.Id == entity.Id);
        if (idx < 0) throw new Exception("Member not found.");
        all[idx] = entity;
        File.WriteAllLines(FileStore.MembersFile, all.Select(ToLine));
    }
    public void Delete(int id)
    {
        var all = GetAll().Where(x => x.Id != id).ToList();
        File.WriteAllLines(FileStore.MembersFile, all.Select(ToLine));
    }
    public List<Member> Search(string keyword)
    {
        keyword = (keyword ?? "").Trim();
        if (keyword.Length == 0) return new();
        return GetAll().Where(m =>
        m.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
        m.Email.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
        m.PhoneNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
    }
    private static string ToLine(Member m)
    {
        string date = m.MembershipDate.ToString("yyyy-MM-dd");
        return FixedWidth.L(m.Id, ID_LEN) +
               FixedWidth.R(m.FullName, NAME_LEN) +
               FixedWidth.R(m.Email, EMAIL_LEN) +
               FixedWidth.R(m.PhoneNumber, PHONE_LEN) +
               FixedWidth.R(date, DATE_LEN) +
               FixedWidth.Bool01(m.IsActive);
    }
    private static Member FromLine(string line)
    {
        int pos = 0;
        int id = int.Parse(line.Substring(pos, ID_LEN)); pos += ID_LEN;
        string name = line.Substring(pos, NAME_LEN).Trim(); pos += NAME_LEN;
        string email = line.Substring(pos, EMAIL_LEN).Trim(); pos += EMAIL_LEN;
        string phone = line.Substring(pos, PHONE_LEN).Trim(); pos += PHONE_LEN;
        string dateStr = line.Substring(pos, DATE_LEN).Trim(); pos += DATE_LEN;
        bool active = line.Substring(pos, ACTIVE_LEN) == "1";

        var dt = DateTime.ParseExact(dateStr, "yyyy-MM-dd", null);
        return new Member
        {
            Id = id,
            FullName = name,
            Email = email,
            PhoneNumber = phone,
            MembershipDate = dt,
            IsActive = active
        };
    }
}

        

