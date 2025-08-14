using Assignment_04Adv.Part_01;

namespace Assignment_04Adv
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>
        {
            new Book("123", "C# Programming",
                   new string[] {"John Doe", "Jane Smith"},
                   DateTime.Now, 29.99m),
            new Book("456", "Advanced C#",
                   new string[] {"Alice Johnson"},
                   DateTime.Now.AddDays(-100), 39.99m)
        };

            // Using method references
            LibraryEngine.ProcessBooks(books, BookFunctions.GetTitle);
            LibraryEngine.ProcessBooks(books, BookFunctions.GetAuthors);
            LibraryEngine.ProcessBooks(books, BookFunctions.GetPrice);

            // Using anonymous method
            LibraryEngine.ProcessBooks(books, delegate (Book b) { return b.ISBN; });

            // Using lambda expression
            LibraryEngine.ProcessBooks(books, b => b.PublicationDate.ToShortDateString());

            // Using ToString()
            LibraryEngine.ProcessBooks(books, b => b.ToString());
        }
    }
}
