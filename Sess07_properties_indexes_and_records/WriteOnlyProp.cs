namespace Sess07_properties_indexers_and_properties

{

    /// <summary>

    /// this class demonstrates a write only property to get users username and passwors

    /// </summary>

    public class WriteOnlyProp

    {

        //private field to store the password

        private string _Password;

        public string _password

        {

            set

            {

                //set the password using the ternarry operator

                _Password = value == string.Empty ? "Supr$ecretPa55" : _Password = value;

            }

        }

        public string Username { get; set; }

        public override string? ToString()

        {

            return $"Account Details" +

                $"\n------------------------" +

                $"\nUsername:{this.Username}" +

                $"\n_Password:{this._Password}" +

                $"\n------------------------\n";

        }

        static void Main(string[] args)

        {

            //Declare and instatite awriteonlyprop object

            WriteOnlyProp user1 = new WriteOnlyProp();

            //prompt the user for their details

            Console.WriteLine("please enter ur username->");

            user1.Username = Console.ReadLine();

            Console.WriteLine("please enter your password->");

            user1._Password = Console.ReadLine();

            //display the users account details

            Console.WriteLine(user1.ToString());

        }

    }

}

