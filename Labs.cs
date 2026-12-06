using System;
using System.Text;

namespace MusicCollection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            const int GenreCapacity = 20;
            int[] genreIds = new int[GenreCapacity];
            string[] genreNames = new string[GenreCapacity];
            bool[] genreActive = new bool[GenreCapacity];
            int genreCount = 0;
            int nextGenreId = 1;

            const int Capacity = 100;
            int[] ids = new int[Capacity];
            string[] titles = new string[Capacity];
            string[] artists = new string[Capacity];
            string[] albums = new string[Capacity];
            int[] trackGenreIds = new int[Capacity];
            int[] releaseYears = new int[Capacity];
            int[] durationSecs = new int[Capacity];
            double[] prices = new double[Capacity];
            bool[] isFavorites = new bool[Capacity];

            int count = 0;
            int nextId = 1;
            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Normalize(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        PrintAllTracks(ids, titles, artists, albums, trackGenreIds, releaseYears, durationSecs, prices, isFavorites, count, genreIds, genreNames, genreCount);
                        Pause();
                        break;
                    case "2":
                        AddTrack(ids, titles, artists, albums, trackGenreIds, releaseYears, durationSecs, prices, isFavorites, ref count, ref nextId, Capacity, genreIds, genreNames, genreActive, genreCount);
                        Pause();
                        break;
                    case "3":
                        HandleSearchMenu(ids, titles, artists, albums, trackGenreIds, releaseYears, durationSecs, prices, isFavorites, count, genreIds, genreNames, genreCount);
                        Pause();
                        break;
                    case "4":
                        EditTrack(ids, titles, artists, albums, trackGenreIds, releaseYears, durationSecs, prices, isFavorites, count, genreIds, genreNames, genreActive, genreCount);
                        Pause();
                        break;
                    case "5":
                        DeleteTrack(ids, titles, artists, albums, trackGenreIds, releaseYears, durationSecs, prices, isFavorites, ref count);
                        Pause();
                        break;
                    case "6":
                        HandlePivotTableMenu(trackGenreIds, releaseYears, prices, count, genreIds, genreNames, genreCount);
                        Pause();
                        break;
                    case "7":
                        HandleGenreDirectoryMenu(genreIds, genreNames, genreActive, ref genreCount, ref nextGenreId, GenreCapacity);
                        Pause();
                        break;
                    case "8":
                        ShowCollectionSummary(ids, durationSecs, prices, isFavorites, count);
                        Pause();
                        break;
                    case "9":
                        SeedSampleTracks(ids, titles, artists, albums, trackGenreIds, releaseYears, durationSecs, prices, isFavorites, ref count, ref nextId, Capacity, genreIds, genreNames, genreActive, ref genreCount, ref nextGenreId, GenreCapacity);
                        Pause();
                        break;
                    case "10":
                        ShowAbout();
                        Pause();
                        break;
                    case "11":
                        HandleTabulation();
                        Pause();
                        break;
                    case "12":
                        HandleListeningStats();
                        Pause();
                        break;
                    case "13":
                        RunPassingDemo();
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("Роботу завершено. До побачення!");
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Музична колекція ===");
            Console.WriteLine("1  - показати всі треки колекції");
            Console.WriteLine("2  - додати музичний трек");
            Console.WriteLine("3  - знайти треки за умовою");
            Console.WriteLine("4  - змінити запис за номером");
            Console.WriteLine("5  - видалити запис за номером");
            Console.WriteLine("6  - зведена таблиця (жанри / періоди випуску)");
            Console.WriteLine("7  - довідник музичних жанрів");
            Console.WriteLine("8  - підсумки музичної колекції");
            Console.WriteLine("9  - заповнити тестовими даними (жанри та 6 треків)");
            Console.WriteLine("10 - довідка про програму та сутність");
            Console.WriteLine("11 - розрахунок вартості треків (табулювання)");
            Console.WriteLine("12 - статистика прослуховувань за жанрами та днями");
            Console.WriteLine("13 - дослід: передавання за значенням і за посиланням");
            Console.WriteLine("0  - вихід");
            Console.Write("Ваш вибір: ");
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

        static bool HasMinLetters(string value, int minLetters) => CountLetters(value) >= minLetters;

        static bool IsValidArtistName(string value)
        {
            if (CountLetters(value) < 2) return false;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (!char.IsLetter(c) && c != ' ' && c != '-' && c != '\'' && c != '’') return false;
            }
            return true;
        }

        static string ReadNormalizedText(string prompt, int minLength, int maxLength, bool strictArtistCheck)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());
                if (value.Length < minLength || value.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: довжина має бути від {minLength} до {maxLength} символів.");
                    continue;
                }
                if (strictArtistCheck && !IsValidArtistName(value))
                {
                    Console.WriteLine("Помилка: виконавець має містити щонайменше 2 літери (лише літери, пробіли, дефіси та апострофи).");
                    continue;
                }
                if (!strictArtistCheck && !HasMinLetters(value, 2))
                {
                    Console.WriteLine("Помилка: поле повинно містити щонайменше 2 літери.");
                    continue;
                }
                return value;
            }
        }

        static string ReadOptionalNormalizedText(string prompt, string currentValue, int minLength, int maxLength, bool strictArtistCheck)
        {
            while (true)
            {
                Console.Write($"{prompt} [{currentValue}]: ");
                string raw = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(raw)) return currentValue;

                string value = Normalize(raw);
                if (value.Length < minLength || value.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: довжина має бути від {minLength} до {maxLength} символів.");
                    continue;
                }
                if (strictArtistCheck && !IsValidArtistName(value))
                {
                    Console.WriteLine("Помилка: виконавець має містити щонайменше 2 літери (лише літери, пробіли, дефіси та апострофи).");
                    continue;
                }
                if (!strictArtistCheck && !HasMinLetters(value, 2))
                {
                    Console.WriteLine("Помилка: поле повинно містити щонайменше 2 літери.");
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
                if (int.TryParse(Normalize(Console.ReadLine()), out int value) && value >= min && value <= max) return value;
                Console.WriteLine($"Помилка: введіть ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Normalize(Console.ReadLine()), out double value) && value >= min && value <= max) return value;
                Console.WriteLine($"Помилка: введіть число від {min} до {max}.");
            }
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string normalized = Normalize(Console.ReadLine()).ToLower();
                if (normalized == "так" || normalized == "т" || normalized == "+") return true;
                if (normalized == "ні" || normalized == "н" || normalized == "-") return false;
                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }

        static int ReadOptionalInt(string prompt, int currentValue, int min, int max)
        {
            while (true)
            {
                Console.Write($"{prompt} [{currentValue}]: ");
                string raw = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(raw)) return currentValue;
                if (int.TryParse(Normalize(raw), out int value) && value >= min && value <= max) return value;
                Console.WriteLine($"Помилка: введіть ціле число від {min} до {max} або натисніть Enter.");
            }
        }

        static double ReadOptionalDouble(string prompt, double currentValue, double min, double max)
        {
            while (true)
            {
                Console.Write($"{prompt} [{currentValue:F2}]: ");
                string raw = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(raw)) return currentValue;
                if (double.TryParse(Normalize(raw), out double value) && value >= min && value <= max) return value;
                Console.WriteLine($"Помилка: введіть число від {min} до {max} або натисніть Enter.");
            }
        }

        static bool ReadOptionalBool(string prompt, bool currentValue)
        {
            string currentText = currentValue ? "так" : "ні";
            while (true)
            {
                Console.Write($"{prompt} [{currentText}]: ");
                string raw = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(raw)) return currentValue;
                string normalized = Normalize(raw).ToLower();
                if (normalized == "так" || normalized == "т" || normalized == "+") return true;
                if (normalized == "ні" || normalized == "н" || normalized == "-") return false;
                Console.WriteLine("Помилка: введіть «так», «ні» або натисніть Enter.");
            }
        }

        static int GetReleasePeriodIndex(int releaseYear)
        {
            if (releaseYear <= 2005) return 0;
            if (releaseYear <= 2015) return 1;
            if (releaseYear <= 2020) return 2;
            return 3;
        }

        static double[,] BuildPivotGrid(int[] trackGenreIds, int[] releaseYears, double[] prices, int count, int[] genreIds, int genreCount, bool sumPrices)
        {
            const int PeriodColumns = 4;
            double[,] grid = new double[genreCount, PeriodColumns];
            for (int k = 0; k < count; k++)
            {
                int row = FindGenreIndexById(genreIds, genreCount, trackGenreIds[k]);
                int col = GetReleasePeriodIndex(releaseYears[k]);
                if (row >= 0 && col >= 0 && col < PeriodColumns)
                    grid[row, col] += sumPrices ? prices[k] : 1;
            }
            return grid;
        }

        static void PrintPivotTable(double[,] grid, string[] genreNames, bool sumPrices)
        {
            string[] periodHeaders = { "до 2005", "2006-2015", "2016-2020", "2021-2026" };
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);
            double[] colTotals = new double[cols];
            double sumOfRowTotals = 0;

            Console.Write(Fit("Жанр \\ Період", 18));
            for (int j = 0; j < cols; j++) Console.Write($" | {periodHeaders[j],11}");
            Console.WriteLine($" | {"Разом",12}");
            Console.WriteLine(new string('-', 18 + cols * 14 + 15));

            for (int i = 0; i < rows; i++)
            {
                double rowTotal = 0;
                Console.Write(Fit(genreNames[i], 18));
                for (int j = 0; j < cols; j++)
                {
                    double cellValue = grid[i, j];
                    rowTotal += cellValue;
                    colTotals[j] += cellValue;
                    Console.Write(sumPrices ? $" | {cellValue,11:F2}" : $" | {(int)cellValue,11}");
                }
                sumOfRowTotals += rowTotal;
                Console.WriteLine(sumPrices ? $" | {rowTotal,12:F2}" : $" | {(int)rowTotal,12}");
            }

            Console.WriteLine(new string('-', 18 + cols * 14 + 15));
            Console.Write(Fit("Разом", 18));
            for (int j = 0; j < cols; j++)
                Console.Write(sumPrices ? $" | {colTotals[j],11:F2}" : $" | {(int)colTotals[j],11}");
            Console.WriteLine(sumPrices ? $" | {sumOfRowTotals,12:F2}" : $" | {(int)sumOfRowTotals,12}");
        }

        static void HandlePivotTableMenu(int[] trackGenreIds, int[] releaseYears, double[] prices, int count, int[] genreIds, string[] genreNames, int genreCount)
        {
            if (genreCount == 0 || count == 0) { Console.WriteLine("Недостатньо даних для зведеної таблиці."); return; }
            Console.WriteLine("1 - кількість треків (шт.) | 2 - вартість треків (грн)");
            bool sumPrices = ReadInt("Оберіть показник (1 або 2): ", 1, 2) == 2;
            Console.WriteLine();
            PrintPivotTable(BuildPivotGrid(trackGenreIds, releaseYears, prices, count, genreIds, genreCount, sumPrices), genreNames, sumPrices);
        }

        static int FindGenreIndexById(int[] genreIds, int genreCount, int id)
        {
            for (int i = 0; i < genreCount; i++)
                if (genreIds[i] == id) return i;
            return -1;
        }

        static string GetGenreName(int[] genreIds, string[] genreNames, int genreCount, int id)
        {
            int index = FindGenreIndexById(genreIds, genreCount, id);
            return index >= 0 ? genreNames[index] : "(невідомий)";
        }

        static bool HasActiveGenres(bool[] genreActive, int genreCount)
        {
            for (int i = 0; i < genreCount; i++)
                if (genreActive[i]) return true;
            return false;
        }

        static void PrintAllGenres(int[] genreIds, string[] genreNames, bool[] genreActive, int genreCount, bool onlyActive)
        {
            if (genreCount == 0) { Console.WriteLine("Довідник жанрів порожній."); return; }
            Console.WriteLine($"{"Код",-6} | {Fit("Назва жанру", 22)} | {"Статус",12}");
            Console.WriteLine(new string('-', 46));
            for (int i = 0; i < genreCount; i++)
            {
                if (onlyActive && !genreActive[i]) continue;
                Console.WriteLine($"{genreIds[i],-6} | {Fit(genreNames[i], 22)} | {(genreActive[i] ? "активний" : "вимкнено"),12}");
            }
        }

        static bool AppendGenre(int[] genreIds, string[] genreNames, bool[] genreActive, ref int genreCount, ref int nextGenreId, int genreCapacity, string name, out int assignedId)
        {
            assignedId = -1;
            string cleanName = Normalize(name);
            if (genreCount == genreCapacity || cleanName.Length == 0) return false;
            for (int i = 0; i < genreCount; i++)
            {
                if (string.Equals(genreNames[i], cleanName, StringComparison.OrdinalIgnoreCase))
                {
                    assignedId = genreIds[i];
                    return false;
                }
            }
            genreIds[genreCount] = nextGenreId;
            genreNames[genreCount] = cleanName;
            genreActive[genreCount] = true;
            assignedId = nextGenreId++;
            genreCount++;
            return true;
        }

        static void HandleGenreDirectoryMenu(int[] genreIds, string[] genreNames, bool[] genreActive, ref int genreCount, ref int nextGenreId, int genreCapacity)
        {
            Console.WriteLine("1 - переглянути жанри | 2 - додати жанр | 3 - увімкнути/вимкнути жанр");
            string subChoice = Normalize(Console.ReadLine());
            Console.WriteLine();
            if (subChoice == "1") PrintAllGenres(genreIds, genreNames, genreActive, genreCount, false);
            else if (subChoice == "2")
            {
                string name = ReadNormalizedText("Введіть назву нового жанру: ", 2, 30, false);
                if (AppendGenre(genreIds, genreNames, genreActive, ref genreCount, ref nextGenreId, genreCapacity, name, out int newId))
                    Console.WriteLine($"Жанр «{name}» додано під кодом {newId}.");
                else
                    Console.WriteLine("Такий жанр уже існує або довідник заповнений.");
            }
            else if (subChoice == "3")
            {
                PrintAllGenres(genreIds, genreNames, genreActive, genreCount, false);
                int code = ReadInt("Код жанру: ", 1, int.MaxValue);
                int idx = FindGenreIndexById(genreIds, genreCount, code);
                if (idx >= 0) { genreActive[idx] = !genreActive[idx]; Console.WriteLine($"Статус жанру «{genreNames[idx]}» змінено."); }
            }
        }

        static int ReadActiveGenreCode(int[] genreIds, string[] genreNames, bool[] genreActive, int genreCount)
        {
            PrintAllGenres(genreIds, genreNames, genreActive, genreCount, true);
            while (true)
            {
                int code = ReadInt("Оберіть код активного жанру: ", 1, int.MaxValue);
                int index = FindGenreIndexById(genreIds, genreCount, code);
                if (index >= 0 && genreActive[index]) return code;
                Console.WriteLine("Помилка: код не існує або жанр вимкнено.");
            }
        }

        static int ReadOptionalActiveGenreCode(int[] genreIds, string[] genreNames, bool[] genreActive, int genreCount, int currentGenreId)
        {
            PrintAllGenres(genreIds, genreNames, genreActive, genreCount, true);
            while (true)
            {
                Console.Write($"Код жанру [{currentGenreId}] (Enter — без змін): ");
                string raw = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(raw)) return currentGenreId;
                if (int.TryParse(Normalize(raw), out int code))
                {
                    int index = FindGenreIndexById(genreIds, genreCount, code);
                    if (index >= 0 && genreActive[index]) return code;
                }
                Console.WriteLine("Помилка: введіть код активного жанру або натисніть Enter.");
            }
        }

        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++)
                if (ids[i] == id) return i;
            return -1;
        }

        static void EditTrack(int[] ids, string[] titles, string[] artists, string[] albums, int[] trackGenreIds, int[] releaseYears, int[] durationSecs, double[] prices, bool[] isFavorites, int count, int[] genreIds, string[] genreNames, bool[] genreActive, int genreCount)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            int id = ReadInt("Введіть номер запису (ID): ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1) { Console.WriteLine($"Запис №{id} не знайдено."); return; }

            titles[index] = ReadOptionalNormalizedText("Назва треку", titles[index], 2, 60, false);
            artists[index] = ReadOptionalNormalizedText("Виконавець / гурт", artists[index], 2, 45, true);
            albums[index] = ReadOptionalNormalizedText("Альбом", albums[index], 2, 45, false);
            if (HasActiveGenres(genreActive, genreCount))
                trackGenreIds[index] = ReadOptionalActiveGenreCode(genreIds, genreNames, genreActive, genreCount, trackGenreIds[index]);
            releaseYears[index] = ReadOptionalInt("Рік випуску (1900-2026)", releaseYears[index], 1900, 2026);
            durationSecs[index] = ReadOptionalInt("Тривалість у сек (10-3600)", durationSecs[index], 10, 3600);
            prices[index] = ReadOptionalDouble("Вартість в грн (0-10000)", prices[index], 0, 10000);
            isFavorites[index] = ReadOptionalBool("Улюблений (так/ні)", isFavorites[index]);
            Console.WriteLine($"Запис №{ids[index]} оновлено.");
        }

        static void DeleteTrack(int[] ids, string[] titles, string[] artists, string[] albums, int[] trackGenreIds, int[] releaseYears, int[] durationSecs, double[] prices, bool[] isFavorites, ref int count)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            int id = ReadInt("Введіть номер запису (ID) для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1) { Console.WriteLine($"Запис №{id} не знайдено."); return; }
            if (!ReadBool($"Видалити «{titles[index]}»? (так/ні): ")) return;

            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1]; titles[i] = titles[i + 1]; artists[i] = artists[i + 1];
                albums[i] = albums[i + 1]; trackGenreIds[i] = trackGenreIds[i + 1]; releaseYears[i] = releaseYears[i + 1];
                durationSecs[i] = durationSecs[i + 1]; prices[i] = prices[i + 1]; isFavorites[i] = isFavorites[i + 1];
            }
            count--;
            Console.WriteLine($"Трек №{id} видалено.");
        }

        static void ShowCollectionSummary(int[] ids, int[] durationSecs, double[] prices, bool[] isFavorites, int count)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            double total = 0; int totalSec = 0; int favs = 0;
            for (int i = 0; i < count; i++) { total += prices[i]; totalSec += durationSecs[i]; if (isFavorites[i]) favs++; }
            Console.WriteLine($"Записів: {count} | Улюблених: {favs} | Тривалість: {FormatDuration(totalSec)} | Вартість: {total:F2} грн");
        }

        static void PrintTableHeader()
        {
            Console.WriteLine($"{"№",-4} | {Fit("Назва треку", 22)} | {Fit("Виконавець", 18)} | {Fit("Альбом", 18)} | {Fit("Жанр", 14)} | {"Рік",5} | {"Час",6} | {"Ціна (грн)",11} | {"Улюб.",6}");
            Console.WriteLine(new string('-', 128));
        }

        static void PrintTrackRow(int id, string title, string artist, string album, string genreName, int year, int durationSec, double price, bool isFavorite)
        {
            Console.WriteLine($"{id,-4} | {Fit(title, 22)} | {Fit(artist, 18)} | {Fit(album, 18)} | {Fit(genreName, 14)} | {year,5} | {FormatDuration(durationSec),6} | {price,11:F2} | {(isFavorite ? "так" : "ні"),6}");
        }

        static bool MatchesText(string field, string query, bool startsWithOnly)
        {
            if (string.IsNullOrEmpty(field)) return false;
            return startsWithOnly
                ? field.StartsWith(query, StringComparison.OrdinalIgnoreCase)
                : field.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static void HandleSearchMenu(int[] ids, string[] titles, string[] artists, string[] albums, int[] trackGenreIds, int[] releaseYears, int[] durationSecs, double[] prices, bool[] isFavorites, int count, int[] genreIds, string[] genreNames, int genreCount)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            Console.WriteLine("1 - за частиною назви або виконавця (без регістру)");
            Console.WriteLine("2 - за діапазоном вартості (грн)");
            Console.WriteLine("3 - за діапазоном року випуску");
            Console.WriteLine("4 - універсальний пошук за всіма текстовими полями");
            string mode = Normalize(Console.ReadLine());
            Console.WriteLine();

            if (mode == "1")
            {
                Console.Write("Введіть частину назви або виконавця: ");
                string query = Normalize(Console.ReadLine());
                if (query.Length == 0) { Console.WriteLine("Нічого шукати: порожній запит."); return; }
                int found = 0;
                for (int i = 0; i < count; i++)
                {
                    if (MatchesText(titles[i], query, false) || MatchesText(artists[i], query, false))
                    {
                        if (found == 0) PrintTableHeader();
                        PrintTrackRow(ids[i], titles[i], artists[i], albums[i], GetGenreName(genreIds, genreNames, genreCount, trackGenreIds[i]), releaseYears[i], durationSecs[i], prices[i], isFavorites[i]);
                        found++;
                    }
                }
                Console.WriteLine(found == 0 ? $"За запитом «{query}» нічого не знайдено." : $"Знайдено збігів: {found}.");
            }
            else if (mode == "2")
            {
                double minP = ReadDouble("Мін. вартість: ", 0, 10000);
                double maxP = ReadDouble("Макс. вартість: ", minP, 10000);
                int found = 0;
                for (int i = 0; i < count; i++)
                {
                    if (prices[i] >= minP && prices[i] <= maxP)
                    {
                        if (found == 0) PrintTableHeader();
                        PrintTrackRow(ids[i], titles[i], artists[i], albums[i], GetGenreName(genreIds, genreNames, genreCount, trackGenreIds[i]), releaseYears[i], durationSecs[i], prices[i], isFavorites[i]);
                        found++;
                    }
                }
                Console.WriteLine(found == 0 ? "Нічого не знайдено." : $"Знайдено записів: {found}.");
            }
            else if (mode == "3")
            {
                int minY = ReadInt("Початковий рік: ", 1900, 2026);
                int maxY = ReadInt("Кінцевий рік: ", minY, 2026);
                int found = 0;
                for (int i = 0; i < count; i++)
                {
                    if (releaseYears[i] >= minY && releaseYears[i] <= maxY)
                    {
                        if (found == 0) PrintTableHeader();
                        PrintTrackRow(ids[i], titles[i], artists[i], albums[i], GetGenreName(genreIds, genreNames, genreCount, trackGenreIds[i]), releaseYears[i], durationSecs[i], prices[i], isFavorites[i]);
                        found++;
                    }
                }
                Console.WriteLine(found == 0 ? "Нічого не знайдено." : $"Знайдено записів: {found}.");
            }
            else if (mode == "4")
            {
                SearchAcrossAllTextFields(ids, titles, artists, albums, trackGenreIds, count, genreIds, genreNames, genreCount);
            }
        }

        static void SearchAcrossAllTextFields(int[] ids, string[] titles, string[] artists, string[] albums, int[] trackGenreIds, int count, int[] genreIds, string[] genreNames, int genreCount)
        {
            Console.WriteLine("Режим збігу: 1 - будь-де в рядку | 2 - лише з початку значення");
            bool startsWithOnly = ReadInt("Оберіть режим (1 або 2): ", 1, 2) == 2;
            Console.Write("Введіть пошуковий запит: ");
            string query = Normalize(Console.ReadLine());
            if (query.Length == 0) { Console.WriteLine("Нічого шукати: порожній запит."); return; }

            Console.WriteLine();
            int found = 0;
            for (int i = 0; i < count; i++)
            {
                string genreName = GetGenreName(genreIds, genreNames, genreCount, trackGenreIds[i]);
                string matched = "";
                if (MatchesText(titles[i], query, startsWithOnly)) matched += "назва";
                if (MatchesText(artists[i], query, startsWithOnly)) matched += (matched.Length > 0 ? ", " : "") + "виконавець";
                if (MatchesText(albums[i], query, startsWithOnly)) matched += (matched.Length > 0 ? ", " : "") + "альбом";
                if (MatchesText(genreName, query, startsWithOnly)) matched += (matched.Length > 0 ? ", " : "") + "жанр";

                if (matched.Length > 0)
                {
                    if (found == 0)
                    {
                        Console.WriteLine($"{"№",-4} | {Fit("Назва треку", 22)} | {Fit("Виконавець", 18)} | {Fit("Альбом", 16)} | {Fit("Жанр", 13)} | {"Збіг у полях",-28}");
                        Console.WriteLine(new string('-', 114));
                    }
                    Console.WriteLine($"{ids[i],-4} | {Fit(titles[i], 22)} | {Fit(artists[i], 18)} | {Fit(albums[i], 16)} | {Fit(genreName, 13)} | {matched,-28}");
                    found++;
                }
            }
            Console.WriteLine(found == 0 ? $"За запитом «{query}» нічого не знайдено." : $"Знайдено записів: {found}.");
        }

        static void AppendTrackRecord(int[] ids, string[] titles, string[] artists, string[] albums, int[] trackGenreIds, int[] releaseYears, int[] durationSecs, double[] prices, bool[] isFavorites, ref int count, ref int nextId, string title, string artist, string album, int genreId, int year, int duration, double price, bool favorite)
        {
            ids[count] = nextId++;
            titles[count] = Normalize(title);
            artists[count] = Normalize(artist);
            albums[count] = Normalize(album);
            trackGenreIds[count] = genreId;
            releaseYears[count] = year;
            durationSecs[count] = duration;
            prices[count] = price;
            isFavorites[count] = favorite;
            count++;
        }

        static void AddTrack(int[] ids, string[] titles, string[] artists, string[] albums, int[] trackGenreIds, int[] releaseYears, int[] durationSecs, double[] prices, bool[] isFavorites, ref int count, ref int nextId, int capacity, int[] genreIds, string[] genreNames, bool[] genreActive, int genreCount)
        {
            if (count == capacity || !HasActiveGenres(genreActive, genreCount)) { Console.WriteLine("Неможливо додати запис."); return; }
            string title = ReadNormalizedText("Назва треку: ", 2, 60, false);
            string artist = ReadNormalizedText("Виконавець / гурт: ", 2, 45, true);
            string album = ReadNormalizedText("Альбом: ", 2, 45, false);
            int genreId = ReadActiveGenreCode(genreIds, genreNames, genreActive, genreCount);
            int year = ReadInt("Рік випуску (1900-2026): ", 1900, 2026);
            int duration = ReadInt("Тривалість у сек (10-3600): ", 10, 3600);
            double price = ReadDouble("Вартість в грн (0-10000): ", 0, 10000);
            bool favorite = ReadBool("Улюблений? (так/ні): ");
            AppendTrackRecord(ids, titles, artists, albums, trackGenreIds, releaseYears, durationSecs, prices, isFavorites, ref count, ref nextId, title, artist, album, genreId, year, duration, price, favorite);
            Console.WriteLine($"Трек «{title}» додано.");
        }

        static void SeedSampleTracks(int[] ids, string[] titles, string[] artists, string[] albums, int[] trackGenreIds, int[] releaseYears, int[] durationSecs, double[] prices, bool[] isFavorites, ref int count, ref int nextId, int capacity, int[] genreIds, string[] genreNames, bool[] genreActive, ref int genreCount, ref int nextGenreId, int genreCapacity)
        {
            if (count + 6 > capacity) return;
            AppendGenre(genreIds, genreNames, genreActive, ref genreCount, ref nextGenreId, genreCapacity, "Рок", out int rockId);
            AppendGenre(genreIds, genreNames, genreActive, ref genreCount, ref nextGenreId, genreCapacity, "Фолк-електро", out int folkId);
            AppendGenre(genreIds, genreNames, genreActive, ref genreCount, ref nextGenreId, genreCapacity, "Хіп-хоп", out int hipId);
            AppendGenre(genreIds, genreNames, genreActive, ref genreCount, ref nextGenreId, genreCapacity, "Інді", out int indieId);

            AppendTrackRecord(ids, titles, artists, albums, trackGenreIds, releaseYears, durationSecs, prices, isFavorites, ref count, ref nextId, "Обійми", "Океан Ельзи", "Земля", rockId, 2013, 224, 45.00, true);
            AppendTrackRecord(ids, titles, artists, albums, trackGenreIds, releaseYears, durationSecs, prices, isFavorites, ref count, ref nextId, "Шум", "Go-A", "Шум", folkId, 2021, 173, 38.50, true);
            AppendTrackRecord(ids, titles, artists, albums, trackGenreIds, releaseYears, durationSecs, prices, isFavorites, ref count, ref nextId, "Стефанія", "Kalush Orchestra", "Йо-Йо", hipId, 2022, 179, 42.00, false);
            AppendTrackRecord(ids, titles, artists, albums, trackGenreIds, releaseYears, durationSecs, prices, isFavorites, ref count, ref nextId, "Тримай", "Христина Соловій", "Жива вода", indieId, 2015, 208, 35.00, true);
            AppendTrackRecord(ids, titles, artists, albums, trackGenreIds, releaseYears, durationSecs, prices, isFavorites, ref count, ref nextId, "Кобза", "Тартак", "Система нервів", rockId, 2003, 246, 30.00, false);
            AppendTrackRecord(ids, titles, artists, albums, trackGenreIds, releaseYears, durationSecs, prices, isFavorites, ref count, ref nextId, "Пливе човен", "Один в каное", "Один в каное", indieId, 2016, 195, 40.00, true);
            Console.WriteLine("Додано 6 тестових треків.");
        }

        static string FormatDuration(int totalSeconds) => $"{totalSeconds / 60}:{totalSeconds % 60:D2}";

        static void PrintAllTracks(int[] ids, string[] titles, string[] artists, string[] albums, int[] trackGenreIds, int[] releaseYears, int[] durationSecs, double[] prices, bool[] isFavorites, int count, int[] genreIds, string[] genreNames, int genreCount)
        {
            if (count == 0) { Console.WriteLine("Колекція порожня."); return; }
            PrintTableHeader();
            for (int i = 0; i < count; i++)
                PrintTrackRow(ids[i], titles[i], artists[i], albums[i], GetGenreName(genreIds, genreNames, genreCount, trackGenreIds[i]), releaseYears[i], durationSecs[i], prices[i], isFavorites[i]);
        }

        static void RunPassingDemo()
        {
            int x = 50; double[] arr = { 50.0 };
            x += 100; arr[0] += 100;
            Console.WriteLine($"x = {x}, arr[0] = {arr[0]:F2}");
        }

        static void ShowAbout() => Console.WriteLine("Тема №7 — Музична колекція (Лабораторна робота №13, фінал).");

        static void HandleTabulation()
        {
            double from = ReadDouble("Початок (хв): ", 0.5, 30);
            double to = ReadDouble("Кінець (хв): ", from, 60);
            double step = ReadDouble("Крок (хв): ", 0.1, 10);
            for (double x = from; x <= to + 1e-9; x += step)
                Console.WriteLine($"{x,6:F2} хв -> {12.5 * Math.Sqrt(x) + 3.2 * x,8:F2} грн");
        }

        static void HandleListeningStats()
        {
            int rows = ReadInt("Жанрів (1-10): ", 1, 10);
            int cols = ReadInt("Днів (1-7): ", 1, 7);
            for (int r = 1; r <= rows; r++)
            {
                for (int c = 1; c <= cols; c++) Console.Write($"{(r * 7 + c * 4) % 25 + 5,5}");
                Console.WriteLine();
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
