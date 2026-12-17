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

            int currentUser = -1;
            while (currentUser == -1)
            {
                Console.WriteLine("=== Спортивна секція: Вхід ===");
                Console.WriteLine("1 — Увійти");
                Console.WriteLine("2 — Зареєструватися");
                Console.WriteLine("0 — Вихід");
                Console.Write("Ваш вибір: ");
                string authChoice = (Console.ReadLine() ?? "").Trim();
                Console.Clear();

                if (authChoice == "1")
                {
                    currentUser = Login(logins, passwordHashes, userActive, userCount);
                    if (currentUser == -1) Pause();
                }
                else if (authChoice == "2")
                {
                    Register(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId);
                    Pause();
                }
                else if (authChoice == "0")
                {
                    return;
                }
                else
                {
                    Console.WriteLine("Невідомий пункт.");
                    Pause();
                }
            }

            bool running = true;
            while (running)
            {
                string role = roles[currentUser];
                bool isAdmin = (role == "адміністратор");

                Console.WriteLine($"=== Спортивна секція ({fullNames[currentUser]}, {role}) ===");
                Console.WriteLine("1 — Показати всі записи");
                if (isAdmin)
                {
                    Console.WriteLine("2 — Додати запис");
                    Console.WriteLine("3 — Заповнити тестовими даними (6 записів)");
                }
                Console.WriteLine("4 — Пошук (усі текстові поля / діапазон вартості)");
                if (isAdmin)
                {
                    Console.WriteLine("5 — Змінити запис за номером");
                    Console.WriteLine("6 — Видалити запис за номером");
                }
                Console.WriteLine("7 — Підсумки");
                if (isAdmin)
                {
                    Console.WriteLine("8 — Довідник рівнів");
                }
                Console.WriteLine("9 — Зведена таблиця (2D-масив)");
                Console.WriteLine("10 — Дослід кодів символів (ASCII / Unicode / UTF-8)");
                Console.WriteLine("11 — Змінити пароль");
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
                        AddRecord(role, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, ref count, ref nextId, catIds, catNames, catActive, catCount);
                        Pause();
                        break;
                    case "3":
                        SeedTestData(role, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, ref count, ref nextId);
                        Pause();
                        break;
                    case "4":
                        SearchMenu(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, count, catIds, catNames, catCount);
                        Pause();
                        break;
                    case "5":
                        EditRecord(role, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, count, catIds, catNames, catActive, catCount);
                        Pause();
                        break;
                    case "6":
                        DeleteRecord(role, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, ref count);
                        Pause();
                        break;
                    case "7":
                        PrintSummary(ids, subscriptionFees, count);
                        Pause();
                        break;
                    case "8":
                        CategoryMenu(role, catIds, catNames, catActive, ref catCount, ref nextCatId);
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
                    case "11":
                        ChangePassword(currentUser, passwordHashes);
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

        // ==================== ПЕРЕВІРКА ПРАВ ТА ПАРОЛІ ====================

        static bool RequireAdmin(string role)
        {
            if (role == "адміністратор") return true;
            Console.WriteLine("Відмова: ця дія доступна лише адміністратору.");
            return false;
        }

        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++)
                hash = hash * 31 + (int)password[i];
            return hash;
        }

        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return password;
                }
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                    continue;
                }
                password += key.KeyChar;
                Console.Write("*");
            }
        }

        static void ChangePassword(int currentUser, int[] passwordHashes)
        {
            string currentPwd = ReadPassword("Поточний пароль: ");
            if (PasswordHash(currentPwd) != passwordHashes[currentUser])
            {
                Console.WriteLine("Поточний пароль неправильний.");
                return;
            }

            string newPwd1 = ReadPassword("Новий пароль (мінімум 4 символи): ");
            if (newPwd1.Length < 4)
            {
                Console.WriteLine("Новий пароль закороткий.");
                return;
            }

            string newPwd2 = ReadPassword("Повторіть новий пароль: ");
            if (newPwd1 != newPwd2)
            {
                Console.WriteLine("Паролі не збігаються. Пароль не змінено.");
                return;
            }

            passwordHashes[currentUser] = PasswordHash(newPwd1);
            Console.WriteLine("Пароль успішно змінено.");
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

        static bool Register(
            int[] userIds, string[] logins, int[] passwordHashes,
            string[] fullNames, string[] roles, bool[] userActive,
            ref int userCount, ref int nextUserId)
        {
            if (userCount == UserCapacity)
            {
                Console.WriteLine("Більше користувачів додати не можна.");
                return false;
            }

            Console.Write("Логін (3-20 символів): ");
            string login = Normalize(Console.ReadLine() ?? "");
            if (login.Length < 3 || login.Length > 20)
            {
                Console.WriteLine("Логін має бути від 3 до 20 символів.");
                return false;
            }

            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].ToLower() == login.ToLower())
                {
                    Console.WriteLine("Такий логін уже зайнятий.");
                    return false;
                }
            }

            string password = ReadPassword("Пароль (мінімум 4 символи): ");
            if (password.Length < 4)
            {
                Console.WriteLine("Пароль закороткий.");
                return false;
            }

            string fullName = ReadNameText("Прізвище та ім'я: ", 2, 40);

            userIds[userCount] = nextUserId++;
            logins[userCount] = login;
            passwordHashes[userCount] = PasswordHash(password);
            fullNames[userCount] = fullName;
            roles[userCount] = "користувач";
            userActive[userCount] = true;
            userCount++;

            Console.WriteLine($"Користувача «{login}» створено з роллю «користувач».");
            return true;
        }

        static int Login(string[] logins, int[] passwordHashes, bool[] userActive, int userCount)
        {
            Console.Write("Логін: ");
            string login = Normalize(Console.ReadLine() ?? "");
            string password = ReadPassword("Пароль: ");
            int hash = PasswordHash(password);

            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].ToLower() == login.ToLower() && passwordHashes[i] == hash && userActive[i])
                {
                    Console.Clear();
                    return i;
                }
            }

            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        // ==================== ДОСЛІД КОДІВ СИМВОЛІВ ====================

        static void InspectTextCodes()
        {
            Console.Write("Введіть рядок для аналізу: ");
            string text = Console.ReadLine() ?? "";
            Console.WriteLine($"\n{"Символ",-8} {"Код (dec)",12} {"UTF-8, байт",12}");
            Console.WriteLine(new string('-', 35));
            for (int i = 0; i < text.Length; i++)
            {
                if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
                {
                    string emoji = text.Substring(i, 2);
                    Console.WriteLine($"{emoji,-8} {char.ConvertToUtf32(text[i], text[i + 1]),12} {Encoding.UTF8.GetByteCount(emoji),12}");
                    i++;
                }
                else
                {
                    char c = text[i];
                    Console.WriteLine($"{(c == ' ' ? "' '" : c.ToString()),-8} {(int)c,12} {Encoding.UTF8.GetByteCount(new char[] { c }),12}");
                }
            }
            Console.WriteLine(new string('-', 35));
            Console.WriteLine($"Довжина у символах: {text.Length}, обсяг у UTF-8: {Encoding.UTF8.GetByteCount(text)} байт");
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

        static void CategoryMenu(string role, int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId)
        {
            if (!RequireAdmin(role)) return;
            Console.WriteLine("1 — Показати всі позиції\n2 — Додати нову позицію\n3 — Вимкнути позицію");
            string sub = (Console.ReadLine() ?? "").Trim();
            if (sub == "1") PrintCategories(catIds, catNames, catActive, catCount, false);
            else if (sub == "2") AddCategory(catIds, catNames, catActive, ref catCount, ref nextCatId);
            else if (sub == "3") DisableCategory(catIds, catNames, catActive, catCount);
        }

        static void PrintCategories(int[] catIds, string[] catNames, bool[] catActive, int catCount, bool onlyActive)
        {
            Console.WriteLine($"{"Код",4}  {"Назва рівня",-20} {"Статус",-12}");
            for (int i = 0; i < catCount; i++)
            {
                if (onlyActive && !catActive[i]) continue;
                Console.WriteLine($"{catIds[i],4}  {Fit(catNames[i], 20)} {(catActive[i] ? "активний" : "вимкнений"),-12}");
            }
        }

        static void AddCategory(int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId)
        {
            if (catCount == CatCapacity) return;
            string name = ReadNameText("Назва: ", 2, 25);
            for (int i = 0; i < catCount; i++) if (catNames[i].ToLower() == name.ToLower()) { Console.WriteLine("Уже існує."); return; }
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
                int id = ReadInt("Оберіть код активного рівня: ", 1, int.MaxValue);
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

        // ==================== CRUD ІЗ ПЕРЕВІРКОЮ РОЛІ ====================

        static void AddRecord(string role, int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, ref int count, ref int nextId, int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (!RequireAdmin(role)) return;
            if (count == Capacity || !HasActiveCategories(catActive, catCount)) return;
            ids[count] = nextId++;
            athleteNames[count] = ReadNameText("ПІБ спортсмена: ", 2, 50);
            disciplines[count] = ReadNameText("Вид спорту: ", 2, 30);
            sessionsCount[count] = ReadInt("Кількість тренувань (1-31): ", 1, 31);
            subscriptionFees[count] = ReadDouble("Вартість, грн (0-50000): ", 0, 50000);
            isPaid[count] = ReadBool("Оплачено? (так/ні): ");
            levelIds[count] = SelectActiveCategory(catIds, catNames, catActive, catCount);
            count++;
        }

        static void PrintAllRecords(int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, int count, int[] catIds, string[] catNames, int catCount)
        {
            if (count == 0) { Console.WriteLine("Записів поки немає."); return; }
            PrintTableHeader();
            for (int i = 0; i < count; i++)
                PrintRecordRow(i, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, catIds, catNames, catCount);
        }

        static void SeedTestData(string role, int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, ref int count, ref int nextId)
        {
            if (!RequireAdmin(role)) return;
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

        static void EditRecord(string role, int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, int count, int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (!RequireAdmin(role)) return;
            int idx = FindIndexById(ids, count, ReadInt("Номер запису: ", 1, int.MaxValue));
            if (idx == -1) return;
            Console.Write($"ПІБ [{athleteNames[idx]}]: ");
            string n = Normalize(Console.ReadLine() ?? "");
            if (n.Length > 0 && LooksLikeName(n)) athleteNames[idx] = n;
        }

        static void DeleteRecord(string role, int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, ref int count)
        {
            if (!RequireAdmin(role)) return;
            int idx = FindIndexById(ids, count, ReadInt("Номер запису: ", 1, int.MaxValue));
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
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int val) && val >= min && val <= max) return val;
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out double val) && val >= min && val <= max) return val;
            }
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
            Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}