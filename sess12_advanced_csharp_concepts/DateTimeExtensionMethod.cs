using System.Runtime.CompilerServices;

namespace sess12_advanced_csharp_concepts
{
    /// <summary>
    /// Provides an extension method for the <see cref="DateTime"/>stuct.
    /// </summary>
    public class DateTimeExtensionMethod
    { /// <summary>
      /// Formats a <see cref="DateTime"/> object as a string in "dd-MM-yyyy" format.
      /// If the year is before 2000, the "19" prefix is removed from the year.
      /// </summary>
      /// <param name="date">The <see cref="DateTime"/> object to format.</param>
      /// <returns>A formatted date string.</returns>
      /// <example>
      /// <code>
      /// DateTime date1 = new DateTime(2016, 03, 25);
      /// Console.WriteLine(date1.FormatDate()); // Output: "25-03-2016"
      /// 
      /// DateTime date2 = new DateTime(1996, 03, 12);
      /// Console.WriteLine(date2.FormatDate()); // Output: "12-03-96"
      /// </code>
      /// </example>
        public static string FormatDate(this DateTime date)
        {
          
            string dateFormat = date.ToString("dd-MM-yyyy");
            return date.Year >= 2000 ? dateFormat : dateFormat.Replace("19", "");
        }

        // Main method begins program execution

        static void Main(string[] args)
        {
            DateTime date1 = new DateTime(2016, 03, 25);
            Console.WriteLine(date1.FormatDate());

            DateTime date2 = new DateTime(1996, 03, 12);
            Console.WriteLine(date2.FormatDate());
        }
    }
}
