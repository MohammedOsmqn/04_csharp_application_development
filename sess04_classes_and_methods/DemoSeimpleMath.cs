namespace sess04_classes_and_methods
{
    /// <summary>
    /// Program to demonstrate the overload methods in the SimpleMath class.
    /// </summary>
    public class DemoSeimpleMath
    {
        static void Main(String[] args)
        {
            // Variables to be used in the program
            int firstNum, secondNum;
            long total;
            int[] scores = { 45, 35, 65, 55, 85, 45 };

            // Prompt the user for the number to be added
            Console.WriteLine("Please enter the first number to be added ->");
            firstNum = int.Parse(Console.ReadLine());
            Console.WriteLine("Please enter the second number to be added ->");
            secondNum = int.Parse(Console.ReadLine());
            Console.WriteLine("Please enter the third number to be added ->");
            var thirdNum = int.Parse(Console.ReadLine());

            //Calculate and dispaly the sum of the above variables
            // Calculate and display the sum of the above variables
            total = SimpleMath.AddNums(firstNum, secondNum);
            Console.WriteLine($"The sum of {firstNum} + {secondNum} = {total}");
            Console.WriteLine($"The sum of {firstNum} + {secondNum} + {thirdNum} = " +
                              $"{SimpleMath.AddNums(firstNum, secondNum, thirdNum)}");

            Console.Write("The sum of ");
            for (uint n = 0; n < scores.Length; n++)
            {
                if (n < scores.Length - 1)
                    Console.Write($"{scores[n]}, ");
                else
                    Console.Write($"and {scores[n]}.");
            }

            Console.WriteLine($" is {SimpleMath.AddNums(scores)}");

            // Demonstrate passing arguments by named parameters
            Console.WriteLine("Passing values by parameter name");
            Console.WriteLine($"The sum of {firstNum} + {secondNum} + {thirdNum} = " +
                              $"{SimpleMath.AddNums(num3: thirdNum, num1: firstNum, num2: secondNum)}");
        }



    }
    }
}
