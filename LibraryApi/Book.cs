namespace Biblioteket
{
    public class Book
    {


        public string Title { get; }
        public string Author { get; }
        public bool IsLoaned { get; private set; }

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

        public bool Lend()
        {
            if (IsLoaned) return false;

            IsLoaned = true;
            return true;
        }

        public bool Return()
        {
            if (!IsLoaned) return false;

            IsLoaned = false;
            return true;
        }

        public string AsText => $"{Title} - {Author}";

    }
}

