using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace MusicCollection
{
    internal class Program
    {
        const int Capacity = 100;
        const int GenreCapacity = 30;
        const int UserCapacity = 50;
        const string CsvSeparator = ";";

        static int[] ids = new int[Capacity];
        static string[] titles = new string[Capacity];
        static string[] artists = new string[Capacity];
        static string[] albums = new string[Capacity];
        static int[] genreIds = new int[Capacity];
        static int[] releaseYears = new int[Capacity];
        static int[] durationSecs = new int[Capacity];
        static double[] prices = new double[Capacity];
        static bool[] isFavorites = new bool[Capacity];
        static int count = 0;
        static int nextId = 1;

        static int[] refGenreIds = new int[GenreCapacity];
        static string[] refGenreNames = new string[GenreCapacity];
        static string[] refGenreDescriptions = new string[GenreCapacity];
        static bool[] refGenreActive = new bool[GenreCapacity];
        static int genreCount = 0;
        static int nextGenreId = 1;

        static int[] userIds = new int[UserCapacity];
        static string[] logins = new string[UserCapacity];
        static int[] passwordHashes = new int[UserCapacity];
        static string[] fullNames = new string[UserCapacity];
        static string[] roles = new string[UserCapacity];
        static bool[] userActive = new bool[UserCapacity];
        static int userCount = 0;
        static int nextUserId = 1;

        static bool hasUnsavedChanges = false;
        static int currentUserIndex = -1;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine($"Папка даних застосунку: {AppContext.BaseDirectory}");
            LoadAllData();
            Console.WriteLine();

            bool appRunning = true;
            while (appRunning)
            {
                if (currentUserIndex == -1)
                {
                    appRunning = ShowAuthMenu();
                }
                else
                {
                    ShowMainMenu();
                }
            }

            ConfirmExitSave();
            Console.WriteLine("Роботу завершено. До побачення!");
        }

        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }

        static string SanitizeField(string value)
        {
            return value.Replace(";", ",").Trim();
        }

        static string EscapeCsv(string value)
        {
            if (value == null) return "";
            bool needQuotes = value.Contains(CsvSeparator)
                || value.Contains("\"")
                || value.Contains("\n")
                || value.Contains("\r");
            if (!needQuotes) return value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        static string[] SplitCsvLine(string line, char sep)
        {
            string[] temp = new string[16];
            int fieldCount = 0;
            StringBuilder current = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            current.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        current.Append(c);
                    }
                }
                else
                {
                    if (c == '"')
                    {
                        inQuotes = true;
                    }
                    else if (c == sep)
                    {
                        if (fieldCount < temp.Length)
                        {
                            temp[fieldCount++] = current.ToString();
                        }
                        current.Clear();
                    }
                    else
                    {
                        current.Append(c);
                    }
                }
            }

            if (inQuotes)
            {
                return new string[0];
            }

            if (fieldCount < temp.Length)
            {
                temp[fieldCount++] = current.ToString();
            }

            string[] result = new string[fieldCount];
            for (int i = 0; i < fieldCount; i++)
            {
                result[i] = temp[i];
            }
            return result;
        }

        static bool IsGenreValid(int gId)
        {
            for (int i = 0; i < genreCount; i++)
            {
                if (refGenreIds[i] == gId) return true;
            }
            return false;
        }

        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++)
            {
                hash = hash * 31 + (int)password[i];
            }
            return hash;
        }

        static void SeedDefaultGenres()
        {
            genreCount = 0;
            nextGenreId = 1;
            AddGenreRecord("Рок", "Гітарна та рок-музика", true);
            AddGenreRecord("Поп", "Популярна сучасна музика", true);
            AddGenreRecord("Фолк-електро", "Поєднання етнічних мотивів та електроніки", true);
            AddGenreRecord("Хіп-хоп", "Ритмічна речитативна музика", true);
            AddGenreRecord("Інді", "Незалежна альтернативна сцена", true);
            hasUnsavedChanges = true;
        }

        static void AddGenreRecord(string name, string desc, bool active)
        {
            if (genreCount >= GenreCapacity) return;
            refGenreIds[genreCount] = nextGenreId++;
            refGenreNames[genreCount] = SanitizeField(name);
            refGenreDescriptions[genreCount] = SanitizeField(desc);
            refGenreActive[genreCount] = active;
            genreCount++;
        }

        static void SeedDefaultAdmin()
        {
            userCount = 0;
            nextUserId = 1;
            userIds[0] = nextUserId++;
            logins[0] = "admin";
            passwordHashes[0] = PasswordHash("admin123");
            fullNames[0] = "Адміністратор Системи";
            roles[0] = "адміністратор";
            userActive[0] = true;
            userCount = 1;
            hasUnsavedChanges = true;
        }

        static string GenreToLine(int i)
        {
            return refGenreIds[i] + ";"
                + SanitizeField(refGenreNames[i]) + ";"
                + SanitizeField(refGenreDescriptions[i]) + ";"
                + (refGenreActive[i] ? "1" : "0");
        }

        static void SaveGenres()
        {
            string path = PathTo("genres.txt");
            string[] lines = new string[genreCount];
            for (int i = 0; i < genreCount; i++)
            {
                lines[i] = GenreToLine(i);
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено жанрів: {genreCount}.");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти жанри: {e.Message}");
            }
        }

        static void LoadGenres()
        {
            string path = PathTo("genres.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл жанрів не знайдено, створюється базовий довідник.");
                SeedDefaultGenres();
                return;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати файл жанрів: {e.Message}");
                return;
            }

            genreCount = 0;
            int maxId = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (genreCount == GenreCapacity) break;

                string[] parts = lines[i].Split(';');
                if (parts.Length != 4) continue;
                if (!int.TryParse(parts[0], out int gId)) continue;

                refGenreIds[genreCount] = gId;
                refGenreNames[genreCount] = parts[1];
                refGenreDescriptions[genreCount] = parts[2];
                refGenreActive[genreCount] = parts[3] == "1";

                if (gId > maxId) maxId = gId;
                genreCount++;
            }

            nextGenreId = maxId + 1;
            Console.WriteLine($"Завантажено жанрів: {genreCount}.");
        }

        static string UserToLine(int i)
        {
            return userIds[i] + ";"
                + SanitizeField(logins[i]) + ";"
                + passwordHashes[i] + ";"
                + SanitizeField(fullNames[i]) + ";"
                + SanitizeField(roles[i]) + ";"
                + (userActive[i] ? "1" : "0");
        }

        static void SaveUsers()
        {
            string path = PathTo("users.txt");
            string[] lines = new string[userCount];
            for (int i = 0; i < userCount; i++)
            {
                lines[i] = UserToLine(i);
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено користувачів: {userCount}.");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти користувачів: {e.Message}");
            }
        }

        static void LoadUsers()
        {
            string path = PathTo("users.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл користувачів не знайдено, створюється адміністратор за замовчуванням.");
                SeedDefaultAdmin();
                return;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати файл користувачів: {e.Message}");
                return;
            }

            userCount = 0;
            int maxId = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (userCount == UserCapacity) break;

                string[] parts = lines[i].Split(';');
                if (parts.Length != 6) continue;
                if (!int.TryParse(parts[0], out int uId)) continue;
                if (!int.TryParse(parts[2], out int hash)) continue;

                userIds[userCount] = uId;
                logins[userCount] = parts[1];
                passwordHashes[userCount] = hash;
                fullNames[userCount] = parts[3];
                roles[userCount] = parts[4];
                userActive[userCount] = parts[5] == "1";

                if (uId > maxId) maxId = uId;
                userCount++;
            }

            nextUserId = maxId + 1;
            Console.WriteLine($"Завантажено користувачів: {userCount}.");
        }

        static string TrackToLine(int i)
        {
            return ids[i] + ";"
                + SanitizeField(titles[i]) + ";"
                + SanitizeField(artists[i]) + ";"
                + SanitizeField(albums[i]) + ";"
                + genreIds[i] + ";"
                + releaseYears[i] + ";"
                + durationSecs[i] + ";"
                + prices[i].ToString(CultureInfo.InvariantCulture) + ";"
                + (isFavorites[i] ? "1" : "0");
        }

        static void SaveTracks()
        {
            string path = PathTo("tracks.txt");
            string[] lines = new string[count];
            for (int i = 0; i < count; i++)
            {
                lines[i] = TrackToLine(i);
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено треків: {count}.");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти треки: {e.Message}");
            }
        }

        static void LoadTracks()
        {
            string path = PathTo("tracks.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл треків не знайдено, починаємо з порожнього сховища.");
                return;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати файл треків: {e.Message}");
                return;
            }

            count = 0;
            int maxId = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (count == Capacity) break;

                string[] parts = lines[i].Split(';');
                if (parts.Length != 9) continue;

                if (!int.TryParse(parts[0], out int id)) continue;
                if (!int.TryParse(parts[4], out int gId)) continue;
                if (!int.TryParse(parts[5], out int year)) continue;
                if (!int.TryParse(parts[6], out int duration)) continue;
                if (!double.TryParse(parts[7], NumberStyles.Float, CultureInfo.InvariantCulture, out double price)) continue;

                ids[count] = id;
                titles[count] = parts[1];
                artists[count] = parts[2];
                albums[count] = parts[3];
                genreIds[count] = gId;
                releaseYears[count] = year;
                durationSecs[count] = duration;
                prices[count] = price;
                isFavorites[count] = parts[8] == "1";

                if (id > maxId) maxId = id;
                count++;
            }

            nextId = maxId + 1;
            Console.WriteLine($"Завантажено треків: {count}.");
        }

        static void SaveAllData()
        {
            SaveGenres();
            SaveUsers();
            SaveTracks();
            hasUnsavedChanges = false;
            Console.WriteLine("Усі три сутності успішно збережено у файли.");
        }

        static void LoadAllData()
        {
            LoadGenres();
            LoadUsers();
            LoadTracks();
            hasUnsavedChanges = false;
        }

        static void ExportCsv()
        {
            string path = PathTo("tracks.csv");
            string[] lines = new string[count + 1];
            lines[0] = string.Join(CsvSeparator,
                "Номер", "Назва треку", "Виконавець", "Альбом",
                "Код жанру", "Рік випуску", "Тривалість (сек)", "Вартість (грн)", "Улюблений");

            for (int i = 0; i < count; i++)
            {
                lines[i + 1] = string.Join(CsvSeparator,
                    ids[i].ToString(),
                    EscapeCsv(titles[i]),
                    EscapeCsv(artists[i]),
                    EscapeCsv(albums[i]),
                    genreIds[i].ToString(),
                    releaseYears[i].ToString(),
                    durationSecs[i].ToString(),
                    prices[i].ToString("F2", CultureInfo.InvariantCulture),
                    isFavorites[i] ? "1" : "0");
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Вивантажено записів у CSV: {count}");
                Console.WriteLine($"Файл: {path}");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Помилка експорту: папку для збереження файлу не знайдено.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка експорту: немає прав доступу для запису у файл.");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося записати CSV: {e.Message}");
                Console.WriteLine("Можливо, файл відкритий в Excel або іншій програмі.");
            }
        }

        static void ImportCsv()
        {
            string path = PathTo("tracks.csv");
            string[] lines;

            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Файл імпорту не знайдено: {path}");
                return;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Папку із файлом імпорту не знайдено.");
                return;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Немає прав доступу для читання файлу CSV.");
                return;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати CSV: {e.Message}");
                Console.WriteLine("Можливо, файл відкритий в Excel.");
                return;
            }

            if (lines.Length == 0)
            {
                Console.WriteLine("Файл CSV порожній.");
                return;
            }

            Console.WriteLine("Оберіть режим імпорту:");
            Console.WriteLine("1 - додати записи до наявних у колекції");
            Console.WriteLine("2 - замінити всі наявні записи даними з CSV");
            Console.Write("Ваш вибір: ");
            string mode = (Console.ReadLine() ?? "").Trim();
            if (mode != "1" && mode != "2")
            {
                Console.WriteLine("Некоректний вибір режиму. Імпорт скасовано.");
                return;
            }

            if (mode == "2")
            {
                count = 0;
                nextId = 1;
            }

            int startLine = 0;
            string[] firstParts = SplitCsvLine(lines[0], CsvSeparator[0]);
            if (firstParts.Length > 0 && !int.TryParse(firstParts[0].Trim(), out _))
            {
                startLine = 1;
            }

            int readDataRows = 0;
            int acceptedRows = 0;
            int rejectedRows = 0;
            int overflowRows = 0;
            string[] rejectReasons = new string[lines.Length];

            int maxId = 0;
            for (int i = 0; i < count; i++)
            {
                if (ids[i] > maxId) maxId = ids[i];
            }

            for (int i = startLine; i < lines.Length; i++)
            {
                int fileLineNumber = i + 1;
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                readDataRows++;

                if (count >= Capacity)
                {
                    overflowRows++;
                    continue;
                }

                string[] parts = SplitCsvLine(lines[i], CsvSeparator[0]);
                if (parts.Length == 0)
                {
                    rejectReasons[rejectedRows++] = $"рядок {fileLineNumber}: незакриті подвійні лапки";
                    continue;
                }
                if (parts.Length != 9)
                {
                    rejectReasons[rejectedRows++] = $"рядок {fileLineNumber}: полів {parts.Length} замість 9";
                    continue;
                }

                if (!int.TryParse(parts[0].Trim(), out int csvId) || csvId <= 0)
                {
                    rejectReasons[rejectedRows++] = $"рядок {fileLineNumber}: «{parts[0]}» не є коректним ID";
                    continue;
                }

                string title = SanitizeField(parts[1]);
                string artist = SanitizeField(parts[2]);
                string album = SanitizeField(parts[3]);
                if (title.Length == 0 || artist.Length == 0)
                {
                    rejectReasons[rejectedRows++] = $"рядок {fileLineNumber}: порожня назва треку або виконавця";
                    continue;
                }

                if (!int.TryParse(parts[4].Trim(), out int gId) || !IsGenreValid(gId))
                {
                    rejectReasons[rejectedRows++] = $"рядок {fileLineNumber}: код жанру «{parts[4]}» не існує у довіднику";
                    continue;
                }

                if (!int.TryParse(parts[5].Trim(), out int year) || year < 1900 || year > 2026)
                {
                    rejectReasons[rejectedRows++] = $"рядок {fileLineNumber}: рік «{parts[5]}» поза межами 1900–2026";
                    continue;
                }

                if (!int.TryParse(parts[6].Trim(), out int duration) || duration < 10 || duration > 3600)
                {
                    rejectReasons[rejectedRows++] = $"рядок {fileLineNumber}: тривалість «{parts[6]}» поза межами 10–3600 сек";
                    continue;
                }

                if (!double.TryParse(parts[7].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double price) || price < 0 || price > 10000)
                {
                    rejectReasons[rejectedRows++] = $"рядок {fileLineNumber}: ціна «{parts[7]}» не є коректним числом";
                    continue;
                }

                string favRaw = parts[8].Trim().ToLower();
                bool isFav;
                if (favRaw == "1" || favRaw == "так" || favRaw == "true")
                {
                    isFav = true;
                }
                else if (favRaw == "0" || favRaw == "ні" || favRaw == "false")
                {
                    isFav = false;
                }
                else
                {
                    rejectReasons[rejectedRows++] = $"рядок {fileLineNumber}: позначка улюбленого «{parts[8]}» не розпізнана";
                    continue;
                }

                int assignedId = mode == "1" ? (maxId + 1) : csvId;
                ids[count] = assignedId;
                titles[count] = title;
                artists[count] = artist;
                albums[count] = album;
                genreIds[count] = gId;
                releaseYears[count] = year;
                durationSecs[count] = duration;
                prices[count] = price;
                isFavorites[count] = isFav;

                if (assignedId > maxId) maxId = assignedId;
                count++;
                acceptedRows++;
            }

            nextId = maxId + 1;
            if (acceptedRows > 0 || mode == "2")
            {
                hasUnsavedChanges = true;
            }

            Console.WriteLine("\n=== Звіт про імпорт CSV ===");
            Console.WriteLine($"Прочитано рядків даних: {readDataRows}");
            Console.WriteLine($"Прийнято: {acceptedRows}");
            Console.WriteLine($"Відкинуто: {rejectedRows}");
            for (int i = 0; i < rejectedRows; i++)
            {
                Console.WriteLine("  " + rejectReasons[i]);
            }
            if (overflowRows > 0)
            {
                Console.WriteLine($"Сховище заповнене ({Capacity} записів): поза межами залишилося рядків — {overflowRows}.");
            }
        }

        static void HandleCsvMenu()
        {
            Console.WriteLine("=== Обмін даними у форматі CSV ===");
            Console.WriteLine("1 - експорт колекції у tracks.csv");
            Console.WriteLine("2 - імпорт записів із tracks.csv");
            Console.Write("Ваш вибір: ");
            string sub = (Console.ReadLine() ?? "").Trim();
            Console.WriteLine();

            if (sub == "1")
            {
                ExportCsv();
            }
            else if (sub == "2")
            {
                if (RequireAdmin())
                {
                    ImportCsv();
                }
            }
            else
            {
                Console.WriteLine("Немає такого пункту.");
            }
        }

        static void ConfirmExitSave()
        {
            if (!hasUnsavedChanges) return;

            Console.Write("Є незбережені зміни. Зберегти дані перед виходом? (так/ні): ");
            string answer = (Console.ReadLine() ?? "").Trim().ToLower();
            if (answer == "так" || answer == "т" || answer == "+")
            {
                SaveAllData();
            }
            else
            {
                Console.WriteLine("Незбережені зміни скасовано.");
            }
        }

        static bool ShowAuthMenu()
        {
            Console.WriteLine("=== МУЗИЧНА КОЛЕКЦІЯ — АВТЕНТИФІКАЦІЯ ===");
            Console.WriteLine("1 - увійти в систему");
            Console.WriteLine("2 - зареєструватися");
            Console.WriteLine("0 - вихід із програми");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine() ?? "";
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    LoginUser();
                    return true;
                case "2":
                    RegisterUser();
                    return true;
                case "0":
                    return false;
                default:
                    Console.WriteLine("Немає такого пункту.");
                    return true;
            }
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
                if (!char.IsControl(key.KeyChar))
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
            }
        }

        static void RegisterUser()
        {
            if (userCount >= UserCapacity)
            {
                Console.WriteLine("Ліміт користувачів вичерпано.");
                return;
            }

            string login = ReadText("Логін (3-20 символів, без пробілів): ");
            if (login.Length < 3 || login.Length > 20 || login.Contains(" "))
            {
                Console.WriteLine("Некоректний формат логіна.");
                return;
            }

            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Такий логін уже використовується.");
                    return;
                }
            }

            string password = ReadPassword("Пароль (мін. 4 символи): ");
            if (password.Length < 4)
            {
                Console.WriteLine("Пароль закороткий.");
                return;
            }

            string confirm = ReadPassword("Повторіть пароль: ");
            if (password != confirm)
            {
                Console.WriteLine("Паролі не збігаються.");
                return;
            }

            string fullName = ReadText("Прізвище та ім'я: ");

            userIds[userCount] = nextUserId++;
            logins[userCount] = SanitizeField(login);
            passwordHashes[userCount] = PasswordHash(password);
            fullNames[userCount] = SanitizeField(fullName);
            roles[userCount] = "користувач";
            userActive[userCount] = true;
            userCount++;
            hasUnsavedChanges = true;

            Console.WriteLine($"Користувача «{login}» успішно зареєстровано.");
        }

        static void LoginUser()
        {
            Console.Write("Логін: ");
            string login = (Console.ReadLine() ?? "").Trim();
            string password = ReadPassword("Пароль: ");
            int enteredHash = PasswordHash(password);

            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase)
                    && passwordHashes[i] == enteredHash && userActive[i])
                {
                    currentUserIndex = i;
                    Console.WriteLine($"Вітаємо, {fullNames[i]}! Роль: {roles[i]}.");
                    return;
                }
            }

            Console.WriteLine("Неправильний логін або пароль.");
        }

        static bool IsAdmin()
        {
            return currentUserIndex >= 0 && roles[currentUserIndex] == "адміністратор";
        }

        static void ShowMainMenu()
        {
            Console.WriteLine($"\n=== МУЗИЧНА КОЛЕКЦІЯ ({fullNames[currentUserIndex]} | {roles[currentUserIndex]}) ===");
            if (hasUnsavedChanges)
            {
                Console.WriteLine("[!] Є незбережені зміни");
            }
            Console.WriteLine("1 - показати всі треки колекції");
            Console.WriteLine("2 - пошук треків за назвою або виконавцем");
            if (IsAdmin())
            {
                Console.WriteLine("3 - [Адмін] додати музичний трек");
                Console.WriteLine("4 - [Адмін] редагувати трек");
                Console.WriteLine("5 - [Адмін] видалити трек");
                Console.WriteLine("6 - [Адмін] керування довідником жанрів");
                Console.WriteLine("7 - [Адмін] зберегти всі дані у файли");
                Console.WriteLine("8 - [Адмін] завантажити всі дані з файлів");
                Console.WriteLine("9 - експорт та імпорт CSV");
            }
            else
            {
                Console.WriteLine("7 - зберегти мої зміни у файли");
                Console.WriteLine("8 - перечитати дані з файлів");
                Console.WriteLine("9 - експорт колекції у CSV");
            }
            Console.WriteLine("10 - змінити власний пароль");
            Console.WriteLine("0 - вийти з облікового запису");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine() ?? "";
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    PrintAllTracks();
                    break;
                case "2":
                    SearchTracks();
                    break;
                case "3":
                    if (RequireAdmin()) AddTrack();
                    break;
                case "4":
                    if (RequireAdmin()) EditTrack();
                    break;
                case "5":
                    if (RequireAdmin()) DeleteTrack();
                    break;
                case "6":
                    if (RequireAdmin()) ManageGenres();
                    break;
                case "7":
                    SaveAllData();
                    break;
                case "8":
                    if (hasUnsavedChanges)
                    {
                        Console.Write("Є незбережені зміни. Перезаписати їх даними з файлів? (так/ні): ");
                        string ans = (Console.ReadLine() ?? "").Trim().ToLower();
                        if (ans != "так" && ans != "т" && ans != "+") break;
                    }
                    LoadAllData();
                    break;
                case "9":
                    HandleCsvMenu();
                    break;
                case "10":
                    ChangeOwnPassword();
                    break;
                case "0":
                    currentUserIndex = -1;
                    Console.WriteLine("Ви вийшли з облікового запису.");
                    break;
                default:
                    Console.WriteLine("Немає такого пункту.");
                    break;
            }
        }

        static bool RequireAdmin()
        {
            if (!IsAdmin())
            {
                Console.WriteLine("Доступ заборонено: потрібні права адміністратора.");
                return false;
            }
            return true;
        }

        static string GetGenreNameById(int gId)
        {
            for (int i = 0; i < genreCount; i++)
            {
                if (refGenreIds[i] == gId) return refGenreNames[i];
            }
            return "Невідомий";
        }

        static void PrintAllTracks()
        {
            if (count == 0)
            {
                Console.WriteLine("Колекція треків порожня.");
                return;
            }

            Console.WriteLine($"{"ID",-4} | {"Назва",-20} | {"Виконавець",-18} | {"Альбом",-16} | {"Жанр",-14} | {"Рік",5} | {"Час",6} | {"Ціна",9} | {"Улюб.",5}");
            Console.WriteLine(new string('-', 122));

            double totalPrice = 0;
            int totalSecs = 0;
            int favs = 0;

            for (int i = 0; i < count; i++)
            {
                string gName = GetGenreNameById(genreIds[i]);
                string dur = $"{durationSecs[i] / 60}:{durationSecs[i] % 60:D2}";
                string fav = isFavorites[i] ? "так" : "ні";
                Console.WriteLine($"{ids[i],-4} | {titles[i],-20} | {artists[i],-18} | {albums[i],-16} | {gName,-14} | {releaseYears[i],5} | {dur,6} | {prices[i],9:F2} | {fav,5}");

                totalPrice += prices[i];
                totalSecs += durationSecs[i];
                if (isFavorites[i]) favs++;
            }

            Console.WriteLine(new string('-', 122));
            Console.WriteLine($"Усього треків: {count} | Улюблених: {favs} | Загальний час: {totalSecs / 60}:{totalSecs % 60:D2} | Вартість: {totalPrice:F2} грн");
        }

        static void SearchTracks()
        {
            string query = ReadText("Введіть текст для пошуку: ").ToLower();
            int found = 0;

            for (int i = 0; i < count; i++)
            {
                if (titles[i].ToLower().Contains(query) || artists[i].ToLower().Contains(query))
                {
                    Console.WriteLine($"#{ids[i]} — {artists[i]} «{titles[i]}» ({GetGenreNameById(genreIds[i])}, {releaseYears[i]}) — {prices[i]:F2} грн");
                    found++;
                }
            }

            if (found == 0) Console.WriteLine("Нічого не знайдено.");
        }

        static void AddTrack()
        {
            if (count >= Capacity)
            {
                Console.WriteLine("Сховище треків заповнене.");
                return;
            }
            if (genreCount == 0)
            {
                Console.WriteLine("Спочатку додайте хоча б один жанр у довідник.");
                return;
            }

            string title = ReadText("Назва треку: ");
            string artist = ReadText("Виконавець: ");
            string album = ReadText("Альбом: ");

            Console.WriteLine("Доступні жанри:");
            for (int i = 0; i < genreCount; i++)
            {
                if (refGenreActive[i])
                {
                    Console.WriteLine($" {refGenreIds[i]} - {refGenreNames[i]}");
                }
            }
            int gId = ReadInt("Введіть ID жанру: ", 1, 10000);
            bool genreExists = false;
            for (int i = 0; i < genreCount; i++)
            {
                if (refGenreIds[i] == gId && refGenreActive[i])
                {
                    genreExists = true;
                    break;
                }
            }
            if (!genreExists)
            {
                Console.WriteLine("Жанр із таким ID не знайдено або він неактивний.");
                return;
            }

            int year = ReadInt("Рік випуску (1900-2026): ", 1900, 2026);
            int duration = ReadInt("Тривалість у секундах (10-3600): ", 10, 3600);
            double price = ReadDouble("Вартість у грн (0-10000): ", 0, 10000);
            bool fav = ReadBool("Улюблений трек? (так/ні): ");

            ids[count] = nextId++;
            titles[count] = title;
            artists[count] = artist;
            albums[count] = album;
            genreIds[count] = gId;
            releaseYears[count] = year;
            durationSecs[count] = duration;
            prices[count] = price;
            isFavorites[count] = fav;
            count++;
            hasUnsavedChanges = true;

            Console.WriteLine($"Трек «{title}» додано.");
        }

        static void EditTrack()
        {
            if (count == 0)
            {
                Console.WriteLine("Немає записів для редагування.");
                return;
            }

            int targetId = ReadInt("Введіть ID треку для редагування: ", 1, 100000);
            int idx = -1;
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == targetId)
                {
                    idx = i;
                    break;
                }
            }
            if (idx == -1)
            {
                Console.WriteLine("Трек із таким ID не знайдено.");
                return;
            }

            titles[idx] = ReadText($"Нова назва ({titles[idx]}): ");
            artists[idx] = ReadText($"Новий виконавець ({artists[idx]}): ");
            prices[idx] = ReadDouble($"Нова ціна ({prices[idx]:F2}): ", 0, 10000);
            isFavorites[idx] = ReadBool("Улюблений? (так/ні): ");
            hasUnsavedChanges = true;

            Console.WriteLine("Запис оновлено.");
        }

        static void DeleteTrack()
        {
            if (count == 0)
            {
                Console.WriteLine("Немає записів для видалення.");
                return;
            }

            int targetId = ReadInt("Введіть ID треку для видалення: ", 1, 100000);
            int idx = -1;
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == targetId)
                {
                    idx = i;
                    break;
                }
            }
            if (idx == -1)
            {
                Console.WriteLine("Трек із таким ID не знайдено.");
                return;
            }

            for (int i = idx; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                titles[i] = titles[i + 1];
                artists[i] = artists[i + 1];
                albums[i] = albums[i + 1];
                genreIds[i] = genreIds[i + 1];
                releaseYears[i] = releaseYears[i + 1];
                durationSecs[i] = durationSecs[i + 1];
                prices[i] = prices[i + 1];
                isFavorites[i] = isFavorites[i + 1];
            }
            count--;
            hasUnsavedChanges = true;

            Console.WriteLine("Трек видалено.");
        }

        static void ManageGenres()
        {
            Console.WriteLine("=== Довідник жанрів ===");
            for (int i = 0; i < genreCount; i++)
            {
                Console.WriteLine($"{refGenreIds[i]} | {refGenreNames[i]} — {refGenreDescriptions[i]} (активний: {(refGenreActive[i] ? "так" : "ні")})");
            }
            Console.Write("Додати новий жанр? (так/ні): ");
            string ans = (Console.ReadLine() ?? "").Trim().ToLower();
            if (ans == "так" || ans == "т" || ans == "+")
            {
                if (genreCount >= GenreCapacity)
                {
                    Console.WriteLine("Довідник заповнений.");
                    return;
                }
                string name = ReadText("Назва жанру: ");
                string desc = ReadText("Опис жанру: ");
                AddGenreRecord(name, desc, true);
                hasUnsavedChanges = true;
                Console.WriteLine("Жанр додано.");
            }
        }

        static void ChangeOwnPassword()
        {
            string oldPass = ReadPassword("Поточний пароль: ");
            if (PasswordHash(oldPass) != passwordHashes[currentUserIndex])
            {
                Console.WriteLine("Неправильний поточний пароль.");
                return;
            }

            string newPass = ReadPassword("Новий пароль (мін. 4 символи): ");
            if (newPass.Length < 4)
            {
                Console.WriteLine("Пароль закороткий.");
                return;
            }

            passwordHashes[currentUserIndex] = PasswordHash(newPass);
            hasUnsavedChanges = true;
            Console.WriteLine("Пароль успішно змінено.");
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(input)) return input.Trim();
                Console.WriteLine("Помилка: поле не може бути порожнім.");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int val) && val >= min && val <= max) return val;
                Console.WriteLine($"Помилка: введіть ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out double val) && val >= min && val <= max) return val;
                Console.WriteLine($"Помилка: введіть число від {min} до {max}.");
            }
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = (Console.ReadLine() ?? "").Trim().ToLower();
                if (s == "так" || s == "т" || s == "+") return true;
                if (s == "ні" || s == "н" || s == "-") return false;
                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }
    }
}
