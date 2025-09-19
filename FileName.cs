using System;

namespace ThreadSyncDemo
{
    class Program
    {
        static System.Threading.ManualResetEvent evt1 = new(false);
        static System.Threading.ManualResetEvent evt2 = new(false);

        static void PrintNumber(int id)
        {
            if (id == 1)
            {
                Console.WriteLine(id);
                evt1.Set();
            }
            else if (id == 2)
            {
                evt1.WaitOne();
                Console.WriteLine(id);
                evt2.Set();
            }
            else if (id == 3)
            {
                evt2.WaitOne();
                Console.WriteLine(id);
            }
        }

        static void Main()
        {
            var t1 = new System.Threading.Thread(() => PrintNumber(1));
            var t2 = new System.Threading.Thread(() => PrintNumber(2));
            var t3 = new System.Threading.Thread(() => PrintNumber(3));

            t3.Start();
            t2.Start();
            t1.Start();

            t1.Join();
            t2.Join();
            t3.Join();
        }
    }
}
