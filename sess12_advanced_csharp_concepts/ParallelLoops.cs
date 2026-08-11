using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sess12_advanced_csharp_concepts
{
    public class ParallelLoops
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Displaying the first ten numbers using a normal for loop -> " +
                "\n------------------------------------------------");
            for (int n = 1; n <= 10; n++)
            {
                Console.WriteLine($"{n:00} executed by thread with id " +
                    $"{Thread.CurrentThread.ManagedThreadId}");
                Thread.Sleep(100);//Put the thread to sleep to simulate lots of processing
            }
            Console.WriteLine("------------------------------------------------");

            Console.WriteLine("Displaying the first ten numbers using a parallel for loop -> " +
                "\n------------------------------------------------");
            Parallel.For(1, 10, n =>
            {
                Console.WriteLine($"{n:00} executed by thread with id " +
                    $"{Thread.CurrentThread.ManagedThreadId}");
                Thread.Sleep(100);//Put the thread to sleep to simulate lots of processing
            });
            Console.WriteLine("------------------------------------------------");
        }
    }
}
