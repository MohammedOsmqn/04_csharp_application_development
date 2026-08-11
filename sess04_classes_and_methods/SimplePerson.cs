using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sess04_classes_and_methods
{
    /// <summary>
    /// The simplePerson class will be used to create/instantiate Person objects and later
    /// inherited to create specialised classes
    /// </summary>
    public class SimplePerson
    {
        protected string names;
        protected DateTime birthDate;
        protected string gender;
        protected string nationality;


        public SimplePerson()
        {
            this.names = string.Empty; 
            this.birthDate = DateTime.MinValue;
            this.gender = string.Empty;
            this.nationality = string.Empty;
        }

        public string GetNames()
        {
            return names;
        }

        public void setNames(string names)
        {
            this.names = names;
        }
        /// <summary>
        /// Retrives/fetchs the person's date of birth
        /// </summary>
        /// <returns></returns>

        public DateTime GetBirthDate()
        {
            return this.birthDate;
        }

        public void SetGenders(string gender)
        {
            this.gender = gender;
        }

        public string GetNationality()
        {
            return this.nationality;
        }

        public void SetNationality(string nationality)
        {
            this.nationality = nationality;
        }

        public override string ToString()
        {
            return $"Person's Details" +
              $"\n-----------------------------------------" +
              $"\nName: {this.GetNames()}" +
              $"\nDate of Birth: {this.GetBirthdate()}" +
              $"\nGender: {this.GetGender()}" +
              $"\nNaitionality: {this.GetNationality()}" +
              $"\n------------------------------------------\n";
        }
           
       
            
        
    }
}
