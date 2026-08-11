namespace Sess07_properties_indexers_and_records
{
    /// <summary>
    /// Represents a person with basic details such as name, age, email
    /// </summary>
    /// <param name="Name">The persons full name.</param>
    /// <param name="Age">The persons age.</param>
    /// <param name="Email">The persons email address.</param>
    public record Person(string Name, byte Age, string Email)
    {
        /// <summary>
        /// Returns a formatted string containing the persons details.
        /// </summary>
        /// <returns>A formatted string containing the persons details</returns>
        public override string? ToString()
        {
            return "PERSON DETAILS" +
                   "\n********************************************" +
                   $"\nName: {Name}" +
                   $"\nAge: {Age}" +
                   $"\nEmail: {Email}" +
                   "\n********************************************";
        }

        public record Student(string Name, byte Age, string Email, string StudentID, char Gender, DateTime EnrollDate)
        {
            public override string ToString()
            {
                return $"Student's Details" +
                   "\n********************************************" +
                   $"\nName: {Name}" +
                   $"\nAge: {Age}" +
                   $"\nEmail: {Email}" +
                   $"\nStudentID: {StudentID}"+
                   $"\nGender: {((Gender == 'M'|| Gender == 'm')? "Male":"Female")}"+
                   $"\nEnrollment Date: {EnrollDate:yyyy-MM-dd}"+

                   "\n********************************************\n";
            }
         
        }
        public class RecordsDemo
        {
            static void Main(string[] args)
            {
                // Declare and initialise a Person record
                Person person = new Person("Ahmed", 18, "ahmed@email.com");
                // Display the person's details
                Console.WriteLine(person);

                // Declare and initialise a Student record
                Student s1 = new Student("Tiha", 16, "tiha@email.com", "s001", 'F', new DateTime(2022, 05, 22));
                var s2 = new Student(
                    Name: "James Kamau",
                    Age: 20,
                    Email: "j.kamau@edulink.com",
                    StudentID: "s002",
                    Gender: 'M',
                    EnrollDate: new DateTime(2023, 9, 1)
                    );

                // Display the students details
                //Console.Writeline(s1 + "" + s2);
                Console.WriteLine(s1);
                Console.WriteLine(s2);

                // update the details student2
                var updateS2 = s2 with { Age = 21, Email = "Kamau@email.com" };
                // display the modified details
                Console.WriteLine($"Modified student details:\n{updateS2}");
            }
        }
    }
}