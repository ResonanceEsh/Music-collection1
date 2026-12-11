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

        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }

        static string TrackToLine(int i)
        {
            return ids[i] + ";"
                + titles[i] + ";"
                + artists[i] + ";"
                + albums[i] + ";"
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
    }
}
