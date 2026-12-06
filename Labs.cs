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
                string choice = Console.ReadLine();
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
                        Console.WriteLine("Зведена таблиця у двовимірному масиві буде додана на наступному кроці.");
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
                Console.Write($"{prompt} [{currentValue:F2
