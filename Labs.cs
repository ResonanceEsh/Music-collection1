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

        static int CountLetters(string value)
        {
            int letters = 0;
            for (int i = 0; i < value.Length; i++)
            {
                if (char.IsLetter(value[i])) letters++;
            }
            return letters;
        }

        static bool HasMinLetters(string value, int minLetters)
        {
            return CountLetters(value) >= minLetters;
        }

        static bool IsValidArtistName(string value)
        {
            if (CountLetters(value) < 2) return false;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (!char.IsLetter(c) && c != ' ' && c != '-' && c != '\'' && c != '’')
                {
                    return false;
                }
            }
            return true;
        }

        static string ReadNormalizedText(string prompt, int minLength, int maxLength, bool strictArtistCheck)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());
                if (value.Length < minLength)
                {
                    Console.WriteLine($"Помилка: треба щонайменше {minLength} символи.");
                    continue;
                }
                if (value.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: не більше {maxLength} символів.");
                    continue;
                }
                if (strictArtistCheck)
                {
                    if (!IsValidArtistName(value))
                    {
                        Console.WriteLine("Помилка: ім'я виконавця має містити щонайменше 2 літери та складатися лише з літер, пробілів, дефісів і апострофів.");
                        continue;
                    }
                }
                else
                {
                    if (!HasMinLetters(value, 2))
                    {
                        Console.WriteLine("Помилка: значення повинно містити щонайменше 2 літери.");
                        continue;
                    }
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
                if (value.Length < minLength)
                {
                    Console.WriteLine($"Помилка: треба щонайменше {minLength} символи або натисніть Enter.");
                    continue;
                }
                if (value.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: не більше {maxLength} символів або натисніть Enter.");
                    continue;
                }
                if (strictArtistCheck)
                {
                    if (!IsValidArtistName(value))
                    {
                        Console.WriteLine("Помилка: ім'я виконавця має містити щонайменше 2 літери та складатися лише з літер, пробілів, дефісів і апострофів.");
                        continue;
                    }
                }
                else
                {
                    if (!HasMinLetters(value, 2))
                    {
                        Console.WriteLine("Помилка: значення повинно містити щонайменше 2 літери.");
                        continue;
                    }
                }
                return value;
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
                {
                    grid[row, col] += sumPrices ? prices[k] : 1;
                }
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

            Console.Write($"{"Жанр \\ Період",-18}");
            for (int j = 0; j < cols; j++) Console.Write($" | {periodHeaders[j],11}");
            Console.WriteLine($" | {"Разом",12}");
            Console.WriteLine(new string('-', 18 + cols * 14 + 15));

            for (int i = 0; i < rows; i++)
            {
                double rowTotal = 0;
                Console.Write($"{genreNames[i],-18}");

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
            Console.Write($"{"Разом",-18}");

            double sumOfColTotals = 0;
            for (int j = 0; j < cols; j++)
            {
                sumOfColTotals += colTotals[j];
                Console.Write(sumPrices ? $" | {colTotals[j],11:F2}" : $" | {(int)colTotals[j],11}");
            }

            if (sumPrices)
            {
                Console.WriteLine($" | {sumOfRowTotals,12:F2}");
                Console.WriteLine($"\nПеревірка підсумків: сума рядків = {sumOfRowTotals:F2} грн, сума стовпців = {sumOfColTotals:F2} грн.");
            }
            else
            {
                Console.WriteLine($" | {(int)sumOfRowTotals,12}");
                Console.WriteLine($"\nПеревірка підсумків: сума рядків = {(int)sumOfRowTotals}, сума стовпців = {(int)sumOfColTotals}.");
            }

            bool isConsistent = Math.Abs(sumOfRowTotals - sumOfColTotals) < 1e-6;
            Console.WriteLine(isConsistent
                ? "Контроль пройдено: підсумки по рядках і стовпцях збігаються."
                : "Помилка контролю: підсумки по рядках і стовпцях не збігаються!");
        }

        static void HandlePivotTableMenu(int[] trackGenreIds, int[] releaseYears, double[] prices, int count, int[] genreIds, string[] genreNames, int genreCount)
        {
            if (genreCount == 0)
            {
                Console.WriteLine("Довідник жанрів порожній. Неможливо побудувати зведену таблицю.");
                return;
            }
            if (count == 0)
            {
                Console.WriteLine("У колекції поки немає треків для побудови зведеної таблиці.");
                return;
            }

            Console.WriteLine("=== Режим зведеної таблиці ===");
            Console.WriteLine("1 - кількість треків (шт.)");
            Console.WriteLine("2 - сумарна вартість треків (грн)");
            int mode = ReadInt("Оберіть показник (1 або 2): ", 1, 2);
            bool sumPrices = mode == 2;
            Console.WriteLine();

            double[,] grid = BuildPivotGrid(trackGenreIds, releaseYears, prices, count, genreIds, genreCount, sumPrices);
            Console.WriteLine(sumPrices
                ? "=== Зведена таблиця: вартість треків (грн) за жанрами та роками ==="
                : "=== Зведена таблиця: кількість треків за жанрами та роками ===");
            PrintPivotTable(grid, genreNames, sumPrices);
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine());
                if (int.TryParse(input, out int value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Помилка: введіть ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine());
                if (double.TryParse(input, out double value) && value >= min && value <= max)
                {
                    return value;
                }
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
            int index = FindGenreIndexById(genreIds, genreCount, id);
            return index >= 0 ? genreNames[index] : "(невідомий)";
        }

        static bool HasActiveGenres(bool[] genreActive, int genreCount)
        {
            for (int i = 0; i < genreCount; i++)
            {
                if (genreActive[i]) return true;
            }
            return false;
        }

        static void PrintAllGenres(int[] genreIds, string[] genreNames, bool[] genreActive, int genreCount, bool onlyActive)
        {
            if (genreCount == 0)
            {
                Console.WriteLine("Довідник жанрів порожній.");
                return;
            }

            Console.WriteLine(onlyActive ? "=== Активні жанри ===" : "=== Довідник музичних жанрів ===");
            Console.WriteLine($"{"Код",-6} | {"Назва жанру",-22} | {"Статус",12}");
            Console.WriteLine(new string('-', 46));

            int shown = 0;
            for (int i = 0; i < genreCount; i++)
            {
                if (onlyActive && !genreActive[i]) continue;
                string status = genreActive[i] ? "активний" : "вимкнено";
                Console.WriteLine($"{genreIds[i],-6} | {genreNames[i],-22} | {status,12}");
                shown++;
            }

            if (shown == 0)
            {
                Console.WriteLine("Немає активних жанрів.");
            }
            else
            {
                Console.WriteLine(new string('-', 46));
                Console.WriteLine($"Показано позицій: {shown}.");
            }
        }

        static bool AppendGenre(int[] genreIds, string[] genreNames, bool[] genreActive, ref int genreCount, ref int nextGenreId, int genreCapacity, string name, out int assignedId)
        {
            assignedId = -1;
            string cleanName = Normalize(name);
            if (genreCount == genreCapacity || cleanName.Length == 0) return false;

            for (int i = 0; i < genreCount; i++)
            {
                if (genreNames[i].ToLower() == cleanName.ToLower())
                {
                    assignedId = genreIds[i];
                    return false;
                }
            }

            genreIds[genreCount] = nextGenreId;
            genreNames[genreCount] = cleanName;
            genreActive[genreCount] = true;
            assignedId = nextGenreId;
            genreCount++;
            nextGenreId++;
            return true;
        }

        static void AddGenreInteractive(int[] genreIds, string[] genreNames, bool[] genreActive, ref int genreCount, ref int nextGenreId, int genreCapacity)
        {
            if (genreCount == genreCapacity)
            {
                Console.WriteLine("Довідник жанрів заповнений.");
                return;
            }

            string name = ReadNormalizedText("Введіть назву нового жанру: ", 2, 30, false);
            for (int i = 0; i < genreCount; i++)
            {
                if (genreNames[i].ToLower() == name.ToLower())
                {
                    Console.WriteLine($"Помилка: жанр «{genreNames[i]}» уже є в довіднику (код {genreIds[i]}).");
                    return;
                }
            }

            AppendGenre(genreIds, genreNames, genreActive, ref genreCount, ref nextGenreId, genreCapacity, name, out int newId);
            Console.WriteLine($"Жанр «{name}» додано під кодом {newId}.");
        }

        static void ToggleGenreActive(int[] genreIds, string[] genreNames, bool[] genreActive, int genreCount)
        {
            if (genreCount == 0)
            {
                Console.WriteLine("Довідник жанрів порожній.");
                return;
            }

            PrintAllGenres(genreIds, genreNames, genreActive, genreCount, false);
            int code = ReadInt("\nВведіть код жанру для зміни статусу: ", 1, int.MaxValue);
            int index = FindGenreIndexById(genreIds, genreCount, code);

            if (index == -1)
            {
                Console.WriteLine($"Жанру з кодом {code} не існує.");
                return;
            }

            genreActive[index] = !genreActive[index];
            string state = genreActive[index] ? "увімкнено" : "вимкнено";
            Console.WriteLine($"Жанр «{genreNames[index]}» (код {code}) тепер {state}.");
        }

        static void HandleGenreDirectoryMenu(int[] genreIds, string[] genreNames, bool[] genreActive, ref int genreCount, ref int nextGenreId, int genreCapacity)
        {
            Console.WriteLine("=== Керування довідником жанрів ===");
            Console.WriteLine("1 - переглянути всі жанри");
            Console.WriteLine("2 - додати новий жанр");
            Console.WriteLine("3 - вимкнути або увімкнути жанр");
            Console.Write("Оберіть дію: ");
            string subChoice = Normalize(Console.ReadLine());
            Console.WriteLine();

            switch (subChoice)
            {
                case "1":
                    PrintAllGenres(genreIds, genreNames, genreActive, genreCount, false);
                    break;
                case "2":
                    AddGenreInteractive(genreIds, genreNames, genreActive, ref genreCount, ref nextGenreId, genreCapacity);
                    break;
                case "3":
                    ToggleGenreActive(genreIds, genreNames, genreActive, genreCount);
                    break;
                default:
                    Console.WriteLine("Невідома дія у довіднику.");
                    break;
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
                Console.WriteLine("Помилка: вказаний код не існує або цей жанр вимкнено.");
            }
        }

        static int ReadOptionalActiveGenreCode(int[] genreIds, string[] genreNames, bool[] genreActive, int genreCount, int currentGenreId)
        {
            PrintAllGenres(genreIds, genreNames, genreActive, genreCount, true);
            string currentName = GetGenreName(genreIds, genreNames, genreCount, currentGenreId);
            while (true)
            {
                Console.Write($"Код жанру [{currentGenreId} — {currentName}] (Enter — без змін): ");
                string raw = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(raw)) return currentGenreId;
                if (int.TryParse(Normalize(raw), out int code))
                {
                    int index = FindGenreIndexById(genreIds, genreCount, code);
                    if (index >= 0 && genreActive[index]) return code;
                }
                Console.WriteLine("Помилка: введіть код активного жанру зі списку або натисніть Enter.");
            }
        }

        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == id) return i;
            }
            return -1;
        }

        static void EditTrack(int[] ids, string[] titles, string[] artists, string[] albums, int[] trackGenreIds, int[] releaseYears, int[] durationSecs, double[] prices, bool[] isFavorites, int count, int[] genreIds, string[] genreNames, bool[] genreActive, int genreCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Немає записів для редагування.");
                return;
            }

            Console.WriteLine("=== Редагування музичного треку ===");
            int id = ReadInt("Введіть номер запису (ID): ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);

            if (index == -1)
            {
                Console.WriteLine($"Запису з номером №{id} не знайдено.");
                return;
            }

            Console.WriteLine("\nПоточні дані запису:");
            PrintTableHeader();
            string currentGenreName = GetGenreName(genreIds, genreNames, genreCount, trackGenreIds[index]);
            PrintTrackRow(ids[index], titles[index], artists[index], albums[index], currentGenreName, releaseYears[index], durationSecs[index], prices[index], isFavorites[index]);
            Console.WriteLine("\nВведіть нові значення (порожній Enter залишає поле без змін):");

            titles[index] = ReadOptionalNormalizedText("Назва треку", titles[index], 2, 60, false);
            artists[index] = ReadOptionalNormalizedText("Виконавець / гурт", artists[index], 2, 45, true);
            albums[index] = ReadOptionalNormalizedText("Альбом", albums[index], 2, 45, false);
            if (HasActiveGenres(genreActive, genreCount))
            {
                trackGenreIds[index] = ReadOptionalActiveGenreCode(genreIds, genreNames, genreActive, genreCount, trackGenreIds[index]);
            }
            releaseYears[index] = ReadOptionalInt("Рік випуску (1900-2026)", releaseYears[index], 1900, 2026);
            durationSecs[index] = ReadOptionalInt("Тривалість у секундах (10-3600)", durationSecs[index], 10, 3600);
            prices[index] = ReadOptionalDouble("Вартість треку в грн (0-10000)", prices[index], 0, 10000);
            isFavorites[index] = ReadOptionalBool("Улюблений трек (так/ні)", isFavorites[index]);

            Console.WriteLine($"\nЗапис №{ids[index]} успішно оновлено.");
        }

        static void DeleteTrack(int[] ids, string[] titles, string[] artists, string[] albums, int[] trackGenreIds, int[] releaseYears, int[] durationSecs, double[] prices, bool[] isFavorites, ref int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Видаляти нічого.");
                return;
            }

            Console.WriteLine("=== Видалення музичного треку ===");
            int id = ReadInt("Введіть номер запису (ID) для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);

            if (index == -1)
            {
                Console.WriteLine($"Запису з номером №{id} не знайдено.");
                return;
            }

            bool confirmed = ReadBool($"Справді видалити трек №{id} «{titles[index]}» ({artists[index]})? (так/ні): ");
            if (!confirmed)
            {
                Console.WriteLine("Видалення скасовано.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                titles[i] = titles[i + 1];
                artists[i] = artists[i + 1];
                albums[i] = albums[i + 1];
                trackGenreIds[i] = trackGenreIds[i + 1];
                releaseYears[i] = releaseYears[i + 1];
                durationSecs[i] = durationSecs[i + 1];
                prices[i] = prices[i + 1];
                isFavorites[i] = isFavorites[i + 1];
            }

            count--;
            Console.WriteLine($"Трек №{id} успішно видалено. Залишилося записів: {count}.");
        }

        static void CalculateCollectionSummary(int[] ids, int[] durationSecs, double[] prices, bool[] isFavorites, int count, out double totalPrice, out double avgPrice, out double maxPrice, out int maxPriceId, out double minPrice, out int minPriceId, out int totalDurationSeconds, out int favoritesCount)
        {
            if (count == 0)
            {
                totalPrice = 0;
                avgPrice = 0;
                maxPrice = 0;
                maxPriceId = 0;
                minPrice = 0;
                minPriceId = 0;
                totalDurationSeconds = 0;
                favoritesCount = 0;
                return;
            }

            totalPrice = prices[0];
            maxPrice = prices[0];
            maxPriceId = ids[0];
            minPrice = prices[0];
            minPriceId = ids[0];
            totalDurationSeconds = durationSecs[0];
            favoritesCount = isFavorites[0] ? 1 : 0;

            for (int i = 1; i < count; i++)
            {
                totalPrice += prices[i];
                totalDurationSeconds += durationSecs[i];
                if (isFavorites[i]) favoritesCount++;
                if (prices[i] > maxPrice)
                {
                    maxPrice = prices[i];
                    maxPriceId = ids[i];
                }
                if (prices[i] < minPrice)
                {
                    minPrice = prices[i];
                    minPriceId = ids[i];
                }
            }

            avgPrice = totalPrice / count;
        }

        static void ShowCollectionSummary(int[] ids, int[] durationSecs, double[] prices, bool[] isFavorites, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Немає даних для підрахунку підсумків.");
                return;
            }

            CalculateCollectionSummary(ids, durationSecs, prices, isFavorites, count, out double totalPrice, out double avgPrice, out double maxPrice, out int maxPriceId, out double minPrice, out int minPriceId, out int totalDurationSeconds, out int favoritesCount);

            Console.WriteLine("=== Підсумки музичної колекції ===");
            Console.WriteLine($"Кількість записів у сховищі: {count}");
            Console.WriteLine($"Кількість улюблених треків:  {favoritesCount}");
            Console.WriteLine($"Загальна тривалість треків:  {FormatDuration(totalDurationSeconds)} ({totalDurationSeconds} сек)");
            Console.WriteLine($"Загальна вартість колекції:  {totalPrice:F2} грн");
            Console.WriteLine($"Середня вартість треку:      {avgPrice:F2} грн");
            Console.WriteLine($"Найдорожчий трек:            №{maxPriceId} — {maxPrice:F2} грн");
            Console.WriteLine($"Найдешевший трек:            №{minPriceId} — {minPrice:F2} грн");
        }

        static void PrintTableHeader()
        {
            Console.WriteLine($"{"№",-4} | {"Назва треку",-22} | {"Виконавець",-18} | {"Альбом",-18} | {"Жанр",-14} | {"Рік",5} | {"Час",6} | {"Ціна (грн)",11} | {"Улюб.",6}");
            Console.WriteLine(new string('-', 128));
        }

        static void PrintTrackRow(int id, string title, string artist, string album, string genreName, int year, int durationSec, double price, bool isFavorite)
        {
            string favMark = isFavorite ? "так" : "ні";
            string timeFormatted = FormatDuration(durationSec);
            Console.WriteLine($"{id,-4} | {title,-22} | {artist,-18} | {album,-18} | {genreName,-14} | {year,5} | {timeFormatted,6} | {price,11:F2} | {favMark,6}");
        }

        static void HandleSearchMenu(int[] ids, string[] titles, string[] artists, string[] albums, int[] trackGenreIds, int[] releaseYears, int[] durationSecs, double[] prices, bool[] isFavorites, int count, int[] genreIds, string[] genreNames, int genreCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Немає записів для пошуку.");
                return;
            }

            Console.WriteLine("=== Пошук музичних треків ===");
            Console.WriteLine("1 - за частиною назви або виконавця");
            Console.WriteLine("2 - за діапазоном вартості (грн)");
            Console.WriteLine("3 - за діапазоном року випуску");
            Console.Write("Оберіть критерій пошуку: ");
            string mode = Normalize(Console.ReadLine());
            Console.WriteLine();

            switch (mode)
            {
                case "1":
                    Console.Write("Введіть частину назви треку або виконавця: ");
                    string query = Normalize(Console.ReadLine());
                    if (query.Length == 0)
                    {
                        Console.WriteLine("Нічого шукати.");
                        return;
                    }
                    SearchByText(ids, titles, artists, albums, trackGenreIds, releaseYears, durationSecs, prices, isFavorites, count, genreIds, genreNames, genreCount, query);
                    break;
                case "2":
                    double minPrice = ReadDouble("Мінімальна вартість (грн, 0-10000): ", 0, 10000);
                    double maxPrice = ReadDouble("Максимальна вартість (грн, 0-10000): ", 0, 10000);
                    SearchByPriceRange(ids, titles, artists, albums, trackGenreIds, releaseYears, durationSecs, prices, isFavorites, count, genreIds, genreNames, genreCount, minPrice, maxPrice);
                    break;
                case "3":
                    int minYear = ReadInt("Початковий рік випуску (1900-2026): ", 1900, 2026);
                    int maxYear = ReadInt("Кінцевий рік випуску (1900-2026): ", 1900, 2026);
                    SearchByYearRange(ids, titles, artists, albums, trackGenreIds, releaseYears, durationSecs, prices, isFavorites, count, genreIds, genreNames, genreCount, minYear, maxYear);
                    break;
                default:
                    Console.WriteLine("Невідомий критерій пошуку.");
                    break;
            }
        }

        static void SearchByText(int[] ids, string[] titles, string[] artists, string[] albums, int[] trackGenreIds, int[] releaseYears, int[] durationSecs, double[] prices, bool[] isFavorites, int count, int[] genreIds, string[] genreNames, int genreCount, string query)
        {
            int foundCount = 0;
            for (int i = 0; i < count; i++)
            {
                if (titles[i].Contains(query) || artists[i].Contains(query))
                {
                    if (foundCount == 0) PrintTableHeader();
                    string genreName = GetGenreName(genreIds, genreNames, genreCount, trackGenreIds[i]);
                    PrintTrackRow(ids[i], titles[i], artists[i], albums[i], genreName, releaseYears[i], durationSecs[i], prices[i], isFavorites[i]);
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('-', 128));
                Console.WriteLine($"Знайдено збігів: {foundCount}.");
            }
        }

        static void SearchByPriceRange(int[] ids, string[] titles, string[] artists, string[] albums, int[] trackGenreIds, int[] releaseYears, int[] durationSecs, double[] prices, bool[] isFavorites, int count, int[] genreIds, string[] genreNames, int genreCount, double from, double to)
        {
            if (from > to)
            {
                Console.WriteLine("Помилка: нижня межа вартості не може бути більшою за верхню.");
                return;
            }

            int foundCount = 0;
            for (int i = 0; i < count; i++)
            {
                if (prices[i] >= from && prices[i] <= to)
                {
                    if (foundCount == 0) PrintTableHeader();
                    string genreName = GetGenreName(genreIds, genreNames, genreCount, trackGenreIds[i]);
                    PrintTrackRow(ids[i], titles[i], artists[i], albums[i], genreName, releaseYears[i], durationSecs[i], prices[i], isFavorites[i]);
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine($"У діапазоні від {from:F2} до {to:F2} грн треків не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('-', 128));
                Console.WriteLine($"Знайдено записів: {foundCount}.");
            }
        }

        static void SearchByYearRange(int[] ids, string[] titles, string[] artists, string[] albums, int[] trackGenreIds, int[] releaseYears, int[] durationSecs, double[] prices, bool[] isFavorites, int count, int[] genreIds, string[] genreNames, int genreCount, int from, int to)
        {
            if (from > to)
            {
                Console.WriteLine("Помилка: початковий рік не може бути більшим за кінцевий.");
                return;
            }

            int foundCount = 0;
            for (int i = 0; i < count; i++)
            {
                if (releaseYears[i] >= from && releaseYears[i] <= to)
                {
                    if (foundCount == 0) PrintTableHeader();
                    string genreName = GetGenreName(genreIds, genreNames, genreCount, trackGenreIds[i]);
                    PrintTrackRow(ids[i], titles[i], artists[i], albums[i], genreName, releaseYears[i], durationSecs[i], prices[i], isFavorites[i]);
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine($"За період {from}–{to} рр. треків не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('-', 128));
                Console.WriteLine($"Знайдено записів: {foundCount}.");
            }
        }

        static void AppendTrackRecord(int[] ids, string[] titles, string[] artists, string[] albums, int[] trackGenreIds, int[] releaseYears, int[] durationSecs, double[] prices, bool[] isFavorites, ref int count, ref int nextId, string title, string artist, string album, int genreId, int year, int duration, double price, bool favorite)
        {
            ids[count] = nextId;
            titles[count] = Normalize(title);
            artists[count] = Normalize(artist);
            albums[count] = Normalize(album);
            trackGenreIds[count] = genreId;
            releaseYears[count] = year;
            durationSecs[count] = duration;
            prices[count] = price;
            isFavorites[count] = favorite;
            count++;
            nextId++;
        }

        static void AddTrack(int[] ids, string[] titles, string[] artists, string[] albums, int[] trackGenreIds, int[] releaseYears, int[] durationSecs, double[] prices, bool[] isFavorites, ref int count, ref int nextId, int capacity, int[] genreIds, string[] genreNames, bool[] genreActive, int genreCount)
        {
            if (count == capacity)
            {
                Console.WriteLine("Сховище заповнене. Видаліть старі записи перед додаванням нових.");
                return;
            }

            if (!HasActiveGenres(genreActive, genreCount))
            {
                Console.WriteLine("Немає жодного активного жанру. Спочатку додайте або увімкніть жанр у довіднику (пункт 7).");
                return;
            }

            Console.WriteLine("=== Додавання нового музичного треку ===");
            string title = ReadNormalizedText("Назва треку: ", 2, 60, false);
            string artist = ReadNormalizedText("Виконавець / гурт: ", 2, 45, true);
            string album = ReadNormalizedText("Альбом: ", 2, 45, false);
            int genreId = ReadActiveGenreCode(genreIds, genreNames, genreActive, genreCount);
            int year = ReadInt("Рік випуску (1900-2026): ", 1900, 2026);
            int duration = ReadInt("Тривалість у секундах (10-3600): ", 10, 3600);
            double price = ReadDouble("Вартість треку в грн (0-10000): ", 0, 10000);
            bool favorite = ReadBool("Додати до улюблених? (так/ні): ");

            AppendTrackRecord(ids, titles, artists, albums, trackGenreIds, releaseYears, durationSecs, prices, isFavorites, ref count, ref nextId, title, artist, album, genreId, year, duration, price, favorite);
            Console.WriteLine($"\nТрек №{ids[count - 1]} «{title}» успішно додано до колекції.");
        }

        static int EnsureGenreExists(int[] genreIds, string[] genreNames, bool[] genreActive, ref int genreCount, ref int nextGenreId, int genreCapacity, string name)
        {
            string cleanName = Normalize(name);
            for (int i = 0; i < genreCount; i++)
            {
                if (genreNames[i].ToLower() == cleanName.ToLower()) return genreIds[i];
            }
            AppendGenre(genreIds, genreNames, genreActive, ref genreCount, ref nextGenreId, genreCapacity, cleanName, out int assignedId);
            return assignedId;
        }

        static void SeedSampleTracks(int[] ids, string[] titles, string[] artists, string[] albums, int[] trackGenreIds, int[] releaseYears, int[] durationSecs, double[] prices, bool[] isFavorites, ref int count, ref int nextId, int capacity, int[] genreIds, string[] genreNames, bool[] genreActive, ref int genreCount, ref int nextGenreId, int genreCapacity)
        {
            int samplesCount = 6;
            if (count + samplesCount > capacity)
            {
                Console.WriteLine("Недостатньо вільного місця у сховищі для додавання тестового набору.");
                return;
            }

            int rockId = EnsureGenreExists(genreIds, genreNames, genreActive, ref genreCount, ref nextGenreId, genreCapacity, "Рок");
            int folkElectroId = EnsureGenreExists(genreIds, genreNames, genreActive, ref genreCount, ref nextGenreId, genreCapacity, "Фолк-електро");
            int hipHopId = EnsureGenreExists(genreIds, genreNames, genreActive, ref genreCount, ref nextGenreId, genreCapacity, "Хіп-хоп");
            int indieId = EnsureGenreExists(genreIds, genreNames, genreActive, ref genreCount, ref nextGenreId, genreCapacity, "Інді");

            AppendTrackRecord(ids, titles, artists, albums, trackGenreIds, releaseYears, durationSecs, prices, isFavorites, ref count, ref nextId, "Обійми", "Океан Ельзи", "Земля", rockId, 2013, 224, 45.00, true);
            AppendTrackRecord(ids, titles, artists, albums, trackGenreIds, releaseYears, durationSecs, prices, isFavorites, ref count, ref nextId, "Шум", "Go_A", "Шум", folkElectroId, 2021, 173, 38.50, true);
            AppendTrackRecord(ids, titles, artists, albums, trackGenreIds, releaseYears, durationSecs, prices, isFavorites, ref count, ref nextId, "Стефанія", "Kalush Orchestra", "Йо-Йо", hipHopId, 2022, 179, 42.00, false);
            AppendTrackRecord(ids, titles, artists, albums, trackGenreIds, releaseYears, durationSecs, prices, isFavorites, ref count, ref nextId, "Тримай", "Христина Соловій", "Жива вода", indieId, 2015, 208, 35.00, true);
            AppendTrackRecord(ids, titles, artists, albums, trackGenreIds, releaseYears, durationSecs, prices, isFavorites, ref count, ref nextId, "Кобза", "Тартак", "Система нервів", rockId, 2003, 246, 30.00, false);
            AppendTrackRecord(ids, titles, artists, albums, trackGenreIds, releaseYears, durationSecs, prices, isFavorites, ref count, ref nextId, "Пливе човен", "Один в каное", "Один в каное", indieId, 2016, 195, 40.00, true);

            Console.WriteLine($"Довідник жанрів заповнено, додано {samplesCount} тестових треків. Усього записів: {count}.");
        }

        static string FormatDuration(int totalSeconds)
        {
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;
            return $"{minutes}:{seconds:D2}";
        }

        static void PrintAllTracks(int[] ids, string[] titles, string[] artists, string[] albums, int[] trackGenreIds, int[] releaseYears, int[] durationSecs, double[] prices, bool[] isFavorites, int count, int[] genreIds, string[] genreNames, int genreCount)
        {
            if (count == 0)
            {
                Console.WriteLine("У музичній колекції поки немає жодного запису.");
                return;
            }

            Console.WriteLine("=== Список музичних треків ===");
            PrintTableHeader();

            for (int i = 0; i < count; i++)
            {
                string genreName = GetGenreName(genreIds, genreNames, genreCount, trackGenreIds[i]);
                PrintTrackRow(ids[i], titles[i], artists[i], albums[i], genreName, releaseYears[i], durationSecs[i], prices[i], isFavorites[i]);
            }

            Console.WriteLine(new string('-', 128));
            CalculateCollectionSummary(ids, durationSecs, prices, isFavorites, count, out double totalPrice, out double avgPrice, out _, out _, out _, out _, out int totalSeconds, out int favoritesCount);

            Console.WriteLine($"Записів у колекції: {count} із {ids.Length} (улюблених: {favoritesCount})");
            Console.WriteLine($"Загальна тривалість колекції: {FormatDuration(totalSeconds)} ({totalSeconds} сек)");
            Console.WriteLine($"Загальна вартість колекції: {totalPrice:F2} грн (середня ціна треку: {avgPrice:F2} грн)");
        }

        static void TryModifyIntByValue(int number)
        {
            number += 100;
        }

        static void ModifyArrayElement(double[] array)
        {
            if (array.Length > 0) array[0] += 100;
        }

        static void RunPassingDemo()
        {
            Console.WriteLine("=== Дослід: значимий і посилальний типи ===");
            int singlePrice = 50;
            double[] demoPrices = { 50.0, 75.0 };

            Console.WriteLine($"До виклику: singlePrice = {singlePrice}, demoPrices[0] = {demoPrices[0]:F2}");
            TryModifyIntByValue(singlePrice);
            ModifyArrayElement(demoPrices);
            Console.WriteLine($"Після виклику: singlePrice = {singlePrice}, demoPrices[0] = {demoPrices[0]:F2}");
        }

        static void ShowAbout()
        {
            Console.WriteLine("=== Довідка про застосунок ===");
            Console.WriteLine("Тема проєкту: №7 — Музична колекція");
            Console.WriteLine("Головна сутність: Музичний трек (місткість: 100 записів)");
            Console.WriteLine("Друга сутність: Довідник музичних жанрів (місткість: 20 позицій)");
            Console.WriteLine("Підсумкова величина: загальна вартість та тривалість колекції\n");
            Console.WriteLine("Поля запису (9 полів):");
            Console.WriteLine(" 1. Номер запису (int) — призначається автоматично");
            Console.WriteLine(" 2. Назва треку (string)");
            Console.WriteLine(" 3. Виконавець / гурт (string)");
            Console.WriteLine(" 4. Альбом (string)");
            Console.WriteLine(" 5. Код жанру з довідника (int)");
            Console.WriteLine(" 6. Рік випуску (int)");
            Console.WriteLine(" 7. Тривалість у секундах (int)");
            Console.WriteLine(" 8. Вартість треку в грн (double)");
            Console.WriteLine(" 9. Улюблений трек (bool)");
        }

        static double CalculateTrackCost(double durationMinutes)
        {
            return 12.5 * Math.Sqrt(durationMinutes) + 3.2 * durationMinutes;
        }

        static void HandleTabulation()
        {
            Console.WriteLine("=== Таблиця вартості треку залежно від тривалості ===");
            double from = ReadDouble("Введіть початкову тривалість (хв, 0.5-30): ", 0.5, 30.0);
            double to = ReadDouble("Введіть кінцеву тривалість (хв, 0.5-60): ", from, 60.0);
            double step = ReadDouble("Введіть крок табулювання (хв, 0.1-10): ", 0.1, 10.0);
            Console.WriteLine();
            PrintCostTabulation(from, to, step);
        }

        static void PrintCostTabulation(double from, double to, double step)
        {
            Console.WriteLine($"{"Тривалість (хв)",-18} | {"Вартість (грн)",15}");
            Console.WriteLine(new string('-', 36));
            for (double x = from; x <= to + 1e-9; x += step)
            {
                Console.WriteLine($"{x,-18:F2} | {CalculateTrackCost(x),15:F2}");
            }
        }

        static int CalculateListens(int genreIndex, int dayIndex)
        {
            return (genreIndex * 7 + dayIndex * 4) % 25 + 5;
        }

        static void HandleListeningStats()
        {
            Console.WriteLine("=== Статистика прослуховувань (жанри / дні) ===");
            int rows = ReadInt("Введіть кількість жанрів (рядків, 1-15): ", 1, 15);
            int cols = ReadInt("Введіть кількість днів (стовпців, 1-10): ", 1, 10);
            Console.WriteLine();
            PrintListeningStatsTable(rows, cols);
        }

        static void PrintListeningStatsTable(int rows, int cols)
        {
            int[] colTotals = new int[cols];
            int grandTotal = 0;

            Console.Write($"{"Жанр \\ День",-14}");
            for (int col = 1; col <= cols; col++) Console.Write($"{"День " + col,9}");
            Console.WriteLine($"{"Разом",10}");
            Console.WriteLine(new string('-', 14 + cols * 9 + 10));

            for (int row = 1; row <= rows; row++)
            {
                int rowTotal = 0;
                Console.Write($"{"Жанр №" + row,-14}");
                for (int col = 1; col <= cols; col++)
                {
                    int listens = CalculateListens(row, col);
                    rowTotal += listens;
                    colTotals[col - 1] += listens;
                    Console.Write($"{listens,9}");
                }
                grandTotal += rowTotal;
                Console.WriteLine($"{rowTotal,10}");
            }

            Console.WriteLine(new string('-', 14 + cols * 9 + 10));
            Console.Write($"{"Разом",-14}");
            for (int col = 0; col < cols; col++) Console.Write($"{colTotals[col],9}");
            Console.WriteLine($"{grandTotal,10}");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}
