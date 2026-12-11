using Biblioteket;
using LibraryApi;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.

var app = builder.Build();

// Configure the HTTP request pipeline.

//app.UseHttpsRedirection();

var books = new List<Book>
        {
            new Book("Sult", "Knut Hamsun"),
            new Book("Et dukkehjem", "Henrik Ibsen")
        };

app.MapGet("/boker", () =>
{
    var result = new List<BookDto>();
    for (int i = 0; i < books.Count; i++)
    {
        result.Add(new BookDto(i + 1, books[i]));
    }
    return result;
});

app.MapPost("/boker/{number:int}/utlan", (int number) =>
{
    if (number < 1 || number > books.Count) return Results.NotFound();
    Book book = books[number - 1];
    if (!book.Lend()) return Results.Conflict("Boken er utlånt");
    return Results.NoContent();
});


app.Run();

