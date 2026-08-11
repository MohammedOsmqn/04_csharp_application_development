
using sess08_namespaces_and_exceptions;
using System;

using System.Collections.Generic;

using System.Linq;

using System.Text;

using System.Threading.Tasks;

namespace sess09_event_delegates_and_collections

{

    public class DictionaryInitialiser

    {

        static void Main(string[] args)

        {

            // Declare, instantiate and initialise a generic dictionary of employees

            Dictionary<uint, Employee> empDictionary = new Dictionary<uint, Employee>()

            {

                {1,

                    new Employee

                    {

                        EmpID = 1005,

                        Name = "Clarion Madiba",

                        BirthDate = Convert.ToDateTime("03-02-1989"),

                        Gender = 'F',

                        Nationality = "Canadian"

                    }

                },

                {2,

                    new Employee

                    {

                        EmpID = 1007,

                        Name = "James Anderson",

                        BirthDate = DateOnly.Parse("02-01-2001"),

                        Gender = 'M',

                        Nationality = "French"

                    }

                },

                {3,

                    new Employee

                    {

                        EmpID = 1008,

                        Name = "Emily Bernard",

                        BirthDate = DateOnly.Parse("03-04-1999"),

                        Gender = 'F',

                        Nationality = "Nigerian"

                    }

                }

            };

            //Add a new employee

            empDictionary.Add(4, new Employee

            {

                EmpID = 1009,

                Name = "John Mathiukure",

                BirthDate = DateOnly.Parse("08-08-1988"),

                Gender = 'M',

                Nationality = "Kenyan"

            });

            // Display the number of keys in the employee dictionary and their values

            Console.WriteLine($"The employee dictionary has {empDictionary.Count} keys and they are: ");

            foreach (var key in empDictionary.Keys)

            {

                Console.WriteLine($"Key: {key}");

            }

            // Display the details of the employees in the empDictionary

            foreach (var details in empDictionary.Values)

            {

                Console.WriteLine(details.ToString());

                Console.WriteLine("\n****************************************");

            }

        }

    }

}

