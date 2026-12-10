using System;

namespace Zadacha5
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = 17;
            int b = 19;
            int s = a * b;
            int p = (a + b) * 2;

            Console.WriteLine("Площадь прямоугольника - {0}", s);
            Console.WriteLine("Периметр прямоугольника - {0}", p);

            Console.ReadKey();
        }
    }
}
