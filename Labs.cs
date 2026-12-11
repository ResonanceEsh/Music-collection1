static bool hasUnsavedChanges = false;

        static string SanitizeField(string value)
        {
            return value.Replace(";", ",").Trim();
        }

        static void MarkDirty()
        {
            hasUnsavedChanges = true;
        }

        static void SaveAllDataWithReset()
        {
            SaveGenres();
            SaveUsers();
            SaveTracks();
            hasUnsavedChanges = false;
            Console.WriteLine("Усі дані успішно збережено у файли.");
        }

        static void ConfirmExitSave()
        {
            if (!hasUnsavedChanges) return;

            Console.Write("Є незбережені зміни. Зберегти дані перед виходом? (так/ні): ");
            string answer = (Console.ReadLine() ?? "").Trim().ToLower();
            if (answer == "так" || answer == "т" || answer == "+")
            {
                SaveAllDataWithReset();
            }
            else
            {
                Console.WriteLine("Зміни не збережено.");
            }
        }
