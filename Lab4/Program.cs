using System;

namespace Lab4
{
    class Program
    {
        static void Main(string[] args)
        {
            char again = 'y';
            Random rand = new Random();
            int wins = 0;
            int losses = 0;
            const int maxAttempts = 7;

            while (again == 'y')
            {
                int i = rand.Next(101);
                bool win = false;
                int attempt = 1;

                Console.WriteLine("Компьютер загадал число от 0 до 100");

                if (i > 50) Console.WriteLine("Число больше 50");
                else Console.WriteLine("Число меньше или равно 50");

                Console.WriteLine("У вас {0} попыток", maxAttempts);

                while (attempt <= maxAttempts && !win)
                {
                    Console.Write("Попытка {0}: ", attempt);
                    int x;

                    if (!int.TryParse(Console.ReadLine(), out x) || x < 0 || x > 100)
                    {
                        Console.WriteLine("Ошибка! Введите целое число от 0 до 100");
                        continue;
                    }

                    if (x == i)
                    {
                        win = true;
                    }
                    else
                    {
                        if (x < i) Console.WriteLine("Загаданное число больше");
                        else Console.WriteLine("Загаданное число меньше");
                        attempt++;
                    }
                }

                if (win)
                {
                    wins++;
                    Console.WriteLine("Поздравляем! Вы победили свой компьютер");
                    Console.WriteLine("Использовано попыток: {0}", attempt);
                }
                else
                {
                    losses++;
                    Console.WriteLine("Вы проиграли! Компьютер загадал число " + i);
                }

                Console.WriteLine("Счет: побед - {0}, поражений - {1}", wins, losses);

                string answer;
                do
                {
                    Console.WriteLine("Попробовать еще? (y = Да, n = Нет)");
                    answer = (Console.ReadLine() ?? "n").Trim().ToLower();
                }
                while (answer != "y" && answer != "n");

                again = answer[0];
                Console.WriteLine();
            }
        }
    }
}
