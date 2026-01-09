
namespace LibraryManagementSystem.DAL;

public static class FixedWidth
{
    public static string R(string? value, int len)
        => (value ?? "").PadRight(len).Substring(0, len);
    public static string L(int value, int len)
        => value.ToString().PadLeft(len, '0');
    public static string Bool01(bool v) => v ? "1" : "0";
}
