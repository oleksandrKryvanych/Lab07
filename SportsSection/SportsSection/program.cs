using System;
using System.Globalization;
using System.Text;

namespace SportsSection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            const int capacity = 100;
            double[] values = new double[capacity];
            int count = 0;

            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine() ?? string.Empty;
                Console.WriteLine();
                running = HandleMenuChoice(choice.Trim(), values, ref count, capacity);
            }
        }

        static bool HandleMenuChoice(string choice, double[] values, ref int count, int capacity)
        {
            switch (choice)
            {
                case "1":
                    ShowAbout();
                    Pause();
                    return true;
                case "2":
                    double from = ReadDouble("Введіть початкову інтенсивність (тренувань/тиж): ", 0.5, 14.0);
                    double to = ReadDouble("Введіть кінцеву інтенсивність (тренувань/тиж): ", from, 14.0);
                    double step = ReadDouble("Введіть крок табулювання: ", 0.1, 5.0);
                    PrintTrainingCostTable(from, to, step);
                    Pause();
                    return true;
                case "3":
                    int rows = ReadInt("Введіть кількість рядків (видів спорту): ", 1, 20);
                    int cols = ReadInt("Введіть кількість стовпців (періодів): ", 1, 20);
                    PrintSessionsMatrix(rows, cols);
                    Pause();
                    return true;
                case "4":
                    double newValue = ReadDouble("Введіть нове значення: ", 0.0, 100000.0);
                    AddValue(values, ref count, newValue, capacity);
                    Console.WriteLine($"Після додавання count = {count}");
                    Pause();
                    return true;
                case "5":
                    PrintValues(values, count);
                    Pause();
                    return true;
                case "6":
                    if (count <= 0)
                    {
                        Console.WriteLine("Масив порожній — видаляти нічого.");
                    }
                    else
                    {
                        PrintValues(values, count);
                        int removeNum = ReadInt($"Введіть номер елемента для видалення (1..{count}): ", 1, count);
                        RemoveAt(values, ref count, removeNum - 1);
                    }
                    Pause();
                    return true;
                case "7":
                    PrintStatistics(values, count);
                    Pause();
                    return true;
                case "8":
                    RunValueVsReferenceDemo();
                    Pause();
                    return true;
                case "0":
                    Console.WriteLine("Роботу завершено. До побачення!");
                    return false;
                default:
                    Console.WriteLine("Немає такого пункту меню. Спробуйте ще раз.");
                    Pause();
                    return true;
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Спортивна секція ===");
            Console.WriteLine("1 - довідка про тему та сутність");
            Console.WriteLine("2 - табулювання вартості від інтенсивності занять");
            Console.WriteLine("3 - таблиця тренувань (види спорту x періоди)");
            Console.WriteLine("4 - додати значення в масив (ref count)");
            Console.WriteLine("5 - показати всі значення масиву");
            Console.WriteLine("6 - видалити значення за номером (RemoveAt)");
            Console.WriteLine("7 - показати статистику (максимум, сума, середнє через out)");
            Console.WriteLine("8 - дослід: значимий тип проти посилального");
            Console.WriteLine("0 - вихід");
            Console.Write("Ваш вибір: ");
        }

        static void AddValue(double[] values, ref int count, double newValue, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Місця більше немає.");
                return;
            }

            values[count] = newValue;
            count++;
        }

        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Помилка: неправильний номер елемента. Масив не змінено.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            count--;
            Console.WriteLine($"Елемент №{index + 1} видалено. Поточна кількість: {count}");
        }

        static bool FindMax(double[] values, int count, out double maxValue, out int maxIndex)
        {
            if (count <= 0)
            {
                maxValue = 0;
                maxIndex = -1;
                return false;
            }

            maxValue = values[0];
            maxIndex = 0;
            for (int i = 1; i < count; i++)
            {
                if (values[i] > maxValue)
                {
                    maxValue = values[i];
                    maxIndex = i;
                }
            }

            return true;
        }

        static void CalculateStatistics(double[] values, int count, out double sum, out double average)
        {
            sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }

            average = count > 0 ? sum / count : 0;
        }

        static void PrintStatistics(double[] values, int count)
        {
            if (!FindMax(values, count, out double maxValue, out int maxIndex))
            {
                Console.WriteLine("Масив порожній — статистику обчислити неможливо.");
                return;
            }

            CalculateStatistics(values, count, out double sum, out double average);
            Console.WriteLine("--- Статистика значень масиву ---");
            Console.WriteLine($"Кількість елементів: {count}");
            Console.WriteLine($"Сума:                {sum:F2}");
            Console.WriteLine($"Середнє значення:    {average:F2}");
            Console.WriteLine($"Максимум:            {maxValue:F2} (№{maxIndex + 1})");
        }

        static void PrintValues(double[] values, int count)
        {
            if (count <= 0)
            {
                Console.WriteLine("Масив порожній.");
                return;
            }

            Console.WriteLine($"{"№",-6} {"Значення",14}");
            Console.WriteLine("---------------------");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,-6} {values[i],14:F2}");
            }
        }

        static void TryChangeIntWithoutRef(int value)
        {
            value = 999;
        }

        static void ChangeFirstElement(int[] numbers)
        {
            if (numbers.Length > 0)
            {
                numbers[0] = 999;
            }
        }

        static void RunValueVsReferenceDemo()
        {
            int originalInt = 50;
            int[] originalArray = { 50, 70, 90 };

            Console.WriteLine("--- Дослід: значимий тип vs посилальний ---");
            Console.WriteLine($"До виклику TryChangeIntWithoutRef: originalInt = {originalInt}");
            TryChangeIntWithoutRef(originalInt);
            Console.WriteLine($"Після виклику TryChangeIntWithoutRef: originalInt = {originalInt} (не змінився, передавалася копія)");

            Console.WriteLine($"\nДо виклику ChangeFirstElement: originalArray[0] = {originalArray[0]}");
            ChangeFirstElement(originalArray);
            Console.WriteLine($"Після виклику ChangeFirstElement: originalArray[0] = {originalArray[0]} (змінився, передалося посилання)");
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? string.Empty;

                if (!int.TryParse(input.Trim(), out int value))
                {
                    Console.WriteLine("Помилка: введіть ціле число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? string.Empty).Trim().Replace(',', '.');

                if (!double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ||
                    double.IsNaN(value) || double.IsInfinity(value))
                {
                    Console.WriteLine("Помилка: введіть коректне дійсне число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        static double CalculateMonthlyLoadCost(double sessionsPerWeek, double baseFee, double ratePerSession)
        {
            return baseFee + ratePerSession * sessionsPerWeek + 25.0 * Math.Pow(sessionsPerWeek, 1.5);
        }

        static int CalculateSessionCell(int sportRow, int periodCol)
        {
            return sportRow * 12 + periodCol * 4;
        }

        static void ShowAbout()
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

        static void PrintTrainingCostTable(double from, double to, double step)
        {
            Console.WriteLine("--- Табулювання: орієнтовна вартість місячного навантаження (грн) ---");
            Console.WriteLine($"{"Тренувань/тиж",15} {"Вартість (грн)",16}");
            Console.WriteLine("-------------------------------");

            for (double load = from; load <= to + 1e-9; load += step)
            {
                double monthlyCost = CalculateMonthlyLoadCost(load, 400.0, 320.0);
                Console.WriteLine($"{load,15:F2} {monthlyCost,16:F2}");
            }
        }

        static void PrintSessionsMatrix(int rows, int cols)
        {
            if (rows <= 0 || cols <= 0)
            {
                Console.WriteLine("Нема чого виводити.");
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
                    int value = CalculateSessionCell(r, c);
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