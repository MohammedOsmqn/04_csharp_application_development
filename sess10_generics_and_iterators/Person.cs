namespace sess10_generics_and_iterators
{
    /// <summary>
    /// Retrives (gets) or assigns(sets) the persons full name
    /// </summary>
    public class Person
    {
        public string Name { get; set; }
        public DateTime Birthdate { get; set; }
        public char Gender { get; set; }
        public string Email { get; set; }
        public string Nationality { get; set; }

        // Default constructor
        public Person()
        {
            this.Name = string.Empty;
            this.Birthdate = DateTime.MinValue;
            this.Gender = 'M';
            this.Email = string.Empty;
            this.Nationality = string.Empty;
        }

        /// <summary>
        /// Creates/initialises a new instance of the <see cref="cref="Person"/>
        /// </summary>
        /// <param name="name"></param>
        /// <param name="dob"></param>
        /// <param name="gender"></param>
        /// <param name="email"></param>
        /// <param name="nationality"></param>
        // Parameterized constructor
        public Person(string name, DateTime dob, char gender, string email, string nationality)
        {
            this.Name = name;
            this.Birthdate = dob;
            this.Gender = gender;
            this.Email = email;
            this.Nationality = nationality;
        }

        // Override ToString method
        public override string ToString()
        {
            return $"Person's Details" +
                   $"\n----------------------------------------" +
                   $"\nName: {this.Name}" +
                   $"\nDate of Birth: {this.Birthdate.ToShortDateString()}" +
                   $"\nGender: {this.Gender}" +
                   $"\nEmail: {this.Email}" +
                   $"\nNationality: {this.Nationality}" +
                   $"\n----------------------------------------\n";
        }
    }
}