using System;
using System.Threading;

namespace MultithreadingDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Main Thread Started");

            // Create thread objects
            Thread thread1 = new Thread(PrintNumbers);
            Thread thread2 = new Thread(PrintAlphabets);

            // Start both threads
            thread1.Start();
            thread2.Start();

            // Wait for both threads to finish
            thread1.Join();
            thread2.Join();

            Console.WriteLine("Main Thread Completed");
        }

        // Method to print numbers
        static void PrintNumbers()
        {
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"[Thread 1] Number: {i}");
                Thread.Sleep(500); // Pause for 0.5 sec to simulate work
            }
        }

        // Method to print alphabets
        static void PrintAlphabets()
        {
            for (char c = 'A'; c <= 'E'; c++)
            {
                Console.WriteLine($"[Thread 2] Alphabet: {c}");
                Thread.Sleep(500); // Pause for 0.5 sec to simulate work
            }
        }
    }
}
