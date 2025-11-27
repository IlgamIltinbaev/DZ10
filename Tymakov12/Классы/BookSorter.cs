using BookClass;
namespace SorterClass
{
    public delegate int BookComparison(Book a, Book b);
    public class BookCollection
    {
        private Book[] books;
        public BookCollection(Book[] books) => this.books = books;
        public void Sort(BookComparison comparison)
        {
            Array.Sort(books, (a, b) => comparison(a, b));
        }
        public void PrintBooks()
        {
            foreach (var book in books)
                Console.WriteLine($"{book.Title} by {book.Author} ({book.Publisher})");
        }
    }
}