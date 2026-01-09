using System;
using System.Collections.Generic;
using LibraryManagementSystem.BLL;
using LibraryManagementSystem.DAL.Entities;

namespace LibraryManagementSystem.UI
{
    public class Program
    {
        private static readonly BookService bookService = new();
        private static readonly CategoryService categoryService = new();
        private static readonly MemberService memberService = new();

        public static void Main()
        {
            while (true)
            {
                Console.Clear();
                PrintMenuBox(
                    title: "LIBRARY MANAGEMENT SYSTEM",
                    rows: new[]
                    {
                        ("1", "Books"),
                        ("2", "Categories"),
                        ("3", "Members"),
                        ("0", "Exit")
                    });
                Console.Write("Select: ");
                var choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1":
                        BooksMenu();
                        break;
                    case "2":
                        CategoriesMenu();
                        break;
                    case "3":
                        MembersMenu();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid option.");
                        Pause();
                        break;
                }
            }
        }
        // Menus 

        private static void BooksMenu()
        {
            while (true)
            {
                Console.Clear();
                PrintMenuBox(
                    title: "BOOKS",
                    rows: new[]
                    {
                        ("1", "Add"),
                        ("2", "List"),
                        ("3", "Update"),
                        ("4", "Delete"),
                        ("5", "Search"),
                        ("6", "Filter by Category"),
                        ("0", "Back")
                    });
                Console.Write("Select: ");
                var choice = Console.ReadLine()?.Trim();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddBookUI();
                            break;
                        case "2":
                            PrintBooksTable(bookService.GetAllBooks());
                            Pause();
                            break;
                        case "3":
                            UpdateBookUI();
                            break;
                        case "4":
                            DeleteBookUI();
                            break;
                        case "5":
                            Console.Write("Keyword: ");
                            var keyword = Console.ReadLine() ?? "";
                            PrintBooksTable(bookService.SearchBooks(keyword));
                            Pause();
                            break;
                        case "6":
                            Console.Write("CategoryId");
                            var catId = ReadInt();
                            PrintBooksTable(bookService.FilterByCategory(catId));
                            Pause();
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("Invalid option. ");
                            Pause();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Pause();
                }
            }
        }
        private static void CategoriesMenu()
        {
            while (true)
            {
                Console.Clear();
                PrintMenuBox(
                   title: "CATEGORIES",
                rows: new[]
                {
                    ("1", "Add"),
                    ("2", "List"),
                    ("3", "Update"),
                    ("4", "Delete"),
                    ("5", "Search"),
                    ("0", "Back")
                });
                Console.Write("Select: ");
                var choice = (Console.ReadLine() ?? "").Trim();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddCategoryUI();
                            break;
                        case "2":
                            PrintCategoriesTable(categoryService.GetAllCategories());
                            Pause();
                            break;
                        case "3":
                            UpdateCategoryUI();
                            break;
                        case "4":
                            DeleteCategoryUI();
                            break;
                        case "5":
                            Console.Write("Keyword: ");
                            var keyword = Console.ReadLine() ?? "";
                            PrintCategoriesTable(categoryService.SearchCategories(keyword));
                            Pause();
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("Invalid option.");
                            Pause();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Pause();
                }
            }
        }
        private static void MembersMenu()
        {
            while (true)
            {
                Console.Clear();
                PrintMenuBox(
                    title: "MEMBERS",
                    rows: new[]
                    {
                    ("1", "Add"),
                    ("2", "List"),
                    ("3", "Update"),
                    ("4", "Delete"),
                    ("5", "Search"),
                    ("0", "Back")
                    });

                Console.Write("Select: ");
                var choice = (Console.ReadLine() ?? "").Trim();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddMemberUI();
                            break;
                        case "2":
                            PrintMembersTable(memberService.GetAllMembers());
                            Pause();
                            break;
                        case "3":
                            UpdateMemberUI();
                            break;
                        case "4":
                            DeleteMemberUI();
                            break;
                        case "5":
                            Console.Write("Keyword: ");
                            var keyword = Console.ReadLine() ?? "";
                            PrintMembersTable(memberService.SearchMembers(keyword));
                            Pause();
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("Invalid option.");
                            Pause();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                        Pause();
                }
            }
        }
        // Book UI
        private static void AddBookUI()
        {
            Console.Clear();
            Console.WriteLine("Add Book");

            var b = new Book
            {
                Title = ReadRequired("Title: "),
                Author = ReadRequired("Author: "),
                ISBN = ReadRequired("ISBN: "),
                PublishedYear = ReadIntRequired("Year: "),
                CategoryId = ReadIntRequired("CategoryId: "),
                IsAvailable = ReadYesNo("Available (y/n): ")
            };

            bookService.AddBook(b);
            Console.WriteLine("Saved.");
            Pause();
        }

        private static void UpdateBookUI()
        {
            Console.Clear();
            Console.WriteLine("Update Book");

            int id = ReadIntRequired("Id: ");
            var old = bookService.GetBookById(id);
            if (old is null) throw new Exception("Book not found.");

            old.Title = ReadOptional("Title: ", old.Title);
            old.Author = ReadOptional("Author: ", old.Author);
            old.ISBN = ReadOptional("ISBN: ", old.ISBN);
            old.PublishedYear = ReadIntOptional("Year: ", old.PublishedYear);
            old.CategoryId = ReadIntOptional("CategoryId: ", old.CategoryId);
            old.IsAvailable = ReadYesNoOptional("Available (y/n): ", old.IsAvailable);

            bookService.UpdateBook(old);
            Console.WriteLine("Updated.");
            Pause();
        }

        private static void DeleteBookUI()
        {
            Console.Clear();
            Console.WriteLine("Delete Book");

            int id = ReadIntRequired("Id: ");
            bookService.DeleteBook(id);
            Console.WriteLine("Deleted.");
            Pause();
        }

        // CATEGORY UI 

        private static void AddCategoryUI()
        {
            Console.Clear();
            Console.WriteLine("Add Category");

            var c = new Category
            {
                Name = ReadRequired("Name: "),
                Description = ReadRequired("Description: ")
            };

            categoryService.AddCategory(c);
            Console.WriteLine("Saved.");
            Pause();
        }

        private static void UpdateCategoryUI()
        {
            Console.Clear();
            Console.WriteLine("Update Category");

            int id = ReadIntRequired("Id: ");
            var old = categoryService.GetCategoryById(id);
            if (old is null) throw new Exception("Category not found.");

            old.Name = ReadOptional("Name: ", old.Name);
            old.Description = ReadOptional("Description: ", old.Description);

            categoryService.UpdateCategory(old);
            Console.WriteLine("Updated.");
            Pause();
        }

        private static void DeleteCategoryUI()
        {
            Console.Clear();
            Console.WriteLine("Delete Category");

            int id = ReadIntRequired("Id: ");
            categoryService.DeleteCategory(id);
            Console.WriteLine("Deleted.");
            Pause();
        }

        // MEMBER UI 

        private static void AddMemberUI()
        {
            Console.Clear();
            Console.WriteLine("Add Member");

            var m = new Member
            {
                FullName = ReadRequired("FullName: "),
                Email = ReadRequired("Email: "),
                PhoneNumber = ReadRequired("Phone: "),
                MembershipDate = ReadDateRequired("MemberDate (yyyy-MM-dd): "),
                IsActive = ReadYesNo("Active (y/n): ")
            };

            memberService.AddMember(m);
            Console.WriteLine("Saved.");
            Pause();
        }

        private static void UpdateMemberUI()
        {
            Console.Clear();
            Console.WriteLine("Update Member");

            int id = ReadIntRequired("Id: ");
            var old = memberService.GetMemberById(id);
            if (old is null) throw new Exception("Member not found.");

            old.FullName = ReadOptional("FullName: ", old.FullName);
            old.Email = ReadOptional("Email: ", old.Email);
            old.PhoneNumber = ReadOptional("Phone: ", old.PhoneNumber);
            old.MembershipDate = ReadDateOptional("MemberDate (yyyy-MM-dd): ", old.MembershipDate);
            old.IsActive = ReadYesNoOptional("Active (y/n): ", old.IsActive);

            memberService.UpdateMember(old);
            Console.WriteLine("Updated.");
            Pause();
        }

        private static void DeleteMemberUI()
        {
            Console.Clear();
            Console.WriteLine("Delete Member");

            int id = ReadIntRequired("Id: ");
            memberService.DeleteMember(id);
            Console.WriteLine("Deleted.");
            Pause();
        }

        //  TABLES 

        private static void PrintBooksTable(List<Book> books)
        {
            Console.WriteLine($"{"ID",-5} {"Title",-30} {"Author",-25} {"ISBN",-13} {"Year",-6} {"CatId",-6} {"Avail",-6}");
            Console.WriteLine(new string('-', 95));

            foreach (var b in books)
                Console.WriteLine($"{b.Id,-5} {b.Title,-30} {b.Author,-25} {b.ISBN,-13} {b.PublishedYear,-6} {b.CategoryId,-6} {(b.IsAvailable ? "Yes" : "No"),-6}");
        }

        private static void PrintCategoriesTable(List<Category> categories)
        {
            Console.WriteLine($"{"ID",-5} {"Name",-50} {"Description",-40}");
            Console.WriteLine(new string('-', 100));

            foreach (var c in categories)
                Console.WriteLine($"{c.Id,-5} {c.Name,-50} {c.Description,-40}");
        }

        private static void PrintMembersTable(List<Member> members)
        {
            Console.WriteLine($"{"ID",-5} {"FullName",-30} {"Email",-30} {"Phone",-15} {"MemberDate",-12} {"Active",-6}");
            Console.WriteLine(new string('-', 105));

            foreach (var m in members)
                Console.WriteLine($"{m.Id,-5} {m.FullName,-30} {m.Email,-30} {m.PhoneNumber,-15} {m.MembershipDate:yyyy-MM-dd,-12} {(m.IsActive ? "Yes" : "No"),-6}");
        }

        //  MENU BOX 

        private static void PrintMenuBox(string title, (string key, string text)[] rows)
        {
            int width = Math.Max(32, title.Length + 6);
            foreach (var r in rows)
                width = Math.Max(width, (r.key.Length + r.text.Length + 8));

            string top = "┌" + new string('─', width - 2) + "┐";
            string mid = "├" + new string('─', width - 2) + "┤";
            string bot = "└" + new string('─', width - 2) + "┘";

            Console.WriteLine(top);
            Console.WriteLine("│ " + title.PadRight(width - 4) + " │");
            Console.WriteLine(mid);

            foreach (var r in rows)
            {
                string line = $"{r.key}) {r.text}";
                Console.WriteLine("│ " + line.PadRight(width - 4) + " │");
            }

            Console.WriteLine(bot);
        }

        //  INPUT HELPERS 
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

        private static string ReadOptional(string label, string current)
        {
            Console.Write(label);
            var s = (Console.ReadLine() ?? "").Trim();
            return s.Length == 0 ? current : s;
        }

        private static int ReadInt()
        {
            var s = (Console.ReadLine() ?? "").Trim();
            return int.TryParse(s, out var v) ? v : 0;
        }

        private static int ReadIntRequired(string label)
        {
            while (true)
            {
                Console.Write(label);
                var s = (Console.ReadLine() ?? "").Trim();
                if (int.TryParse(s, out var v)) return v;
                Console.WriteLine("Invalid number.");
            }
        }

        private static int ReadIntOptional(string label, int current)
        {
            Console.Write(label);
            var s = (Console.ReadLine() ?? "").Trim();
            if (s.Length == 0) return current;
            return int.TryParse(s, out var v) ? v : current;
        }

        private static DateTime ReadDateRequired(string label)
        {
            while (true)
            {
                Console.Write(label);
                var s = (Console.ReadLine() ?? "").Trim();
                if (DateTime.TryParse(s, out var dt)) return dt;
                Console.WriteLine("Invalid date.");
            }
        }

        private static DateTime ReadDateOptional(string label, DateTime current)
        {
            Console.Write(label);
            var s = (Console.ReadLine() ?? "").Trim();
            if (s.Length == 0) return current;
            return DateTime.TryParse(s, out var dt) ? dt : current;
        }

        private static bool ReadYesNo(string label)
        {
            while (true)
            {
                Console.Write(label);
                var s = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                if (s == "y") return true;
                if (s == "n") return false;
                Console.WriteLine("Type y or n.");
            }
        }

        private static bool ReadYesNoOptional(string label, bool current)
        {
            Console.Write(label);
            var s = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
            if (s.Length == 0) return current;
            if (s == "y") return true;
            if (s == "n") return false;
            return current;
        }

        private static void Pause()
        {
            Console.WriteLine();
            Console.Write("Press Enter...");
            Console.ReadLine();
        }
    }
}


















