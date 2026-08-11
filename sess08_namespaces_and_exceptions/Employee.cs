using sess07_properties_indexers_and_records;
using sess04_classes_and_methods;
using Sess07_properties_indexers_and_records;


namespace sess08_namespaces_and_exceptions

{

    /// <summary>

    /// This class will be used to create Employee objects with name, date of birth, gender, nationality, employee ID

    /// </summary>

    public class Employee : SimplerPerson

    {

        public uint EmpID { get; set; }

        public override string ToString()

        {

            return "EMPLOYEE DEAILS" +

                   "\n**************************************" +

                   $"\nEmployee ID: {this.EmpID}" +

                   $"\nName: {this.Name}" +

                   $"\nGender: {((this.Gender == 'M' || this.Gender == 'm') ? "Male" : "Female")}" +

                   $"\nBirth Date: {this.BirthDate:D}" +

                   $"\nNationality: {this.Nationality}";

        }

    }

    namespace Salary

    {

        class SalaryDetails

        {

            public double EmployeeSalary { get; set; }

            public override string ToString()

            {

                return $"Salary Amount: {this.EmployeeSalary:C}" +

                   "\n**************************************";

            }

        }

    }

}

