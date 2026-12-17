using System;
using System.Text;

namespace SportsSection
{
    internal class Program
    {
        const int Capacity = 100;
        const int CatCapacity = 20;
        const int UserCapacity = 20;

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

            int[] catIds = new int[CatCapacity];
            string[] catNames = new string[CatCapacity];
            bool[] catActive = new bool[CatCapacity];
            int catCount = 0;
            int nextCatId = 1;

            // Третя сутність: Користувачі
            int[] userIds = new int[UserCapacity];
            string[] logins = new string[UserCapacity];
            int[] passwordHashes = new int[UserCapacity];
            string[] fullNames = new string[UserCapacity];
            string[] roles = new string[UserCapacity];
            bool[] userActive = new bool[UserCapacity];
            int userCount = 0;
            int nextUserId = 1;

            SeedCategories(catIds, catNames, catActive, ref catCount, ref nextCatId);
            SeedAdmin(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId);

            bool running = true;
            while (running)
            {
                Console.WriteLine("=== Спортивна секція ===");
                Console.WriteLine("1 — Показати всі записи");
                Console.WriteLine("2 — Додати запис");
                Console.WriteLine("3 — Заповнити тестовими даними (6 записів)");
                Console.WriteLine("4 — Пошук (усі текстові поля / діапазон вартості)");
                Console.WriteLine("5 — Змінити запис за номером");
                Console.WriteLine("6 — Видалити запис за номером");
                Console.WriteLine("7 — Підсумки");
                Console.WriteLine("8 — Довідник рівнів");
                Console.WriteLine("9 — Зведена таблиця (2D-масив)");
                Console.WriteLine("10 — Дослід кодів символів (ASCII / Unicode / UTF-8)");
                Console.WriteLine("0 — Вихід");
                Console.Write("Ваш вибір: ");
                string choice = (Console.ReadLine() ?? "").Trim();

                Console.Clear();
                switch (choice)
                {
                    case "1":
                        PrintAllRecords(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, count, catIds, catNames, catCount);
                        Pause();
                        break;
                    case "2":
                        AddRecord(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, ref count, ref nextId, catIds, catNames, catActive, catCount);
                        Pause();
                        break;
                    case "3":
                        SeedTestData(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, ref count, ref nextId);
                        Pause();
                        break;
                    case "4":
                        SearchMenu(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, count, catIds, catNames, catCount);
                        Pause();
                        break;
                    case "5":
                        EditRecord(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, count, catIds, catNames, catActive, catCount);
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
                    case "8":
                        CategoryMenu(catIds, catNames, catActive, ref catCount, ref nextCatId);
                        Pause();
                        break;
                    case "9":
                        PivotTableMenu(levelIds, isPaid, subscriptionFees, count, catIds, catNames, catCount);
                        Pause();
                        break;
                    case "10":
                        InspectTextCodes();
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

        // ==================== ДОСЛІД КОДІВ СИМВОЛІВ ====================

        static void InspectTextCodes()
        {
            Console.Write("Введіть рядок для аналізу (латиниця, кирилиця, цифри, емодзі): ");
            string text = Console.ReadLine() ?? "";

            Console.WriteLine($"\n{"Символ",-8} {"Код (dec)",12} {"UTF-8, байт",12}");
            Console.WriteLine(new string('-', 35));

            for (int i = 0; i < text.Length; i++)
            {
                if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
                {
                    string emoji = text.Substring(i, 2);
                    int codePoint = char.ConvertToUtf32(text[i], text[i + 1]);
                    int bytes = Encoding.UTF8.GetByteCount(emoji);
                    Console.WriteLine($"{emoji,-8} {codePoint,12} {bytes,12}");
                    i++;
                }
                else
                {
                    char c = text[i];
                    string ch = c == ' ' ? "' '" : c.ToString();
                    int code = (int)c;
                    int bytes = Encoding.UTF8.GetByteCount(new char[] { c });
                    Console.WriteLine($"{ch,-8} {code,12} {bytes,12}");
                }
            }

            Console.WriteLine(new string('-', 35));
            Console.WriteLine($"Довжина у символах (Length): {text.Length}");
            Console.WriteLine($"Обсяг у UTF-8 (GetByteCount): {Encoding.UTF8.GetByteCount(text)} байт");
        }

        // ==================== КОРИСТУВАЧІ ====================

        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++)
            {
                hash = hash * 31 + (int)password[i];
            }
            return hash;
        }

        static void SeedAdmin(
            int[] userIds, string[] logins, int[] passwordHashes,
            string[] fullNames, string[] roles, bool[] userActive,
            ref int userCount, ref int nextUserId)
        {
            if (userCount > 0) return;

            userIds[userCount] = nextUserId++;
            logins[userCount] = "admin";
            passwordHashes[userCount] = PasswordHash("admin123");
            fullNames[userCount] = "Головний Адміністратор";
            roles[userCount] = "адміністратор";
            userActive[userCount] = true;
            userCount++;
        }

        // ==================== ОБРОБКА РЯДКІВ ====================

        static string Normalize(string input)
        {
            if (input == null) return "";
            string result = input.Trim();
            while (result.Contains("  "))
                result = result.Replace("  ", " ");
            return result;
        }

        static string Fit(string value, int width)
        {
            if (value == null) value = "";
            if (value.Length <= width) return value.PadRight(width);
            return value.Substring(0, width - 1) + "…";
        }

        static bool LooksLikeName(string value)
        {
            int letters = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c)) letters++;
                else if (c != ' ' && c != '-' && c != '\'') return false;
            }
            return letters >= 2;
        }

        static string ReadNameText(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine() ?? "");
                if (value.Length < minLength) { Console.WriteLine($"Треба щонайменше {minLength} символи."); continue; }
                if (value.Length > maxLength) { Console.WriteLine($"Не більше {maxLength} символів."); continue; }
                if (!LooksLikeName(value)) { Console.WriteLine("Дозволені лише літери, пробіли, дефіс та апостроф."); continue; }
                return value;
            }
        }

        static bool MatchText(string source, string query, bool startsWithOnly)
        {
            if (startsWithOnly) return source.StartsWith(query, StringComparison.OrdinalIgnoreCase);
            return source.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // ==================== ДОВІДНИК КАТЕГОРІЙ ====================

        static void SeedCategories(int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId)
        {
            string[] defaults = { "Початківець", "Середній", "Профі", "Ветеран" };
            for (int i = 0; i < defaults.Length && catCount < CatCapacity; i++)
            {
                catIds[catCount] = nextCatId++;
                catNames[catCount] = defaults[i];
                catActive[catCount] = true;
                catCount++;
            }
        }

        static void CategoryMenu(int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId)
        {
            Console.WriteLine("=== Довідник рівнів підготовки ===");
            Console.WriteLine("1 — Показати всі позиції");
            Console.WriteLine("2 — Додати нову позицію");
            Console.WriteLine("3 — Вимкнути позицію");
            Console.Write("Ваш вибір: ");
            string sub = (Console.ReadLine() ?? "").Trim();

            if (sub == "1") PrintCategories(catIds, catNames, catActive, catCount, false);
            else if (sub == "2") AddCategory(catIds, catNames, catActive, ref catCount, ref nextCatId);
            else if (sub == "3") DisableCategory(catIds, catNames, catActive, catCount);
            else Console.WriteLine("Невідомий пункт.");
        }

        static void PrintCategories(int[] catIds, string[] catNames, bool[] catActive, int catCount, bool onlyActive)
        {
            if (catCount == 0) { Console.WriteLine("Довідник порожній."); return; }
            Console.WriteLine($"{"Код",4}  {"Назва рівня",-20} {"Статус",-12}");
            Console.WriteLine(new string('-', 38));
            for (int i = 0; i < catCount; i++)
            {
                if (onlyActive && !catActive[i]) continue;
                Console.WriteLine($"{catIds[i],4}  {Fit(catNames[i], 20)} {(catActive[i] ? "активний" : "вимкнений"),-12}");
            }
        }

        static void AddCategory(int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId)
        {
            if (catCount == CatCapacity) { Console.WriteLine("Довідник заповнений."); return; }
            string name = ReadNameText("Назва нового рівня: ", 2, 25);
            for (int i = 0; i < catCount; i++)
                if (catNames[i].ToLower() == name.ToLower()) { Console.WriteLine("Такий рівень уже існує."); return; }

            catIds[catCount] = nextCatId++;
            catNames[catCount] = name;
            catActive[catCount] = true;
            catCount++;
            Console.WriteLine($"Додано рівень «{name}».");
        }

        static void DisableCategory(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            PrintCategories(catIds, catNames, catActive, catCount, false);
            if (catCount == 0) return;
            int id = ReadInt("Код рівня для вимкнення: ", 1, int.MaxValue);
            int idx = CategoryIndex(catIds, catCount, id);
            if (idx == -1) { Console.WriteLine("Позиції з таким кодом немає."); return; }
            catActive[idx] = false;
            Console.WriteLine($"Рівень «{catNames[idx]}» вимкнено.");
        }

        static int CategoryIndex(int[] catIds, int catCount, int id)
        {
            for (int i = 0; i < catCount; i++) if (catIds[i] == id) return i;
            return -1;
        }

        static string CategoryName(int[] catIds, string[] catNames, int catCount, int id)
        {
            int idx = CategoryIndex(catIds, catCount, id);
            return idx >= 0 ? catNames[idx] : "(невідомий)";
        }

        static bool HasActiveCategories(bool[] catActive, int catCount)
        {
            for (int i = 0; i < catCount; i++) if (catActive[i]) return true;
            return false;
        }

        static int SelectActiveCategory(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            PrintCategories(catIds, catNames, catActive, catCount, true);
            while (true)
            {
                int id = ReadInt("Оберіть код активного рівня: ", 1, int.MaxValue);
                int idx = CategoryIndex(catIds, catCount, id);
                if (idx >= 0 && catActive[idx]) return id;
                Console.WriteLine("Оберіть код зі списку активних рівнів.");
            }
        }

        // ==================== ЗВЕДЕНА ТАБЛИЦЯ ====================

        static void PivotTableMenu(int[] levelIds, bool[] isPaid, double[] subscriptionFees, int count, int[] catIds, string[] catNames, int catCount)
        {
            if (count == 0 || catCount == 0) { Console.WriteLine("Недостатньо даних."); return; }
            Console.WriteLine("1 — Кількість записів\n2 — Сума вартості абонементів, грн");
            string mode = (Console.ReadLine() ?? "").Trim();
            bool bySum = (mode == "2");
            if (mode != "1" && mode != "2") { Console.WriteLine("Невідомий режим."); return; }
            double[,] grid = BuildGrid(levelIds, isPaid, subscriptionFees, count, catIds, catCount, bySum);
            PrintPivotTable(grid, catNames, bySum);
        }

        static double[,] BuildGrid(int[] levelIds, bool[] isPaid, double[] subscriptionFees, int count, int[] catIds, int catCount, bool bySum)
        {
            double[,] grid = new double[catCount, 2];
            for (int k = 0; k < count; k++)
            {
                int row = CategoryIndex(catIds, catCount, levelIds[k]);
                int col = isPaid[k] ? 0 : 1;
                if (row >= 0) grid[row, col] += bySum ? subscriptionFees[k] : 1;
            }
            return grid;
        }

        static void PrintPivotTable(double[,] grid, string[] catNames, bool bySum)
        {
            int rows = grid.GetLength(0), cols = grid.GetLength(1);
            double[] colTotals = new double[cols];
            double grandTotal = 0;
            Console.WriteLine($"{"Рівень",-18} {"Оплачено",12} {"Не оплач.",12} {"Разом",12}");
            Console.WriteLine(new string('-', 56));
            for (int i = 0; i < rows; i++)
            {
                double rowTotal = 0;
                Console.Write($"{Fit(catNames[i], 18)} ");
                for (int j = 0; j < cols; j++)
                {
                    rowTotal += grid[i, j];
                    colTotals[j] += grid[i, j];
                    Console.Write(bySum ? $"{grid[i, j],12:F2} " : $"{grid[i, j],12:F0} ");
                }
                grandTotal += rowTotal;
                Console.WriteLine(bySum ? $"{rowTotal,12:F2}" : $"{rowTotal,12:F0}");
            }
            Console.WriteLine(new string('-', 56));
            Console.Write($"{"Всього",-18} ");
            for (int j = 0; j < cols; j++)
                Console.Write(bySum ? $"{colTotals[j],12:F2} " : $"{colTotals[j],12:F0} ");
            Console.WriteLine(bySum ? $"{grandTotal,12:F2}" : $"{grandTotal,12:F0}");
        }

        // ==================== ОСНОВНІ ОПЕРАЦІЇ (CRUD) ====================

        static void AddRecord(int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, ref int count, ref int nextId, int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (count == Capacity) { Console.WriteLine("Сховище заповнене."); return; }
            if (!HasActiveCategories(catActive, catCount)) { Console.WriteLine("Немає активних рівнів."); return; }

            ids[count] = nextId++;
            athleteNames[count] = ReadNameText("ПІБ спортсмена: ", 2, 50);
            disciplines[count] = ReadNameText("Вид спорту: ", 2, 30);
            sessionsCount[count] = ReadInt("Кількість тренувань (1-31): ", 1, 31);
            subscriptionFees[count] = ReadDouble("Вартість, грн (0-50000): ", 0, 50000);
            isPaid[count] = ReadBool("Оплачено? (так/ні): ");
            levelIds[count] = SelectActiveCategory(catIds, catNames, catActive, catCount);
            count++;
            Console.WriteLine($"Додано запис №{ids[count - 1]}.");
        }

        static void PrintAllRecords(int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, int count, int[] catIds, string[] catNames, int catCount)
        {
            if (count == 0) { Console.WriteLine("Записів поки немає."); return; }
            PrintTableHeader();
            for (int i = 0; i < count; i++)
                PrintRecordRow(i, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, catIds, catNames, catCount);
            Console.WriteLine($"Записів: {count}.");
        }

        static void SeedTestData(int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, ref int count, ref int nextId)
        {
            string[] sampleNames = { "Іван Петренко", "Олена Коваль", "Максим Бондар", "Анна Шевченко", "Дмитро Ткач", "Софія Мельник" };
            string[] sampleDisciplines = { "Футбол", "Плавання", "Бокс", "Легка атлетика", "Баскетбол", "Плавання" };
            int[] sampleSessions = { 12, 8, 16, 10, 12, 6 };
            double[] sampleFees = { 800, 1200, 950, 700, 850, 1100 };
            bool[] samplePaid = { true, true, false, true, false, true };
            int[] sampleLevels = { 2, 1, 3, 2, 2, 1 };
            for (int i = 0; i < sampleNames.Length && count < Capacity; i++)
            {
                ids[count] = nextId++;
                athleteNames[count] = sampleNames[i];
                disciplines[count] = sampleDisciplines[i];
                sessionsCount[count] = sampleSessions[i];
                subscriptionFees[count] = sampleFees[i];
                isPaid[count] = samplePaid[i];
                levelIds[count] = sampleLevels[i];
                count++;
            }
            Console.WriteLine("Додано 6 тестових записів.");
        }

        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++) if (ids[i] == id) return i;
            return -1;
        }

        static void SearchMenu(int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, int count, int[] catIds, string[] catNames, int catCount)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            Console.WriteLine("1 — Пошук по всіх текстових полях\n2 — За діапазоном вартості");
            string sub = (Console.ReadLine() ?? "").Trim();
            if (sub == "1")
            {
                Console.Write("Запит: ");
                string q = Normalize(Console.ReadLine() ?? "");
                if (q.Length == 0) { Console.WriteLine("Запит порожній."); return; }
                Console.Write("Режим (1 — будь-де, 2 — з початку): ");
                bool startsWithOnly = ((Console.ReadLine() ?? "").Trim() == "2");
                int found = 0;
                for (int i = 0; i < count; i++)
                {
                    string lvlName = CategoryName(catIds, catNames, catCount, levelIds[i]);
                    string matched = "";
                    if (MatchText(athleteNames[i], q, startsWithOnly)) matched += "ПІБ; ";
                    if (MatchText(disciplines[i], q, startsWithOnly)) matched += "Вид спорту; ";
                    if (MatchText(lvlName, q, startsWithOnly)) matched += "Рівень; ";
                    if (matched.Length > 0)
                    {
                        if (found == 0) PrintTableHeader();
                        PrintRecordRow(i, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, catIds, catNames, catCount);
                        Console.WriteLine($"      ↳ Збіг у полі: {matched.TrimEnd(' ', ';')}");
                        found++;
                    }
                }
                Console.WriteLine(found == 0 ? "Нічого не знайдено." : $"Знайдено: {found}.");
            }
            else if (sub == "2")
            {
                double from = ReadDouble("Від, грн: ", 0, 50000);
                double to = ReadDouble("До, грн: ", 0, 50000);
                if (from > to) { Console.WriteLine("Нижня межа більша за верхню."); return; }
                for (int i = 0; i < count; i++)
                    if (subscriptionFees[i] >= from && subscriptionFees[i] <= to)
                        PrintRecordRow(i, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, catIds, catNames, catCount);
            }
        }

        static void EditRecord(int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, int count, int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            int id = ReadInt("Номер запису: ", 1, int.MaxValue);
            int idx = FindIndexById(ids, count, id);
            if (idx == -1) { Console.WriteLine("Запис не знайдено."); return; }
            Console.Write($"ПІБ [{athleteNames[idx]}]: ");
            string n = Normalize(Console.ReadLine() ?? "");
            if (n.Length > 0 && LooksLikeName(n) && n.Length <= 50) athleteNames[idx] = n;
            Console.WriteLine("Оновлено.");
        }

        static void DeleteRecord(int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, ref int count)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            int id = ReadInt("Номер запису: ", 1, int.MaxValue);
            int idx = FindIndexById(ids, count, id);
            if (idx == -1) { Console.WriteLine("Запис не знайдено."); return; }
            for (int i = idx; i < count - 1; i++)
            {
                ids[i] = ids[i + 1]; athleteNames[i] = athleteNames[i + 1]; disciplines[i] = disciplines[i + 1];
                sessionsCount[i] = sessionsCount[i + 1]; subscriptionFees[i] = subscriptionFees[i + 1];
                isPaid[i] = isPaid[i + 1]; levelIds[i] = levelIds[i + 1];
            }
            count--;
            Console.WriteLine("Видалено.");
        }

        static void PrintSummary(int[] ids, double[] subscriptionFees, int count)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            double sum = subscriptionFees[0], max = subscriptionFees[0], min = subscriptionFees[0];
            for (int i = 1; i < count; i++)
            {
                sum += subscriptionFees[i];
                if (subscriptionFees[i] > max) max = subscriptionFees[i];
                if (subscriptionFees[i] < min) min = subscriptionFees[i];
            }
            Console.WriteLine($"Записів: {count}, Сума: {sum:F2} грн, Середнє: {sum / count:F2} грн, Макс: {max:F2}, Мін: {min:F2}");
        }

        static void PrintTableHeader()
        {
            Console.WriteLine($"{"№",4}  {"ПІБ спортсмена",-22} {"Напрямок",-15} {"Трен.",6} {"Абон., грн",11} {"Оплач.",7} {"Рівень",-14}");
            Console.WriteLine(new string('-', 95));
        }

        static void PrintRecordRow(int i, int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, int[] catIds, string[] catNames, int catCount)
        {
            string lvlName = CategoryName(catIds, catNames, catCount, levelIds[i]);
            Console.WriteLine($"{ids[i],4}  {Fit(athleteNames[i], 22)} {Fit(disciplines[i], 15)} {sessionsCount[i],6} {subscriptionFees[i],11:F2} {(isPaid[i] ? "так" : "ні"),7} {Fit(lvlName, 14)}");
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int val) && val >= min && val <= max) return val;
                Console.WriteLine($"Потрібне ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out double val) && val >= min && val <= max) return val;
                Console.WriteLine($"Потрібне число від {min} до {max}.");
            }
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Normalize(Console.ReadLine() ?? "").ToLower();
                if (s == "так" || s == "т" || s == "yes" || s == "y") return true;
                if (s == "ні" || s == "н" || s == "no" || s == "n") return false;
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