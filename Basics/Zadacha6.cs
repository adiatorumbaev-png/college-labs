using System;

namespace Zadacha6
{
    class Program
    {
        static void Main(string[] args)
        {
            double a = 7;
            double h = 6.06;
            double s = a * h / 2;

            Console.WriteLine("Площадь равностороннего треугольника - {0:f1}", s);

            Console.ReadKey();
        }
    }
}
