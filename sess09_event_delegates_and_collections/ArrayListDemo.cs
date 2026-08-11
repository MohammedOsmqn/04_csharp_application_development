using System.Collections;
 
namespace sess09_event_delegates_and_collections
{
    public class ArrayListDemo
    {
        static void Main(string[] args)
        {
            ArrayList fruitlist = new ArrayList();
 
            Console.WriteLine($"\nInitial size of array list: {fruitlist.Capacity}\n");
 
            fruitlist.Add("Banana");
            fruitlist.Add("Strawberry");
            fruitlist.Add("Avocado");
            fruitlist.Add("Lemon");
            fruitlist.Add("Orange");
            fruitlist.Add("Mango");
            fruitlist.Add("Grapes");
            fruitlist.Add("Pineapple");
            fruitlist.Add("Apple");
            fruitlist.Add("Watermelon");
            fruitlist.Add("Durian");
 
            Console.WriteLine($"\nSize of array list after adding fruits: {fruitlist.Capacity}\n");
            for (int i = 0; i < fruitlist.Count; i++)
            {
                Console.WriteLine($"\nFruit at index {i}: {fruitlist[i]}");
            }
 
            // Insert a fruit before mango
            fruitlist.Insert(6, "Kiwi Fruit");
            // Replace the lemon with dragon fruit
            fruitlist[3] = "Dragon Fruit";
 
            // Display the modified
            Console.WriteLine($"The modified and unsorted fruitlist has {fruitlist.Count} fruits and they are listed below: ");
            for (uint n = 0; n < fruitlist.Count; n++) ;
            Console.WriteLine($"{(n + 1):00}.{fruitlist[(int)n]}");

            //Sort the fruits in reverse lexicographical order
            fruitlist.Sort();// sort ascending
            fruitlist.Reverse();//sort descending
            Console.WriteLine("The list of fruits in reverse lexicographical");
            for (uint n = 0; n < fruitlist.Count; n++) ;
            Console.WriteLine($"{(n + 1):00}.{fruitlist[(int)n]}");

        }
    }
}