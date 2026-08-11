using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sess03_program_construct_and_arrays
{ 
    /// <summary>
    /// program that displays the first 5 muli=tiiples of 8 intergers using a do...while loop.
    /// </summary>
    public class FirstFiveMultiples
    {
        static void Main(string[] args)
        {
            uint n = 1; // Start with firts multiple
            do
            {
                Console.WriteLine(n + 8);
            }
            while (n <= 5);
        }
    }
}
