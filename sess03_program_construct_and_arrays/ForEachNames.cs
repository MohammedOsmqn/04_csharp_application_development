namespace sess03_program_construct_and_arrays
{
    /// <summary>
    /// Program to display name of each student in the class using a for ... each loop
    /// </summary>
    public class ForEachNames
    {
        static void Main(String[] args)
        {
            // Declare an array of studentr names
            string[] studentNames =
                {"sama","Kena","Hamdi","Jessicah","Robert","Ahmed","Osman","Irungu","Alvin","Jonathan","Njunguna","Dosa"};

            // Display the name of the students in the class
            Console.WriteLine("The name of the students in the class are: ");
            uint n = 1;
            foreach (string name in studentNames)
             Console.WriteLine($" student {n++:d2}:{name}");
               
            
        }
    }
}
