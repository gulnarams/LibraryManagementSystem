

namespace LibraryManagementSystem.DAL.Entities;

public class Member
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public DateTime MembershipDate { get; set; }
    public bool IsActive { get; set; }
}
