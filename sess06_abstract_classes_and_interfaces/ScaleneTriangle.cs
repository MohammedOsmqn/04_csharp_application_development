namespace sess06_abstract_classes_and_interfaces
{


    /// <summary>


    /// The ScaleneTriangle class derives / inherits from the Triangle class.


    /// It represents a scalene triangle, where all the 3 sides have different dimensions


    /// It provides methods to calculate its area and perimeter.


    /// </summary>


    public abstract class ScaleneTriangle


    {


        private byte sideA, sideB, sideC;

        /// <summary>


        /// This sonstuctor initialises a new instance of the ScaleneTriangle class


        /// with all its sides initialised to 0


        /// </summary>


        protected ScaleneTriangle()


        {


            sideA = 0;


            sideB = 0;


            sideC = 0;


        }

        /// <summary>


        /// This constructor initialises a new instance of the ScaleneTriangle class


        /// </summary>


        /// <param name="a">The lenght of the first side of the triangle</param>


        /// <param name="b">The lenght of the second side of the triangle</param>


        /// <param name="c">The lenght of the third side of the triangle</param>


        protected ScaleneTriangle(byte a, byte b, byte c)


        {


            sideA = a;


            sideB = b;


            sideC = c;

            if (sideA <= 0 || sideB <= 0 || sideC <= 0)


            {


                throw new ArgumentException("Side lengths must be positive.");


            }


            if (sideA + sideB <= sideC || sideA + sideC <= sideB || sideB + sideC <= sideA)


            {


                throw new ArgumentException("The sum of the lengths of any two sides must be greater than the third side.");


            }


        }

        public float CalculatePerimeter()


        {


            return this.sideA + this.sideB + this.sideC;


        }

        // Calculate the area using the Hero's formula


        public override float calcArea()


        {


            float semiPerimeter = CalculatePerimeter() / 2;


            return (float)Math.Sqrt(semiPerimeter * (semiPerimeter - sideA) *


                    (semiPerimeter - sideB) * (semiPerimeter - sideC));


        }

        public override void DisplayDimensions()


        {


            Console.WriteLine("\n-------------------------------------" +





                    $"\nBase: {this.sideA}" +


                    $"\nHeight: {this.sideB}" +


                    $"\nHypotenuse: {this.sideC}" +


                    $"\nArea: {this.calcArea()}" +


                    $"\nPerimeter: {this.CalculatePerimeter()}" +


                    "\n----------------------------------");


        }


    }


}


