using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sess03_program_construct_and_arrays
{
    /// <summary>
    /// Program to demnstrate the use of reference/object types in a one
    /// dimensional array.
    /// </summary>
    public class OneDimArrayReacts
    {
        static void Main(String[] args)
        {
            // Declare an array of Rectangle
            Rect[] rectangles;

            // Prompt the user forthe number of rectangle they'd like to create
            Console.WriteLine("How many rectangles do you wish to create");
            uint numOfReacts = UInt32.Parse(Console.ReadLine());

            // Intialise the number of rectangles the user wishes to create
            rectangles = new Rect[numOfReacts];

            //Get the dimensions of the rectangle from the user
            for (uint n = 0; n < numOfReacts; n++)
            {
                Console.WriteLine($"Please enter the lenghth of rectangle{ (n + 1)}:");
                len = UInt32.Parse(Console.ReadLine());
                Console.WriteLine($"Please enter the width rectangle {(n + 1)}: ");
                wid = UInt32.Parse(Console.ReadLine());
                rectangles[n] = new Rect(len, wid);
                // Display the dimensions/details
                Console.WriteLine(rectangles[n]);
                    
            }
                
                    
         }
    }
}
