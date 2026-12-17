using System;
using System.Text;

namespace SportsSection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool running = true;
            while (running)
            {
                Console.WriteLine("=== Спортивна секція ===");
                Console.WriteLine("Користувач: гість");
                Console.WriteLine("1 - довідка про тему та сутність");
                Console.WriteLine("2 - табулювання вартості від інтенсивності занять");
                Console.WriteLine("3 - таблиця тренувань (види спорту x періоди)");
                Console.WriteLine("4 - показати всіх вихованців (буде пізніше)");
                Console.WriteLine("5 - додати вихованця (буде пізніше)");
                Console.WriteLine("0 - вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine() ?? string.Empty;
                Console.WriteLine();

                switch (choice.Trim())
                {
                    case "1":
                        ShowInfo();
                        Pause();
                        break;
                    case "2":
                        ShowTrainingCostTable();
                        Pause();
                        break;
                    case "3":
                        ShowSessionsMatrix();
                        Pause();
                        break;
                    case "4":
                    case "5":
                        Console.WriteLine("Цей пункт буде реалізовано в наступних лабораторних роботах.");
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("Роботу завершено. До побачення!");
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту меню. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        static void ShowInfo()
        {
            Console.WriteLine("--- Довідка про проєкт ---");
            Console.WriteLine("Тема: Спортивна секція");
            Console.WriteLine("Головна сутність: Вихованець");
            Console.WriteLine("Довідник: Вид спорту (код, назва, чи активний)");
            Console.WriteLine("Підсумкова величина: розподіл вихованців за віковими групами");
            Console.WriteLine("\nПоля головної сутності «Вихованець»:");
            Console.WriteLine("  1. номер (int)");
            Console.WriteLine("  2. прізвище та ім'я (string)");
            Console.WriteLine("  3. рік народження (int)");
            Console.WriteLine("  4. код виду спорту з довідника (int)");
            Console.WriteLine("  5. розряд (string)");
            Console.WriteLine("  6. дата вступу (DateTime)");
            Console.WriteLine("  7. кількість тренувань на тиждень (int)");
        }

        static void ShowTrainingCostTable()
        {
            Console.WriteLine("--- Табулювання: орієнтовна вартість місячного навантаження (грн) ---");
            double from = 1.0;
            double to = 4.5;
            double step = 0.5;

            Console.WriteLine($"{"Тренувань/тиж",15} {"Вартість (грн)",16}");
            Console.WriteLine("-------------------------------");

            for (double load = from; load <= to + 1e-9; load += step)
            {
                double monthlyCost = 400.0 + 320.0 * load + 25.0 * Math.Pow(load, 1.5);
                Console.WriteLine($"{load,15:F2} {monthlyCost,16:F2}");
            }
        }

        static void ShowSessionsMatrix()
        {
            Console.WriteLine("--- Таблиця занять (умовні значення за рядками та стовпцями) ---");
            Console.Write("Введіть кількість рядків (наприклад, видів спорту): ");
            string rowsInput = Console.ReadLine() ?? string.Empty;

            Console.Write("Введіть кількість стовпців (наприклад, днів/періодів): ");
            string colsInput = Console.ReadLine() ?? string.Empty;

            if (!int.TryParse(rowsInput.Trim(), out int rows) ||
                !int.TryParse(colsInput.Trim(), out int cols) ||
                rows <= 0 || cols <= 0)
            {
                Console.WriteLine("Помилка: кількість рядків і стовпців має бути додатним цілим числом.");
                return;
            }

            const int colWidth = 9;
            const int labelWidth = 10;

            Console.WriteLine();
            Console.Write($"{"Ряд\\Стовп",-labelWidth}");
            for (int c = 1; c <= cols; c++)
            {
                Console.Write($"{"П" + c,colWidth}");
            }
            Console.WriteLine($"{"Разом",colWidth}");

            int[] colTotals = new int[cols];
            int grandTotal = 0;

            for (int r = 1; r <= rows; r++)
            {
                Console.Write($"{"Вид " + r,-labelWidth}");
                int rowSum = 0;

                for (int c = 1; c <= cols; c++)
                {
                    int value = r * 12 + c * 4;
                    rowSum += value;
                    colTotals[c - 1] += value;
                    Console.Write($"{value,colWidth}");
                }

                grandTotal += rowSum;
                Console.WriteLine($"{rowSum,colWidth}");
            }

            Console.Write($"{"Підсумок",-labelWidth}");
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{colTotals[c],colWidth}");
            }
            Console.WriteLine($"{grandTotal,colWidth}");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}