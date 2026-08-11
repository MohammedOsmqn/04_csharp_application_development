namespace sess04_classes_and_methods
{
    /// <summary>
    /// The RightANgledTriangle class will be used to instantiate right Angeled Triangle objects.
    /// </summary>
   public class RightAngledTriangle
    {
        // Private instance variables
        private byte height;
        private byte @base;
        private byte hypotenuse;

        public RightAngledTriangle()
        {
            this.height = 0;
            this.@base = 0;
            this.hypotenuse = 0;
              
        }

        /// <summary>
        /// Instantiate a Right Angled Triangle with the heigh and base passed in as paramer=ters.
        /// The Hypotenuse will bw calculated using Pythagoras theorm.
        /// </summary>
        /// <param name="height">The Triangle's height</param>
        /// <param name="base">The Triangl's base</param>
        /// 
        public RightAngledTriangle ( byte height, byte @base)
        {
            this.height = height;
            this.@base = @base;
            this.hypotenuse = (byte) (Math.Sqrt(Math.Pow(height,2)+ Math.Pow(@base,2)) + 1);


        }
        public int CalculateArea()
        { return (int)(.5 * this.@base + this.height);
            // not the same as 1/2 * this.@base * this.height;
        }

        public int CalculatePerimeter ()
        { return this.@base + this.height + this.hypotenuse; }

        public override string ToString()
        {
            return $"Right Angled Triangle's Dimensions" +
                $"\n-----------------------------------" +
                $"\nBase: {this.@base}" +
                $"\nHeight: {this.height}" +
                $"\nHypotenuse: {this.hypotenuse}" +
                $"\nArea: {this.CalculateArea()}" +
                $"\nPerimeter: {this.CalculatePerimeter()}" +
                $"\n-----------------------------------\n";
                
        }
    }
}
