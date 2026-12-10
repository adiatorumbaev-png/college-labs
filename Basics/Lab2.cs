using System;

namespace Zadachi
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задача 1");
            string fio = "Student";
            int age = 17;
            Console.WriteLine("Меня зовут {0}.", fio);
            Console.WriteLine("Мой возраст: {0}.", age);

            Console.WriteLine("\nЗадача 2");
            double a = 8;
            double b = 5;
            Console.WriteLine("Площадь прямоугольника: {0}", a * b);
            Console.WriteLine("Периметр прямоугольника: {0}", 2 * (a + b));

            Console.WriteLine("\nЗадача 3");
            double r = 3;
            double h = 10;
            double volume = Math.PI * r * r * h;
            double surface = 2 * Math.PI * r * (r + h);
            Console.WriteLine("Объем цилиндра: {0:f2}", volume);
            Console.WriteLine("Площадь поверхности цилиндра: {0:f2}", surface);

            Console.WriteLine("\nЗадача 4");
            double radius = 5;
            Console.WriteLine("Длина окружности: {0:f2}", 2 * Math.PI * radius);
            Console.WriteLine("Площадь круга: {0:f2}", Math.PI * radius * radius);

            Console.WriteLine("\nЗадача 5");
            double candyPrice = 2500;
            double cookiePrice = 1200;
            double applePrice = 600;
            double x = 2;
            double y = 1.5;
            double z = 3;
            double total = candyPrice * x + cookiePrice * y + applePrice * z;
            Console.WriteLine("Стоимость покупки: {0} тг", total);

            Console.WriteLine("\nЗадача 6");
            double side = 7;
            Console.WriteLine("Периметр квадрата: {0}", 4 * side);

            Console.WriteLine("\nЗадача 7");
            double circleRadius = 6;
            Console.WriteLine("Диаметр окружности: {0}", 2 * circleRadius);

            Console.WriteLine("\nЗадача 8");
            double edge = 4;
            Console.WriteLine("Объем куба: {0}", edge * edge * edge);
            Console.WriteLine("Площадь боковой поверхности: {0}", 4 * edge * edge);

            Console.WriteLine("\nЗадача 9");
            int m = 4;
            int n = 9;
            Console.WriteLine("Среднее арифметическое: {0}", (m + n) / 2.0);
            Console.WriteLine("Среднее геометрическое: {0}", Math.Sqrt(m * n));

            Console.WriteLine("\nЗадача 10");
            double mass = 78;
            double bodyVolume = 10;
            Console.WriteLine("Плотность: {0} г/см3", mass / bodyVolume);

            Console.WriteLine("\nЗадача 11");
            double people = 20000000;
            double area = 2725000;
            Console.WriteLine("Плотность населения: {0:f2} чел/км2", people / area);

            Console.WriteLine("\nЗадача 12");
            double k1 = 3;
            double k2 = 4;
            double c = Math.Sqrt(k1 * k1 + k2 * k2);
            Console.WriteLine("Гипотенуза: {0}", c);

            Console.WriteLine("\nЗадача 13");
            double leg1 = 6;
            double leg2 = 8;
            double hypotenuse = Math.Sqrt(leg1 * leg1 + leg2 * leg2);
            Console.WriteLine("Периметр треугольника: {0}", leg1 + leg2 + hypotenuse);

            Console.WriteLine("\nЗадача 14");
            double base1 = 10;
            double base2 = 4;
            double height = 4;
            double half = (base1 - base2) / 2;
            double lateral = Math.Sqrt(height * height + half * half);
            Console.WriteLine("Периметр трапеции: {0}", base1 + base2 + 2 * lateral);

            Console.WriteLine("\nЗадача 15");
            double celsius = 25;
            Console.WriteLine("По Фаренгейту: {0}", celsius * 1.8 + 32);
            Console.WriteLine("По Кельвину: {0}", celsius + 273.15);

            Console.ReadKey();
        }
    }
}
