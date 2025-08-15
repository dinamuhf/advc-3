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
    }
}

