using System;

namespace Zadacha4
{
    class Program
    {
        static void Main(string[] args)
        {
            int me = 17;
            int mother = 40;
            int father = 40;
            int sum = me + mother + father;

            Console.WriteLine("Мой возраст: {0}", me);
            Console.WriteLine("Возраст мамы: {0}", mother);
            Console.WriteLine("Возраст папы: {0}", father);
            Console.WriteLine("Суммарный возраст: {0} + {1} + {2} = {3}", me, mother, father, sum);

            Console.ReadKey();
        }
    }
}
