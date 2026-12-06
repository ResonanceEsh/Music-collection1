using System;
using System.Text;

class Program
{
    const int TrackCapacity = 100;
    const int GenreCapacity = 20;
    const int UserCapacity = 30;

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        int[] genreIds = new int[GenreCapacity];
        string[] genreNames = new string[GenreCapacity];
        bool[] genreActive = new bool[GenreCapacity];
        int genreCount = 0;
        int nextGenreId = 1;

        int[] trackIds = new int[TrackCapacity];
        string[] titles = new string[TrackCapacity];
        string[] artists = new string[TrackCapacity];
        string[] albums = new string[TrackCapacity];
        int[] trackGenreIds = new int[TrackCapacity];
        int[] releaseYears = new int[TrackCapacity];
        int[] durationsSec = new int[TrackCapacity];
        double[] prices = new double[TrackCapacity];
        bool[] isFavorite = new bool[TrackCapacity];
        int trackCount = 0;
        int nextTrackId = 1;

        int[] userIds = new int[UserCapacity];
        string[] logins = new string[UserCapacity];
        int[] passwordHashes = new int[UserCapacity];
        string[] fullNames = new string[UserCapacity];
        string[] roles = new string[UserCapacity];
        bool[] userActive = new bool[UserCapacity];
        int userCount = 0;
        int nextUserId = 1;

        SeedGenres(genreIds, genreNames, genreActive, ref genreCount, ref nextGenreId);
        SeedTracks(trackIds, titles, artists, albums, trackGenreIds, releaseYears,
            durationsSec, prices, isFavorite, ref trackCount, ref nextTrackId);
        EnsureDefaultAdmin(userIds, logins, passwordHashes, fullNames, roles, userActive,
            ref userCount, ref nextUserId);

        while (true)
        {
            Console.WriteLine("\n==========================================");
            Console.WriteLine("   МУЗИЧНА КОЛЕКЦІЯ — ВХІД У СИСТЕМУ");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. Увійти");
            Console.WriteLine("2. Зареєструватися");
            Console.WriteLine("3. Дослід кодів символів (Unicode / UTF-8)");
            Console.WriteLine("0. Вихід із програми");

            int authChoice = ReadInt("Ваш вибір: ", 0, 3);
            if (authChoice == 0)
            {
                Console.WriteLine("Роботу завершено.");
                break;
            }

            if (authChoice == 2)
            {
                RegisterUser(userIds, logins, passwordHashes, fullNames, roles, userActive,
                    ref userCount, ref nextUserId);
                continue;
            }

            if (authChoice == 3)
            {
                RunEncodingExperiment();
                continue;
            }

            int currentUserIndex = LoginUser(logins, passwordHashes, userActive, userCount);
            if (currentUserIndex == -1)
            {
                continue;
            }

            Console.WriteLine($"\nВітаємо, {fullNames[currentUserIndex]}! Ваша роль: {roles[currentUserIndex]}.");

            RunUserSession(
                currentUserIndex,
                userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                genreIds, genreNames, genreActive, ref genreCount, ref nextGenreId,
                trackIds, titles, artists, albums, trackGenreIds, releaseYears,
                durationsSec, prices, isFavorite, ref trackCount, ref nextTrackId
            );
        }
    }

    static void RunUserSession(
        int currentUserIndex,
        int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames, string[] roles, bool[] userActive, int userCount,
        int[] genreIds, string[] genreNames, bool[] genreActive, ref int genreCount, ref int nextGenreId,
        int[] trackIds, string[] titles, string[] artists, string[] albums, int[] trackGenreIds,
        int[] releaseYears, int[] durationsSec, double[] prices, bool[] isFavorite,
        ref int trackCount, ref int nextTrackId)
    {
        while (true)
        {
            string currentRole = roles[currentUserIndex];
            bool isAdmin = currentRole == "адміністратор";

            Console.WriteLine("\n------------------------------------------");
            Console.WriteLine($"Користувач: {logins[currentUserIndex]} ({currentRole})");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("1. Переглянути всі музичні треки");
            Console.WriteLine("2. Пошук треків за текстом (без регістру)");
            Console.WriteLine("3. Зведена таблиця (жанри × роки випуску)");
            Console.WriteLine("4. Дослід кодів символів та обсягу в UTF-8");
            Console.WriteLine("5. Змінити власний пароль");

            if (isAdmin)
            {
                Console.WriteLine("6. [Адмін] Додати новий трек");
                Console.WriteLine("7. [Адмін] Редагувати трек");
                Console.WriteLine("8. [Адмін] Видалити трек");
                Console.WriteLine("9. [Адмін] Керування довідником жанрів");
                Console.WriteLine("10. [Адмін] Переглянути список користувачів");
            }
            Console.WriteLine("0. Вийти з облікового запису");

            int maxOption = isAdmin ? 10 : 5;
            int choice = ReadInt("Оберіть дію: ", 0, maxOption);

            if (choice == 0)
            {
                Console.WriteLine("Ви вийшли з облікового запису.");
                break;
            }

            switch (choice)
            {
                case 1:
                    PrintAllTracks(trackIds, titles, artists, albums, trackGenreIds,
                        releaseYears, durationsSec, prices, isFavorite, trackCount,
                        genreIds, genreNames, genreCount);
                    break;
                case 2:
                    SearchTracks(trackIds, titles, artists, albums, trackGenreIds,
                        releaseYears, durationsSec, prices, isFavorite, trackCount,
                        genreIds, genreNames, genreCount);
                    break;
                case 3:
                    ShowPivotReport(trackGenreIds, releaseYears, prices, trackCount,
                        genreIds, genreNames, genreCount);
                    break;
                case 4:
                    RunEncodingExperiment();
                    break;
                case 5:
                    ChangeOwnPassword(currentUserIndex, passwordHashes);
                    break;
                case 6:
                    AddTrack(currentRole, trackIds, titles, artists, albums, trackGenreIds,
                        releaseYears, durationsSec, prices, isFavorite, ref trackCount, ref nextTrackId,
                        genreIds, genreNames, genreActive, genreCount);
                    break;
                case 7:
                    EditTrack(currentRole, trackIds, titles, artists, albums, trackGenreIds,
                        releaseYears, durationsSec, prices, isFavorite, trackCount,
                        genreIds, genreNames, genreActive, genreCount);
                    break;
                case 8:
                    DeleteTrack(currentRole, trackIds, titles, artists, albums, trackGenreIds,
                        releaseYears, durationsSec, prices, isFavorite, ref trackCount);
                    break;
                case 9:
                    ManageGenres(currentRole, genreIds, genreNames, genreActive, ref genreCount, ref nextGenreId);
                    break;
                case 10:
                    PrintAllUsers(currentRole, userIds, logins, passwordHashes, fullNames, roles, userActive, userCount);
                    break;
            }
        }
    }

    static void RunEncodingExperiment()
    {
        Console.WriteLine("\n=== Дослід кодів символів у Unicode та байтів у UTF-8 ===");
        Console.Write("Введіть рядок для аналізу: ");
        string text = Console.ReadLine() ?? "";

        if (text.Length == 0)
        {
            Console.WriteLine("Рядок порожній (0 символів, 0 байтів).");
            return;
        }

        Console.WriteLine("\nІндекс | Символ | Код (int) | Код (Hex) | Байтів у UTF-8");
        Console.WriteLine("----------------------------------------------------------");

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            int code = (int)c;
            int utf8Bytes = Encoding.UTF8.GetByteCount(c.ToString());
            string displayChar = char.IsControl(c) ? "\\ctrl" : (c == ' ' ? "' '" : c.ToString());
            Console.WriteLine($"{i,-6} | {displayChar,-6} | {code,-9} | U+{code:X4}    | {utf8Bytes}");
        }

        int totalBytes = Encoding.UTF8.GetByteCount(text);
        Console.WriteLine("----------------------------------------------------------");
        Console.WriteLine($"Підсумок: {text.Length} char (UTF-16), {totalBytes} байтів у UTF-8.");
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

    static void EnsureDefaultAdmin(int[] userIds, string[] logins, int[] hashes,
        string[] fullNames, string[] roles, bool[] userActive,
        ref int userCount, ref int nextUserId)
    {
        if (userCount > 0) return;

        userIds[0] = nextUserId++;
        logins[0] = "admin";
        hashes[0] = PasswordHash("admin123");
        fullNames[0] = "Головний Адміністратор";
        roles[0] = "адміністратор";
        userActive[0] = true;
        userCount = 1;

        Console.WriteLine("[Система] Створено першого адміністратора: логін 'admin', пароль 'admin123'.");
    }

    static bool RegisterUser(int[] userIds, string[] logins, int[] hashes,
        string[] fullNames, string[] roles, bool[] userActive,
        ref int userCount, ref int nextUserId)
    {
        Console.WriteLine("\n=== Реєстрація нового користувача ===");
        if (userCount >= UserCapacity)
        {
            Console.WriteLine("Досягнуто ліміту користувачів у системі.");
            return false;
        }

        string login = ReadValidatedText("Логін (3-20 символів, без пробілів): ", 3, 20, false);
        if (login.Contains(" "))
        {
            Console.WriteLine("Помилка: логін не може містити пробіли.");
            return false;
        }

        for (int i = 0; i < userCount; i++)
        {
            if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase))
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

        string confirm = ReadPassword("Повторіть пароль: ");
        if (password != confirm)
        {
            Console.WriteLine("Паролі не збігаються.");
            return false;
        }

        string fullName = ReadArtistName("Прізвище та ім'я (2-40 символів): ", 2, 40);

        userIds[userCount] = nextUserId++;
        logins[userCount] = login;
        hashes[userCount] = PasswordHash(password);
        fullNames[userCount] = fullName;
        roles[userCount] = "користувач";
        userActive[userCount] = true;
        userCount++;

        Console.WriteLine($"Користувача «{login}» успішно зареєстровано.");
        return true;
    }

    static int LoginUser(string[] logins, int[] hashes, bool[] userActive, int userCount)
    {
        Console.WriteLine("\n=== Вхід у систему ===");
        Console.Write("Логін: ");
        string login = Normalize(Console.ReadLine() ?? "");
        string password = ReadPassword("Пароль: ");
        int enteredHash = PasswordHash(password);

        for (int i = 0; i < userCount; i++)
        {
            if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase)
                && hashes[i] == enteredHash
                && userActive[i])
            {
                return i;
            }
        }

        Console.WriteLine("Неправильний логін або пароль.");
        return -1;
    }

    static void ChangeOwnPassword(int userIndex, int[] passwordHashes)
    {
        Console.WriteLine("\n=== Зміна власного пароля ===");
        string currentPass = ReadPassword("Введіть поточний пароль: ");
        if (PasswordHash(currentPass) != passwordHashes[userIndex])
        {
            Console.WriteLine("Помилка: поточний пароль введено неправильно.");
            return;
        }

        string newPass = ReadPassword("Введіть новий пароль (мінімум 4 символи): ");
        if (newPass.Length < 4)
        {
            Console.WriteLine("Помилка: новий пароль закороткий.");
            return;
        }

        string confirmPass = ReadPassword("Підтвердіть новий пароль: ");
        if (newPass != confirmPass)
        {
            Console.WriteLine("Помилка: нові паролі не збігаються.");
            return;
        }

        passwordHashes[userIndex] = PasswordHash(newPass);
        Console.WriteLine("Пароль успішно змінено.");
    }

    static bool RequireAdmin(string currentRole)
    {
        if (currentRole != "адміністратор")
        {
            Console.WriteLine("Доступ заборонено: дія доступна лише адміністратору.");
            return false;
        }
        return true;
    }

    static void PrintAllUsers(string currentRole, int[] userIds, string[] logins, int[] hashes,
        string[] fullNames, string[] roles, bool[] userActive, int userCount)
    {
        if (!RequireAdmin(currentRole)) return;

        Console.WriteLine("\n=== Зареєстровані користувачі ===");
        Console.WriteLine($"{Fit("Код", 4)} | {Fit("Логін", 15)} | {Fit("Прізвище та ім'я", 25)} | {Fit("Роль", 14)} | {Fit("Відбиток", 12)} | Статус");
        Console.WriteLine(new string('-', 88));
        for (int i = 0; i < userCount; i++)
        {
            string status = userActive[i] ? "активний" : "вимкнений";
            Console.WriteLine($"{Fit(userIds[i].ToString(), 4)} | {Fit(logins[i], 15)} | {Fit(fullNames[i], 25)} | {Fit(roles[i], 14)} | {Fit(hashes[i].ToString(), 12)} | {status}");
        }
    }

    static string Normalize(string input)
    {
        if (input == null) return "";
        string result = input.Trim();
        while (result.Contains("  "))
        {
            result = result.Replace("  ", " ");
        }
        return result;
    }

    static string Fit(string value, int width)
    {
        if (value == null) value = "";
        if (value.Length <= width) return value.PadRight(width);
        if (width <= 1) return value.Substring(0, width);
        return value.Substring(0, width - 1) + "…";
    }

    static int CountLetters(string value)
    {
        int letters = 0;
        for (int i = 0; i < value.Length; i++)
        {
            if (char.IsLetter(value[i])) letters++;
        }
        return letters;
    }

    static bool IsValidArtistName(string value)
    {
        if (CountLetters(value) < 2) return false;
        for (int i = 0; i < value.Length; i++)
        {
            char c = value[i];
            if (!char.IsLetter(c) && c != ' ' && c != '-' && c != '\'' && c != '’')
                return false;
        }
        return true;
    }

    static bool MatchesText(string field, string query, bool startsWithOnly)
    {
        if (string.IsNullOrEmpty(field)) return false;
        return startsWithOnly
            ? field.StartsWith(query, StringComparison.OrdinalIgnoreCase)
            : field.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
    }

    static string ReadValidatedText(string prompt, int minLen, int maxLen, bool requireLetters = true)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Normalize(Console.ReadLine() ?? "");
            if (value.Length < minLen || value.Length > maxLen)
            {
                Console.WriteLine($"Помилка: довжина має бути від {minLen} до {maxLen} символів.");
                continue;
            }
            if (requireLetters && CountLetters(value) < 2)
            {
                Console.WriteLine("Помилка: текст повинен містити щонайменше 2 літери.");
                continue;
            }
            return value;
        }
    }

    static string ReadArtistName(string prompt, int minLen, int maxLen)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Normalize(Console.ReadLine() ?? "");
            if (value.Length < minLen || value.Length > maxLen)
            {
                Console.WriteLine($"Помилка: довжина має бути від {minLen} до {maxLen} символів.");
                continue;
            }
            if (!IsValidArtistName(value))
            {
                Console.WriteLine("Помилка: дозволені лише літери, пробіли, дефіс і апостроф (мін. 2 літери).");
                continue;
            }
            return value;
        }
    }

    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int val) && val >= min && val <= max)
                return val;
            Console.WriteLine($"Помилка: введіть ціле число від {min} до {max}.");
        }
    }

    static double ReadDouble(string prompt, double min, double max)
    {
        while (true)
        {
            Console.Write(prompt);
            string raw = (Console.ReadLine() ?? "").Replace(',', '.');
            if (double.TryParse(raw, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double val) && val >= min && val <= max)
                return val;
            Console.WriteLine($"Помилка: введіть число від {min} до {max}.");
        }
    }

    static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string ans = Normalize(Console.ReadLine() ?? "").ToLower();
            if (ans == "так" || ans == "т" || ans == "yes" || ans == "y" || ans == "1") return true;
            if (ans == "ні" || ans == "н" || ans == "no" || ans == "n" || ans == "0") return false;
            Console.WriteLine("Помилка: введіть 'так' або 'ні'.");
        }
    }

    static int FindGenreIndexById(int[] genreIds, int genreCount, int id)
    {
        for (int i = 0; i < genreCount; i++)
        {
            if (genreIds[i] == id) return i;
        }
        return -1;
    }

    static string GetGenreName(int[] genreIds, string[] genreNames, int genreCount, int id)
    {
        int idx = FindGenreIndexById(genreIds, genreCount, id);
        return idx >= 0 ? genreNames[idx] : "(невідомий)";
    }

    static void PrintAllGenres(int[] genreIds, string[] genreNames, bool[] genreActive, int genreCount, bool onlyActive)
    {
        Console.WriteLine(onlyActive ? "\n=== Активні жанри ===" : "\n=== Довідник музичних жанрів ===");
        Console.WriteLine($"{Fit("Код", 6)} | {Fit("Назва жанру", 22)} | Статус");
        Console.WriteLine(new string('-', 44));
        for (int i = 0; i < genreCount; i++)
        {
            if (onlyActive && !genreActive[i]) continue;
            string state = genreActive[i] ? "активний" : "вимкнено";
            Console.WriteLine($"{Fit(genreIds[i].ToString(), 6)} | {Fit(genreNames[i], 22)} | {state}");
        }
    }

    static int ReadActiveGenreCode(int[] genreIds, string[] genreNames, bool[] genreActive, int genreCount)
    {
        PrintAllGenres(genreIds, genreNames, genreActive, genreCount, true);
        while (true)
        {
            int code = ReadInt("Оберіть код активного жанру: ", 1, int.MaxValue);
            int idx = FindGenreIndexById(genreIds, genreCount, code);
            if (idx >= 0 && genreActive[idx]) return code;
            Console.WriteLine("Помилка: код не існує або цей жанр вимкнено.");
        }
    }

    static void ManageGenres(string currentRole, int[] genreIds, string[] genreNames, bool[] genreActive,
        ref int genreCount, ref int nextGenreId)
    {
        if (!RequireAdmin(currentRole)) return;

        while (true)
        {
            Console.WriteLine("\n=== Керування довідником жанрів ===");
            Console.WriteLine("1. Показати всі жанри");
            Console.WriteLine("2. Додати новий жанр");
            Console.WriteLine("3. Увімкнути / вимкнути жанр");
            Console.WriteLine("0. Повернутися");

            int ch = ReadInt("Ваш вибір: ", 0, 3);
            if (ch == 0) break;

            if (ch == 1)
            {
                PrintAllGenres(genreIds, genreNames, genreActive, genreCount, false);
            }
            else if (ch == 2)
            {
                if (genreCount >= GenreCapacity)
                {
                    Console.WriteLine("Довідник заповнений.");
                    continue;
                }
                string name = ReadValidatedText("Назва нового жанру (2-30 символів): ", 2, 30);
                bool exists = false;
                for (int i = 0; i < genreCount; i++)
                {
                    if (string.Equals(genreNames[i], name, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"Такий жанр уже є під кодом {genreIds[i]}.");
                        exists = true;
                        break;
                    }
                }
                if (!exists)
                {
                    genreIds[genreCount] = nextGenreId++;
                    genreNames[genreCount] = name;
                    genreActive[genreCount] = true;
                    genreCount++;
                    Console.WriteLine($"Жанр «{name}» додано.");
                }
            }
            else if (ch == 3)
            {
                PrintAllGenres(genreIds, genreNames, genreActive, genreCount, false);
                int code = ReadInt("Введіть код жанру: ", 1, int.MaxValue);
                int idx = FindGenreIndexById(genreIds, genreCount, code);
                if (idx == -1)
                {
                    Console.WriteLine("Жанр не знайдено.");
                }
                else
                {
                    genreActive[idx] = !genreActive[idx];
                    Console.WriteLine($"Статус жанру «{genreNames[idx]}» змінено на: {(genreActive[idx] ? "активний" : "вимкнено")}.");
                }
            }
        }
    }

    static void PrintTracksHeader()
    {
        Console.WriteLine($"{Fit("№", 4)} | {Fit("Назва треку", 22)} | {Fit("Виконавець", 18)} | {Fit("Альбом", 18)} | {Fit("Жанр", 14)} | {"Рік",5} | {"Час",6} | {"Ціна (грн)",11} | {"Улюб.",6}");
        Console.WriteLine(new string('-', 122));
    }

    static void PrintTrackRow(int id, string title, string artist, string album, string genreName,
        int year, int durationSec, double price, bool favorite)
    {
        string timeStr = $"{durationSec / 60}:{durationSec % 60:D2}";
        string favStr = favorite ? "так" : "ні";
        Console.WriteLine($"{Fit(id.ToString(), 4)} | {Fit(title, 22)} | {Fit(artist, 18)} | {Fit(album, 18)} | {Fit(genreName, 14)} | {year,5} | {timeStr,6} | {price,11:F2} | {favStr,6}");
    }

    static void PrintAllTracks(int[] trackIds, string[] titles, string[] artists, string[] albums,
        int[] trackGenreIds, int[] releaseYears, int[] durationsSec, double[] prices, bool[] isFavorite,
        int trackCount, int[] genreIds, string[] genreNames, int genreCount)
    {
        Console.WriteLine("\n=== Музична колекція ===");
        if (trackCount == 0)
        {
            Console.WriteLine("Колекція порожня.");
            return;
        }
        PrintTracksHeader();
        for (int i = 0; i < trackCount; i++)
        {
            string gName = GetGenreName(genreIds, genreNames, genreCount, trackGenreIds[i]);
            PrintTrackRow(trackIds[i], titles[i], artists[i], albums[i], gName,
                releaseYears[i], durationsSec[i], prices[i], isFavorite[i]);
        }
    }

    static void SearchTracks(int[] trackIds, string[] titles, string[] artists, string[] albums,
        int[] trackGenreIds, int[] releaseYears, int[] durationsSec, double[] prices, bool[] isFavorite,
        int trackCount, int[] genreIds, string[] genreNames, int genreCount)
    {
        Console.WriteLine("\n=== Пошук треків ===");
        Console.WriteLine("1. Підрядок у будь-якому місці");
        Console.WriteLine("2. З початку значення");
        int mode = ReadInt("Режим пошуку: ", 1, 2);
        bool startsWithOnly = (mode == 2);

        Console.Write("Введіть текст для пошуку: ");
        string query = Normalize(Console.ReadLine() ?? "");
        if (query.Length == 0)
        {
            Console.WriteLine("Нічого шукати: порожній запит.");
            return;
        }

        int found = 0;
        PrintTracksHeader();
        for (int i = 0; i < trackCount; i++)
        {
            string gName = GetGenreName(genreIds, genreNames, genreCount, trackGenreIds[i]);
            if (MatchesText(titles[i], query, startsWithOnly) ||
                MatchesText(artists[i], query, startsWithOnly) ||
                MatchesText(albums[i], query, startsWithOnly) ||
                MatchesText(gName, query, startsWithOnly))
            {
                PrintTrackRow(trackIds[i], titles[i], artists[i], albums[i], gName,
                    releaseYears[i], durationsSec[i], prices[i], isFavorite[i]);
                found++;
            }
        }
        Console.WriteLine($"Знайдено збігів: {found}.");
    }

    static int FindTrackIndexById(int[] trackIds, int trackCount, int id)
    {
        for (int i = 0; i < trackCount; i++)
        {
            if (trackIds[i] == id) return i;
        }
        return -1;
    }

    static void AddTrack(string currentRole, int[] trackIds, string[] titles, string[] artists, string[] albums,
        int[] trackGenreIds, int[] releaseYears, int[] durationsSec, double[] prices, bool[] isFavorite,
        ref int trackCount, ref int nextTrackId, int[] genreIds, string[] genreNames, bool[] genreActive, int genreCount)
    {
        if (!RequireAdmin(currentRole)) return;

        if (trackCount >= TrackCapacity)
        {
            Console.WriteLine("Колекція заповнена.");
            return;
        }

        bool hasActiveGenre = false;
        for (int i = 0; i < genreCount; i++)
        {
            if (genreActive[i]) { hasActiveGenre = true; break; }
        }
        if (!hasActiveGenre)
        {
            Console.WriteLine("Немає жодного активного жанру. Спочатку додайте або увімкніть жанр.");
            return;
        }

        Console.WriteLine("\n=== Додавання нового треку ===");
        titles[trackCount] = ReadValidatedText("Назва треку (2-60 символів): ", 2, 60);
        artists[trackCount] = ReadArtistName("Виконавець / гурт (2-45 символів): ", 2, 45);
        albums[trackCount] = ReadValidatedText("Альбом (2-45 символів): ", 2, 45);
        trackGenreIds[trackCount] = ReadActiveGenreCode(genreIds, genreNames, genreActive, genreCount);
        releaseYears[trackCount] = ReadInt("Рік випуску (1900-2026): ", 1900, 2026);
        durationsSec[trackCount] = ReadInt("Тривалість у секундах (10-3600): ", 10, 3600);
        prices[trackCount] = ReadDouble("Вартість у грн (0-10000): ", 0, 10000);
        isFavorite[trackCount] = ReadYesNo("Додати до улюблених? (так/ні): ");

        trackIds[trackCount] = nextTrackId++;
        trackCount++;
        Console.WriteLine($"Трек №{trackIds[trackCount - 1]} успішно додано.");
    }

    static void EditTrack(string currentRole, int[] trackIds, string[] titles, string[] artists, string[] albums,
        int[] trackGenreIds, int[] releaseYears, int[] durationsSec, double[] prices, bool[] isFavorite,
        int trackCount, int[] genreIds, string[] genreNames, bool[] genreActive, int genreCount)
    {
        if (!RequireAdmin(currentRole)) return;

        int id = ReadInt("Введіть номер (ID) треку для редагування: ", 1, int.MaxValue);
        int idx = FindTrackIndexById(trackIds, trackCount, id);
        if (idx == -1)
        {
            Console.WriteLine("Трек не знайдено.");
            return;
        }

        titles[idx] = ReadValidatedText($"Нова назва ({titles[idx]}): ", 2, 60);
        artists[idx] = ReadArtistName($"Новий виконавець ({artists[idx]}): ", 2, 45);
        albums[idx] = ReadValidatedText($"Новий альбом ({albums[idx]}): ", 2, 45);
        trackGenreIds[idx] = ReadActiveGenreCode(genreIds, genreNames, genreActive, genreCount);
        releaseYears[idx] = ReadInt("Новий рік (1900-2026): ", 1900, 2026);
        durationsSec[idx] = ReadInt("Нова тривалість у сек (10-3600): ", 10, 3600);
        prices[idx] = ReadDouble("Нова ціна у грн (0-10000): ", 0, 10000);
        isFavorite[idx] = ReadYesNo("Улюблений? (так/ні): ");
        Console.WriteLine("Дані треку оновлено.");
    }

    static void DeleteTrack(string currentRole, int[] trackIds, string[] titles, string[] artists, string[] albums,
        int[] trackGenreIds, int[] releaseYears, int[] durationsSec, double[] prices, bool[] isFavorite,
        ref int trackCount)
    {
        if (!RequireAdmin(currentRole)) return;

        int id = ReadInt("Введіть номер (ID) треку для видалення: ", 1, int.MaxValue);
        int idx = FindTrackIndexById(trackIds, trackCount, id);
        if (idx == -1)
        {
            Console.WriteLine("Трек не знайдено.");
            return;
        }

        for (int i = idx; i < trackCount - 1; i++)
        {
            trackIds[i] = trackIds[i + 1];
            titles[i] = titles[i + 1];
            artists[i] = artists[i + 1];
            albums[i] = albums[i + 1];
            trackGenreIds[i] = trackGenreIds[i + 1];
            releaseYears[i] = releaseYears[i + 1];
            durationsSec[i] = durationsSec[i + 1];
            prices[i] = prices[i + 1];
            isFavorite[i] = isFavorite[i + 1];
        }
        trackCount--;
        Console.WriteLine("Трек видалено.");
    }

    static int GetReleasePeriodIndex(int releaseYear)
    {
        if (releaseYear <= 2005) return 0;
        if (releaseYear <= 2015) return 1;
        if (releaseYear <= 2020) return 2;
        return 3;
    }

    static void ShowPivotReport(int[] trackGenreIds, int[] releaseYears, double[] prices,
        int count, int[] genreIds, string[] genreNames, int genreCount)
    {
        if (count == 0 || genreCount == 0)
        {
            Console.WriteLine("Недостатньо даних для побудови зведеної таблиці.");
            return;
        }

        Console.WriteLine("\n=== Зведена таблиця ===");
        Console.WriteLine("1. Кількість треків");
        Console.WriteLine("2. Сумарна вартість (грн)");
        bool sumPrices = ReadInt("Оберіть показник: ", 1, 2) == 2;

        const int PeriodColumns = 4;
        string[] headers = { "до 2005", "2006-2015", "2016-2020", "2021-2026" };
        double[,] grid = new double[genreCount, PeriodColumns];

        for (int k = 0; k < count; k++)
        {
            int r = FindGenreIndexById(genreIds, genreCount, trackGenreIds[k]);
            int c = GetReleasePeriodIndex(releaseYears[k]);
            if (r >= 0 && c >= 0 && c < PeriodColumns)
            {
                grid[r, c] += sumPrices ? prices[k] : 1;
            }
        }

        Console.WriteLine($"\n{Fit("Жанр \\ Період", 18)} | {headers[0],11} | {headers[1],11} | {headers[2],11} | {headers[3],11} | {"Разом",12}");
        Console.WriteLine(new string('-', 91));

        double[] colTotals = new double[PeriodColumns];
        for (int i = 0; i < genreCount; i++)
        {
            double rowTotal = 0;
            Console.Write($"{Fit(genreNames[i], 18)} |");
            for (int j = 0; j < PeriodColumns; j++)
            {
                double val = grid[i, j];
                rowTotal += val;
                colTotals[j] += val;
                Console.Write(sumPrices ? $" {val,11:F2} |" : $" {val,11:F0} |");
            }
            Console.WriteLine(sumPrices ? $" {rowTotal,12:F2}" : $" {rowTotal,12:F0}");
        }

        Console.WriteLine(new string('-', 91));
        Console.Write($"{Fit("Разом", 18)} |");
        double sumColTotals = 0;
        for (int j = 0; j < PeriodColumns; j++)
        {
            sumColTotals += colTotals[j];
            Console.Write(sumPrices ? $" {colTotals[j],11:F2} |" : $" {colTotals[j],11:F0} |");
        }
        Console.WriteLine(sumPrices ? $" {sumColTotals,12:F2}" : $" {sumColTotals,12:F0}");
    }

    static void SeedGenres(int[] genreIds, string[] genreNames, bool[] genreActive,
        ref int genreCount, ref int nextGenreId)
    {
        string[] initial = { "Рок", "Фолк-електро", "Хіп-хоп", "Інді" };
        for (int i = 0; i < initial.Length; i++)
        {
            genreIds[i] = nextGenreId++;
            genreNames[i] = initial[i];
            genreActive[i] = true;
        }
        genreCount = initial.Length;
    }

    static void SeedTracks(int[] trackIds, string[] titles, string[] artists, string[] albums,
        int[] trackGenreIds, int[] releaseYears, int[] durationsSec, double[] prices, bool[] isFavorite,
        ref int trackCount, ref int nextTrackId)
    {
        AddSeed(trackIds, titles, artists, albums, trackGenreIds, releaseYears, durationsSec, prices, isFavorite,
            ref trackCount, ref nextTrackId, "Обійми", "Океан Ельзи", "Земля", 1, 2013, 224, 45.00, true);
        AddSeed(trackIds, titles, artists, albums, trackGenreIds, releaseYears, durationsSec, prices, isFavorite,
            ref trackCount, ref nextTrackId, "Шум", "Go-A", "Шум", 2, 2021, 173, 38.50, true);
        AddSeed(trackIds, titles, artists, albums, trackGenreIds, releaseYears, durationsSec, prices, isFavorite,
            ref trackCount, ref nextTrackId, "Стефанія", "Kalush Orchestra", "Йо-Йо", 3, 2022, 179, 42.00, false);
        AddSeed(trackIds, titles, artists, albums, trackGenreIds, releaseYears, durationsSec, prices, isFavorite,
            ref trackCount, ref nextTrackId, "Тримай", "Христина Соловій", "Жива вода", 4, 2015, 208, 35.00, true);
        AddSeed(trackIds, titles, artists, albums, trackGenreIds, releaseYears, durationsSec, prices, isFavorite,
            ref trackCount, ref nextTrackId, "Весна", "Воплі Відоплясова", "Країна мрій", 1, 1997, 305, 30.00, false);
        AddSeed(trackIds, titles, artists, albums, trackGenreIds, releaseYears, durationsSec, prices, isFavorite,
            ref trackCount, ref nextTrackId, "Крила", "Jamala", "Крила", 4, 2018, 236, 40.00, false);
    }

    static void AddSeed(int[] trackIds, string[] titles, string[] artists, string[] albums,
        int[] trackGenreIds, int[] releaseYears, int[] durationsSec, double[] prices, bool[] isFavorite,
        ref int trackCount, ref int nextTrackId,
        string title, string artist, string album, int genreId, int year, int dur, double price, bool fav)
    {
        trackIds[trackCount] = nextTrackId++;
        titles[trackCount] = title;
        artists[trackCount] = artist;
        albums[trackCount] = album;
        trackGenreIds[trackCount] = genreId;
        releaseYears[trackCount] = year;
        durationsSec[trackCount] = dur;
        prices[trackCount] = price;
        isFavorite[trackCount] = fav;
        trackCount++;
    }
}
