namespace sess08_namespaces_and_exceptions
{
    /// <summary>
    /// This class has aprogrram that demonstrates how to handle multiple exceptions
    /// </summary>
    public class MultipleExceptions
    {
        static void Main(string[] args)
        {
            byte numerator, denominator, quotient;
            try
            {
                // Prompt the user for the numerator and denominator
                Console.WriteLine("Please enter the numerator->");
                numerator = byte.Parse(Console.ReadLine());

                Console.WriteLine("Please enter the denominator->");
                denominator = byte.Parse(Console.ReadLine());
            }
        }
    }
}
