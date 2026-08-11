namespace sess10_generics_and_iterators
{
    /// <summary>
    /// Class with a program to demonstrate how to work with a Generic class
    /// </summary>
    public class DemoGenericClass
    {
        static void Main(string[] args)
        {
            int n; // looping variable

            // Decalre value and instantiate using the generic class
            GenericClass<float> temps;
            GenericClass<string> computerGames;
            GenericClass<Person> person;

            int numOfItems;

            // Prompt the user for the number of temperatures they would like to store
            Console.WriteLine("How many temperatures would you wish to store: ");
            numOfItems = int.Parse(Console.ReadLine());

            // Instantiate the genericClass of temperatures
            temps = new(numOfItems);
            // Use a loop to read in the temps from the user
            for (n = 0; n < numOfItems; n++)
            {
                Console.WriteLine($"Please enter the value for temperature {n + 1}");
                temps.AddItem(float.Parse(Console.ReadLine()));
            }

            // display the temperatues entered by the user
            Console.WriteLine(temps);

            Console.WriteLine("Enter the number of games you wish to store");
            numOfItems = int.Parse(Console.ReadLine());

            computerGames = new(numOfItems);
            for (n = 0; n < numOfItems; n++)
            {
                Console.WriteLine($"Enter the game for position {n + 1}");
                computerGames.AddItem(Console.ReadLine());
            }

            Console.WriteLine(computerGames);

            // Promt the user for the number of people the user would like to store
            Console.WriteLine("How many people you would like to store");
            numOfItems = int.Parse(Console.ReadLine());

            person = new(numOfItems);

            // read in the details of the persons / peoples details
            for (n = 0; n < numOfItems; n++)
            {
                Console.WriteLine($"PLease enter the name of the person {n + 1}: ");
                string name = Console.ReadLine();

                Console.WriteLine($"Please enter {name}'s Date of Birth: ");
                DateTime dob = DateTime.Parse(Console.ReadLine());

                Console.WriteLine($"Please enter {name}'s Gender: ");
                char gender = Char.Parse(Console.ReadLine());

                Console.WriteLine($"Please enter {name}'s Nationality: ");
                string nationality = Console.ReadLine();

                Console.WriteLine($"Please enter {name}'s Email: ");
                string email = Console.ReadLine();

                // Create a new person and ad it to the list of people
                person.AddItem(new Person(name, dob, gender, email, nationality));

            }

            foreach (Person p in person)
            {
                Console.WriteLine(p);
            }
        }
    }
}