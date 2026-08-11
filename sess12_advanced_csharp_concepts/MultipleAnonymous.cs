namespace sess12_advanced_csharp_concepts
{
    /// <summary>
    /// Class with a program to demonstrate how to work with multiple anonymous method using a delegates.
    /// </summary>
    

    // Delegate declaration
    delegate void Dispaly();
    public class MultipleAnonymous
    {
        static void Main(string[] args)
        {
            // Instantiate the display delegate with a single anonymous method
            Dispaly disp = delegate
            {
                Console.WriteLine("Inside the first anonymous method!!");
            };

            // Add the 2nd anonymous method to the delegate
            disp += delegate
            { Console.WriteLine("Inside the second anonymous method!!"); ; };

            // Promptthe user for their name
            Console.WriteLine("Please enter your name ->");
            String username = Console.ReadLine();

            //Add the 3rd anonymous method to the delegate
            disp += delegate
            { Console.WriteLine($"hello {username} from the 3rd anonymous method!!"); };

            //call/invoke the delegate
            disp();
        }

    }
}
