namespace sess06_abstract_classes_and_interfaces
{
    /// <summary>
    /// Program that creates and instantiates instances of the Scalene Triangle and Right Angled Triangle
    /// using the dimensions provided as whole numbers (integers).
    /// </summary>
    public class DemoTriangle
    {
        static void Main(string[] args)
        {
            // Prompt user for Scalene Triangle dimensions
            Console.WriteLine("Enter the dimensions for the Scalene Triangle:");
            Console.Write("SideA: ");
            int scaleneSideA = int.Parse(Console.ReadLine());

            Console.Write("SideB: ");
            int scaleneSideB = int.Parse(Console.ReadLine());

            Console.Write("SideC: ");
            int scaleneSideC = int.Parse(Console.ReadLine());

            // Create a Scalene Triangle instance
            ScaleneTriangle scaleneTriangle = new ScaleneTriangle(scaleneSideA, scaleneSideB, scaleneSideC);

            // Prompt user for Right Angled Triangle dimensions
            Console.WriteLine("\nEnter the dimensions for the Right-Angled Triangle:");
            Console.Write("Side 1 (perpendicular): ");
            int rightAngleSide1 = int.Parse(Console.ReadLine());

            Console.Write("Side 2 (perpendicular): ");
            int rightAngleSide2 = int.Parse(Console.ReadLine());

            Console.Write("Hypotenuse: ");
            int rightAngleHypotenuse = int.Parse(Console.ReadLine());

            // Create a Right-Angled Triangle instance
            RightAngledTriangle rightAngledTriangle = new RightAngledTriangle(rightAngleSide1, rightAngleSide2, rightAngleHypotenuse);

            // Display the dimensions of both triangles
            Console.WriteLine("\nDisplaying Triangle Dimensions:");
            scaleneTriangle.DisplayDimensions();
            rightAngledTriangle.DisplayDimensions();
        }
    }

    // Base Triangle class
    public abstract class Triangle : Shape
    {
        public int SideA { get; set; }
        public int SideB { get; set; }
        public int SideC { get; set; }

        protected Triangle(int sideA, int sideB, int sideC)
        {
            SideA = sideA;
            SideB = sideB;
            SideC = sideC;
        }

        public abstract void DisplayDimensions();
    }

    // Scalene Triangle class
    public class ScaleneTriangle : Triangle
    {
        public ScaleneTriangle(int sideA, int sideB, int sideC)
            : base(sideA, sideB, sideC) { }

        public override void DisplayDimensions()
        {
            Console.WriteLine($"Scalene Triangle: SideA = {SideA}, SideB = {SideB}, SideC = {SideC}");
        }
    }

    // Right-Angled Triangle class
    public class RightAngledTriangle : Triangle
    {
        public RightAngledTriangle(int sideA, int sideB, int sideC)
            : base(sideA, sideB, sideC) { }

        public override void DisplayDimensions()
        {
            Console.WriteLine($"Right-Angled Triangle: SideA = {SideA}, SideB = {SideB}, SideC = {SideC}");
        }
    }
}
