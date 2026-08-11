namespace sess04_classes_and_methods
{
    /// <summary>
    ///  Program to demonstarte instantiating an object and calling/invoking its method
    /// </summary>
    public class DemoRightAngledTriangle
    {
        static void Main(String[] args)
        {
            // Prompt the user for thr dimensions of the right angle triangle
            Console.WriteLine("Please enter the base of the right angle triangle ->");
            byte @base = byte.Parse(Console.ReadLine());
            Console.WriteLine("Please enter the height of the right angle triangle ->");
            byte height = byte.Parse(Console.ReadLine());

            // Declare and instantiate a right angle tiangle using the above dimensions
            RightAngledTriangle trl = new RightAngledTriangle(height:height, @base:@base);

            //Invoke the triangle's Tostring method to dispaly its dimensions
            Console.WriteLine(trl.ToString());

        }
    }
}
