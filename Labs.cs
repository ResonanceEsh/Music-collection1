static string GenreToLine(int i)
        {
            return refGenreIds[i] + ";"
                + refGenreNames[i] + ";"
                + refGenreDescriptions[i] + ";"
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
                + logins[i] + ";"
                + passwordHashes[i] + ";"
                + fullNames[i] + ";"
                + roles[i] + ";"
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

        static void SaveAllData()
        {
            SaveGenres();
            SaveUsers();
            SaveTracks();
        }

        static void LoadAllData()
        {
            LoadGenres();
            LoadUsers();
            LoadTracks();
        }
