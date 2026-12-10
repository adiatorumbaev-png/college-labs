using System;

namespace Zadachi
{
    class Program
    {
        static void Main(string[] args)
        {
            string teacher = "Преподаватель";
            string fio = "Student";
            int myAge = 17;
            int motherAge = 40;
            int fatherAge = 40;

            Console.WriteLine("Задача 1");
            Console.WriteLine("Мой преподаватель: {0}", teacher);

            Console.WriteLine("\nЗадача 2");
            int side = 25;
            Console.WriteLine("Площадь квадрата - {0}", side * side);
            Console.WriteLine("Периметр квадрата - {0}", side * 4);

            Console.WriteLine("\nЗадача 3");
            Console.WriteLine("Меня зовут {0}.", fio);
            Console.WriteLine("Мой возраст: {0}.", myAge);

            Console.WriteLine("\nЗадача 4");
            int sum = myAge + motherAge + fatherAge;
            Console.WriteLine("Мой возраст: {0}", myAge);
            Console.WriteLine("Возраст мамы: {0}", motherAge);
            Console.WriteLine("Возраст папы: {0}", fatherAge);
            Console.WriteLine("Суммарный возраст: {0} + {1} + {2} = {3}", myAge, motherAge, fatherAge, sum);

            Console.WriteLine("\nЗадача 5");
            int a = 17;
            int b = 19;
            Console.WriteLine("Площадь прямоугольника - {0}", a * b);
            Console.WriteLine("Периметр прямоугольника - {0}", (a + b) * 2);

            Console.WriteLine("\nЗадача 6");
            double triangleSide = 7;
            double height = 6.06;
            Console.WriteLine("Площадь равностороннего треугольника - {0:f1}", triangleSide * height / 2);

            Console.ReadKey();
        }
    }
}
