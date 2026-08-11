namespace sess09_event_delegates_and_collections
{
    /// <summary>
    /// This class has a program that demonstrates how to work with Delegates and Events
    /// </summary>
    // Define the delegate for the event handler outside the class
    public delegate void MyEventHandler(string value);
    public class EventDelegate
    {
        static void Main(string[] args)
        {
            // Declare and instantiate an EventPublisher object
            EventPublisher eventPub = new EventPublisher();
            //  Assign the EventPublisher  object to the UserStringChanged method
            eventPub.valueChanged += UserStringChanged;

            // String variable to hold the string/input from the user
            string userString;
            do
            {
                // Prompt the user for a string
                Console.WriteLine("Please enter some text or type \"Exit\" to" + "end/quit the program->");
                userString = Console.ReadLine();
                // display the string if it's not exit
                if (!userString.ToUpper().Equals("EXIT"))
                    eventPub.val = userString;
            } while (!userString.ToLower().Equals("EXIT"));
            Console.WriteLine("Goodbye!!");
        }

        // class method to handle the event of the user typing in a new string on the console
        static void UserStringChanged(string newInput)
        {
            Console.WriteLine($"The user has typer: \"{newInput}\"\n");
        }
    }

    /// <summary>
    ///  This class is used to publish events.
    /// </summary>
    internal class EventPublisher
    {
        private string _Val;

        //Declare the event
        public event MyEventHandler valueChanged;


        public string val
        {
            set
            {
                // set the private strung to the value of the string passed in
                this._Val = value;
                // When the string value changes, fire/trigger the event
                this.valueChanged(_Val);
            }
        }
    }
}
