namespace Sess07_properties_indexers_and_records

{

    /// <summary>

    /// This class will be used to create SimplerPerson objects with name, birthdate, gender, and nationality.

    /// </summary>

    public class SimplerPerson

    {

        /// <summary>

        /// Gets or Sets the name of the Person.

        /// </summary>

        public string Name { get; set; }

        /// <summary>

        /// Gets or Sets the date the person was born.

        /// </summary>

        public DateTime Birthdate { get; set; }

        /// <summary>

        /// Gets or Sets the person's gender.

        /// </summary>

        public string Gender { get; set; }

        /// <summary>

        /// Gets or Sets the person's Nationality.

        /// </summary>

        public string Nationality { get; set; }

        // Constructors

        /// <summary>

        /// sets a new instance of the SimplerPerson class with default values.

        /// </summary>

        public SimplerPerson()

        {

            this.Name = string.Empty;

            this.Birthdate = DateTime.MinValue;

            this.Gender = string.Empty;

            this.Nationality = string.Empty;

        }

        /// <summary>

        /// Sets a new instance of the SimplerPerson class with specified values.

        /// </summary>

        /// <param name="name">The Person's name.</param>

        /// <param name="birthdate">The Person's birthdate.</param>

        /// <param name="gender">The Person's gender.</param>

        /// <param name="nationality">The Person's nationality.</param>

        public SimplerPerson(string name, DateTime birthdate, string gender, string nationality)

        {

            this.Name = name;

            this.Birthdate = birthdate;

            this.Gender = gender;

            this.Nationality = nationality;

        }

        /// <summary>

        /// ToString method that shows the details of the person.

        /// </summary>

        /// <returns>The Name, date of birth, gender and nationality of the SimplerPerson.</returns>

        // Override ToString method to display the SimplerPerson's details

        public override string ToString()

        {

            return $"SimplerPerson's Details" +

                $"\n-----------------------------------------" +

                $"\nName: {Name}" +

                $"\nDate of Birth: {Birthdate}" +

                $"\nGender: {Gender}" +

                $"\nNationality: {Nationality}" +

                $"\n------------------------------------------\n";

        }

    }

    public class DemoSimplerperson
    {
        static void Main(string[] args)
        {
            // Declare and instantiate a SimplerPerson object
            SimplerPerson mybuddy = new SimplerPerson();

            // Prompt the user for the details of their friend or buddy
            Console.WriteLine("Please enter your buddy's name->");
            mybuddy.Name = Console.ReadLine();

            Console.WriteLine("Please enter your buddy's date of birth->");
            mybuddy.Birthdate = Convert.ToDateTime(Console.ReadLine()); // ✅ Corrected `BirthDate`

            Console.WriteLine("Please enter your buddy's GENDER using 'M' for male or 'F' for female ->");
            mybuddy.Gender = Console.ReadLine();

            //dispaly my buddies 
            Console.WriteLine("\nBuddy's Details:");
        }
           
    }

}
