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

            const int capacity = 100;
            double[] trackPrices = new double[capacity];
            int count = 0;

            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": HandleTabulation(); Pause(); break;
                    case "3": HandleListeningStats(); Pause(); break;
                    case "4":
                        double newPrice = ReadDouble("Введіть вартість треку (грн, 0-10000): ", 0, 10000);
                        AddTrackPrice(trackPrices, ref count, newPrice, capacity);
                        Console.WriteLine($"Поточна кількість записів у сховищі: {count}");
                        Pause();
                        break;
                    case "5":
                        PrintTrackPricesTable(trackPrices, count);
                        Pause();
                        break;
                    case "6":
                        ShowCollectionStatistics(trackPrices, count);
                        Pause();
                        break;
                    case "7":
                        int removeNumber = ReadInt("Введіть номер запису для видалення: ", 1, 1000);
                        RemoveAt(trackPrices, ref count, removeNumber - 1);
                        Pause();
                        break;
                    case "8":
                        RunPassingDemo();
                        Pause();
                        break;
                    case "0": running = false; Console.WriteLine("Роботу завершено. До побачення!"); break;
                    default: Console.WriteLine("Немає такого пункту. Спробуйте ще раз."); Pause(); break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Музична колекція ===");
            Console.WriteLine("1 - довідка про програму та сутність");
            Console.WriteLine("2 - розрахунок вартості треків (табулювання)");
            Console.WriteLine("3 - статистика прослуховувань за жанрами та днями (таблиця)");
            Console.WriteLine("4 - додати вартість треку до сховища");
            Console.WriteLine("5 - показати всі вартості треків");
            Console.WriteLine("6 - показати статистику вартості колекції");
            Console.WriteLine("7 - видалити запис за номером");
            Console.WriteLine("8 - дослід: передавання за значенням і за посиланням");
            Console.WriteLine("0 - вихід");
            Console.Write("Ваш вибір: ");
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

        static void AddTrackPrice(double[] prices, ref int count, double newPrice, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Сховище заповнене. Додати новий запис неможливо.");
                return;
            }
            prices[count] = newPrice;
            count++;
            Console.WriteLine("Вартість треку успішно додано.");
        }

        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Помилка: запису з таким номером не існує.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }
            count--;
            Console.WriteLine($"Запис №{index + 1} видалено. Залишилося записів: {count}.");
        }

        static void PrintTrackPricesTable(double[] prices, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Список вартостей треків порожній.");
                return;
            }

            Console.WriteLine("=== Вартості треків у колекції ===");
            Console.WriteLine($"{"№",-6} | {"Вартість (грн)",16}");
            Console.WriteLine(new string('-', 25));

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,-6} | {prices[i],16:F2}");
            }
        }

        static void FindMaxPrice(double[] prices, int count, out double maxPrice, out int maxNumber)
        {
            if (count == 0)
            {
                maxPrice = 0;
                maxNumber = 0;
                return;
            }

            maxPrice = prices[0];
            maxNumber = 1;

            for (int i = 1; i < count; i++)
            {
                if (prices[i] > maxPrice)
                {
                    maxPrice = prices[i];
                    maxNumber = i + 1;
                }
            }
        }

        static void CalculatePriceStats(double[] prices, int count, out double sum, out double average)
        {
            sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += prices[i];
            }
            average = count > 0 ? sum / count : 0;
        }

        static void ShowCollectionStatistics(double[] prices, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Немає даних для статистики: колекція порожня.");
                return;
            }

            CalculatePriceStats(prices, count, out double totalSum, out double avgPrice);
            FindMaxPrice(prices, count, out double maxPrice, out int maxNumber);

            Console.WriteLine("=== Статистика вартості колекції ===");
            Console.WriteLine($"Кількість записів: {count}");
            Console.WriteLine($"Загальна вартість: {totalSum:F2} грн");
            Console.WriteLine($"Середня вартість: {avgPrice:F2} грн");
            Console.WriteLine($"Найдорожчий трек: №{maxNumber} ({maxPrice:F2} грн)");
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
            Console.WriteLine("Підсумкова величина: загальна тривалість та вартість колекції\n");
            Console.WriteLine("Поля запису (8 полів):");
            Console.WriteLine(" 1. Номер запису (int) — призначається автоматично");
            Console.WriteLine(" 2. Назва треку (string)");
            Console.WriteLine(" 3. Виконавець / гурт (string)");
            Console.WriteLine(" 4. Альбом (string)");
            Console.WriteLine(" 5. Жанр (string)");
            Console.WriteLine(" 6. Рік випуску (int)");
            Console.WriteLine(" 7. Тривалість у секундах (int)");
            Console.WriteLine(" 8. Вартість треку в грн (double)");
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
