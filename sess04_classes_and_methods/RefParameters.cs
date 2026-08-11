namespace sess04_classes_and_methods
{
    /// <summary>
    /// Program to demonstrate passign parameters by reference using the out keywod.
    /// </summary>
    public class RefParameters

    {
        static void Calculate(ref int num1, ref int num2)
        {
            // reduce value of num1 by half
            num1 /= 2;
            //double value 2
            num2 *=2;
        }

        static void Main(string[] args)
        {
            // prompt the user for the value of num1
            Console.WriteLine("Please enter a number and i'll have it for you ->");
            int num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Please enter a number and i'll double it for you ->");
            int num2 = int.Parse(Console.ReadLine());

            // Display the values of num1 and num2 before method call
            Console.WriteLine($"The value before method invocation are:"+$"\num1 : {num1}\num2: {num2}");
            //Invoke the calculate method
            Calculate(ref num1, ref num2);
            // Display the values of num1 and num2 after method call
            Console.WriteLine($"The value of invocation are:" + $"\num1 : {num1}\num2: {num2}");

        }
    }
}
