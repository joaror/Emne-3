namespace MyFirstAPI
{
    public class Person
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        private string Password { get; set; } = "";
    }
}
