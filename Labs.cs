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

            const int Capacity = 100;
            int[] ids = new int[Capacity];
            string[] titles = new string[Capacity];
            string[] artists = new string[Capacity];
            string[] albums = new string[Capacity];
            string[] genres = new string[Capacity];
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
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        PrintAllTracks(ids, titles, artists, albums, genres, releaseYears, durationSecs, prices, isFavorites, count);
                        Pause();
                        break;
                    case "2":
                        AddTrack(ids, titles, artists, albums, genres, releaseYears, durationSecs, prices, isFavorites, ref count, ref nextId, Capacity);
                        Pause();
                        break;
                    case "3":
                        HandleSearchMenu(ids, titles, artists, albums, genres, releaseYears, durationSecs, prices, isFavorites, count);
                        Pause();
                        break;
                    case "4":
                        EditTrack(ids, titles, artists, albums, genres, releaseYears, durationSecs, prices, isFavorites, count);
                        Pause();
                        break;
                    case "5":
                        DeleteTrack(ids, titles, artists, albums, genres, releaseYears, durationSecs, prices, isFavorites, ref count);
                        Pause();
                        break;
                    case "6":
                        ShowCollectionSummary(ids, durationSecs, prices, isFavorites, count);
                        Pause();
                        break;
                    case "7":
                        SeedSampleTracks(ids, titles, artists, albums, genres, releaseYears, durationSecs, prices, isFavorites, ref count, ref nextId, Capacity);
                        Pause();
                        break;
                    case "8":
                        ShowAbout();
                        Pause();
                        break;
                    case "9":
                        HandleTabulation();
                        Pause();
                        break;
                    case "10":
                        HandleListeningStats();
                        Pause();
                        break;
                    case "11":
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
            Console.WriteLine("6  - підсумки музичної колекції");
            Console.WriteLine("7  - заповнити тестовими треками (6 записів)");
            Console.WriteLine("8  - довідка про програму та сутність");
            Console.WriteLine("9  - розрахунок вартості треків (табулювання)");
            Console.WriteLine("10 - статистика прослуховувань за жанрами та днями");
            Console.WriteLine("11 - дослід: передавання за значенням і за посиланням");
            Console.WriteLine("0  - вихід");
            Console.Write("Ваш вибір: ");
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }
                Console.WriteLine("Помилка: рядок не може бути порожнім.");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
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
                string input = Console.ReadLine();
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
                string input = Console.ReadLine();
                if (input != null)
                {
                    string normalized = input.Trim().ToLower();
                    if (normalized == "так" || normalized == "т" || normalized == "+")
                    {
                        return true;
                    }
                    if (normalized == "ні" || normalized == "н" || normalized == "-")
                    {
                        return false;
                    }
                }
                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }

        static string ReadOptionalText(string prompt, string currentValue)
        {
            Console.Write($"{prompt} [{currentValue}]: ");
            string input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                return currentValue;
            }
            return input.Trim();
        }

        static int ReadOptionalInt(string prompt, int currentValue, int min, int max)
        {
            while (true)
            {
                Console.Write($"{prompt} [{currentValue}]: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    return currentValue;
                }
                if (int.TryParse(input, out int value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Помилка: введіть ціле число від {min} до {max} або натисніть Enter.");
            }
        }

        static double ReadOptionalDouble(string prompt, double currentValue, double min, double max)
        {
            while (true)
            {
                Console.Write($"{prompt} [{currentValue:F2}]: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    return currentValue;
                }
                if (double.TryParse(input, out double value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Помилка: введіть число від {min} до {max} або натисніть Enter.");
            }
        }

        static bool ReadOptionalBool(string prompt, bool currentValue)
        {
            string currentText = currentValue ? "так" : "ні";
            while (true)
            {
                Console.Write($"{prompt} [{currentText}]: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    return currentValue;
                }
                string normalized = input.Trim().ToLower();
                if (normalized == "так" || normalized == "т" || normalized == "+")
                {
                    return true;
                }
                if (normalized == "ні" || normalized == "н" || normalized == "-")
                {
                    return false;
                }
                Console.WriteLine("Помилка: введіть «так», «ні» або натисніть Enter.");
            }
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

        static void EditTrack(
            int[] ids,
            string[] titles,
            string[] artists,
            string[] albums,
            string[] genres,
            int[] releaseYears,
            int[] durationSecs,
            double[] prices,
            bool[] isFavorites,
            int count)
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
            PrintTrackRow(ids[index], titles[index], artists[index], albums[index], genres[index], releaseYears[index], durationSecs[index], prices[index], isFavorites[index]);
            Console.WriteLine("\nВведіть нові значення (порожній Enter залишає поле без змін):");

            titles[index] = ReadOptionalText("Назва треку", titles[index]);
            artists[index] = ReadOptionalText("Виконавець / гурт", artists[index]);
            albums[index] = ReadOptionalText("Альбом", albums[index]);
            genres[index] = ReadOptionalText("Жанр", genres[index]);
            releaseYears[index] = ReadOptionalInt("Рік випуску (1900-2026)", releaseYears[index], 1900, 2026);
            durationSecs[index] = ReadOptionalInt("Тривалість у секундах (10-3600)", durationSecs[index], 10, 3600);
            prices[index] = ReadOptionalDouble("Вартість треку в грн (0-10000)", prices[index], 0, 10000);
            isFavorites[index] = ReadOptionalBool("Улюблений трек (так/ні)", isFavorites[index]);

            Console.WriteLine($"\nЗапис №{ids[index]} успішно оновлено.");
        }

        static void DeleteTrack(
            int[] ids,
            string[] titles,
            string[] artists,
            string[] albums,
            string[] genres,
            int[] releaseYears,
            int[] durationSecs,
            double[] prices,
            bool[] isFavorites,
            ref int count)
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
                genres[i] = genres[i + 1];
                releaseYears[i] = releaseYears[i + 1];
                durationSecs[i] = durationSecs[i + 1];
                prices[i] = prices[i + 1];
                isFavorites[i] = isFavorites[i + 1];
            }

            count--;
            Console.WriteLine($"Трек №{id} успішно видалено. Залишилося записів: {count}.");
        }

        static void CalculateCollectionSummary(
            int[] ids,
            int[] durationSecs,
            double[] prices,
            bool[] isFavorites,
            int count,
            out double totalPrice,
            out double avgPrice,
            out double maxPrice,
            out int maxPriceId,
            out double minPrice,
            out int minPriceId,
            out int totalDurationSeconds,
            out int favoritesCount)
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

                if (isFavorites[i])
                {
                    favoritesCount++;
                }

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

        static void ShowCollectionSummary(
            int[] ids,
            int[] durationSecs,
            double[] prices,
            bool[] isFavorites,
            int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Немає даних для підрахунку підсумків.");
                return;
            }

            CalculateCollectionSummary(
                ids, durationSecs, prices, isFavorites, count,
                out double totalPrice,
                out double avgPrice,
                out double maxPrice,
                out int maxPriceId,
                out double minPrice,
                out int minPriceId,
                out int totalDurationSeconds,
                out int favoritesCount);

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
            Console.WriteLine(
                $"{"№",-4} | {"Назва треку",-22} | {"Виконавець",-18} | {"Альбом",-18} | {"Жанр",-12} | {"Рік",5} | {"Час",6} | {"Ціна (грн)",11} | {"Улюб.",6}");
            Console.WriteLine(new string('-', 126));
        }

        static void PrintTrackRow(
            int id,
            string title,
            string artist,
            string album,
            string genre,
            int year,
            int durationSec,
            double price,
            bool isFavorite)
        {
            string favMark = isFavorite ? "так" : "ні";
            string timeFormatted = FormatDuration(durationSec);
            Console.WriteLine(
                $"{id,-4} | {title,-22} | {artist,-18} | {album,-18} | {genre,-12} | {year,5} | {timeFormatted,6} | {price,11:F2} | {favMark,6}");
        }

        static void HandleSearchMenu(
            int[] ids,
            string[] titles,
            string[] artists,
            string[] albums,
            string[] genres,
            int[] releaseYears,
            int[] durationSecs,
            double[] prices,
            bool[] isFavorites,
            int count)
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
            string mode = Console.ReadLine();
            Console.WriteLine();

            switch (mode)
            {
                case "1":
                    string query = ReadText("Введіть частину назви треку або виконавця: ");
                    SearchByText(ids, titles, artists, albums, genres, releaseYears, durationSecs, prices, isFavorites, count, query);
                    break;
                case "2":
                    double minPrice = ReadDouble("Мінімальна вартість (грн, 0-10000): ", 0, 10000);
                    double maxPrice = ReadDouble("Максимальна вартість (грн, 0-10000): ", 0, 10000);
                    SearchByPriceRange(ids, titles, artists, albums, genres, releaseYears, durationSecs, prices, isFavorites, count, minPrice, maxPrice);
                    break;
                case "3":
                    int minYear = ReadInt("Початковий рік випуску (1900-2026): ", 1900, 2026);
                    int maxYear = ReadInt("Кінцевий рік випуску (1900-2026): ", 1900, 2026);
                    SearchByYearRange(ids, titles, artists, albums, genres, releaseYears, durationSecs, prices, isFavorites, count, minYear, maxYear);
                    break;
                default:
                    Console.WriteLine("Невідомий критерій пошуку.");
                    break;
            }
        }

        static void SearchByText(
            int[] ids,
            string[] titles,
            string[] artists,
            string[] albums,
            string[] genres,
            int[] releaseYears,
            int[] durationSecs,
            double[] prices,
            bool[] isFavorites,
            int count,
            string query)
        {
            int foundCount = 0;

            for (int i = 0; i < count; i++)
            {
                if (titles[i].Contains(query) || artists[i].Contains(query))
                {
                    if (foundCount == 0)
                    {
                        PrintTableHeader();
                    }
                    PrintTrackRow(ids[i], titles[i], artists[i], albums[i], genres[i], releaseYears[i], durationSecs[i], prices[i], isFavorites[i]);
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('-', 126));
                Console.WriteLine($"Знайдено збігів: {foundCount}.");
            }
        }

        static void SearchByPriceRange(
            int[] ids,
            string[] titles,
            string[] artists,
            string[] albums,
            string[] genres,
            int[] releaseYears,
            int[] durationSecs,
            double[] prices,
            bool[] isFavorites,
            int count,
            double from,
            double to)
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
                    if (foundCount == 0)
                    {
                        PrintTableHeader();
                    }
                    PrintTrackRow(ids[i], titles[i], artists[i], albums[i], genres[i], releaseYears[i], durationSecs[i], prices[i], isFavorites[i]);
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine($"У діапазоні від {from:F2} до {to:F2} грн треків не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('-', 126));
                Console.WriteLine($"Знайдено записів: {foundCount}.");
            }
        }

        static void SearchByYearRange(
            int[] ids,
            string[] titles,
            string[] artists,
            string[] albums,
            string[] genres,
            int[] releaseYears,
            int[] durationSecs,
            double[] prices,
            bool[] isFavorites,
            int count,
            int from,
            int to)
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
                    if (foundCount == 0)
                    {
                        PrintTableHeader();
                    }
                    PrintTrackRow(ids[i], titles[i], artists[i], albums[i], genres[i], releaseYears[i], durationSecs[i], prices[i], isFavorites[i]);
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine($"За період {from}–{to} рр. треків не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('-', 126));
                Console.WriteLine($"Знайдено записів: {foundCount}.");
            }
        }

        static void AppendTrackRecord(
            int[] ids,
            string[] titles,
            string[] artists,
            string[] albums,
            string[] genres,
            int[] releaseYears,
            int[] durationSecs,
            double[] prices,
            bool[] isFavorites,
            ref int count,
            ref int nextId,
            string title,
            string artist,
            string album,
            string genre,
            int year,
            int duration,
            double price,
            bool favorite)
        {
            ids[count] = nextId;
            titles[count] = title;
            artists[count] = artist;
            albums[count] = album;
            genres[count] = genre;
            releaseYears[count] = year;
            durationSecs[count] = duration;
            prices[count] = price;
            isFavorites[count] = favorite;

            count++;
            nextId++;
        }

        static void AddTrack(
            int[] ids,
            string[] titles,
            string[] artists,
            string[] albums,
            string[] genres,
            int[] releaseYears,
            int[] durationSecs,
            double[] prices,
            bool[] isFavorites,
            ref int count,
            ref int nextId,
            int capacity)
        {
            if (count == capacity)
            {
                Console.WriteLine("Сховище заповнене. Видаліть старі записи перед додаванням нових.");
                return;
            }

            Console.WriteLine("=== Додавання нового музичного треку ===");
            string title = ReadText("Назва треку: ");
            string artist = ReadText("Виконавець / гурт: ");
            string album = ReadText("Альбом: ");
            string genre = ReadText("Жанр: ");
            int year = ReadInt("Рік випуску (1900-2026): ", 1900, 2026);
            int duration = ReadInt("Тривалість у секундах (10-3600): ", 10, 3600);
            double price = ReadDouble("Вартість треку в грн (0-10000): ", 0, 10000);
            bool favorite = ReadBool("Додати до улюблених? (так/ні): ");

            AppendTrackRecord(
                ids, titles, artists, albums, genres, releaseYears, durationSecs, prices, isFavorites,
                ref count, ref nextId, title, artist, album, genre, year, duration, price, favorite);

            Console.WriteLine($"\nТрек №{ids[count - 1]} «{title}» успішно додано до колекції.");
        }

        static void SeedSampleTracks(
            int[] ids,
            string[] titles,
            string[] artists,
            string[] albums,
            string[] genres,
            int[] releaseYears,
            int[] durationSecs,
            double[] prices,
            bool[] isFavorites,
            ref int count,
            ref int nextId,
            int capacity)
        {
            int samplesCount = 6;
            if (count + samplesCount > capacity)
            {
                Console.WriteLine("Недостатньо вільного місця у сховищі для додавання тестового набору.");
                return;
            }

            AppendTrackRecord(ids, titles, artists, albums, genres, releaseYears, durationSecs, prices, isFavorites,
                ref count, ref nextId, "Обійми", "Океан Ельзи", "Земля", "Рок", 2013, 224, 45.00, true);
            AppendTrackRecord(ids, titles, artists, albums, genres, releaseYears, durationSecs, prices, isFavorites,
                ref count, ref nextId, "Шум", "Go_A", "Шум", "Фолк-електро", 2021, 173, 38.50, true);
            AppendTrackRecord(ids, titles, artists, albums, genres, releaseYears, durationSecs, prices, isFavorites,
                ref count, ref nextId, "Стефанія", "Kalush Orchestra", "Йо-Йо", "Хіп-хоп", 2022, 179, 42.00, false);
            AppendTrackRecord(ids, titles, artists, albums, genres, releaseYears, durationSecs, prices, isFavorites,
                ref count, ref nextId, "Тримай", "Христина Соловій", "Жива вода", "Інді-поп", 2015, 208, 35.00, true);
            AppendTrackRecord(ids, titles, artists, albums, genres, releaseYears, durationSecs, prices, isFavorites,
                ref count, ref nextId, "Кобза", "Тартак", "Система нервів", "Реп-рок", 2003, 246, 30.00, false);
            AppendTrackRecord(ids, titles, artists, albums, genres, releaseYears, durationSecs, prices, isFavorites,
                ref count, ref nextId, "Пливе човен", "Один в каное", "Один в каное", "Інді-фолк", 2016, 195, 40.00, true);

            Console.WriteLine($"Успішно додано {samplesCount} тестових треків. Усього записів: {count}.");
        }

        static double CalculateTotalCollectionPrice(double[] prices, int count)
        {
            double total = 0;
            for (int i = 0; i < count; i++)
            {
                total += prices[i];
            }
            return total;
        }

        static double CalculateAverageTrackPrice(double[] prices, int count)
        {
            if (count == 0)
            {
                return 0;
            }
            return CalculateTotalCollectionPrice(prices, count) / count;
        }

        static int CalculateTotalDurationSeconds(int[] durationSecs, int count)
        {
            int total = 0;
            for (int i = 0; i < count; i++)
            {
                total += durationSecs[i];
            }
            return total;
        }

        static int CountFavoriteTracks(bool[] isFavorites, int count)
        {
            int favorites = 0;
            for (int i = 0; i < count; i++)
            {
                if (isFavorites[i])
                {
                    favorites++;
                }
            }
            return favorites;
        }

        static string FormatDuration(int totalSeconds)
        {
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;
            return $"{minutes}:{seconds:D2}";
        }

        static void PrintAllTracks(
            int[] ids,
            string[] titles,
            string[] artists,
            string[] albums,
            string[] genres,
            int[] releaseYears,
            int[] durationSecs,
            double[] prices,
            bool[] isFavorites,
            int count)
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
                PrintTrackRow(ids[i], titles[i], artists[i], albums[i], genres[i], releaseYears[i], durationSecs[i], prices[i], isFavorites[i]);
            }

            Console.WriteLine(new string('-', 126));

            double totalPrice = CalculateTotalCollectionPrice(prices, count);
            double avgPrice = CalculateAverageTrackPrice(prices, count);
            int totalSeconds = CalculateTotalDurationSeconds(durationSecs, count);
            int favoritesCount = CountFavoriteTracks(isFavorites, count);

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
            if (array.Length > 0)
            {
                array[0] += 100;
            }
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
            Console.WriteLine("Головна сутність: Музичний трек");
            Console.WriteLine("Місткість сховища: 100 записів");
            Console.WriteLine("Підсумкова величина: загальна вартість та тривалість колекції\n");
            Console.WriteLine("Поля запису (9 полів):");
            Console.WriteLine(" 1. Номер запису (int) — призначається автоматично");
            Console.WriteLine(" 2. Назва треку (string)");
            Console.WriteLine(" 3. Виконавець / гурт (string)");
            Console.WriteLine(" 4. Альбом (string)");
            Console.WriteLine(" 5. Жанр (string)");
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
                double y = CalculateTrackCost(x);
                Console.WriteLine($"{x,-18:F2} | {y,15:F2}");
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
            for (int col = 1; col <= cols; col++)
            {
                Console.Write($"{"День " + col,9}");
            }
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
            for (int col = 0; col < cols; col++)
            {
                Console.Write($"{colTotals[col],9}");
            }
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
