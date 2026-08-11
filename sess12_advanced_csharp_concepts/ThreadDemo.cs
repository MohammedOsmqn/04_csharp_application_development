namespace sess12_advanced_csharp_concepts
{
    public class ThreadDemo
    {

        //Class/static variables used to control the threads
        private static string threadOutput = "";
        private static bool stopThreads = false;

        static void Main(string[] args)
        {
            Console.WriteLine("Main Thread Started!");

            // Spawn/create other threads
            Thread thread1 = new Thread(new ThreadDemo().DisplayThread1);
            Thread thread2 = new Thread(new ThreadDemo().DisplayThread2);

            // Assign the above threads names
            thread1.Name = "Thread1";
            thread2.Name = "Thread2";

            // run/execute the threads
            thread1.Start();
            thread2.Start();


            // Join the threads to the main thread
            thread1.Join();
            thread2.Join();

            Console.WriteLine("Main thread terminated!");
        }


        private void DisplayThread1()
        {
            while (stopThreads) // while(stopThreads == false)
            {
                // lock the current instance of the class for thread1
                lock(this)
                {
                    Console.WriteLine("Display  Thread 1");
                    threadOutput = "Hello from Thread1";
                    Thread.Sleep(500); //  Put the thread to sleep to simulate lots of processing
                    Console.WriteLine("Thread 1 feedback/output --> {0}", threadOutput);
                }// Lock released for thread 1
            }
        }

        private void DisplayThread2 ()
        {
            while (!stopThreads) // while (stopThreads == false)
            {
                // lock on the current instance of the class for thread2
                lock (this)
                {
                    Console.WriteLine("Display  Thread 2");
                    threadOutput = "Hello from Thread 2";
                    Thread.Sleep(500); //  Put the thread to sleep to simulate lots of processing
                    Console.WriteLine("Thread 2 feedback/output --> {0}", threadOutput);
                }
                stopThreads = true; // Stops the loops
            }// lock released for thread 2
        }
    }
}
