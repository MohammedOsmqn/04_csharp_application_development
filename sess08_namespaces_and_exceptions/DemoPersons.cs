using sess04_classes_and_methods;


namespace sess08_namespaces_and_exceptions
{
    public class DemoPersons
    {

        static void Main(string[] args)
        {
            SimplePerson buddy1 = new SimplePerson();
            // You van prompt the user for the values, but for now we'llmhard core them
            buddy1.SetNames("Tiha Yahya");
            buddy1.SetGender("Female");
            buddy1.SetBirthDate(Convert.ToDateTime("03-25-2016"));
            buddy1.SetNationality("Egypt");

            // Display buddy1,s details
            Console.WriteLine(buddy1);


            SimplePerson friend2= new SimplePerson();
            Console.WriteLine();
            friend2.Names = "Tima Moha";
            friend2.Gender = "Female";
            friend2.Birthdate = "";
            friend2.Nationality = "Kenyan";




        }
    }
}
