namespace sess09_event_delegates_and_collections

{

    /// <summary>

    /// This class has a program that demonstrates how to work ith multicast delegates

    /// </summary>

    // Declare the delegate outside the class

    public delegate void MulticastCalc(int num1, int num2);

    public class MulticastDelegate

    {

        static void AddNums(int num1, int num2)

        {

            Console.WriteLine($"{num1} + {num2} = {num1 + num2}");

        }

        static void SubtractNums(int num1, int num2)

        {

            Console.WriteLine($"{num1} - {num2} = {num1 - num2}");

        }

        static void MultiplyNums(int num1, int num2)

        {

            Console.WriteLine($"{num1} * {num2} = {num1 * num2}");

        }

        static void DivideNums(int num1, int num2)

        {

            Console.WriteLine((num1 > num2) ? $"{num1} / {num2} = {num1 / num2}" : $"{num2} / {num1} = {num2 / num1}");

        }

        static void GetRemainderNums(int num1, int num2)

        {

            Console.WriteLine($"{num1} % {num2} = {num1 % num2}");

        }

        static void Main(string[] args)

        {

            // Declare and instantiate the multicast delegate

            // Pass the first method

            MulticastCalc mathOperation = new(AddNums);

            mathOperation += SubtractNums;

            mathOperation += MultiplyNums;

            mathOperation += DivideNums;

            mathOperation += GetRemainderNums;

            // Prompt the user for the numbers to be used for the calculations

            Console.WriteLine("Please enter the first number to be used in the calculations: ");

            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Please enter the second number to be used in the calculations: ");

            int num2 = Convert.ToInt32(Console.ReadLine());

            // Perform and display the result of the various arithmetic operations

            mathOperation(num1, num2);

            // Remove the Multiply and modulus / remainder operations

            Console.WriteLine("\nRemoving the multiplication and remainder methods...");

            mathOperation -= MultiplyNums;

            mathOperation -= GetRemainderNums;

            // Perform and display the result of the various arithemtic operations

            mathOperation(num1, num2);



        }

    }

}

