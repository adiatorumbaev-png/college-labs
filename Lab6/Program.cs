using System;

namespace Lab6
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

        static double ReadPositive(string text)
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

        static bool IsPrime(int number)
        {
            if (number < 2) return false;
            for (int d = 2; (long)d * d <= number; d++)
                if (number % d == 0) return false;
            return true;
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
                        int n1 = ReadInt("Введите натуральное n: ", 1, 100000);
                        long squares = 0;
                        for (int i = 1; i <= n1; i++)
                            squares += (long)i * i;
                        Console.WriteLine("Сумма квадратов = {0}", squares);
                        break;

                    case 2:
                        int n2 = ReadInt("Введите n (0-20): ", 0, 20);
                        long fact = 1;
                        for (int i = 2; i <= n2; i++)
                            fact *= i;
                        Console.WriteLine("{0}! = {1}", n2, fact);
                        break;

                    case 3:
                        int n3 = ReadInt("Введите n (n >= 2): ", 2, 1000);
                        string expression = "";
                        long total = 0;
                        for (int i = 1; i < n3; i++)
                        {
                            total += i * (i + 1);
                            if (i > 1) expression += "+";
                            expression += i + "*" + (i + 1);
                        }
                        Console.WriteLine("{0}={1}", expression, total);
                        break;

                    case 4:
                        int n4 = ReadInt("Введите N (N > 0): ", 1, 1000);
                        double a = ReadPositive("Введите a (a > 0): ");
                        double x = a;   
                        for (int i = 1; i <= n4; i++)
                        {
                            x = (x + a / x) / 2;
                            Console.WriteLine("x{0} = {1}", i, x);
                        }
                        Console.WriteLine("Math.Sqrt({0}) = {1}", a, Math.Sqrt(a));
                        break;

                    case 5:
                        int n5 = ReadInt("Введите N (N > 1): ", 2, 90);
                        long f1 = 1;
                        long f2 = 1;
                        Console.WriteLine("F1 = {0}", f1);
                        Console.WriteLine("F2 = {0}", f2);
                        for (int i = 3; i <= n5; i++)
                        {
                            long f3 = f1 + f2;
                            Console.WriteLine("F{0} = {1}", i, f3);
                            f1 = f2;
                            f2 = f3;
                        }
                        break;

                    case 6:
                        int n6 = ReadInt("Введите N (N > 0): ", 1, 100);
                        double term = 1;
                        double sum6 = 1;
                        for (int k = 1; k <= n6; k++)
                        {
                            term /= k;
                            sum6 += term;
                        }
                        Console.WriteLine("Сумма = {0}", sum6);
                        break;

                    case 7:
                        int n7 = ReadInt("Введите N (N > 2): ", 3, 50);
                        long p1 = 1;
                        long p2 = 2;
                        long p3 = 3;
                        Console.WriteLine("A1 = {0}", p1);
                        Console.WriteLine("A2 = {0}", p2);
                        Console.WriteLine("A3 = {0}", p3);
                        for (int k = 4; k <= n7; k++)
                        {
                            long next = p3 + p2 - 2 * p1;
                            Console.WriteLine("A{0} = {1}", k, next);
                            p1 = p2;
                            p2 = p3;
                            p3 = next;
                        }
                        break;

                    case 8:
                        int n8 = ReadInt("Введите N (N > 1): ", 2, 1000000);
                        int prime = n8;
                        while (!IsPrime(prime))
                            prime++;
                        if (prime == n8)
                            Console.WriteLine("Число {0} простое", n8);
                        else
                            Console.WriteLine("Число {0} не простое, ближайшее большее простое: {1}", n8, prime);
                        break;

                    case 9:
                        int n9 = ReadInt("Введите N (N > 1): ", 2, int.MaxValue);
                        long fa = 1;
                        long fb = 1;
                        while (fb < n9)
                        {
                            long t = fa + fb;
                            fa = fb;
                            fb = t;
                        }
                        Console.WriteLine(fb == n9 ? "True" : "False");
                        break;

                    case 10:
                        double e = ReadPositive("Введите e (e > 0): ");
                        double prev = 1;
                        double cur = 2;
                        int num = 2;
                        do
                        {
                            double next = (prev + 2 * cur) / 3;
                            prev = cur;
                            cur = next;
                            num++;
                        }
                        while (Math.Abs(cur - prev) >= e);
                        Console.WriteLine("K = {0}", num);
                        Console.WriteLine("A{0} = {1}", num - 1, prev);
                        Console.WriteLine("A{0} = {1}", num, cur);
                        break;
                }
            }
            while (task != 0);
        }
    }
}
