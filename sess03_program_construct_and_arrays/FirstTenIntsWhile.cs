using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sess03_program_construct_and_arrays
{
    public class FirstTenIntsWhile
    {
        static void Main(string[] args)
        {
            uint i = 1;
            while (i <= 10)
            {
                Console.WriteLine(i++);
            }
        }
    }
}
