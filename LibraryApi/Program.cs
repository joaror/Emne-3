using Biblioteket;
using LibraryApi;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.

var app = builder.Build();

// Configure the HTTP request pipeline.

var Registry = new LoanRegistry();

//Registry.GetBooks()[0] = new Book("Hacket", "Ukjent");

app.MapGet("/boker", () =>
{
    var result = new List<BookDto>();
    for (int i = 0; i < Registry.Count; i++)
    {
        result.Add(new BookDto(i + 1, Registry.GetBooks()[i]));
    }
    return result;
});

app.MapPost("/boker/{number:int}/utlan", (int number) =>
{
    if (number < 1 || number > Registry.GetBooks().Count()) return Results.NotFound();
    Book book = Registry.GetBooks()[number - 1];
    if (!book.Lend()) return Results.Conflict("Boken er utlånt");
    return Results.NoContent();
});

app.MapPost("/boker", (CreateBookRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Title) ||
       string.IsNullOrWhiteSpace(request.Author))
        return Results.BadRequest("Tittel og forfatter må fylles ut.");

    Registry.AddBook(new Book(request.Title, request.Author));
    return Results.NoContent();

});

app.Run();

