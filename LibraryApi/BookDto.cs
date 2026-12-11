using Biblioteket;

namespace LibraryApi
{
    public class BookDto
    {
        public string Title { get; }
        public string Author { get; }
        public bool IsLoaned { get; }
        public int Number { get; }

        public BookDto(int number, Book book)
        {
            Number = number;
            Title = book.Title;
            Author = book.Author;
            IsLoaned = book.IsLoaned;
        }
    }
}
