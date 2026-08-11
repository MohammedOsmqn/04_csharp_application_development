namespace sess10_generics_and_iterators
{
    public class Student : Person
    {
        public string StudentNo { get; set; }
        public string Course { get; set; }

        public byte currentSem { get; set; }

        public Student() : base()
        {
            this.StudentNo = string.Empty;
            this.Course = string.Empty;
            this.currentSem = 1;

        }

        public Student(string names, DateTime dob, char gender, string email, string nationality, string studentNo, string Course
            , byte currentSem)
        {
            this.StudentNo = studentNo;
            this.Course = Course;
            this.currentSem = currentSem;

        }

        /// <summary>
        /// creates/initialises anew instance of the <see cref="person"/>class with the specified details
        /// </summary>
        /// <returns></returns>

        // Override ToString method
        public override string ToString()
        {
            return $"Person's Details" +
                   $"\n----------------------------------------" +
                   $"\nName: {this.Name}" +
                   $"\nDate of Birth: {this.Birthdate.ToShortDateString()}" +
                   $"\nCurrent Semester: {this.currentSem}" +
                   $"\nEmail: {this.Email}" +
                   $"\nGender: {this.Gender}" +
                   $"\nCourse: {this.Course}" +
                   $"\nNationality: {this.Nationality}" +
                   $"\n----------------------------------------\n";
        }
    }


}