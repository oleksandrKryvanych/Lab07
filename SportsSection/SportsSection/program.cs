using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace SportsSection
{
    internal class Program
    {
        const int Capacity = 100;
        const int CatCapacity = 20;
        const int UserCapacity = 50;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine($"Шлях до файлів даних: {PathTo("")}");

            // Третя сутність: Користувач
            int[] userIds = new int[UserCapacity];
            string[] logins = new string[UserCapacity];
            int[] hashes = new int[UserCapacity];
            string[] fullNames = new string[UserCapacity];
            string[] roles = new string[UserCapacity];
            bool[] userActive = new bool[UserCapacity];
            int userCount = 0;
            int nextUserId = 1;

            EnsureAdminExists(userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId);

            // Екран входу / реєстрації
            int currentUser = -1;
            while (currentUser == -1)
            {
                Console.WriteLine("=== Вхід у систему «Спортивна секція» ===");
                Console.WriteLine("1 — Увійти");
                Console.WriteLine("2 — Зареєструватися");
                Console.WriteLine("0 — Вихід");
                Console.Write("Ваш вибір: ");
                string authChoice = (Console.ReadLine() ?? "").Trim();

                if (authChoice == "1") currentUser = Login(logins, hashes, userActive, userCount);
                else if (authChoice == "2") Register(userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId);
                else if (authChoice == "0") return;
                else Console.WriteLine("Невідомий пункт.");
                if (currentUser == -1) Pause();
            }
            Console.Clear();

            string currentRole = roles[currentUser];

            // Головна сутність: Спортивна секція
            int[] ids = new int[Capacity];
            string[] athleteNames = new string[Capacity];
            string[] disciplines = new string[Capacity];
            int[] sessionsCount = new int[Capacity];
            double[] subscriptionFees = new double[Capacity];
            bool[] isPaid = new bool[Capacity];
            int[] levelIds = new int[Capacity];
            int count = 0;
            int nextId = 1;

            // Довідник рівнів підготовки
            int[] catIds = new int[CatCapacity];
            string[] catNames = new string[CatCapacity];
            bool[] catActive = new bool[CatCapacity];
            int catCount = 0;
            int nextCatId = 1;

            SeedCategories(catIds, catNames, catActive, ref catCount, ref nextCatId);

            bool running = true;
            while (running)
            {
                bool isAdmin = currentRole == "адміністратор";
                Console.WriteLine($"=== Спортивна секція | {fullNames[currentUser]} ({currentRole}) ===");
                Console.WriteLine("1 — Показати всі записи");
                if (isAdmin) Console.WriteLine("2 — Додати запис");
                if (isAdmin) Console.WriteLine("3 — Заповнити тестовими даними (6 записів)");
                Console.WriteLine("4 — Пошук (усі текстові поля / діапазон вартості)");
                if (isAdmin) Console.WriteLine("5 — Змінити запис за номером");
                if (isAdmin) Console.WriteLine("6 — Видалити запис за номером");
                Console.WriteLine("7 — Зберегти у файл (records.txt)");
                Console.WriteLine("9 — Підсумки");
                if (isAdmin) Console.WriteLine("10 — Довідник рівнів");
                Console.WriteLine("11 — Зведена таблиця (2D-масив)");
                Console.WriteLine("12 — Змінити пароль");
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
                        AddRecord(currentRole, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, ref count, ref nextId, catIds, catNames, catActive, catCount);
                        Pause();
                        break;
                    case "3":
                        SeedTestData(currentRole, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, ref count, ref nextId);
                        Pause();
                        break;
                    case "4":
                        SearchMenu(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, count, catIds, catNames, catCount);
                        Pause();
                        break;
                    case "5":
                        EditRecord(currentRole, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, count, catIds, catNames, catActive, catCount);
                        Pause();
                        break;
                    case "6":
                        DeleteRecord(currentRole, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, ref count);
                        Pause();
                        break;
                    case "7":
                        SaveRecords(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, count);
                        Pause();
                        break;
                    case "9":
                        PrintSummary(ids, subscriptionFees, count);
                        Pause();
                        break;
                    case "10":
                        CategoryMenu(currentRole, catIds, catNames, catActive, ref catCount, ref nextCatId);
                        Pause();
                        break;
                    case "11":
                        PivotTableMenu(levelIds, isPaid, subscriptionFees, count, catIds, catNames, catCount);
                        Pause();
                        break;
                    case "12":
                        ChangePassword(currentUser, hashes);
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

        // ==================== РОБОТА З ФАЙЛАМИ ====================

        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }

        static void SaveRecords(
            int[] ids, string[] athleteNames, string[] disciplines,
            int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds,
            int count)
        {
            string path = PathTo("records.txt");
            string[] lines = new string[count];
            for (int i = 0; i < count; i++)
            {
                lines[i] = ids[i] + ";"
                    + athleteNames[i] + ";"
                    + disciplines[i] + ";"
                    + sessionsCount[i] + ";"
                    + subscriptionFees[i].ToString(CultureInfo.InvariantCulture) + ";"
                    + (isPaid[i] ? "1" : "0") + ";"
                    + levelIds[i];
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено записів: {count} ({path}).");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти: {e.Message}");
            }
        }

        // ==================== РОЛІ ТА АВТОРИЗАЦІЯ ====================

        static bool RequireAdmin(string currentRole)
        {
            if (currentRole != "адміністратор")
            {
                Console.WriteLine("Доступ заборонено: ця дія доступна лише адміністратору.");
                return false;
            }
            return true;
        }

        static void EnsureAdminExists(int[] userIds, string[] logins, int[] hashes, string[] fullNames, string[] roles, bool[] userActive, ref int userCount, ref int nextUserId)
        {
            if (userCount == 0)
            {
                userIds[0] = nextUserId++;
                logins[0] = "admin";
                hashes[0] = PasswordHash("admin");
                fullNames[0] = "Адміністратор системи";
                roles[0] = "адміністратор";
                userActive[0] = true;
                userCount = 1;
            }
        }

        static bool Register(int[] userIds, string[] logins, int[] hashes, string[] fullNames, string[] roles, bool[] userActive, ref int userCount, ref int nextUserId)
        {
            if (userCount == UserCapacity) { Console.WriteLine("Більше користувачів додати не можна."); return false; }
            Console.Write("Логін (3–20 символів): ");
            string login = Normalize(Console.ReadLine() ?? "");
            if (login.Length < 3 || login.Length > 20) { Console.WriteLine("Логін 3–20 символів."); return false; }
            for (int i = 0; i < userCount; i++) if (logins[i].ToLower() == login.ToLower()) { Console.WriteLine("Такий логін уже зайнятий."); return false; }
            string password = ReadPassword("Пароль (мін. 4 символи): ");
            if (password.Length < 4) { Console.WriteLine("Пароль закороткий."); return false; }
            string fullName = ReadNameText("Прізвище та ім'я: ", 2, 40);

            userIds[userCount] = nextUserId++; logins[userCount] = login; hashes[userCount] = PasswordHash(password);
            fullNames[userCount] = fullName; roles[userCount] = "користувач"; userActive[userCount] = true; userCount++;
            Console.WriteLine($"Користувача «{login}» створено.");
            return true;
        }

        static int Login(string[] logins, int[] hashes, bool[] userActive, int userCount)
        {
            Console.Write("Логін: ");
            string login = Normalize(Console.ReadLine() ?? "");
            int hash = PasswordHash(ReadPassword("Пароль: "));
            for (int i = 0; i < userCount; i++)
                if (logins[i].ToLower() == login.ToLower() && hashes[i] == hash && userActive[i]) return i;
            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        static void ChangePassword(int currentUser, int[] hashes)
        {
            if (PasswordHash(ReadPassword("Поточний пароль: ")) != hashes[currentUser]) { Console.WriteLine("Неправильний поточний пароль."); return; }
            string p1 = ReadPassword("Новий пароль (мін. 4 символи): ");
            if (p1.Length < 4) { Console.WriteLine("Закороткий."); return; }
            if (p1 != ReadPassword("Повторіть новий пароль: ")) { Console.WriteLine("Паролі не збігаються."); return; }
            hashes[currentUser] = PasswordHash(p1);
            Console.WriteLine("Пароль успішно змінено.");
        }

        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++) hash = hash * 31 + (int)password[i];
            return hash;
        }

        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter) { Console.WriteLine(); return password; }
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0) { password = password.Substring(0, password.Length - 1); Console.Write("\b \b"); }
                    continue;
                }
                if (!char.IsControl(key.KeyChar)) { password += key.KeyChar; Console.Write("*"); }
            }
        }

        // ==================== ОБРОБКА РЯДКІВ ====================

        static string Normalize(string input)
        {
            if (input == null) return "";
            string result = input.Trim();
            while (result.Contains("  ")) result = result.Replace("  ", " ");
            return result;
        }

        static string Fit(string value, int width)
        {
            if (value == null) value = "";
            return value.Length <= width ? value.PadRight(width) : value.Substring(0, width - 1) + "…";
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
            return startsWithOnly
                ? source.StartsWith(query, StringComparison.OrdinalIgnoreCase)
                : source.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // ==================== ДОВІДНИК КАТЕГОРІЙ ====================

        static void SeedCategories(int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId)
        {
            string[] defaults = { "Початківець", "Середній", "Профі", "Ветеран" };
            for (int i = 0; i < defaults.Length && catCount < CatCapacity; i++)
            {
                catIds[catCount] = nextCatId++; catNames[catCount] = defaults[i]; catActive[catCount] = true; catCount++;
            }
        }

        static void CategoryMenu(string currentRole, int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId)
        {
            if (!RequireAdmin(currentRole)) return;
            Console.WriteLine("1 — Показати всі\n2 — Додати\n3 — Вимкнути");
            string sub = (Console.ReadLine() ?? "").Trim();
            if (sub == "1") PrintCategories(catIds, catNames, catActive, catCount, false);
            else if (sub == "2") AddCategory(catIds, catNames, catActive, ref catCount, ref nextCatId);
            else if (sub == "3") DisableCategory(catIds, catNames, catActive, catCount);
        }

        static void PrintCategories(int[] catIds, string[] catNames, bool[] catActive, int catCount, bool onlyActive)
        {
            if (catCount == 0) { Console.WriteLine("Довідник порожній."); return; }
            for (int i = 0; i < catCount; i++)
            {
                if (onlyActive && !catActive[i]) continue;
                Console.WriteLine($"{catIds[i],4}  {Fit(catNames[i], 20)} {(catActive[i] ? "активний" : "вимкнений"),-12}");
            }
        }

        static void AddCategory(int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId)
        {
            if (catCount == CatCapacity) return;
            string name = ReadNameText("Назва рівня: ", 2, 25);
            for (int i = 0; i < catCount; i++) if (catNames[i].ToLower() == name.ToLower()) { Console.WriteLine("Такий рівень уже є."); return; }
            catIds[catCount] = nextCatId++; catNames[catCount] = name; catActive[catCount] = true; catCount++;
        }

        static void DisableCategory(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            PrintCategories(catIds, catNames, catActive, catCount, false);
            int idx = CategoryIndex(catIds, catCount, ReadInt("Код: ", 1, int.MaxValue));
            if (idx >= 0) catActive[idx] = false;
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
                int id = ReadInt("Код рівня: ", 1, int.MaxValue);
                int idx = CategoryIndex(catIds, catCount, id);
                if (idx >= 0 && catActive[idx]) return id;
            }
        }

        // ==================== ЗВЕДЕНА ТАБЛИЦЯ ====================

        static void PivotTableMenu(int[] levelIds, bool[] isPaid, double[] subscriptionFees, int count, int[] catIds, string[] catNames, int catCount)
        {
            if (count == 0 || catCount == 0) { Console.WriteLine("Недостатньо даних."); return; }
            Console.WriteLine("1 — Кількість\n2 — Сума, грн");
            bool bySum = ((Console.ReadLine() ?? "").Trim() == "2");
            double[,] grid = new double[catCount, 2];
            for (int k = 0; k < count; k++)
            {
                int row = CategoryIndex(catIds, catCount, levelIds[k]);
                if (row >= 0) grid[row, isPaid[k] ? 0 : 1] += bySum ? subscriptionFees[k] : 1;
            }
            for (int i = 0; i < catCount; i++)
                Console.WriteLine($"{Fit(catNames[i], 18)} {grid[i, 0],10:F2} {grid[i, 1],10:F2} {(grid[i, 0] + grid[i, 1]),10:F2}");
        }

        // ==================== CRUD ====================

        static void AddRecord(string currentRole, int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, ref int count, ref int nextId, int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (!RequireAdmin(currentRole) || count == Capacity || !HasActiveCategories(catActive, catCount)) return;
            ids[count] = nextId++; athleteNames[count] = ReadNameText("ПІБ: ", 2, 50); disciplines[count] = ReadNameText("Вид спорту: ", 2, 30);
            sessionsCount[count] = ReadInt("Тренувань (1-31): ", 1, 31); subscriptionFees[count] = ReadDouble("Абонемент, грн: ", 0, 50000);
            isPaid[count] = ReadBool("Оплачено? (так/ні): "); levelIds[count] = SelectActiveCategory(catIds, catNames, catActive, catCount);
            count++;
            Console.WriteLine($"Додано запис №{ids[count - 1]}.");
        }

        static void PrintAllRecords(int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, int count, int[] catIds, string[] catNames, int catCount)
        {
            if (count == 0) { Console.WriteLine("Записів поки немає."); return; }
            PrintTableHeader();
            for (int i = 0; i < count; i++) PrintRecordRow(i, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, catIds, catNames, catCount);
            Console.WriteLine($"Записів: {count}.");
        }

        static void SeedTestData(string currentRole, int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, ref int count, ref int nextId)
        {
            if (!RequireAdmin(currentRole)) return;
            string[] sampleNames = { "Іван Петренко", "Олена Коваль", "Максим Бондар", "Анна Шевченко", "Дмитро Ткач", "Софія Мельник" };
            string[] sampleDisciplines = { "Футбол", "Плавання", "Бокс", "Легка атлетика", "Баскетбол", "Плавання" };
            int[] sampleSessions = { 12, 8, 16, 10, 12, 6 };
            double[] sampleFees = { 800, 1200, 950, 700, 850, 1100 };
            bool[] samplePaid = { true, true, false, true, false, true };
            int[] sampleLevels = { 2, 1, 3, 2, 2, 1 };
            for (int i = 0; i < sampleNames.Length && count < Capacity; i++)
            {
                ids[count] = nextId++; athleteNames[count] = sampleNames[i]; disciplines[count] = sampleDisciplines[i];
                sessionsCount[count] = sampleSessions[i]; subscriptionFees[count] = sampleFees[i];
                isPaid[count] = samplePaid[i]; levelIds[count] = sampleLevels[i]; count++;
            }
            Console.WriteLine("Тестові дані додано.");
        }

        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++) if (ids[i] == id) return i;
            return -1;
        }

        static void SearchMenu(int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, int count, int[] catIds, string[] catNames, int catCount)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            Console.Write("Запит: ");
            string q = Normalize(Console.ReadLine() ?? "");
            if (q.Length == 0) return;
            for (int i = 0; i < count; i++)
            {
                string lvl = CategoryName(catIds, catNames, catCount, levelIds[i]);
                if (MatchText(athleteNames[i], q, false) || MatchText(disciplines[i], q, false) || MatchText(lvl, q, false))
                    PrintRecordRow(i, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, catIds, catNames, catCount);
            }
        }

        static void EditRecord(string currentRole, int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, int count, int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (!RequireAdmin(currentRole) || count == 0) return;
            int idx = FindIndexById(ids, count, ReadInt("Номер запису: ", 1, int.MaxValue));
            if (idx == -1) return;
            Console.Write($"ПІБ [{athleteNames[idx]}]: ");
            string n = Normalize(Console.ReadLine() ?? "");
            if (n.Length > 0 && LooksLikeName(n)) athleteNames[idx] = n;
            Console.WriteLine("Оновлено.");
        }

        static void DeleteRecord(string currentRole, int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, ref int count)
        {
            if (!RequireAdmin(currentRole) || count == 0) return;
            int idx = FindIndexById(ids, count, ReadInt("Номер: ", 1, int.MaxValue));
            if (idx == -1) return;
            for (int i = idx; i < count - 1; i++)
            {
                ids[i] = ids[i + 1]; athleteNames[i] = athleteNames[i + 1]; disciplines[i] = disciplines[i + 1];
                sessionsCount[i] = sessionsCount[i + 1]; subscriptionFees[i] = subscriptionFees[i + 1];
                isPaid[i] = isPaid[i + 1]; levelIds[i] = levelIds[i + 1];
            }
            count--;
        }

        static void PrintSummary(int[] ids, double[] subscriptionFees, int count)
        {
            if (count == 0) return;
            double sum = 0; for (int i = 0; i < count; i++) sum += subscriptionFees[i];
            Console.WriteLine($"Записів: {count}, Сума: {sum:F2} грн");
        }

        static void PrintTableHeader()
        {
            Console.WriteLine($"{"№",4}  {"ПІБ спортсмена",-22} {"Напрямок",-15} {"Трен.",6} {"Абон., грн",11} {"Оплач.",7} {"Рівень",-14}");
        }

        static void PrintRecordRow(int i, int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, int[] catIds, string[] catNames, int catCount)
        {
            Console.WriteLine($"{ids[i],4}  {Fit(athleteNames[i], 22)} {Fit(disciplines[i], 15)} {sessionsCount[i],6} {subscriptionFees[i],11:F2} {(isPaid[i] ? "так" : "ні"),7} {Fit(CategoryName(catIds, catNames, catCount, levelIds[i]), 14)}");
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true) { Console.Write(prompt); if (int.TryParse(Console.ReadLine(), out int v) && v >= min && v <= max) return v; }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true) { Console.Write(prompt); if (double.TryParse(Console.ReadLine(), out double v) && v >= min && v <= max) return v; }
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Normalize(Console.ReadLine() ?? "").ToLower();
                if (s == "так" || s == "yes") return true;
                if (s == "ні" || s == "no") return false;
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}