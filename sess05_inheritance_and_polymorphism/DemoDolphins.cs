namespace sess05_inheritance_and_polymorphism
{
    public class DemoDolphin : Dolphin
    {
        static void Main(string[] args)
        {
            // Declare and instantiate a Dolphin object
            DemoDolphin flipper = new DemoDolphin();

            // Set the properties of the Dolphin instance
            flipper.food = "Fish"; // from the Animal class
            flipper.activity = "Dolphins swim"; // from the Animal class
            flipper.habitat = "Oceans and seas"; // from the Mammal class

            // Display the details of the DemoDolphin instance
            flipper.DisplayDolphinDetails();
        }

        private void DisplayDolphinDetails()
        {
            Console.WriteLine($"Details of the dolphin" +
                $"\n-----------------------------------------------------");
            this.Eat(food);
            Console.WriteLine($"Number of flippers: {Flippers}" +
                $"\nNumber of snouts: {Snout}" +
                $"\nNumber of blowholes: {Blowhole}" +
                $"\nNumber of fins: {Fins}");
            Console.Write("\nReproduction: ");
            MultiplyMammal("Dolphin");
            Console.Write("\nBehaviour: ");
            DisplayDolphinBehaviour();
            Console.WriteLine($"\n---------------------------------------------------------------------");
        }
    }

}