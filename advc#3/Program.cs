using System;
using System.Collections.Generic;

namespace advc_3
{
    internal class Program
    {
  public static void Main(string[] args)
            {
                // Create a new book instance
                Book book = new Book("978-3-16-148410-0", "C# Programming Basics", new string[] { "John Doe", "Jane Smith" }, new DateTime(2023, 10, 1), 29.99m);
                // Display book information
                Console.WriteLine(book.ToString());
                // Use BookFunctions to get specific details
                Console.WriteLine($"Title: {BookFunctions.GetTitle(book)}");
                Console.WriteLine($"Authors: {BookFunctions.GetAuthors(book)}");
                Console.WriteLine($"Price: {BookFunctions.GetPrice(book)}");
        }
        #region 1
        public class Book
        {
            public string ISBN { get; set; }
            public string Title { get; set; }
            public string[] Authors { get; set; }
            public DateTime PublicationDate { get; set; }
            public decimal Price { get; set; }

            // Constructor
            public Book(string _ISBN, string _Title, string[] _Authors, DateTime _PublicationDate, decimal _Price)
            {
                ISBN = _ISBN;
                Title = _Title;
                Authors = _Authors;
                PublicationDate = _PublicationDate;
                Price = _Price;
            }

            // ToString Method
            public override string ToString()
            {
                return $"ISBN: {ISBN}\n" +
                       $"Title: {Title}\n" +
                       $"Authors: {string.Join(", ", Authors)}\n" +
                       $"Publication Date: {PublicationDate.ToShortDateString()}\n" +
                       $"Price: {Price:C}";
            }
        }

        public class BookFunctions
        {
            public static string GetTitle(Book B)
            {
                return B.Title;
            }

            public static string GetAuthors(Book B)
            {
                return string.Join(", ", B.Authors);
            }

            public static string GetPrice(Book B)
            {
                return B.Price.ToString("C");
            }
            
        }
        #endregion

        #region 2

// ==================== Book Class ====================
public class Book1
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string[] Authors { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }

        public Book1(string _ISBN, string _Title, string[] _Authors, DateTime _PublicationDate, decimal _Price)
        {
            ISBN = _ISBN;
            Title = _Title;
            Authors = _Authors;
            PublicationDate = _PublicationDate;
            Price = _Price;
        }

        public override string ToString()
        {
            return $"{Title} - {ISBN} - {Price:C}";
        }
    }

    // ==================== BookFunctions Class ====================
    public class BookFunctions1
    {
        public static string GetTitle(Book b)
        {
            return b.Title;
        }

        public static string GetAuthors(Book b)
        {
            return string.Join(", ", b.Authors);
        }

        public static string GetPrice(Book b)
        {
            return b.Price.ToString();
        }
    }

    // ==================== LibraryEngine Class ====================
    public delegate string BookDelegate(Book b);

    public class LibraryEngine
    {
        public static void ProcessBooks1(List<Book> blist, BookDelegate fPtr)
        {
            foreach (Book b in blist)
            {
                Console.WriteLine(fPtr(b));
            }
        }

        public static void ProcessBooks(List<Book> blist, Func<Book, string> fPtr)
        {
            foreach (Book b in blist)
            {
                Console.WriteLine(fPtr(b));
            }
        }
    }

    // ==================== Program Class ====================
    public class Program1
    {
        public static void Main()
        {
            // Create book list
            List<Book> books = new List<Book>
        {
            new Book("111", "C# Basics", new[] { "Ali", "Omar" }, new DateTime(2023, 5, 1), 150),
            new Book("222", "Advanced C#", new[] { "Sara" }, new DateTime(2022, 8, 10), 200)
        };

            Console.WriteLine("===== 1. User Defined Delegate =====");
            BookDelegate del1 = new BookDelegate(BookFunctions.GetTitle);
            LibraryEngine.ProcessBooks1(books, del1);

            Console.WriteLine("\n===== 2. Built-in Delegate (Func) =====");
            LibraryEngine.ProcessBooks1(books, BookFunctions.GetAuthors);

            Console.WriteLine("\n===== 3. Anonymous Method =====");
            LibraryEngine.ProcessBooks1(books, delegate (Book b)
            {
                return b.ISBN;
            });

            Console.WriteLine("\n===== 4. Lambda Expression =====");
            LibraryEngine.ProcessBooks1(books, b => b.PublicationDate.ToShortDateString());
        }
    }
        #endregion

    }
}

