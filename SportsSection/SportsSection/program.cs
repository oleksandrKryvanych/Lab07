using System;

namespace SportsSection
{
    internal class Program
    {
        const int Capacity = 100;

        static void Main(string[] args)
        {
            // Паралельні масиви для головної сутності (Спортивна секція)
            int[] ids = new int[Capacity];
            string[] athleteNames = new string[Capacity];      // ПІБ спортсмена
            string[] disciplines = new string[Capacity];       // Вид спорту / напрямок
            int[] sessionsCount = new int[Capacity];           // Кількість відвідувань за місяць
            double[] subscriptionFees = new double[Capacity];  // Вартість абонемента (грн)
            bool[] isPaid = new bool[Capacity];                // Чи оплачено абонемент
            int[] levelIds = new int[Capacity];                // Код рівня підготовки (1-3)

            int count = 0;
            int nextId = 1;

            bool running = true;
            while (running)
            {
                Console.WriteLine("=== Спортивна секція ===");
                Console.WriteLine("1 — Показати всі записи");
                Console.WriteLine("2 — Додати запис");
                Console.WriteLine("3 — Заповнити тестовими даними (6 записів)");
                Console.WriteLine("0 — Вихід");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine();

                Console.Clear();
                switch (choice)
                {
                    case "1":
                        PrintAllRecords(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, count);
                        Pause();
                        break;
                    case "2":
                        AddRecord(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, ref count, ref nextId);
                        Pause();
                        break;
                    case "3":
                        SeedTestData(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, ref count, ref nextId);
                        Pause();
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Невідомий пункт меню.");
                        Pause();
                        break;
                }
            }
        }

        // Збирання полів у локальні змінні та запис у паралельні масиви
        static void AddRecord(
            int[] ids, string[] athleteNames, string[] disciplines,
            int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds,
            ref int count, ref int nextId)
        {
            if (count == Capacity)
            {
                Console.WriteLine("Сховище заповнене. Додати новий запис неможливо.");
                return;
            }

            string name = ReadText("ПІБ спортсмена: ");
            string discipline = ReadText("Вид спорту / напрямок: ");
            int sessions = ReadInt("Кількість тренувань за місяць (1-31): ", 1, 31);
            double fee = ReadDouble("Вартість абонемента, грн (0-50000): ", 0, 50000);
            bool paid = ReadBool("Абонемент оплачено? (так/ні): ");
            int level = ReadInt("Код рівня підготовки (1-початківець, 2-середній, 3-профі): ", 1, 3);

            // Запис усіх полів під одним індексом count
            ids[count] = nextId;
            athleteNames[count] = name;
            disciplines[count] = discipline;
            sessionsCount[count] = sessions;
            subscriptionFees[count] = fee;
            isPaid[count] = paid;
            levelIds[count] = level;

            count++;
            nextId++;

            Console.WriteLine($"Додано запис №{ids[count - 1]}.");
        }

        // Виведення всіх записів таблицею + підсумкова величина
        static void PrintAllRecords(
            int[] ids, string[] athleteNames, string[] disciplines,
            int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds,
            int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine($"{"№",4}  {"ПІБ спортсмена",-24} {"Напрямок",-16} {"Тренув.",8} {"Абон., грн",12} {"Оплач.",8} {"Рівень",7}");
            Console.WriteLine(new string('-', 86));

            for (int i = 0; i < count; i++)
            {
                string paidText = isPaid[i] ? "так" : "ні";
                Console.WriteLine(
                    $"{ids[i],4}  {athleteNames[i],-24} {disciplines[i],-16} {sessionsCount[i],8} {subscriptionFees[i],12:F2} {paidText,8} {levelIds[i],7}");
            }

            Console.WriteLine(new string('-', 86));
            Console.WriteLine($"Записів: {count}.");

            double totalRevenue = CalculateTotalRevenue(subscriptionFees, count);
            Console.WriteLine($"Загальна сума абонементів: {totalRevenue:F2} грн.");
        }

        // Автоматичне заповнення 6 тестовими записами без запитань
        static void SeedTestData(
            int[] ids, string[] athleteNames, string[] disciplines,
            int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds,
            ref int count, ref int nextId)
        {
            string[] sampleNames = { "Іван Петренко", "Олена Коваль", "Максим Бондар", "Анна Шевченко", "Дмитро Ткач", "Софія Мельник" };
            string[] sampleDisciplines = { "Футбол", "Плавання", "Бокс", "Легка атлетика", "Баскетбол", "Плавання" };
            int[] sampleSessions = { 12, 8, 16, 10, 12, 6 };
            double[] sampleFees = { 800, 1200, 950, 700, 850, 1100 };
            bool[] samplePaid = { true, true, false, true, false, true };
            int[] sampleLevels = { 2, 1, 3, 2, 2, 1 };

            int added = 0;
            for (int i = 0; i < sampleNames.Length; i++)
            {
                if (count == Capacity)
                {
                    Console.WriteLine("Сховище заповнене — додано лише частину тестових даних.");
                    break;
                }

                ids[count] = nextId;
                athleteNames[count] = sampleNames[i];
                disciplines[count] = sampleDisciplines[i];
                sessionsCount[count] = sampleSessions[i];
                subscriptionFees[count] = sampleFees[i];
                isPaid[count] = samplePaid[i];
                levelIds[count] = sampleLevels[i];

                count++;
                nextId++;
                added++;
            }

            Console.WriteLine($"Додано тестових записів: {added}.");
        }

        // Рівень Б: окремий метод підрахунку підсумкової величини
        static double CalculateTotalRevenue(double[] subscriptionFees, int count)
        {
            if (count == 0)
            {
                return 0;
            }

            double sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += subscriptionFees[i];
            }
            return sum;
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }
                Console.WriteLine("Рядок не може бути порожнім.");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Потрібне ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, out double value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Потрібне число від {min} до {max}.");
            }
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim().ToLower();
                if (input == "так" || input == "т" || input == "yes" || input == "y")
                {
                    return true;
                }
                if (input == "ні" || input == "н" || input == "no" || input == "n")
                {
                    return false;
                }
                Console.WriteLine("Введіть «так» або «ні».");
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}