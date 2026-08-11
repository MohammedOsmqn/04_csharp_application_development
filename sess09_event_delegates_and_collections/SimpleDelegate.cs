namespace sess09_event_delegates_and_collections
{

    /// <summary>
    /// This class has a program to demonstrate working with a simple delegate
    /// </summary>

    // Declare a delegate outside the class
    public delegate int Calculation(int num1, int num2);
    public class SimpleDelegate
    {
        // class methods 

        static int AddNums(int num1, int num2) {return num1 + num2;  }

        static int MultiplyNums(int num1, int num2) { return num1 + num2; }

        static int SubtractNums(int num1, int num2) { return num1 - num2; }

        static void Main(string[] args)
        {
            // Declare and initialise values to be used in the program 
            int val1 = 5, val2 = 6;

            // Declare for the class methods
            Calculation addDelegate, proDelegate, subtDelegate;
            // Instantiate the above delegates
            addDelegate = new Calculation(AddNums);
            proDelegate = new Calculation(MultiplyNums);
            subtDelegate = new Calculation(SubtractNums);

            // Invoke the respective methods using their delegates
            Console.WriteLine($"Sum of {val1} + {val2} = {addDelegate(val1, val2)}");
            Console.WriteLine($"Product of {val1} x {val2} = {proDelegate(val1, val2)}");
            Console.WriteLine($"Diffrence of {val1} - {val2} = {subtDelegate(val1, val2)}");
        }
    }
}
