namespace sess10_generics_and_iterators
{
    public class Staff : Person
    {
        public string staffID { get; set; }

        public DateTime EmploymentDate { get; set; }

        public string jobtitle { get; set; }

        public string phoneNo { get; set; }

    

    public Staff() 
        {
            this.staffID = string.Empty;
            this.EmploymentDate = DateTime.MinValue;
            this.jobtitle = string.Empty;
            this.phoneNo = string.Empty;
        }
        public Staff(string name, DateOnly dob, char gender, string email, string nationality, string staffid, DateTime empDate, string jobTitle, string phonenum) 
        {
            this.staffID = staffid;
            this.EmploymentDate =DateTime.MinValue;
            this.jobtitle = jobTitle;
            this.phoneNo = phonenum;
        }

        public override string ToString()
        {
            return "STAFF DEAILS" +
                   "\n**************************************" +
                   $"\nName: {this.Name}" +
                   $"\nGender: {((this.Gender == 'M' || this.Gender == 'm') ? "Male" : "Female")}" +
                   $"\nEmail: {this.Email}" +
                   $"\nNationality: {this.Nationality}" +
                   $"\nStaff ID: {this.staffID}" +
                   $"\nJob Title: {this.jobtitle}" +
                   $"\nDate Of Employment: {this.EmploymentDate}" +
                   $"\nStaff Phone Number: {this.phoneNo}" +
                   "\n**************************************";
        }
    }
}