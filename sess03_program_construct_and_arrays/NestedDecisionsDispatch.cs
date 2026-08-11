namespace sess03_program_constructs_and_Arrays
{

    /// <summary>
    /// program that uses nested decision construct to determine whether or not to
    /// accept goods delivered to a company and the department to which they should be dispatched tt
    /// </summary>
    public class NestedDecisionGoodDispatch
    {
        static void Main(string[] args)
        {
            //variables to be used in the program
            bool goodsOK = false;
            string? department = "Marketing";

            //prompt the user for the condition of the delivered goods
            Console.WriteLine("Are the goods damaged?\n 'Y'OR 'Y' for Yes or " +
                "'N' or 'n' for no->");
            char goodstatus = Console.ReadKey().KeyChar;

            if (goodstatus == 'N' || goodstatus == 'n')
            {
                goodsOK = true;

                //make a decision based on the condition of the delivered goods
                if (!goodsOK)
                {

                    Console.WriteLine($"\ngoods are damaged and returned to the manufacturer");
                }
                else
                {
                    //prompt the user for the department
                    Console.WriteLine("\nwhat the dapartment should the goods be dispatched to?");
                    department = Console.ReadLine()?.ToLower();

                    switch (department)
                    {
                        case "sales":
                            Console.WriteLine("Goods are ok and dispatched to the sales department!");
                            break;

                        case "marketing":
                            Console.WriteLine("Goods are ok and dispatched to the sales marketing" +
                                "department!");
                            break;
                        case "IT":
                            Console.WriteLine("Goods are ok and dispatched to the IT department!");
                            break;
                        case "accounts":
                            Console.WriteLine("Goods are ok and dispatched to the Accounts department!");
                            break;

                        default:
                            Console.WriteLine("Goods are ok .kindlyconfirm the department they should" +
                                "be dispatched to! ");
                            break;
                    }


                }
            }
        }
    }
}
