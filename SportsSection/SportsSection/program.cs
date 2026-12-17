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

            int[] userIds = new int[UserCapacity];
            string[] logins = new string[UserCapacity];
            int[] hashes = new int[UserCapacity];
            string[] fullNames = new string[UserCapacity];
            string[] roles = new string[UserCapacity];
            bool[] userActive = new bool[UserCapacity];
            int userCount = 0;
            int nextUserId = 1;

            EnsureAdminExists(userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId);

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

            SeedCategories(catIds, catNames, catActive, ref catCount, ref nextCatId);

            // Автоматичне завантаження записів при запуску
            LoadRecords(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, ref count, ref nextId);
            Pause();

            bool running = true;
            while (running)
            {
                bool isAdmin = currentRole == "адміністратор";
                Console.WriteLine($"=== Спортивна секція | {fullNames[currentUser]} ({currentRole}) ===");
                Console.WriteLine("1 — Показати всі записи");
                if (isAdmin) Console.WriteLine("2 — Додати запис");
                if (isAdmin) Console.WriteLine("3 — Заповнити тестовими даними (6 записів)");
                Console.WriteLine("4 — Пошук");
                if (isAdmin) Console.WriteLine("5 — Змінити запис за номером");
                if (isAdmin) Console.WriteLine("6 — Видалити запис за номером");
                Console.WriteLine("7 — Зберегти у файл");
                Console.WriteLine("8 — Завантажити з файлу");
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
                    case "1": PrintAllRecords(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, count, catIds, catNames, catCount); Pause(); break;
                    case "2": AddRecord(currentRole, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, ref count, ref nextId, catIds, catNames, catActive, catCount); Pause(); break;
                    case "3": SeedTestData(currentRole, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, ref count, ref nextId); Pause(); break;
                    case "4": SearchMenu(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, count, catIds, catNames, catCount); Pause(); break;
                    case "5": EditRecord(currentRole, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, count, catIds, catNames, catActive, catCount); Pause(); break;
                    case "6": DeleteRecord(currentRole, ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, ref count); Pause(); break;
                    case "7": SaveRecords(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, count); Pause(); break;
                    case "8": LoadRecords(ids, athleteNames, disciplines, sessionsCount, subscriptionFees, isPaid, levelIds, ref count, ref nextId); Pause(); break;
                    case "9": PrintSummary(ids, subscriptionFees, count); Pause(); break;
                    case "10": CategoryMenu(currentRole, catIds, catNames, catActive, ref catCount, ref nextCatId); Pause(); break;
                    case "11": PivotTableMenu(levelIds, isPaid, subscriptionFees, count, catIds, catNames, catCount); Pause(); break;
                    case "12": ChangePassword(currentUser, hashes); Pause(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Невідомий пункт меню."); Pause(); break;
                }
            }
        }

        // ==================== РОБОТА З ФАЙЛАМИ ====================

        static string PathTo(string name) => Path.Combine(AppContext.BaseDirectory, name);

        static void SaveRecords(
            int[] ids, string[] athleteNames, string[] disciplines,
            int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds,
            int count)
        {
            string path = PathTo("records.txt");
            string[] lines = new string[count];
            for (int i = 0; i < count; i++)
            {
                lines[i] = ids[i] + ";" + athleteNames[i] + ";" + disciplines[i] + ";"
                    + sessionsCount[i] + ";"
                    + subscriptionFees[i].ToString(CultureInfo.InvariantCulture) + ";"
                    + (isPaid[i] ? "1" : "0") + ";" + levelIds[i];
            }
            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено записів: {count}.");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти: {e.Message}");
            }
        }

        static void LoadRecords(
            int[] ids, string[] athleteNames, string[] disciplines,
            int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds,
            ref int count, ref int nextId)
        {
            string path = PathTo("records.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл records.txt не знайдено, починаємо з порожнього сховища.");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            count = 0;
            int maxId = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (count == Capacity) break;

                string[] parts = lines[i].Split(';');
                if (parts.Length != 7) continue;

                if (!int.TryParse(parts[0], out int id)) continue;
                if (!int.TryParse(parts[3], out int sessions)) continue;
                if (!double.TryParse(parts[4], NumberStyles.Float, CultureInfo.InvariantCulture, out double fee)) continue;
                if (!int.TryParse(parts[6], out int levelId)) continue;

                ids[count] = id;
                athleteNames[count] = parts[1];
                disciplines[count] = parts[2];
                sessionsCount[count] = sessions;
                subscriptionFees[count] = fee;
                isPaid[count] = (parts[5] == "1");
                levelIds[count] = levelId;
                if (id > maxId) maxId = id;
                count++;
            }

            nextId = maxId + 1;
            Console.WriteLine($"Завантажено записів: {count}.");
        }

        // ==================== РОЛІ ТА АВТОРИЗАЦІЯ ====================

        static bool RequireAdmin(string currentRole)
        {
            if (currentRole != "адміністратор") { Console.WriteLine("Доступ заборонено."); return false; }
            return true;
        }

        static void EnsureAdminExists(int[] userIds, string[] logins, int[] hashes, string[] fullNames, string[] roles, bool[] userActive, ref int userCount, ref int nextUserId)
        {
            if (userCount == 0)
            {
                userIds[0] = nextUserId++; logins[0] = "admin"; hashes[0] = PasswordHash("admin");
                fullNames[0] = "Адміністратор системи"; roles[0] = "адміністратор"; userActive[0] = true; userCount = 1;
            }
        }

        static bool Register(int[] userIds, string[] logins, int[] hashes, string[] fullNames, string[] roles, bool[] userActive, ref int userCount, ref int nextUserId)
        {
            if (userCount == UserCapacity) return false;
            Console.Write("Логін (3–20 символів): ");
            string login = Normalize(Console.ReadLine() ?? "");
            if (login.Length < 3 || login.Length > 20) return false;
            for (int i = 0; i < userCount; i++) if (logins[i].ToLower() == login.ToLower()) { Console.WriteLine("Зайнятий."); return false; }
            string pwd = ReadPassword("Пароль (мін. 4 символи): ");
            if (pwd.Length < 4) return false;
            userIds[userCount] = nextUserId++; logins[userCount] = login; hashes[userCount] = PasswordHash(pwd);
            fullNames[userCount] = ReadNameText("Прізвище та ім'я: ", 2, 40); roles[userCount] = "користувач"; userActive[userCount] = true; userCount++;
            return true;
        }

        static int Login(string[] logins, int[] hashes, bool[] userActive, int userCount)
        {
            Console.Write("Логін: ");
            string login = Normalize(Console.ReadLine() ?? "");
            int hash = PasswordHash(ReadPassword("Пароль: "));
            for (int i = 0; i < userCount; i++) if (logins[i].ToLower() == login.ToLower() && hashes[i] == hash && userActive[i]) return i;
            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        static void ChangePassword(int currentUser, int[] hashes)
        {
            if (PasswordHash(ReadPassword("Поточний пароль: ")) != hashes[currentUser]) return;
            string p1 = ReadPassword("Новий пароль: ");
            if (p1.Length >= 4 && p1 == ReadPassword("Повторіть: ")) hashes[currentUser] = PasswordHash(p1);
        }

        static int PasswordHash(string password)
        {
            int hash = 7; for (int i = 0; i < password.Length; i++) hash = hash * 31 + (int)password[i]; return hash;
        }

        static string ReadPassword(string prompt)
        {
            Console.Write(prompt); string pwd = "";
            while (true)
            {
                ConsoleKeyInfo k = Console.ReadKey(true);
                if (k.Key == ConsoleKey.Enter) { Console.WriteLine(); return pwd; }
                if (k.Key == ConsoleKey.Backspace && pwd.Length > 0) { pwd = pwd.Substring(0, pwd.Length - 1); Console.Write("\b \b"); }
                else if (!char.IsControl(k.KeyChar)) { pwd += k.KeyChar; Console.Write("*"); }
            }
        }

        // ==================== ОБРОБКА РЯДКІВ ====================

        static string Normalize(string input) { if (input == null) return ""; string r = input.Trim(); while (r.Contains("  ")) r = r.Replace("  ", " "); return r; }
        static string Fit(string value, int width) { if (value == null) value = ""; return value.Length <= width ? value.PadRight(width) : value.Substring(0, width - 1) + "…"; }
        static bool LooksLikeName(string value) { int l = 0; for (int i = 0; i < value.Length; i++) { char c = value[i]; if (char.IsLetter(c)) l++; else if (c != ' ' && c != '-' && c != '\'') return false; } return l >= 2; }
        static string ReadNameText(string prompt, int min, int max) { while (true) { Console.Write(prompt); string v = Normalize(Console.ReadLine() ?? ""); if (v.Length >= min && v.Length <= max && LooksLikeName(v)) return v; Console.WriteLine("Некоректне значення."); } }
        static bool MatchText(string source, string query, bool sw) => sw ? source.StartsWith(query, StringComparison.OrdinalIgnoreCase) : source.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;

        // ==================== ДОВІДНИК ====================

        static void SeedCategories(int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId)
        {
            string[] d = { "Початківець", "Середній", "Профі", "Ветеран" };
            for (int i = 0; i < d.Length && catCount < CatCapacity; i++) { catIds[catCount] = nextCatId++; catNames[catCount] = d[i]; catActive[catCount] = true; catCount++; }
        }
        static void CategoryMenu(string role, int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId)
        {
            if (!RequireAdmin(role)) return;
            Console.WriteLine("1 — Показати\n2 — Додати\n3 — Вимкнути");
            string s = (Console.ReadLine() ?? "").Trim();
            if (s == "1") PrintCategories(catIds, catNames, catActive, catCount, false);
            else if (s == "2" && catCount < CatCapacity) { string n = ReadNameText("Назва: ", 2, 25); catIds[catCount] = nextCatId++; catNames[catCount] = n; catActive[catCount] = true; catCount++; }
            else if (s == "3") { int idx = CategoryIndex(catIds, catCount, ReadInt("Код: ", 1, int.MaxValue)); if (idx >= 0) catActive[idx] = false; }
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
        static void AddRecord(string role, int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, ref int count, ref int nextId, int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (!RequireAdmin(role) || count == Capacity || !HasActiveCategories(catActive, catCount)) return;
            ids[count] = nextId++; athleteNames[count] = ReadNameText("ПІБ: ", 2, 50); disciplines[count] = ReadNameText("Вид спорту: ", 2, 30);
            sessionsCount[count] = ReadInt("Тренувань: ", 1, 31); subscriptionFees[count] = ReadDouble("Абонемент: ", 0, 50000);
            isPaid[count] = ReadBool("Оплачено? (так/ні): "); levelIds[count] = SelectActiveCategory(catIds, catNames, catActive, catCount); count++;
        }
        static void PrintAllRecords(int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, int count, int[] catIds, string[] catNames, int catCount)
        {
            if (count == 0) { Console.WriteLine("Записів поки немає."); return; }
            for (int i = 0; i < count; i++) Console.WriteLine($"{ids[i],4}  {Fit(athleteNames[i], 22)} {Fit(disciplines[i], 15)} {sessionsCount[i],6} {subscriptionFees[i],11:F2} {(isPaid[i] ? "так" : "ні"),7} {Fit(CategoryName(catIds, catNames, catCount, levelIds[i]), 14)}");
        }
        static void SeedTestData(string role, int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, ref int count, ref int nextId)
        {
            if (!RequireAdmin(role)) return;
            string[] sn = { "Іван Петренко", "Олена Коваль", "Максим Бондар", "Анна Шевченко", "Дмитро Ткач", "Софія Мельник" };
            string[] sd = { "Футбол", "Плавання", "Бокс", "Легка атлетика", "Баскетбол", "Плавання" };
            int[] ss = { 12, 8, 16, 10, 12, 6 }; double[] sf = { 800, 1200, 950, 700, 850, 1100 }; bool[] sp = { true, true, false, true, false, true }; int[] sl = { 2, 1, 3, 2, 2, 1 };
            for (int i = 0; i < sn.Length && count < Capacity; i++) { ids[count] = nextId++; athleteNames[count] = sn[i]; disciplines[count] = sd[i]; sessionsCount[count] = ss[i]; subscriptionFees[count] = sf[i]; isPaid[count] = sp[i]; levelIds[count] = sl[i]; count++; }
            Console.WriteLine("Тестові дані додано.");
        }
        static int FindIndexById(int[] ids, int count, int id) { for (int i = 0; i < count; i++) if (ids[i] == id) return i; return -1; }
        static void SearchMenu(int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, int count, int[] catIds, string[] catNames, int catCount)
        {
            Console.Write("Запит: "); string q = Normalize(Console.ReadLine() ?? ""); if (q.Length == 0) return;
            for (int i = 0; i < count; i++) if (MatchText(athleteNames[i], q, false) || MatchText(disciplines[i], q, false)) Console.WriteLine($"{ids[i],4}  {Fit(athleteNames[i], 22)} {Fit(disciplines[i], 15)}");
        }
        static void EditRecord(string role, int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, int count, int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (!RequireAdmin(role)) return; int idx = FindIndexById(ids, count, ReadInt("Номер: ", 1, int.MaxValue)); if (idx >= 0) { Console.Write($"ПІБ [{athleteNames[idx]}]: "); string n = Normalize(Console.ReadLine() ?? ""); if (n.Length > 0 && LooksLikeName(n)) athleteNames[idx] = n; }
        }
        static void DeleteRecord(string role, int[] ids, string[] athleteNames, string[] disciplines, int[] sessionsCount, double[] subscriptionFees, bool[] isPaid, int[] levelIds, ref int count)
        {
            if (!RequireAdmin(role)) return; int idx = FindIndexById(ids, count, ReadInt("Номер: ", 1, int.MaxValue)); if (idx == -1) return;
            for (int i = idx; i < count - 1; i++) { ids[i] = ids[i + 1]; athleteNames[i] = athleteNames[i + 1]; disciplines[i] = disciplines[i + 1]; sessionsCount[i] = sessionsCount[i + 1]; subscriptionFees[i] = subscriptionFees[i + 1]; isPaid[i] = isPaid[i + 1]; levelIds[i] = levelIds[i + 1]; }
            count--;
        }
        static void PrintSummary(int[] ids, double[] subscriptionFees, int count) { if (count == 0) return; double s = 0; for (int i = 0; i < count; i++) s += subscriptionFees[i]; Console.WriteLine($"Записів: {count}, Сума: {s:F2} грн"); }
        static int ReadInt(string p, int min, int max) { while (true) { Console.Write(p); if (int.TryParse(Console.ReadLine(), out int v) && v >= min && v <= max) return v; } }
        static double ReadDouble(string p, double min, double max) { while (true) { Console.Write(p); if (double.TryParse(Console.ReadLine(), out double v) && v >= min && v <= max) return v; } }
        static bool ReadBool(string p) { while (true) { Console.Write(p); string s = Normalize(Console.ReadLine() ?? "").ToLower(); if (s == "так" || s == "yes") return true; if (s == "ні" || s == "no") return false; } }
        static void Pause() { Console.WriteLine("\nНатисніть будь-яку клавішу..."); Console.ReadKey(true); Console.Clear(); }
    }
}