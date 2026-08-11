namespace sess04_classes_and_methods
{
    /// <summary>
    /// Program to demonstrate passing values by reference using the out keyboard 
    /// </summary>
    public class OutParameter
    {
        static void Depreciation(out int value)
        {
            value = 40000;
            int dep = value * 20 / 100;
            int amount = value - dep;
            // Display the depreciation amount and final value of the item
            Console.WriteLine($"Depreciation amount : {dep}" + $"\nReduced value after depreciation: {amount}");
        }


        static void Main(string[] args)
        {
            int value;
            Depreciation(out value);
        }
    }
}
