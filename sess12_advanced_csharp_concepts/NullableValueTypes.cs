using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sess12_advanced_csharp_concepts
{
  public class NullableValueTypes
    {
        static void Main(string[] args)
        {
            //Declare non-nullable value type(s)
            int firstNum = 2, secondNum = 5;

            //Declare a nullable value type
            int? thirdNum = null;
            long sum = AddNums(firstNum, secondNum, thirdNum);

            //Display the initial values of the first, second and thirdNum
            Console.WriteLine($"Initial values of the variables:" +
                $"\nfirstNum: {firstNum}" +
                $"\nsecondNum: {secondNum}" +
                $"\nthirdNum: {(thirdNum == null ? "null" : thirdNum.ToString())}" +
                $"\nsum: {sum}\n");

            //Assign a value to the thirdNum variable
            thirdNum = 8;
            sum = AddNums(firstNum, secondNum, thirdNum);
            //Display the modified values of the first, second and thirdNum
            Console.WriteLine($"Modified values of the variables:" +
                $"\nfirstNum: {firstNum}" +
                $"\nsecondNum: {secondNum}" +
                $"\nthirdNum: {(thirdNum == null ? "null" : thirdNum.ToString())}" +
                $"\nsum: {sum}\n");
        }

        private static long AddNums(int num1, int num2, int? num3)
        {
            return (long)(num3 == null ? (num1 + num2) : (num1 + num2 + num3));
        }
    }
}
