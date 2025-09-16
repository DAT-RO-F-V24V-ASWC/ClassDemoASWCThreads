using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace ClassDemoASWCThreads
{
    public class ThreadWorker
    {
        /*
         * Demo 1
         */


        // definere metodeRef
        public delegate int CalcType(int x, int y);
        

        // lave variable
        //public CalcType? calcMethod;


        // kunne benytte FUNC
        public Func<int, int, int>? calcMethod;

        public void StartDelegate()
        {
            // form 1
            calcMethod = (i, j) =>
            {
                int res = i + j;
                Console.WriteLine("lambda exp " + res);
                return res;
            };

            int sum = calcMethod(8, 9);
            Console.WriteLine("sum= " + sum);


            calcMethod += Mul;
            int mul = calcMethod(8, 9);
            Console.WriteLine("mul= " + mul);
        }

        private int Mul(int x, int y)
        {
            int res = x * y;
            Console.WriteLine("explicit " + res);
            return res;
        }




        /*
         * Demo 2 - from note and PowerPoint
         */
        private static bool done = false;
        public void ExampleThread()
        {
            new Thread(Go).Start();
            Go();
        }


        private object gandalf = new object();
        public Mutex mutex = new Mutex();
        public Semaphore sem = new Semaphore(1, 1);

        private void Go()
        {
            sem.WaitOne();
            //mutex.WaitOne();
            //lock (gandalf)
            //{
                if (!done)
                {
                    Console.WriteLine("Done");
                    done = true;
                }
            //}
            //mutex.ReleaseMutex();
            sem.Release();

        }


        /*
         * demo 3
         */
        public void StartTaskTest()
        {
            Task t1 = Task.Run(() => DoWork("Number One", ConsoleColor.Red));
            Task t2 = Task.Run(() => DoWork("Number Two", ConsoleColor.Green));

            Thread.Sleep(1000);
            t1.Wait();
            t2.Wait();
        }

        private void DoWork(String name, ConsoleColor colour)
        {
            for (int i = 0; i < 30; i++)
            {
                Console.ForegroundColor = colour;
                Console.WriteLine($"Name {name} no={i}");
            }
        }

    }




}
