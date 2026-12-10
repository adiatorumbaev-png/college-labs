using System;

namespace Lab5
{
    class Program
    {
        static int ReadInt(string text, int min, int max)
        {
            int value;
            bool ok;
            do
            {
                Console.Write(text);
                ok = int.TryParse(Console.ReadLine(), out value) && value >= min && value <= max;
                if (!ok) Console.WriteLine("Ошибка! Введите целое число от {0} до {1}", min, max);
            }
            while (!ok);
            return value;
        }

        static double ReadRate(string text)
        {
            double value;
            bool ok;
            do
            {
                Console.Write(text);
                string input = (Console.ReadLine() ?? "").Replace(',', '.');
                ok = double.TryParse(input, System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out value) && value > 0;
                if (!ok) Console.WriteLine("Ошибка! Введите положительное число");
            }
            while (!ok);
            return value;
        }

        static void Main(string[] args)
        {
            int task;

            do
            {
                Console.WriteLine();
                task = ReadInt("Введите номер задачи (1-10, 0 - выход): ", 0, 10);

                switch (task)
                {
                    case 1:
                        for (int i = 21; i <= 28; i++)
                            Console.WriteLine(i / 10.0);
                        break;

                    case 2:
                        Console.WriteLine("Фунты\tКилограммы");
                        for (int i = 1; i <= 10; i++)
                            Console.WriteLine("{0}\t{1:f3}", i, i * 0.453);
                        break;

                    case 3:
                        double rate = ReadRate("Введите курс доллара в тенге: ");
                        Console.WriteLine("USD\tТенге");
                        for (int i = 1; i <= 20; i++)
                            Console.WriteLine("{0}\t{1:f2}", i, i * rate);
                        break;

                    case 4:
                        int evenSum = 0;
                        int evenCount = 0;
                        for (int i = 1; i <= 15; i++)
                        {
                            int digit = ReadInt("Цифра " + i + ": ", 0, 9);
                            if (digit % 2 == 0)
                            {
                                evenSum += digit;
                                evenCount++;
                            }
                        }
                        if (evenCount > 0)
                            Console.WriteLine("Среднее арифметическое четных: {0:f2}", (double)evenSum / evenCount);
                        else
                            Console.WriteLine("Четных чисел нет");
                        break;

                    case 5:
                        int[] numbers = new int[10];
                        for (int i = 0; i < numbers.Length; i++)
                            numbers[i] = ReadInt("Число " + (i + 1) + ": ", int.MinValue, int.MaxValue);
                        Console.WriteLine("Отрицательные числа:");
                        bool found = false;
                        foreach (int number in numbers)
                        {
                            if (number < 0)
                            {
                                Console.WriteLine(number);
                                found = true;
                            }
                        }
                        if (!found) Console.WriteLine("Отрицательных чисел нет");
                        break;

                    case 6:
                        int max = 0;
                        int min = 0;
                        int maxIndex = 0;
                        int minIndex = 0;
                        for (int i = 1; i <= 20; i++)
                        {
                            int x = ReadInt("Число " + i + ": ", int.MinValue, int.MaxValue);
                            if (i == 1 || x > max)
                            {
                                max = x;
                                maxIndex = i;
                            }
                            if (i == 1 || x < min)
                            {
                                min = x;
                                minIndex = i;
                            }
                        }
                        Console.WriteLine("Максимальное: {0}, номер: {1}", max, maxIndex);
                        Console.WriteLine("Минимальное: {0}, номер: {1}", min, minIndex);
                        break;

                    case 7:
                        int zeros = 0;
                        int even = 0;
                        int odd = 0;
                        int k = 1;
                        while (k <= 20)
                        {
                            int x = ReadInt("Число " + k + ": ", int.MinValue, int.MaxValue);
                            if (x == 0) zeros++;
                            else if (x % 2 == 0) even++;
                            else odd++;
                            k++;
                        }
                        Console.WriteLine("Нулей - {0}", zeros);
                        Console.WriteLine("Четных - {0}", even);
                        Console.WriteLine("Нечетных - {0}", odd);
                        break;

                    case 8:
                        int n = ReadInt("Введите n (количество множителей): ", 1, 100);
                        double p = 1;
                        for (int i = 1; i <= n; i++)
                            p *= 1.0 / (2 * i + 1);
                        Console.WriteLine("p = {0}", p);
                        break;

                    case 9:
                        for (int i = 1; i <= 10; i++)
                            Console.WriteLine("{0} тиын", i * 10);
                        break;

                    case 10:
                        double sum = 0;
                        for (int i = 2; i <= 32; i += 2)
                            sum += 1.0 / i;
                        Console.WriteLine("Сумма = {0:f6}", sum);
                        break;
                }
            }
            while (task != 0);
        }
    }
}
