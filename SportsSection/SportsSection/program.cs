using System;

namespace SportsSection
{
    internal class Program
    {
        const int Capacity = 100;

        static void Main(string[] args)
        {
            int[] ids = new int[Capacity];
            string[] athleteNames = new string[Capacity];
            string[] disciplines = new string[Capacity];
            int[] sessionsCount = new int[Capacity];
            double[] subscriptionFees = new double[Capacity];
            bool[] isPaid = new bool[Capacity];
            int[] levelIds = new int[Capacity];

            int count = 0;
            int nextId = 1;

            bool running = true;
            while (running)
            {
                Console.WriteLine("=== Спортивна секція ===");
                Console.WriteLine("1 — Показати всі записи");
                Console.WriteLine("2 — Додати запис");
                Console.WriteLine("3 — Заповнити тестовими даними (6 записів)");
                Console.WriteLine("4 — Пошук (за текстом / за діапазоном вартості)");
                Console.WriteLine("5 — Змінити запис за номером");
                Console.WriteLine("6 — Видалити запис за номером");
                Console.WriteLine("7 — Підсумки");
                Console.WriteLine("0 — Вихід");
                Console.Write("Ваш вибір: ");
                string choice = (Console.ReadLine() ?? "").Trim();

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
                    case "4":
                        SearchMenu(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, count);
                        Pause();
                        break;
                    case "5":
                        EditRecord(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, count);
                        Pause();
                        break;
                    case "6":
                        DeleteRecord(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, ref count);
                        Pause();
                        break;
                    case "7":
                        PrintSummary(ids, subscriptionFees, count);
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

            PrintTableHeader();
            for (int i = 0; i < count; i++)
            {
                PrintRecordRow(i, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds);
            }
            Console.WriteLine(new string('-', 86));
            Console.WriteLine($"Записів: {count}.");
        }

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

        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }

        static void SearchMenu(
            int[] ids, string[] athleteNames, string[] disciplines,
            int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds,
            int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Немає чого шукати.");
                return;
            }

            Console.WriteLine("1 — Пошук за частиною ПІБ спортсмена");
            Console.WriteLine("2 — Пошук за діапазоном вартості абонемента");
            Console.Write("Оберіть тип пошуку: ");
            string subChoice = (Console.ReadLine() ?? "").Trim();

            if (subChoice == "1")
            {
                SearchByName(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, count);
            }
            else if (subChoice == "2")
            {
                SearchByFeeRange(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, count);
            }
            else
            {
                Console.WriteLine("Невідомий тип пошуку.");
            }
        }

        static void SearchByName(
            int[] ids, string[] athleteNames, string[] disciplines,
            int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds,
            int count)
        {
            Console.Write("Введіть частину ПІБ: ");
            string query = (Console.ReadLine() ?? "").Trim();
            if (query.Length == 0)
            {
                Console.WriteLine("Пошуковий запит не може бути порожнім.");
                return;
            }

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (athleteNames[i].Contains(query))
                {
                    if (found == 0)
                    {
                        PrintTableHeader();
                    }
                    PrintRecordRow(i, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine("За вашим запитом нічого не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('-', 86));
                Console.WriteLine($"Знайдено записів: {found}.");
            }
        }

        static void SearchByFeeRange(
            int[] ids, string[] athleteNames, string[] disciplines,
            int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds,
            int count)
        {
            double from = ReadDouble("Вартість ВІД, грн: ", 0, 50000);
            double to = ReadDouble("Вартість ДО, грн: ", 0, 50000);

            if (from > to)
            {
                Console.WriteLine("Помилка: нижня межа не може бути більшою за верхню.");
                return;
            }

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (subscriptionFees[i] >= from && subscriptionFees[i] <= to)
                {
                    if (found == 0)
                    {
                        PrintTableHeader();
                    }
                    PrintRecordRow(i, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine("У вказаному діапазоні записів не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('-', 86));
                Console.WriteLine($"Знайдено записів: {found}.");
            }
        }

        static void EditRecord(
            int[] ids, string[] athleteNames, string[] disciplines,
            int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds,
            int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Номер запису для зміни: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine($"Запису №{id} немає.");
                return;
            }

            Console.WriteLine("Натисніть Enter, щоб залишити поле без змін.");

            Console.Write($"ПІБ спортсмена [{athleteNames[index]}]: ");
            string nameInput = (Console.ReadLine() ?? "").Trim();
            if (nameInput.Length > 0)
            {
                athleteNames[index] = nameInput;
            }

            Console.Write($"Вид спорту [{disciplines[index]}]: ");
            string discInput = (Console.ReadLine() ?? "").Trim();
            if (discInput.Length > 0)
            {
                disciplines[index] = discInput;
            }

            Console.Write($"Кількість тренувань (1-31) [{sessionsCount[index]}]: ");
            string sessInput = (Console.ReadLine() ?? "").Trim();
            if (sessInput.Length > 0)
            {
                if (int.TryParse(sessInput, out int newSess) && newSess >= 1 && newSess <= 31)
                {
                    sessionsCount[index] = newSess;
                }
                else
                {
                    Console.WriteLine("Некоректне число — залишено старе значення.");
                }
            }

            Console.Write($"Вартість абонемента, грн (0-50000) [{subscriptionFees[index]:F2}]: ");
            string feeInput = (Console.ReadLine() ?? "").Trim();
            if (feeInput.Length > 0)
            {
                if (double.TryParse(feeInput, out double newFee) && newFee >= 0 && newFee <= 50000)
                {
                    subscriptionFees[index] = newFee;
                }
                else
                {
                    Console.WriteLine("Некоректна сума — залишено старе значення.");
                }
            }

            string currentPaid = isPaid[index] ? "так" : "ні";
            Console.Write($"Абонемент оплачено? (так/ні) [{currentPaid}]: ");
            string paidInput = (Console.ReadLine() ?? "").Trim().ToLower();
            if (paidInput == "так" || paidInput == "т")
            {
                isPaid[index] = true;
            }
            else if (paidInput == "ні" || paidInput == "н")
            {
                isPaid[index] = false;
            }

            Console.Write($"Рівень підготовки (1-3) [{levelIds[index]}]: ");
            string levelInput = (Console.ReadLine() ?? "").Trim();
            if (levelInput.Length > 0)
            {
                if (int.TryParse(levelInput, out int newLevel) && newLevel >= 1 && newLevel <= 3)
                {
                    levelIds[index] = newLevel;
                }
                else
                {
                    Console.WriteLine("Некоректний код — залишено старе значення.");
                }
            }

            Console.WriteLine($"Запис №{ids[index]} оновлено.");
        }

        static void DeleteRecord(
            int[] ids, string[] athleteNames, string[] disciplines,
            int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds,
            ref int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Номер запису для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine($"Запису №{id} немає.");
                return;
            }

            Console.Write($"Видалити запис №{id} ({athleteNames[index]})? (так/ні): ");
            string confirm = (Console.ReadLine() ?? "").Trim().ToLower();
            if (confirm != "так")
            {
                Console.WriteLine("Скасовано.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                athleteNames[i] = athleteNames[i + 1];
                disciplines[i] = disciplines[i + 1];
                sessionsCount[i] = sessionsCount[i + 1];
                subscriptionFees[i] = subscriptionFees[i + 1];
                isPaid[i] = isPaid[i + 1];
                levelIds[i] = levelIds[i + 1];
            }

            count--;
            Console.WriteLine($"Запис №{id} видалено. Лишилося записів: {count}.");
        }

        static bool CalculateSummary(
            int[] ids, double[] subscriptionFees, int count,
            out double totalSum, out double average,
            out double maxFee, out int maxId,
            out double minFee, out int minId)
        {
            if (count == 0)
            {
                totalSum = 0;
                average = 0;
                maxFee = 0;
                maxId = -1;
                minFee = 0;
                minId = -1;
                return false;
            }

            totalSum = subscriptionFees[0];
            maxFee = subscriptionFees[0];
            maxId = ids[0];
            minFee = subscriptionFees[0];
            minId = ids[0];

            for (int i = 1; i < count; i++)
            {
                double fee = subscriptionFees[i];
                totalSum += fee;

                if (fee > maxFee)
                {
                    maxFee = fee;
                    maxId = ids[i];
                }

                if (fee < minFee)
                {
                    minFee = fee;
                    minId = ids[i];
                }
            }

            average = totalSum / count;
            return true;
        }

        static void PrintSummary(int[] ids, double[] subscriptionFees, int count)
        {
            bool hasData = CalculateSummary(
                ids, subscriptionFees, count,
                out double totalSum, out double average,
                out double maxFee, out int maxId,
                out double minFee, out int minId);

            if (!hasData)
            {
                Console.WriteLine("Сховище порожнє. Неможливо обчислити підсумки.");
                return;
            }

            Console.WriteLine("=== Підсумки ===");
            Console.WriteLine($"Кількість записів: {count}");
            Console.WriteLine($"Загальна сума абонементів: {totalSum:F2} грн");
            Console.WriteLine($"Середня вартість абонемента: {average:F2} грн");
            Console.WriteLine($"Найдорожчий абонемент: {maxFee:F2} грн (запис №{maxId})");
            Console.WriteLine($"Найдешевший абонемент: {minFee:F2} грн (запис №{minId})");
        }

        static void PrintTableHeader()
        {
            Console.WriteLine($"{"№",4}  {"ПІБ спортсмена",-24} {"Напрямок",-16} {"Тренув.",8} {"Абон., грн",12} {"Оплач.",8} {"Рівень",7}");
            Console.WriteLine(new string('-', 86));
        }

        static void PrintRecordRow(
            int i, int[] ids, string[] athleteNames, string[] disciplines,
            int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds)
        {
            string paidText = isPaid[i] ? "так" : "ні";
            Console.WriteLine(
                $"{ids[i],4}  {athleteNames[i],-24} {disciplines[i],-16} {sessionsCount[i],8} {subscriptionFees[i],12:F2} {paidText,8} {levelIds[i],7}");
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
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
                string input = Console.ReadLine() ?? "";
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
                string input = Console.ReadLine() ?? "";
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