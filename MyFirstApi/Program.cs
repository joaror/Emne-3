using MyFirstAPI;
//chrome://vivaldi-webui/startpage?section=Speed-dials&background-color=#363536
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Serverer index.html og api.js fra wwwroot.
app.UseDefaultFiles(); // "/" gir index.html
app.UseStaticFiles();  // Serverer filene i wwwroot


// Vis først dette endepunktet alene, rett i nettleseren.
app.MapGet("/hei", () => "Hei fra C#");

// Denne listen lever så lenge API-et kjører.
var people = new List<Person>
{
    new Person { Id = 1, FirstName = "Per", LastName = "Hansen" },
    new Person { Id = 2, FirstName = "Pål", LastName = "Olsen" }
};

// Neste ledige ID. Brukes aldri på nytt, selv etter DELETE.
int nextId = 3;

// Svar-DTO: vi bestemmer selv hvilke opplysninger API-et sender ut.
app.MapGet("/personer", () =>
{
    var result = new List<PersonDto>();
    foreach (Person person in people)
        result.Add(new PersonDto(person));
    return result;
});

//app.MapGet("/personer/{id:int}", (int id) =>
//{
//    try
//    {
//        Person person = people.First(person => person.Id == id);
//        return Results.Ok(new PersonDto(person));
//    }
//    catch (Exception error)
//    {
//        app.Logger.LogError(error, "Kunne ikke hente person {Id}", id);
//        return Results.Problem("Noe gikk galt.");
//    }
//});



app.MapGet("/personer/{id:int}", (int id) =>
{
    Person? person = people.Find(person => person.Id == id);
    return person == null ? Results.NotFound() : Results.Ok(new PersonDto(person));
});

// Dataene fra klienten bindes til en DTO med riktig C#-type.
app.MapPost("/personer", (CreatePersonRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.FirstName) ||
        string.IsNullOrWhiteSpace(request.LastName))
        return Results.BadRequest("Fornavn og etternavn må fylles ut.");

    people.Add(new Person
    {
        Id = nextId++,
        FirstName = request.FirstName.Trim(),
        LastName = request.LastName.Trim()
    });

    // Ingen data returneres. Klienten gjør en ny GET etterpå.
    return Results.NoContent();
});

// PUT erstatter hele personen. Samme DTO som POST, fordi alle feltene sendes.
app.MapPut("/personer/{id:int}", (int id, CreatePersonRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.FirstName) ||
        string.IsNullOrWhiteSpace(request.LastName))
        return Results.BadRequest("Fornavn og etternavn må fylles ut.");

    Person? person = people.Find(person => person.Id == id);
    if (person == null) return Results.NotFound();

    person.FirstName = request.FirstName.Trim();
    person.LastName = request.LastName.Trim();
    return Results.NoContent();
});

// PATCH endrer bare feltene som er sendt med.
app.MapPatch("/personer/{id:int}", (int id, PatchPersonRequest request) =>
{
    Person? person = people.Find(person => person.Id == id);
    if (person == null) return Results.NotFound();

    if (!string.IsNullOrWhiteSpace(request.FirstName))
        person.FirstName = request.FirstName.Trim();
    if (!string.IsNullOrWhiteSpace(request.LastName))
        person.LastName = request.LastName.Trim();
    return Results.NoContent();
});

app.MapDelete("/personer/{id:int}", (int id) =>
{
    Person? person = people.Find(person => person.Id == id);
    if (person == null) return Results.NotFound();

    people.Remove(person);
    return Results.NoContent();
});

app.Run();