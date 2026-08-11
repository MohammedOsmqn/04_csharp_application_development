using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sess04_classes_and_methods
{
    /// <summary>
    /// The SimpleMath class demonstrates the use of methods 
    /// </summary>
    public class SimpleMath
    {
       static void Main(String[] args)
        {

        }
        public static long AddNums (int num1, int num2, int num3)
        { return num1 + num2 + num3;
        }

        /// <summary>
        /// Add value in an array of integers and return the sum
        /// </summary>
        /// <param name="nums"> An array of integer values </param>
        /// <return>The sum of the integer values in the array.</return>

        public static long AddNums(params int[] nums)
        {
            long sum = 0;
            foreach (int n in nums)
                sum += n;
            return sum;

        }
    }
}
