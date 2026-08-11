using System.Collections;

namespace sess09_event_delegates_and_collections
{
    /// <summary>
    /// This class has a program to demonsteate woring with SortedList class
    /// </summary>
    public class SortedAccountList
    {
        static void Main(string[] args)
        {
            SortedList accountDetails = new SortedList();
            // create some dummy useracccounts
            accountDetails.Add(10, new UserAccount("James56", "Password326"));
            accountDetails.Add(8, new UserAccount("Nanchos29", "Secret127*3"));
            accountDetails.Add(17, new UserAccount("Light54", "Discreet_y1"));
            accountDetails.Add(4, new UserAccount("Tesfai48", "Hidden@123"));
            accountDetails.Add(30, new UserAccount("Kyalo41", "Mustard_344"));
            accountDetails.Add(12, new UserAccount("Chandni89", "Ihave_n0Id3@"));

            // Dispaly the keys from the sortedlist
            Console.WriteLine($"Keys in the account details collection are:");
            foreach (int key in accountDetails.Keys)
            { 
                Console.WriteLine(key);
            }

            // Display the calues (user accoount details)
            Console.WriteLine($"User details in the  account details are:");
            foreach(UserAccount account in accountDetails.Values)
            {
                Console.WriteLine(account);  
            }
        }
    }
}
