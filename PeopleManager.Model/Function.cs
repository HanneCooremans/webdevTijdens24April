namespace PeopleManager.Model
{
    public class Function
    {
        public int Id { get; set; }

        public required string Name { get; set; }

        public ICollection<Person> People { get; set; } = new List<Person>();
    }
}
