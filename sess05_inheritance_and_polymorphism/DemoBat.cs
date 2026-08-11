namespace sess05_inheritance_and_polymorphism
{
    /// <summary>
    /// Program to demonstrate inheritance and object instantiation.
    /// </summary>
    public class DemoBat : Bat
    {
        static void Main(string[] args)
        {
            // Declare and instantiate a Bat object 
            DemoBat batman = new DemoBat();

            // Set the properties of the Bat instance
            batman.food = "Insects"; // from the Animal class
            batman.activity = "Bats are nocturnal"; // from the Animal class
            batman.habitat = "Bat cave in Gotham"; // from the Mammal class

            // Display the details of the DemoBat instance
            batman.DisplayBatDetails();
        }

        private void DisplayBatDetails()
        {
            Console.WriteLine($"Details of the bat" +
                $"\n-----------------------------------------------------");
            this.Eat(food);
            Console.WriteLine($"Number of wings: {Wings}" +
                $"\nNumber of legs: {Legs}" +
                $"\nNumber of ears: {Ears}");
            Console.Write("\nReproduction: ");
            MultiplyMammal("Bat");
            Console.Write("\nBehaviour: ");
            DisplayBatBehaviour();
            Console.WriteLine($"\n---------------------------------------------------------------------");
        }
    }

}
