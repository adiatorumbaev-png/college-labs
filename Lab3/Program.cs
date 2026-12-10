using System;

namespace Zadachi
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задача 1");
            double a1 = 0.5;
            double b1 = 2;
            double c1 = 2.7;
            Console.WriteLine("Числа из интервала (1, 3):");
            if (a1 > 1 && a1 < 3) Console.WriteLine(a1);
            if (b1 > 1 && b1 < 3) Console.WriteLine(b1);
            if (c1 > 1 && c1 < 3) Console.WriteLine(c1);

            Console.WriteLine("\nЗадача 2");
            double x = 3;
            double y = 7;
            double halfSum = (x + y) / 2;
            double doubleProduct = 2 * x * y;
            if (x < y)
            {
                x = halfSum;
                y = doubleProduct;
            }
            else
            {
                x = doubleProduct;
                y = halfSum;
            }
            Console.WriteLine("x = {0}, y = {1}", x, y);

            Console.WriteLine("\nЗадача 3");
            double a3 = 4;
            double b3 = -5;
            double c3 = 1.5;
            if (a3 >= 0) a3 = a3 * a3;
            if (b3 >= 0) b3 = b3 * b3;
            if (c3 >= 0) c3 = c3 * c3;
            Console.WriteLine("Результат: {0}; {1}; {2}", a3, b3, c3);

            Console.WriteLine("\nЗадача 4");
            double s1 = 3;
            double s2 = 4;
            double s3 = 5;
            if (s1 + s2 > s3 && s1 + s3 > s2 && s2 + s3 > s1)
                Console.WriteLine("Треугольник существует");
            else
                Console.WriteLine("Треугольник не существует");

            Console.WriteLine("\nЗадача 5");
            double a = 1.5;
            double f;
            Console.WriteLine("a = {0}", a);

            if (a >= -2 && a < 2)
                f = a * a;
            else
                f = 4;
            Console.WriteLine("а) f(a) = {0:f4}", f);

            if (a <= 2)
                f = a * a + 4 * a + 5;
            else
                f = 1 / (a * a + 4 * a + 5);
            Console.WriteLine("б) f(a) = {0:f4}", f);

            if (a <= 0)
                f = 0;
            else if (a <= 1)
                f = a;
            else
                f = Math.Pow(a, 4);
            Console.WriteLine("в) f(a) = {0:f4}", f);

            if (a <= 0)
                f = 0;
            else if (a <= 1)
                f = a * a - a;
            else
                f = a * a - Math.Sin(Math.PI * a * a);
            Console.WriteLine("г) f(a) = {0:f4}", f);

            Console.ReadKey();
        }
    }
}
