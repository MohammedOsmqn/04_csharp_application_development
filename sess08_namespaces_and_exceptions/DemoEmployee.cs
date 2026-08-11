using sess04_classes_and_methods;
using sess07_properties_indexers_and_records;

namespace sess08_namespaces_and_exceptions
{
    /// <summary>
    /// Class with a program to demonstrate namespaces from the same project / nested namespaces
    /// </summary>
    public class DemoEmployee
    {
        static void Main(string[] args)
        {
            // Declare and instantiate an EMployee Object
            Employee employee = new Employee();

            // Prompt the user for the employee's details
            Console.WriteLine(@"Please enter the employee's Name: ");
            employee.Name = Console.ReadLine();

            // Prompt the user for the employee id
            Console.WriteLine($"Please enter {employee.Name}'s ID: ");
            employee.EmpID = uint.Parse(Console.ReadLine());

            // Prompt the user for their gender
            Console.WriteLine($"Please enter {employee.Name}'s gender (M or F): ");
            employee.Gender = char.Parse(Console.ReadLine());

            // Prompt the user to enter the employees nationality
            Console.WriteLine($"Please enter {employee.Name}'s nationality: ");
            employee.Nationality = Console.ReadLine();

            // Prompt the user for the employees birth date
            Console.WriteLine($"Please enter {employee.Name}'s date of birth: ");
            employee.BirthDate = DateOnly.Parse(Console.ReadLine());

            // Declare and instantiate the salary class from the nested namespace
            SalaryDetails EmployeeSalary = new SalaryDetails();
            Console.WriteLine($"Please Enter {employee.Name}'s salary: ");
            EmployeeSalary.EmployeeSalary = double.Parse(Console.ReadLine());

            // DIsplay the employee and their salary details
            Console.WriteLine(employee.ToString());
            Console.WriteLine(EmployeeSalary.ToString());

        }
    }
}