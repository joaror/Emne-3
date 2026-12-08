namespace MyFirstAPI
{
    public class PersonDto
    {
        public int Id { get; }
        public string FirstName { get; }
        public string LastName { get; }

        public PersonDto(Person person)
        {
            Id = person.Id;
            FirstName = person.FirstName;
            LastName = person.LastName;
        }
    }
}

