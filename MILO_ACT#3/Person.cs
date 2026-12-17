namespace StudentRegistration
{
    // Base class for any person.
    public class Person
    {
        public string Name { get; set; }

        public Person(string name)
        {
            Name = name;
        }

        public virtual string GetSummary()
        {
            return Name;
        }
    }
}
