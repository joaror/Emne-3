namespace Biblioteket
{
    public class LoanRegistry
    {
        private readonly List<Book> _books = new List<Book>();
        public int Count => _books.Count;

        //    private List<Book> books = new List<Book>
        //{
        //    new Book("Sult", "Knut Hamsun"),
        //    new Book("Et dukkehjem", "Henrik Ibsen")
        //};


        public void AddBook(Book book)
        {
            _books.Add(book);
        }

        public Book[] GetBooks()
        {
            return _books.ToArray();

            //foreach (var book in _books)
            //{
            //    //book.Lend();
            //    Console.WriteLine(book.IsLoaned);
            //}


        }

        public bool Lend(int number)
        {
            if (!_books[number].IsLoaned)
            {
                _books[number].Lend();
                return true;
            }
            else
            {
                return false;
            }
        }
    }
    //internal partial class Program
    //{
    //}
}
