namespace sess12_advanced_csharp_concepts
{
    /// <summary>
    ///  This has a program that demonstrates assigning asingle anonymous method to a delegate
    /// </summary>
    public class SingleAnonymous
    {
        // Delegate declaration
        delegate void Display(string message, int num);

        static void Main(string[] args)
        {
            // Instantiate the Display delegate and assign it an anonymous inline method
            Display display = delegate (String message, int num)
        {
            Console.WriteLine(message, num);
        };

            // call/invoke the display delegate object
            display("Missing you x {0}!!!", 10);
        }
    }
}
