namespace sess08_namespaces_and_exceptions
{
    /// <summary>
    ///  This class has a program to demonstrate the  ArraymisMatchException.
    /// </summary>
    public class ArrayMisMatchException
    {
        static void Main(string[] args)
        {
            // Declare and initialise an array of student names
            string[] studentnames = { "Chandi", "Tesfei", "kyalo" };

            // Decalre and initialise an array of tution fees
            uint[] admissionNums = { 1001, 1002, 1003 };

            // declare and initialise an array of tuition fees
            double[] tutionFee = { 500.5, 4500.5, 5500.5 };

            // Declare and instatiate a float array of caution fee/money
            float[] cautionFee = new float [3];

            try
            {
                // set the caution amount to the semester's tution fee
                for (int n = 0; n < studentnames.Length; n++)
                {
                    tutionFee.CopyTo(cautionFee, n); // will cause an exception (double to float)
                }
            }
            catch( ArrayTypeMismatchException atme)
            {
                Console.WriteLine($"what went wrong: {atme.Message}" +
                    $"\nError:{atme}");
               
            }
            catch (Exception ex)
            {
                Console.WriteLine($"The exception " +
                       $"{ex.GetType().ToString().Replace("System.", "")} occurred.");
            }
        }
    }
}
