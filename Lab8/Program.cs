using System;

namespace Lab8
{
    class Program
    {
        static Random rand = new Random();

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

        static int[,] CreateInt(int rows, int cols, int min, int max)
        {
            int[,] a = new int[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    a[i, j] = rand.Next(min, max + 1);
            return a;
        }

        static double[,] CreateDouble(int n)
        {
            double[,] a = new double[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    a[i, j] = Math.Round(rand.NextDouble() * 20 - 10, 1);
            return a;
        }

        static void Print(string title, int[,] a)
        {
            Console.WriteLine(title);
            for (int i = 0; i < a.GetLength(0); i++)
            {
                for (int j = 0; j < a.GetLength(1); j++)
                    Console.Write("{0,5}", a[i, j]);
                Console.WriteLine();
            }
        }

        static void Print(string title, double[,] a)
        {
            Console.WriteLine(title);
            for (int i = 0; i < a.GetLength(0); i++)
            {
                for (int j = 0; j < a.GetLength(1); j++)
                    Console.Write("{0,8:f1}", a[i, j]);
                Console.WriteLine();
            }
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
                        int[,] a1 = CreateInt(8, 8, -20, 20);
                        Print("Матрица 8x8:", a1);
                        int sum = 0;
                        foreach (int x in a1)
                            if (x < 0) sum += x;
                        Console.WriteLine("Сумма отрицательных элементов: {0}", sum);
                        break;

                    case 2:
                        int[,] a2 = CreateInt(6, 9, -20, 20);
                        Print("Матрица 6x9:", a2);
                        for (int i = 0; i < 6; i++)
                            for (int j = 0; j < 9 / 2; j++)
                            {
                                int t = a2[i, j];
                                a2[i, j] = a2[i, 8 - j];
                                a2[i, 8 - j] = t;
                            }
                        Print("После перестановки столбцов:", a2);
                        break;

                    case 3:
                        int[,] a3 = CreateInt(11, 11, -20, 20);
                        Print("Матрица 11x11:", a3);
                        int count = 0;
                        foreach (int x in a3)
                            if (x > 0) count++;
                        Console.WriteLine("Количество положительных элементов: {0}", count);
                        break;

                    case 4:
                        int n4 = ReadInt("Введите порядок n (2-8): ", 2, 8);
                        double[,] a4 = CreateDouble(n4);
                        Print("Исходная матрица:", a4);
                        for (int j = 0; j < n4 - 1; j++)
                        {
                            double t = a4[n4 - 1, j];
                            a4[n4 - 1, j] = a4[j, n4 - 1];
                            a4[j, n4 - 1] = t;
                        }
                        Print("Последняя строка и последний столбец поменяны:", a4);
                        break;

                    case 5:
                        int n5 = ReadInt("Введите порядок n (2-8): ", 2, 8);
                        double[,] first = CreateDouble(n5);
                        double[,] second = CreateDouble(n5);
                        double[,] result = new double[n5, n5];
                        Print("Первая матрица:", first);
                        Print("Вторая матрица:", second);
                        for (int i = 0; i < n5; i++)
                        {
                            double rowMax = second[i, 0];
                            for (int j = 1; j < n5; j++)
                                if (second[i, j] > rowMax) rowMax = second[i, j];
                            for (int j = 0; j < n5; j++)
                                result[i, j] = first[i, j] * rowMax;
                        }
                        Print("Новая матрица:", result);
                        break;

                    case 6:
                        int n6 = ReadInt("Введите порядок n (2-8): ", 2, 8);
                        double[,] a6 = CreateDouble(n6);
                        Print("Исходная матрица:", a6);
                        int minRow = 0, minCol = 0, maxRow = 0, maxCol = 0;
                        for (int i = 0; i < n6; i++)
                            for (int j = 0; j < n6; j++)
                            {
                                if (a6[i, j] < a6[minRow, minCol]) { minRow = i; minCol = j; }
                                if (a6[i, j] > a6[maxRow, maxCol]) { maxRow = i; maxCol = j; }
                            }
                        double min = a6[minRow, minCol];
                        double max = a6[maxRow, maxCol];
                        a6[minRow, minCol] = max;
                        a6[maxRow, maxCol] = min;
                        Console.WriteLine("Наименьший: {0:f1}, наибольший: {1:f1}", min, max);
                        Print("После обмена:", a6);
                        break;

                    case 7:
                        int n7 = ReadInt("Введите порядок n (2-10): ", 2, 10);
                        int[,] a7 = CreateInt(n7, n7, -20, 20);
                        Print("Исходная матрица:", a7);
                        for (int i = 0; i < n7; i++)
                            for (int j = i + 1; j < n7; j++)
                            {
                                int t = a7[i, j];
                                a7[i, j] = a7[j, i];
                                a7[j, i] = t;
                            }
                        Print("Строки заменены столбцами:", a7);
                        break;

                    case 8:
                        int m8 = ReadInt("Введите число строк M (1-10): ", 1, 10);
                        int n8 = ReadInt("Введите число столбцов N (1-10): ", 1, 10);
                        int[,] a8 = CreateInt(m8, n8, 0, 9);
                        Print("Матрица:", a8);
                        bool any = false;
                        for (int i = 0; i < m8; i++)
                        {
                            bool different = true;
                            for (int j = 0; j < n8; j++)
                                for (int k = j + 1; k < n8; k++)
                                    if (a8[i, j] == a8[i, k]) different = false;
                            if (different)
                            {
                                Console.WriteLine("Все элементы различны в строке {0}", i + 1);
                                any = true;
                            }
                        }
                        if (!any) Console.WriteLine("Таких строк нет");
                        break;

                    case 9:
                        int m9 = ReadInt("Введите порядок M (2-6): ", 2, 6);
                        int[,] a9 = new int[m9, m9];
                        for (int i = 0; i < m9; i++)
                            for (int j = 0; j < m9; j++)
                                a9[i, j] = ReadInt("a[" + (i + 1) + "," + (j + 1) + "] = ", -1000, 1000);
                        Print("Матрица:", a9);
                        int magic = 0;
                        for (int j = 0; j < m9; j++)
                            magic += a9[0, j];
                        bool isMagic = true;
                        int diagonal1 = 0;
                        int diagonal2 = 0;
                        for (int i = 0; i < m9; i++)
                        {
                            int rowSum = 0;
                            int colSum = 0;
                            for (int j = 0; j < m9; j++)
                            {
                                rowSum += a9[i, j];
                                colSum += a9[j, i];
                            }
                            if (rowSum != magic || colSum != magic) isMagic = false;
                            diagonal1 += a9[i, i];
                            diagonal2 += a9[i, m9 - 1 - i];
                        }
                        if (diagonal1 != magic || diagonal2 != magic) isMagic = false;
                        if (isMagic)
                            Console.WriteLine("Это магический квадрат, сумма равна {0}", magic);
                        else
                            Console.WriteLine("Это не магический квадрат");
                        break;

                    case 10:
                        int m10 = ReadInt("Введите число строк M (1-10): ", 1, 10);
                        int n10 = ReadInt("Введите число столбцов N (2-10): ", 2, 10);
                        int[,] a10 = CreateInt(m10, n10, -20, 20);
                        Print("Исходная матрица:", a10);
                        for (int pass = 0; pass < n10 - 1; pass++)
                            for (int j = 0; j < n10 - 1 - pass; j++)
                                if (a10[m10 - 1, j] < a10[m10 - 1, j + 1])
                                    for (int i = 0; i < m10; i++)
                                    {
                                        int t = a10[i, j];
                                        a10[i, j] = a10[i, j + 1];
                                        a10[i, j + 1] = t;
                                    }
                        Print("Столбцы упорядочены по последней строке:", a10);
                        break;
                }
            }
            while (task != 0);
        }
    }
}
