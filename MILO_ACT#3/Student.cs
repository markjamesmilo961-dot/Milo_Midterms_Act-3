namespace StudentRegistration
{
    // Student inherits Name from Person.
    public class Student : Person
    {
        // Private setter: the ID can only be set by the constructor.
        public string StudentId { get; private set; }
        public string Course { get; set; }

        public Student(string studentId, string name, string course) : base(name)
        {
            StudentId = studentId;
            Course = course;
        }

        // Polymorphism: replaces the Person version.
        public override string GetSummary()
        {
            return $"{StudentId} - {Name} - {Course}";
        }
    }
}
