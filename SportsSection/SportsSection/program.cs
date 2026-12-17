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

            bool hasUnsavedChanges = false;

            // Третя сутність: Користувач
            int[] userIds = new int[UserCapacity];
            string[] logins = new string[UserCapacity];
            int[] hashes = new int[UserCapacity];
            string[] fullNames = new string[UserCapacity];
            string[] roles = new string[UserCapacity];
            bool[] userActive = new bool[UserCapacity];
            int userCount = 0;
            int nextUserId = 1;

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

            // Автоматичне завантаження всіх 3 сутностей у правильному порядку:
            // спершу довідник, потім користувачі, потім записи
            LoadAll(
                catIds, catNames, catActive, ref catCount, ref nextCatId,
                userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId,
                ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, ref count, ref nextId);

            if (catCount == 0)
                SeedCategories(catIds, catNames, catActive, ref catCount, ref nextCatId);

            EnsureAdminExists(userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId);
            Pause();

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
                else if (authChoice == "2")
                {
                    if (Register(userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId))
                        hasUnsavedChanges = true;
                }
                else if (authChoice == "0") return;
                else Console.WriteLine("Невідомий пункт.");
                if (currentUser == -1) Pause();
            }
            Console.Clear();

            string currentRole = roles[currentUser];

            bool running = true;
            while (running)
            {
                bool isAdmin = currentRole == "адміністратор";
                string dirtyMark = hasUnsavedChanges ? " *" : "";
                Console.WriteLine($"=== Спортивна секція{dirtyMark} | {fullNames[currentUser]} ({currentRole}) ===");
                Console.WriteLine("1 — Показати всі записи");
                if (isAdmin) Console.WriteLine("2 — Додати запис");
                if (isAdmin) Console.WriteLine("3 — Заповнити тестовими даними (6 записів)");
                Console.WriteLine("4 — Пошук");
                if (isAdmin) Console.WriteLine("5 — Змінити запис за номером");
                if (isAdmin) Console.WriteLine("6 — Видалити запис за номером");
                Console.WriteLine("7 — Зберегти все у файли");
                Console.WriteLine("8 — Завантажити все з файлів");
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
                        if (AddRecord(currentRole, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, ref count, ref nextId, catIds, catNames, catActive, catCount))
                            hasUnsavedChanges = true;
                        Pause();
                        break;
                    case "3":
                        if (SeedTestData(currentRole, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, ref count, ref nextId))
                            hasUnsavedChanges = true;
                        Pause();
                        break;
                    case "4":
                        SearchMenu(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, count, catIds, catNames, catCount);
                        Pause();
                        break;
                    case "5":
                        if (EditRecord(currentRole, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, count, catIds, catNames, catActive, catCount))
                            hasUnsavedChanges = true;
                        Pause();
                        break;
                    case "6":
                        if (DeleteRecord(currentRole, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, ref count))
                            hasUnsavedChanges = true;
                        Pause();
                        break;
                    case "7":
                        SaveAll(
                            catIds, catNames, catActive, catCount,
                            userIds, logins, hashes, fullNames, roles, userActive, userCount,
                            ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, count,
                            ref hasUnsavedChanges);
                        Pause();
                        break;
                    case "8":
                        LoadAll(
                            catIds, catNames, catActive, ref catCount, ref nextCatId,
                            userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId,
                            ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, ref count, ref nextId);
                        hasUnsavedChanges = false;
                        Pause();
                        break;
                    case "9":
                        PrintSummary(ids, subscriptionFees, count);
                        Pause();
                        break;
                    case "10":
                        if (CategoryMenu(currentRole, catIds, catNames, catActive, ref catCount, ref nextCatId))
                            hasUnsavedChanges = true;
                        Pause();
                        break;
                    case "11":
                        PivotTableMenu(levelIds, isPaid, subscriptionFees, count, catIds, catNames, catCount);
                        Pause();
                        break;
                    case "12":
                        if (ChangePassword(currentUser, hashes))
                            hasUnsavedChanges = true;
                        Pause();
                        break;
                    case "0":
                        if (hasUnsavedChanges)
                        {
                            Console.Write("Є незбережені зміни. Зберегти перед виходом? (так/ні): ");
                            string ans = Normalize(Console.ReadLine() ?? "").ToLower();
                            if (ans == "так" || ans == "т" || ans == "yes" || ans == "y")
                            {
                                SaveAll(
                                    catIds, catNames, catActive, catCount,
                                    userIds, logins, hashes, fullNames, roles, userActive, userCount,
                                    ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, count,
                                    ref hasUnsavedChanges);
                            }
                        }
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Невідомий пункт меню.");
                        Pause();
                        break;
                }
            }
        }

        // ==================== РОБОТА З ФАЙЛАМИ (УСІ 3 СУТНОСТІ) ====================

        static string PathTo(string name) => Path.Combine(AppContext.BaseDirectory, name);

        static void SaveAll(
            int[] catIds, string[] catNames, bool[] catActive, int catCount,
            int[] userIds, string[] logins, int[] hashes, string[] fullNames, string[] roles, bool[] userActive, int userCount,
            int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, int count,
            ref bool hasUnsavedChanges)
        {
            bool ok1 = SaveCategories(catIds, catNames, catActive, catCount);
            bool ok2 = SaveUsers(userIds, logins, hashes, fullNames, roles, userActive, userCount);
            bool ok3 = SaveRecords(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, count);
            if (ok1 && ok2 && ok3) hasUnsavedChanges = false;
        }

        static void LoadAll(
            int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId,
            int[] userIds, string[] logins, int[] hashes, string[] fullNames, string[] roles, bool[] userActive, ref int userCount, ref int nextUserId,
            int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, ref int count, ref int nextId)
        {
            // Порядок важливий: 1) довідник, 2) користувачі, 3) записи
            LoadCategories(catIds, catNames, catActive, ref catCount, ref nextCatId);
            LoadUsers(userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId);
            LoadRecords(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, ref count, ref nextId);
        }

        static bool SaveCategories(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            string[] lines = new string[catCount];
            for (int i = 0; i < catCount; i++)
                lines[i] = catIds[i] + ";" + catNames[i] + ";" + (catActive[i] ? "1" : "0");
            try
            {
                File.WriteAllLines(PathTo("categories.txt"), lines, Encoding.UTF8);
                Console.WriteLine($"Збережено категорій: {catCount}.");
                return true;
            }
            catch (IOException e) { Console.WriteLine($"Помилка categories.txt: {e.Message}"); return false; }
        }

        static void LoadCategories(int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId)
        {
            string path = PathTo("categories.txt");
            if (!File.Exists(path)) { Console.WriteLine("categories.txt не знайдено."); return; }
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            catCount = 0; int maxId = 0;
            for (int i = 0; i < lines.Length && catCount < CatCapacity; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                string[] p = lines[i].Split(';');
                if (p.Length != 3 || !int.TryParse(p[0], out int id)) continue;
                catIds[catCount] = id; catNames[catCount] = p[1]; catActive[catCount] = (p[2] == "1");
                if (id > maxId) maxId = id; catCount++;
            }
            nextCatId = maxId + 1;
            Console.WriteLine($"Завантажено категорій: {catCount}.");
        }

        static bool SaveUsers(int[] userIds, string[] logins, int[] hashes, string[] fullNames, string[] roles, bool[] userActive, int userCount)
        {
            string[] lines = new string[userCount];
            for (int i = 0; i < userCount; i++)
                lines[i] = userIds[i] + ";" + logins[i] + ";" + hashes[i] + ";" + fullNames[i] + ";" + roles[i] + ";" + (userActive[i] ? "1" : "0");
            try
            {
                File.WriteAllLines(PathTo("users.txt"), lines, Encoding.UTF8);
                Console.WriteLine($"Збережено користувачів: {userCount}.");
                return true;
            }
            catch (IOException e) { Console.WriteLine($"Помилка users.txt: {e.Message}"); return false; }
        }

        static void LoadUsers(int[] userIds, string[] logins, int[] hashes, string[] fullNames, string[] roles, bool[] userActive, ref int userCount, ref int nextUserId)
        {
            string path = PathTo("users.txt");
            if (!File.Exists(path)) { Console.WriteLine("users.txt не знайдено."); return; }
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            userCount = 0; int maxId = 0;
            for (int i = 0; i < lines.Length && userCount < UserCapacity; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                string[] p = lines[i].Split(';');
                if (p.Length != 6 || !int.TryParse(p[0], out int id) || !int.TryParse(p[2], out int h)) continue;
                userIds[userCount] = id; logins[userCount] = p[1]; hashes[userCount] = h;
                fullNames[userCount] = p[3]; roles[userCount] = p[4]; userActive[userCount] = (p[5] == "1");
                if (id > maxId) maxId = id; userCount++;
            }
            nextUserId = maxId + 1;
            Console.WriteLine($"Завантажено користувачів: {userCount}.");
        }

        static bool SaveRecords(int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, int count)
        {
            string[] lines = new string[count];
            for (int i = 0; i < count; i++)
                lines[i] = ids[i] + ";" + athleteNames[i] + ";" + disciplines[i] + ";" + sessionsCount[i] + ";"
                    + subscriptionFees[i].ToString(CultureInfo.InvariantCulture) + ";" + (isPaid[i] ? "1" : "0") + ";" + levelIds[i];
            try
            {
                File.WriteAllLines(PathTo("records.txt"), lines, Encoding.UTF8);
                Console.WriteLine($"Збережено записів: {count}.");
                return true;
            }
            catch (IOException e) { Console.WriteLine($"Помилка records.txt: {e.Message}"); return false; }
        }

        static void LoadRecords(int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, ref int count, ref int nextId)
        {
            string path = PathTo("records.txt");
            if (!File.Exists(path)) { Console.WriteLine("records.txt не знайдено, починаємо з порожнього сховища."); return; }
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            count = 0; int maxId = 0;
            for (int i = 0; i < lines.Length && count < Capacity; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                string[] p = lines[i].Split(';');
                if (p.Length != 7) continue;
                if (!int.TryParse(p[0], out int id) || !int.TryParse(p[3], out int s)
                    || !double.TryParse(p[4], NumberStyles.Float, CultureInfo.InvariantCulture, out double fee)
                    || !int.TryParse(p[6], out int lvl)) continue;
                ids[count] = id; athleteNames[count] = p[1]; disciplines[count] = p[2]; sessionsCount[count] = s;
                subscriptionFees[count] = fee; isPaid[count] = (p[5] == "1"); levelIds[count] = lvl;
                if (id > maxId) maxId = id; count++;
            }
            nextId = maxId + 1;
            Console.WriteLine($"Завантажено записів: {count}.");
        }

        // ==================== РОЛІ ТА АВТОРИЗАЦІЯ ====================

        static bool RequireAdmin(string role) { if (role != "адміністратор") { Console.WriteLine("Доступ заборонено."); return false; } return true; }
        static void EnsureAdminExists(int[] userIds, string[] logins, int[] hashes, string[] fullNames, string[] roles, bool[] userActive, ref int userCount, ref int nextUserId)
        {
            if (userCount == 0) { userIds[0] = nextUserId++; logins[0] = "admin"; hashes[0] = PasswordHash("admin"); fullNames[0] = "Адміністратор системи"; roles[0] = "адміністратор"; userActive[0] = true; userCount = 1; }
        }
        static bool Register(int[] userIds, string[] logins, int[] hashes, string[] fullNames, string[] roles, bool[] userActive, ref int userCount, ref int nextUserId)
        {
            if (userCount == UserCapacity) return false;
            Console.Write("Логін (3–20): "); string login = Normalize(Console.ReadLine() ?? "");
            if (login.Length < 3 || login.Length > 20) return false;
            for (int i = 0; i < userCount; i++) if (logins[i].ToLower() == login.ToLower()) { Console.WriteLine("Зайнятий."); return false; }
            string pwd = ReadPassword("Пароль (мін. 4): "); if (pwd.Length < 4) return false;
            userIds[userCount] = nextUserId++; logins[userCount] = login; hashes[userCount] = PasswordHash(pwd);
            fullNames[userCount] = ReadNameText("Прізвище та ім'я: ", 2, 40); roles[userCount] = "користувач"; userActive[userCount] = true; userCount++;
            Console.WriteLine($"Користувача «{login}» створено."); return true;
        }
        static int Login(string[] logins, int[] hashes, bool[] userActive, int userCount)
        {
            Console.Write("Логін: "); string login = Normalize(Console.ReadLine() ?? "");
            int hash = PasswordHash(ReadPassword("Пароль: "));
            for (int i = 0; i < userCount; i++) if (logins[i].ToLower() == login.ToLower() && hashes[i] == hash && userActive[i]) return i;
            Console.WriteLine("Неправильний логін або пароль."); return -1;
        }
        static bool ChangePassword(int currentUser, int[] hashes)
        {
            if (PasswordHash(ReadPassword("Поточний пароль: ")) != hashes[currentUser]) { Console.WriteLine("Неправильний пароль."); return false; }
            string p1 = ReadPassword("Новий пароль (мін. 4): "); if (p1.Length < 4) return false;
            if (p1 != ReadPassword("Повторіть новий пароль: ")) { Console.WriteLine("Паролі не збігаються."); return false; }
            hashes[currentUser] = PasswordHash(p1); Console.WriteLine("Пароль змінено."); return true;
        }
        static int PasswordHash(string p) { int h = 7; for (int i = 0; i < p.Length; i++) h = h * 31 + (int)p[i]; return h; }
        static string ReadPassword(string prompt)
        {
            Console.Write(prompt); string pwd = "";
            while (true) { ConsoleKeyInfo k = Console.ReadKey(true); if (k.Key == ConsoleKey.Enter) { Console.WriteLine(); return pwd; } if (k.Key == ConsoleKey.Backspace && pwd.Length > 0) { pwd = pwd.Substring(0, pwd.Length - 1); Console.Write("\b \b"); } else if (!char.IsControl(k.KeyChar)) { pwd += k.KeyChar; Console.Write("*"); } }
        }

        // ==================== ОБРОБКА РЯДКІВ ====================

        static string Normalize(string input) { if (input == null) return ""; string r = input.Trim(); while (r.Contains("  ")) r = r.Replace("  ", " "); return r; }
        static string Fit(string v, int w) { if (v == null) v = ""; return v.Length <= w ? v.PadRight(w) : v.Substring(0, w - 1) + "…"; }
        static bool LooksLikeName(string v) { int l = 0; for (int i = 0; i < v.Length; i++) { char c = v[i]; if (char.IsLetter(c)) l++; else if (c != ' ' && c != '-' && c != '\'') return false; } return l >= 2; }
        static string ReadNameText(string p, int min, int max) { while (true) { Console.Write(p); string v = Normalize(Console.ReadLine() ?? ""); if (v.Length >= min && v.Length <= max && LooksLikeName(v)) return v; Console.WriteLine("Некоректне значення."); } }
        static bool MatchText(string s, string q, bool sw) => sw ? s.StartsWith(q, StringComparison.OrdinalIgnoreCase) : s.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0;

        // ==================== ДОВІДНИК ====================

        static void SeedCategories(int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId)
        {
            string[] d = { "Початківець", "Середній", "Профі", "Ветеран" };
            for (int i = 0; i < d.Length && catCount < CatCapacity; i++) { catIds[catCount] = nextCatId++; catNames[catCount] = d[i]; catActive[catCount] = true; catCount++; }
        }
        static bool CategoryMenu(string role, int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId)
        {
            if (!RequireAdmin(role)) return false;
            Console.WriteLine("1 — Показати\n2 — Додати\n3 — Вимкнути");
            string s = (Console.ReadLine() ?? "").Trim();
            if (s == "1") { PrintCategories(catIds, catNames, catActive, catCount, false); return false; }
            if (s == "2" && catCount < CatCapacity) { string n = ReadNameText("Назва: ", 2, 25); catIds[catCount] = nextCatId++; catNames[catCount] = n; catActive[catCount] = true; catCount++; return true; }
            if (s == "3") { int idx = CategoryIndex(catIds, catCount, ReadInt("Код: ", 1, int.MaxValue)); if (idx >= 0) { catActive[idx] = false; return true; } }
            return false;
        }
        static void PrintCategories(int[] catIds, string[] catNames, bool[] catActive, int catCount, bool onlyActive)
        {
            for (int i = 0; i < catCount; i++) if (!onlyActive || catActive[i]) Console.WriteLine($"{catIds[i],4}  {Fit(catNames[i], 20)} {(catActive[i] ? "активний" : "вимкнений"),-12}");
        }
        static int CategoryIndex(int[] catIds, int catCount, int id) { for (int i = 0; i < catCount; i++) if (catIds[i] == id) return i; return -1; }
        static string CategoryName(int[] catIds, string[] catNames, int catCount, int id) { int idx = CategoryIndex(catIds, catCount, id); return idx >= 0 ? catNames[idx] : "(невідомий)"; }
        static bool HasActiveCategories(bool[] catActive, int catCount) { for (int i = 0; i < catCount; i++) if (catActive[i]) return true; return false; }
        static int SelectActiveCategory(int[] catIds, string[] catNames, bool[] catActive, int catCount) { PrintCategories(catIds, catNames, catActive, catCount, true); while (true) { int id = ReadInt("Код рівня: ", 1, int.MaxValue); int idx = CategoryIndex(catIds, catCount, id); if (idx >= 0 && catActive[idx]) return id; } }

        // ==================== ЗВЕДЕНА ТАБЛИЦЯ ТА CRUD ====================

        static void PivotTableMenu(int[] levelIds, bool[] isPaid, double[] subscriptionFees, int count, int[] catIds, string[] catNames, int catCount)
        {
            if (count == 0 || catCount == 0) return;
            Console.WriteLine("1 — Кількість\n2 — Сума, грн");
            bool bySum = ((Console.ReadLine() ?? "").Trim() == "2");
            double[,] grid = new double[catCount, 2];
            for (int k = 0; k < count; k++) { int r = CategoryIndex(catIds, catCount, levelIds[k]); if (r >= 0) grid[r, isPaid[k] ? 0 : 1] += bySum ? subscriptionFees[k] : 1; }
            for (int i = 0; i < catCount; i++) Console.WriteLine($"{Fit(catNames[i], 18)} {grid[i, 0],10:F2} {grid[i, 1],10:F2} {(grid[i, 0] + grid[i, 1]),10:F2}");
        }
        static bool AddRecord(string role, int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, ref int count, ref int nextId, int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (!RequireAdmin(role) || count == Capacity || !HasActiveCategories(catActive, catCount)) return false;
            ids[count] = nextId++; athleteNames[count] = ReadNameText("ПІБ: ", 2, 50); disciplines[count] = ReadNameText("Вид спорту: ", 2, 30);
            sessionsCount[count] = ReadInt("Тренувань: ", 1, 31); subscriptionFees[count] = ReadDouble("Абонемент: ", 0, 50000);
            isPaid[count] = ReadBool("Оплачено? (так/ні): "); levelIds[count] = SelectActiveCategory(catIds, catNames, catActive, catCount); count++; return true;
        }
        static void PrintAllRecords(int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, int count, int[] catIds, string[] catNames, int catCount)
        {
            if (count == 0) { Console.WriteLine("Записів поки немає."); return; }
            for (int i = 0; i < count; i++) Console.WriteLine($"{ids[i],4}  {Fit(athleteNames[i], 22)} {Fit(disciplines[i], 15)} {sessionsCount[i],6} {subscriptionFees[i],11:F2} {(isPaid[i] ? "так" : "ні"),7} {Fit(CategoryName(catIds, catNames, catCount, levelIds[i]), 14)}");
        }
        static bool SeedTestData(string role, int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, ref int count, ref int nextId)
        {
            if (!RequireAdmin(role)) return false;
            string[] sn = { "Іван Петренко", "Олена Коваль", "Максим Бондар", "Анна Шевченко", "Дмитро Ткач", "Софія Мельник" };
            string[] sd = { "Футбол", "Плавання", "Бокс", "Легка атлетика", "Баскетбол", "Плавання" };
            int[] ss = { 12, 8, 16, 10, 12, 6 }; double[] sf = { 800, 1200, 950, 700, 850, 1100 }; bool[] sp = { true, true, false, true, false, true }; int[] sl = { 2, 1, 3, 2, 2, 1 };
            for (int i = 0; i < sn.Length && count < Capacity; i++) { ids[count] = nextId++; athleteNames[count] = sn[i]; disciplines[count] = sd[i]; sessionsCount[count] = ss[i]; subscriptionFees[count] = sf[i]; isPaid[count] = sp[i]; levelIds[count] = sl[i]; count++; }
            Console.WriteLine("Тестові дані додано."); return true;
        }
        static int FindIndexById(int[] ids, int count, int id) { for (int i = 0; i < count; i++) if (ids[i] == id) return i; return -1; }
        static void SearchMenu(int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, int count, int[] catIds, string[] catNames, int catCount)
        {
            Console.Write("Запит: "); string q = Normalize(Console.ReadLine() ?? ""); if (q.Length == 0) return;
            for (int i = 0; i < count; i++) if (MatchText(athleteNames[i], q, false) || MatchText(disciplines[i], q, false)) Console.WriteLine($"{ids[i],4}  {Fit(athleteNames[i], 22)} {Fit(disciplines[i], 15)}");
        }
        static bool EditRecord(string role, int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, int count, int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (!RequireAdmin(role)) return false; int idx = FindIndexById(ids, count, ReadInt("Номер: ", 1, int.MaxValue)); if (idx == -1) return false;
            Console.Write($"ПІБ [{athleteNames[idx]}]: "); string n = Normalize(Console.ReadLine() ?? ""); if (n.Length > 0 && LooksLikeName(n)) { athleteNames[idx] = n; return true; } return false;
        }
        static bool DeleteRecord(string role, int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, ref int count)
        {
            if (!RequireAdmin(role)) return false; int idx = FindIndexById(ids, count, ReadInt("Номер: ", 1, int.MaxValue)); if (idx == -1) return false;
            for (int i = idx; i < count - 1; i++) { ids[i] = ids[i + 1]; athleteNames[i] = athleteNames[i + 1]; disciplines[i] = disciplines[i + 1]; sessionsCount[i] = sessionsCount[i + 1]; subscriptionFees[i] = subscriptionFees[i + 1]; isPaid[i] = isPaid[i + 1]; levelIds[i] = levelIds[i + 1]; }
            count--; return true;
        }
        static void PrintSummary(int[] ids, double[] subscriptionFees, int count) { if (count == 0) return; double s = 0; for (int i = 0; i < count; i++) s += subscriptionFees[i]; Console.WriteLine($"Записів: {count}, Сума: {s:F2} грн"); }
        static int ReadInt(string p, int min, int max) { while (true) { Console.Write(p); if (int.TryParse(Console.ReadLine(), out int v) && v >= min && v <= max) return v; } }
        static double ReadDouble(string p, double min, double max) { while (true) { Console.Write(p); if (double.TryParse(Console.ReadLine(), out double v) && v >= min && v <= max) return v; } }
        static bool ReadBool(string p) { while (true) { Console.Write(p); string s = Normalize(Console.ReadLine() ?? "").ToLower(); if (s == "так" || s == "yes") return true; if (s == "ні" || s == "no") return false; } }
        static void Pause() { Console.WriteLine("\nНатисніть будь-яку клавішу..."); Console.ReadKey(true); Console.Clear(); }
    }
}