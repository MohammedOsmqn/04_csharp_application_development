using Sess07_properties_indexers_and_properties;
using System.Collections;


namespace sess09_event_delegates_and_collections
{
    public class HashTableDemo
    {
        static void Main(string[] args)
        {
            uint n = 0;
            Hashtable bookTable = new Hashtable();
            bookTable.Add(101, new Book(578, "C# How to Program", "Deitel & Deitel", 54.55f));
            bookTable.Add(102, new Book(579, "C# Notes for Professionals", "Et al", 0.0f));
            bookTable.Add(103, new Book(580, "Java The Complete Reference", "Oracle Inc.", 89.99f));
            bookTable.Add(104, new Book(581, "Web Scraping with Python", "Ryan Mitchelle", 45.55f));
            bookTable.Add(105, new Book(582, "Fundamentals of Web Development", "Randy & Ricardo", 74.55f));

            // Display the number of books in the books hashtable
            Console.WriteLine($"The number of books in the books HashTable is: {bookTable.Count}");

            // Get a collection of keys from the books hashtable
            ICollection bookTableKeys = bookTable.Keys;
            // Display the bookTable Keys
            Console.WriteLine($"The Keys in the books HashTable are: " +
                "/n----------------------------------------------");
            foreach (Int32 key in bookTableKeys)
                Console.WriteLine($"Key {++n:00} -> {key}");

            // Display the keys and their corresponding values
            Console.WriteLine("Keys and values in the books hashtable are: ");
            DisplayHashTableContents(bookTable);

            // Remove the details for key 104
            if (bookTable.Contains(104))
            {
                bookTable.Remove(104);
                Console.WriteLine("Removed the details for record 104");
            }
            else
                Console.WriteLine("Sorry, record 104 doesn't exist.\n Kindly confirm and try again.");

            // Display the hashtable contents after removing record 104
            Console.WriteLine("\nThe contents of the books hashtable after removing key 104 are: \n");
            DisplayHashTableContents(bookTable);

            //Display some properties of the books hashTable
            Console.WriteLine($"The books hashtable is read-only: {bookTable.IsReadOnly}");
            Console.WriteLine($"The books hashtable is fixed size: {bookTable.IsFixedSize}");


        }

        private static void DisplayHashTableContents(Hashtable bookTable)
        {
            IDictionaryEnumerator bookEnumerator = bookTable.GetEnumerator();
            while (bookEnumerator.MoveNext())
                Console.WriteLine($"Key: {bookEnumerator.Key}\nValue: {bookEnumerator.Value.ToString()}");
        }
    }
}