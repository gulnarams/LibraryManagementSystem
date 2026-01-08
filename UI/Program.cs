using LibraryManagementSystem.BLL;
using LibraryManagementSystem.DAL.Entities;

namespace LibraryManagementSystem.UI
{
    public class Program
    {
        private static readonly CategoryService categoryService = new();
        private static readonly BookService bookService = new();
        private static readonly MemberService memberService = new();

        public static void Main()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Library Management System");
                Console.WriteLine("1) Books");
                Console.WriteLine("2) Categories");
                Console.WriteLine("3) Members");
                Console.WriteLine("0) Exit");
                Console.Write("Select: ");
                var c = Console.ReadLine();

                try
                {
                    if (c == "1") BooksMenu();
                    else if (c == "2") CategoriesMenu();
                    else if (c == "3") MembersMenu();
                    else if (c == "0") return;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    Pause();
                }
            }
        }

        private static void BooksMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Books");
                Console.WriteLine("1) Add");
                Console.WriteLine("2) List");
                Console.WriteLine("3) Update");
                Console.WriteLine("4) Delete");
                Console.WriteLine("5) Search");
                Console.WriteLine("0) Back");
                Console.Write("Select: ");
                var c = Console.ReadLine();

                if (c == "0") return;

                if (c == "1")
                {
                    var b = new Book();
                    b.Title = ReadRequired("Title: ");
                    b.Author = ReadRequired("Author: ");
                    b.ISBN = ReadRequired("ISBN: ");
                    b.PublishedYear = ReadInt("Year: ");

                    Console.WriteLine();
                    PrintCategoriesTable(categoryService.GetAll());

                    b.CategoryId = ReadInt("CategoryId: ");
                    b.IsAvailable = ReadBool("Available (y/n): ");

                    bookService.Add(b);
                    Console.WriteLine("OK");
                    Pause();
                }
                else if (c == "2")
                {
                    var list = bookService.GetAll();
                    PrintBooksTable(list);
                    Pause();
                }
                else if (c == "3")
                {
                    var b = new Book();
                    b.Id = ReadInt("Id: ");
                    b.Title = ReadRequired("Title: ");
                    b.Author = ReadRequired("Author: ");
                    b.ISBN = ReadRequired("ISBN: ");
                    b.PublishedYear = ReadInt("Year: ");

                    Console.WriteLine();
                    PrintCategoriesTable(categoryService.GetAll());

                    b.CategoryId = ReadInt("CategoryId: ");
                    b.IsAvailable = ReadBool("Available (y/n): ");

                    bookService.Update(b);
                    Console.WriteLine("OK");
                    Pause();
                }
                else if (c == "4")
                {
                    int id = ReadInt("Id: ");
                    bookService.Delete(id);
                    Console.WriteLine("OK");
                    Pause();
                }
                else if (c == "5")
                {
                    var k = ReadRequired("Keyword: ");
                    var list = bookService.Search(k);
                    PrintBooksTable(list);
                    Pause();
                }
            }
        }

        private static void CategoriesMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Categories");
                Console.WriteLine("1) Add");
                Console.WriteLine("2) List");
                Console.WriteLine("3) Update");
                Console.WriteLine("4) Delete");
                Console.WriteLine("5) Search");
                Console.WriteLine("0) Back");
                Console.Write("Select: ");
                var c = Console.ReadLine();

                if (c == "0") return;

                if (c == "1")
                {
                    var cat = new Category
                    {
                        Name = ReadRequired("Name: "),
                        Description = ReadOptional("Desc: ")
                    };
                    categoryService.Add(cat);
                    Console.WriteLine("OK");
                    Pause();
                }
                else if (c == "2")
                {
                    var list = categoryService.GetAll();
                    PrintCategoriesTable(list);
                    Pause();
                }
                else if (c == "3")
                {
                    var cat = new Category
                    {
                        Id = ReadInt("Id: "),
                        Name = ReadRequired("Name: "),
                        Description = ReadOptional("Desc: ")
                    };
                    categoryService.Update(cat);
                    Console.WriteLine("OK");
                    Pause();
                }
                else if (c == "4")
                {
                    int id = ReadInt("Id: ");
                    categoryService.Delete(id);
                    Console.WriteLine("OK");
                    Pause();
                }
                else if (c == "5")
                {
                    var k = ReadRequired("Keyword: ");
                    var list = categoryService.Search(k);
                    PrintCategoriesTable(list);
                    Pause();
                }
            }
        }

        private static void MembersMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Members");
                Console.WriteLine("1) Add");
                Console.WriteLine("2) List");
                Console.WriteLine("3) Update");
                Console.WriteLine("4) Delete");
                Console.WriteLine("5) Search");
                Console.WriteLine("0) Back");
                Console.Write("Select: ");
                var c = Console.ReadLine();

                if (c == "0") return;

                if (c == "1")
                {
                    var m = new Member
                    {
                        FullName = ReadRequired("Name: "),
                        Email = ReadRequired("Email: "),
                        PhoneNumber = ReadRequired("Phone: "),
                        MembershipDate = ReadDate("Date (yyyy-MM-dd): "),
                        IsActive = ReadBool("Active (y/n): ")
                    };
                    memberService.Add(m);
                    Console.WriteLine("OK");
                    Pause();
                }
                else if (c == "2")
                {
                    var list = memberService.GetAll();
                    PrintMembersTable(list);
                    Pause();
                }
                else if (c == "3")
                {
                    var m = new Member
                    {
                        Id = ReadInt("Id: "),
                        FullName = ReadRequired("Name: "),
                        Email = ReadRequired("Email: "),
                        PhoneNumber = ReadRequired("Phone: "),
                        MembershipDate = ReadDate("Date (yyyy-MM-dd): "),
                        IsActive = ReadBool("Active (y/n): ")
                    };
                    memberService.Update(m);
                    Console.WriteLine("OK");
                    Pause();
                }
                else if (c == "4")
                {
                    int id = ReadInt("Id: ");
                    memberService.Delete(id);
                    Console.WriteLine("OK");
                    Pause();
                }
                else if (c == "5")
                {
                    var k = ReadRequired("Keyword: ");
                    var list = memberService.Search(k);
                    PrintMembersTable(list);
                    Pause();
                }
            }
        }

        private static string ReadRequired(string label)
        {
            while (true)
            {
                Console.Write(label);
                var s = (Console.ReadLine() ?? "").Trim();
                if (s.Length > 0) return s;
                Console.WriteLine("Required.");
            }
        }

        private static string ReadOptional(string label)
        {
            Console.Write(label);
            return (Console.ReadLine() ?? "").Trim();
        }

        private static int ReadInt(string label)
        {
            while (true)
            {
                Console.Write(label);
                if (int.TryParse(Console.ReadLine(), out int v)) return v;
                Console.WriteLine("Invalid.");
            }
        }

        private static bool ReadBool(string label)
        {
            while (true)
            {
                Console.Write(label);
                var s = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                if (s is "y" or "yes" or "1") return true;
                if (s is "n" or "no" or "0") return false;
                Console.WriteLine("Invalid.");
            }
        }

        private static DateTime ReadDate(string label)
        {
            while (true)
            {
                Console.Write(label);
                var s = (Console.ReadLine() ?? "").Trim();
                if (DateTime.TryParseExact(s, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out var dt))
                    return dt;

                Console.WriteLine("Invalid.");
            }
        }

        // ----- Tables -----

        private static void PrintBooksTable(List<Book> books)
        {
            Console.WriteLine($"{"ID",-5} {"Title",-30} {"Author",-25} {"ISBN",-13} {"Year",-6} {"CatId",-6} {"Avail",-6}");
            Console.WriteLine(new string('-', 95));

            foreach (var b in books)
                Console.WriteLine($"{b.Id,-5} {b.Title,-30} {b.Author,-25} {b.ISBN,-13} {b.PublishedYear,-6} {b.CategoryId,-6} {(b.IsAvailable ? "Yes" : "No"),-6}");
        }

        private static void PrintCategoriesTable(List<Category> categories)
        {
            Console.WriteLine($"{"ID",-5} {"Name",-25} {"Description",-50}");
            Console.WriteLine(new string('-', 85));

            foreach (var c in categories)
                Console.WriteLine($"{c.Id,-5} {c.Name,-25} {(c.Description ?? ""),-50}");
        }

        private static void PrintMembersTable(List<Member> members)
        {
            Console.WriteLine($"{"ID",-5} {"FullName",-30} {"Email",-30} {"Phone",-15} {"MemberDate",-12} {"Active",-6}");
            Console.WriteLine(new string('-', 105));

            foreach (var m in members)
                Console.WriteLine($"{m.Id,-5} {m.FullName,-30} {m.Email,-30} {m.PhoneNumber,-15} {m.MembershipDate:yyyy-MM-dd,-12} {(m.IsActive ? "Yes" : "No"),-6}");
        }

        private static void Pause()
        {
            Console.WriteLine();
            Console.Write("Press Enter to continue...");
            Console.ReadLine();
        }
    }
}











