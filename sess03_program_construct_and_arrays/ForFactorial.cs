namespace sess03_program_construct_and_arrays
{
    /// <summary>
    /// Program to comute the Facorial of a number entered by the user using a for loop
    /// </summary>
    public class ForFactorial
    {
        static void Main (String [] args)
        {
            // Variables to be used in the program
            uint? userNum;
            ulong? factorial = 1lu;

            // Prompt the user for positive number whose factorial they would like to know
            Console.WriteLine("Please enter a number and iwill tell you its Factorial ->");
            userNum = uint.Parse(Console.ReadLine());

            for (uint n = 1; n <= userNum; factorial *= n++) ;// compute factorial using a for without a body

            // dispaly factorial
            Console.WriteLine($"\nThe factorial of {userNum} is {factorial}");
        }
    }
}
