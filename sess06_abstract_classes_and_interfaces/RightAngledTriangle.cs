namespace sess06_abstract_classes_and_interfaces
{
    /// <summary>
    /// The RightAngledTriangle class will be used to instantiate RightAngledTriangle objects.
    /// </summary>
    public class RightAngledTriangled
    {
        // Private instance variables
        private byte height;
        private byte @base;
        private byte hypotenuse;

        public RightAngledTriangled()
        {
            this.height = 0;
            this.@base = 0;
            this.hypotenuse = 0;
        }

        /// <summary>
        /// Instantiate a Right angled triange with the height and base passed in as parameters.
        /// The hypotenuse will be calculated using pythagoras theorem
        /// </summary>
        /// <param name="height">The triangles height</param>
        /// <param name="base">The triangles base</param>
        public RightAngledTriangled(byte height, byte @base)
        {
            this.height = height;
            this.@base = @base;
            this.hypotenuse = (byte)Math.Sqrt((Math.Pow(height, 2)) + (Math.Pow(@base, 2)));
        }
        public int CalculateArea()
        {
            return (int)(0.5 * this.@base * this.height);
        }

        public int CalculatePerimeter()
        {
            return (int)(this.@base + this.height + this.hypotenuse);
        }

        public override string ToString()
        {
            return "\n************************************" +
                    "\nDIMENSIONS OF A TRIANGLE" +
                    $"\nBase: {this.@base}" +
                    $"\nHeight: {this.height}" +
                    $"\nHypotenuse: {this.hypotenuse}" +
                    $"\nArea: {this.CalculateArea()}" +
                    $"\nPerimeter: {this.CalculatePerimeter()}" +
                    "\n************************************";
        }
    }
}
