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
                        Console.WriteLine("Зміна запису буде додана на наступному кроці.");
                        Pause();
                        break;
                    case "5":
                        Console.WriteLine("Видалення запису буде додане на наступному кроці.");
                        Pause();
                        break;
                    case "6":
                        Console.WriteLine("Однопрохідні підсумки будуть додані на наступному кроці.");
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

            if (foundCount ==)
