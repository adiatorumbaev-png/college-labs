using System;

namespace Zadacha2
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = 25;
            int s = a * a;
            int p = a * 4;

            Console.WriteLine("Площадь квадрата - {0}", s);
            Console.WriteLine("Периметр квадрата - {0}", p);

            Console.ReadKey();
        }
    }
}
