namespace sess12_advanced_csharp_concepts
{
    // Continuation of the Geometry class
    public abstract partial class Geometry
    {
        public virtual double CalcVolume(float side) { return 0.0d; }
    }

    public class Cube : Geometry
    {
        public override float CalcArea(float value)
        {
            return (float)(Math.Pow(value, 2) * 6);
        }

        /*public override double CalcVolume(float side)
        {
            return Math.Pow(side, 3);
        }*/

        // using lambda notation
        public override double CalcVolume(float side) => Math.Pow(side, 3);

        static void Main(string[] args)
        {
            // Prompt the user for the dimensions of the cube
            Console.WriteLine("Enter the length of the cube: ");
            float userInput = float.Parse(Console.ReadLine());

            // Declare and instantiate a new cube obejct
            Cube cube = new Cube();

            Console.WriteLine(
                "CUBE DETAILS" +
                $"\nSide dimension: {userInput}m" +
                $"\nSurface Area: {cube.CalcArea(userInput):0.000} m^2" +
                $"\nVolume: {cube.CalcVolume(userInput):0.000}m^3"
                );

            /*Console.WriteLine($"Area of cube: {cube.CalcArea(userInput)}");
            Console.WriteLine($"Volume of cube: {cube.CalcVolume(userInput)}");*/

        }

    }
}