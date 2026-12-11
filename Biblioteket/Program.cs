namespace Biblioteket
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Book[] books = new Book[3];
            //books[0] = new Book("Sult", "Knut Hamsun");
            //books[1] = new Book("Markens grøde", "Knut Hamsun");
            //books[2] = new Book("Et dukkehjem", "Henrik Ibsen");

            LoanRegistry Biblioteket = new();
            Biblioteket.AddBook(new Book("Sult", "Knut Hamsun"));
            Biblioteket.AddBook(new Book("Markens grøde", "Knut Hamsun"));
            Biblioteket.AddBook(new Book("Et dukkehjem", "Henrik Ibsen"));
            //Biblioteket.GetBooks();
            Biblioteket.Lend(0);
            //Biblioteket.GetBooks();

            foreach (var book in Biblioteket.GetBooks())
            {
                //book.Lend();
                Console.WriteLine(book.IsLoaned);
            }
        }

        public class LoanRegistry
        {
            private readonly List<Book> _books = new List<Book>();
            public int Count => _books.Count;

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



        public class Book
        {
            readonly string Title;
            readonly string Author;
            public Boolean IsLoaned { get; private set; }

            public Book(string title, string author)
            {
                if (String.IsNullOrWhiteSpace(title))
                {
                    throw new ArgumentException("Tittel mangler.", nameof(title));
                }

                if (String.IsNullOrWhiteSpace(author))
                {
                    throw new ArgumentException("Forfatter mangler.", nameof(author));
                }

                Title = title;
                Author = author;
            }

            public Boolean Lend()
            {
                if (IsLoaned)
                {
                    return false;
                }
                else
                {
                    IsLoaned = true;
                    return true;
                }
            }

            public Boolean Return()
            {
                if (IsLoaned)
                {
                    IsLoaned = false;
                    return true;
                }
                else
                {
                    return false;
                }
            }

            public string AsText => $"{Title} - {Author}";

        }
    }
}
