namespace sess10_generics_and_iterators
{
    /// <summary>
    /// Class that demonstrates how creating a generic class with constraints. 
    /// This class will accept a type parameter of type Person or its subclasses
    /// </summary>
    public class GenericWithConstraints<T> where T : Person
    {
        public List<T> genericPerson = new List<T>();
    }

    public class DemoGenericWithConstraints
    {
        static void Main(string[] args)
        {
            // Declare and instantiate a generic classes
            GenericWithConstraints<Student> student = new GenericWithConstraints<Student>();
            GenericWithConstraints<Staff> staff = new GenericWithConstraints<Staff>();
            //GenericWithConstraints<string> staff = new GenericWithConstraints<Staff>();

            // Prompt the user for the number of students 
            Console.WriteLine("How many students are in the class: ");
            int n, numOfPersons = int.Parse(Console.ReadLine());

            // TODO: Assignment prompt user for staff members

            try
            {
                // Read in the students details
                for (n = 0; n < numOfPersons; n++)
                {
                    Console.WriteLine($"Please enter the name of student {n + 1}");
                    string studentName = Console.ReadLine();
                    Console.WriteLine($"Enter {studentName}'s Date of Birth");
                    DateTime dob = DateTime.Parse(Console.ReadLine());
                    Console.WriteLine($"Enter {studentName}'s Gender: ");
                    char gender = Char.Parse(Console.ReadLine());
                    Console.WriteLine($"Enter {studentName}'s Email: ");
                    string email = Console.ReadLine();
                    Console.WriteLine($"Enter {studentName}'s Nationality: ");
                    string nationality = Console.ReadLine();
                    Console.WriteLine($"Enter {studentName}'s Student Number: ");
                    string studentNum = Console.ReadLine();
                    Console.WriteLine($"Enter the course {studentName} has enrolled for: : ");
                    string course = Console.ReadLine();
                    Console.WriteLine($"Enter {studentName}'s Current semester: ");
                    byte currentSem = byte.Parse(Console.ReadLine());

                    // Add the above details to the students list
                    student.genericPerson.Add(new Student(studentName, dob, gender, email, nationality, studentNum, course, currentSem));
                }

                foreach (Student std in student.genericPerson)
                {
                    Console.WriteLine(std);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception {ex.GetType().ToString().Replace("System.", "")}  ");
            }


        }
    }
}