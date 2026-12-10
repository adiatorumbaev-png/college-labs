using System;

namespace Lab7
{
    class Program
    {
        static Random rand = new Random();

        static int[] CreateArray(int size, int min, int max)
        {
            int[] a = new int[size];
            for (int i = 0; i < a.Length; i++)
                a[i] = rand.Next(min, max + 1);

            Console.WriteLine("Массив из {0} элементов:", size);
            foreach (int x in a)
                Console.Write(x + "  ");
            Console.WriteLine();
            return a;
        }

        static double Average(int[] a)
        {
            int sum = 0;
            foreach (int x in a)
                sum += x;
            return (double)sum / a.Length;
        }

        static void Main(string[] args)
        {
            int task;

            do
            {
                Console.WriteLine();
                Console.Write("Введите номер задачи (1-10, 0 - выход): ");
                if (!int.TryParse(Console.ReadLine(), out task) || task < 0 || task > 10)
                {
                    Console.WriteLine("Ошибка! Введите число от 0 до 10");
                    task = -1;
                    continue;
                }

                switch (task)
                {
                    case 1:
                        int[] a1 = CreateArray(20, -20, 20);
                        int minIndex = 0;
                        for (int i = 1; i < a1.Length; i++)
                            if (a1[i] < a1[minIndex]) minIndex = i;
                        Console.WriteLine("Минимальный элемент: {0}, индекс: {1}", a1[minIndex], minIndex);
                        break;

                    case 2:
                        int[] a2 = CreateArray(20, -20, 20);
                        int positiveSum = 0;
                        int positiveCount = 0;
                        int absSum = 0;
                        foreach (int x in a2)
                        {
                            absSum += Math.Abs(x);
                            if (x > 0)
                            {
                                positiveSum += x;
                                positiveCount++;
                            }
                        }
                        if (positiveCount > 0)
                        {
                            Console.WriteLine("Сумма положительных: {0}", positiveSum);
                            Console.WriteLine("Среднее положительных: {0:f2}", (double)positiveSum / positiveCount);
                            Console.WriteLine("Доля от суммы модулей всех элементов: {0:f2}%", 100.0 * positiveSum / absSum);
                        }
                        else
                            Console.WriteLine("Положительных элементов нет");
                        break;

                    case 3:
                        int[] a3 = CreateArray(15, -20, 20);
                        double avg3 = Average(a3);
                        Console.WriteLine("Среднее арифметическое: {0:f2}", avg3);
                        Console.WriteLine("Элементы, не превышающие среднее:");
                        foreach (int x in a3)
                            if (x <= avg3) Console.Write(x + "  ");
                        Console.WriteLine();
                        break;

                    case 4:
                        int[] a4 = CreateArray(18, -20, 20);
                        int oddSum = 0;
                        foreach (int x in a4)
                            if (x % 2 != 0) oddSum += x;
                        Console.WriteLine("Сумма нечетных элементов: {0}", oddSum);
                        break;

                    case 5:
                        int[] a5 = CreateArray(30, -20, 20);
                        int firstNegative = -1;
                        for (int i = 0; i < a5.Length; i++)
                            if (a5[i] < 0)
                            {
                                firstNegative = i;
                                break;
                            }
                        if (firstNegative >= 0)
                            Console.WriteLine("После первого отрицательного элементов: {0}", a5.Length - firstNegative - 1);
                        else
                            Console.WriteLine("Отрицательных элементов нет");
                        break;

                    case 6:
                        int[] a6 = CreateArray(22, -20, 20);
                        int count6 = 0;
                        foreach (int x in a6)
                            if (x > 0) count6++;
                        Console.WriteLine("Количество положительных: {0}", count6);
                        break;

                    case 7:
                        int[] a7 = CreateArray(25, -20, 20);
                        int sum7 = 0;
                        for (int i = 1; i < a7.Length; i += 2)
                            sum7 += a7[i];
                        Console.WriteLine("Сумма элементов на четных местах (2, 4, 6...): {0}", sum7);
                        break;

                    case 8:
                        int[] a8 = CreateArray(14, -20, 20);
                        double avg8 = Average(a8);
                        int count8 = 0;
                        foreach (int x in a8)
                            if (x < avg8) count8++;
                        Console.WriteLine("Среднее арифметическое: {0:f2}", avg8);
                        Console.WriteLine("Элементов меньше среднего: {0}", count8);
                        break;

                    case 9:
                        int[] a9 = CreateArray(35, -10, 10);
                        int firstFive = Array.IndexOf(a9, 5);
                        if (firstFive >= 0)
                            Console.WriteLine("После первого элемента, равного 5, элементов: {0}", a9.Length - firstFive - 1);
                        else
                            Console.WriteLine("Элемента, равного 5, нет");
                        break;

                    case 10:
                        int[] a10 = CreateArray(18, -9, 9);
                        long product = 1;
                        int used = 0;
                        for (int i = 0; i < a10.Length && a10[i] >= 0; i++)
                        {
                            product *= a10[i];
                            used++;
                        }
                        if (used > 0)
                            Console.WriteLine("Произведение до первого отрицательного: {0}", product);
                        else
                            Console.WriteLine("Первый элемент отрицательный, перемножать нечего");
                        break;
                }
            }
            while (task != 0);
        }
    }
}
