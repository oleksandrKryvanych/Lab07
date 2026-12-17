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
            Console.WriteLine("Довідка поки не зроблена.");
        }

        static void ShowTrainingCostTable()
        {
            Console.WriteLine("Табулювання поки не зроблене.");
        }

        static void ShowSessionsMatrix()
        {
            Console.WriteLine("Таблиця поки не зроблена.");
        }

        static void Pause()
        {
           Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}