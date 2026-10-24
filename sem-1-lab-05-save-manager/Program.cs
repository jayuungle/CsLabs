using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Linq;
using Newtonsoft.Json;

namespace SaveManager
{
    public class Position
    {
        [JsonProperty("x")]
        public int X { get; set; }

        [JsonProperty("y")]
        public int Y { get; set; }
    }

    public class SaveData
    {
        [JsonProperty("character")]
        public string Character { get; set; } = "";

        [JsonProperty("map")]
        public string Map { get; set; } = "";

        [JsonProperty("position")]
        public Position Position { get; set; } = new Position();

        [JsonProperty("health")]
        public int Health { get; set; }

        [JsonProperty("inventory")]
        public List<string> Inventory { get; set; } = new List<string>();
    }

    public class SaveEntry
    {
        [JsonProperty("name")]
        public string Name { get; set; } = "";

        [JsonProperty("file")]
        public string File { get; set; } = "";

        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; } = "";
    }

    internal class Program
    {
        private const string IndexPath = "index.json";
        private const string SavesDirectory = "saves";
        private const string BackupsDirectory = "backups";
        private const string LogPath = "operations.log";
        private const string DateFormat = "yyyy-MM-ddTHH:mm:ss";

        public static List<SaveEntry> LoadIndex(string indexPath)
        {
            try
            {
                if (!File.Exists(indexPath))
                {
                    Console.WriteLine("Файл индекса не найден.");
                    return null;
                }

                string json = File.ReadAllText(indexPath);
                return JsonConvert.DeserializeObject<List<SaveEntry>>(json)!;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Не удалось загрузить индекс: " + ex.Message);
                return null;
            }
        }

        public static SaveData LoadSave(string savesDirectory, SaveEntry entry)
        {
            try
            {
                string path = Path.Combine(savesDirectory, entry.File);
                if (!File.Exists(path))
                {
                    Console.WriteLine("Файл сохранения не найден: " + path);
                    return null;
                }

                string json = File.ReadAllText(path);
                return JsonConvert.DeserializeObject<SaveData>(json)!;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Не удалось загрузить сохранение: " + ex.Message);
                return null;
            }
        }

        public static SaveEntry FindByName(List<SaveEntry> entries, string name)
        {
            if (entries == null || string.IsNullOrWhiteSpace(name))
            {
                return null;
            }

            foreach (SaveEntry entry in entries)
            {
                if (entry.Name != null && entry.Name.Trim().Equals(name.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return entry;
                }
            }

            return null;
        }

        public static void SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
        {
            try
            {
                Directory.CreateDirectory(savesDirectory);
                string path = Path.Combine(savesDirectory, entry.File);
                string json = JsonConvert.SerializeObject(save, Formatting.Indented);
                File.WriteAllText(path, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Не удалось сохранить данные игры: " + ex.Message);
            }
        }

        public static void SaveIndex(string indexPath, List<SaveEntry> entries)
        {
            try
            {
                string directory = Path.GetDirectoryName(indexPath);
                if (!string.IsNullOrEmpty(directory))
                    Directory.CreateDirectory(directory);

                string json = JsonConvert.SerializeObject(entries, Formatting.Indented);
                File.WriteAllText(indexPath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Не удалось сохранить индекс: " + ex.Message);
            }
        }

        public static void CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
        {
            try
            {
                Directory.CreateDirectory(backupsDirectory);
                string source = Path.Combine(savesDirectory, entry.File);
                string destination = Path.Combine(backupsDirectory, entry.File);
                if (!File.Exists(source))
                {
                    Console.WriteLine("Исходный файл сохранения не найден.");
                    return;
                }

                File.Copy(source, destination, true);
                Console.WriteLine("Резервная копия создана.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Не удалось создать резервную копию: " + ex.Message);
            }
        }

        public static void RestoreBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
        {
            try
            {
                Directory.CreateDirectory(savesDirectory);
                string source = Path.Combine(backupsDirectory, entry.File);
                string destination = Path.Combine(savesDirectory, entry.File);
                if (!File.Exists(source))
                {
                    Console.WriteLine("Резервная копия не найдена.");
                    return;
                }

                File.Copy(source, destination, true);
                Console.WriteLine("Сохранение восстановлено.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Не удалось восстановить сохранение: " + ex.Message);
            }
        }

        public static void DeleteSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
        {
            try
            {
                string path = Path.Combine(savesDirectory, entry.File);
                if (File.Exists(path))
                    File.Delete(path);

                entries.Remove(entry);
                SaveIndex(indexPath, entries);
                LogOperation(entry.Name, "Удаление сохранения");
                Console.WriteLine("Сохранение удалено.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Не удалось удалить сохранение: " + ex.Message);
            }
        }

        public static void PrintSave(SaveEntry entry, SaveData save)
        {
            if (entry == null || save == null)
            {
                Console.WriteLine("Нет данных для отображения.");
                return;
            }

            if (save.Position == null)
                save.Position = new Position();
            if (save.Inventory == null)
                save.Inventory = new List<string>();

            Console.WriteLine("Название сохранения: " + entry.Name);
            Console.WriteLine("Персонаж: " + save.Character);
            Console.WriteLine("Карта: " + save.Map);
            Console.WriteLine("Позиция: (" + save.Position.X + ", " + save.Position.Y + ")");
            Console.WriteLine("Здоровье: " + save.Health);
            Console.WriteLine("Инвентарь: " + (save.Inventory.Count == 0 ? "пуст" : string.Join(", ", save.Inventory)));
            Console.WriteLine("Обновлено: " + entry.UpdatedAt);
        }

        public static void LogOperation(string saveName, string action)
        {
            try
            {
                string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
                    + " | Сохранение: " + saveName + " | Действие: " + action + Environment.NewLine;
                File.AppendAllText(LogPath, line);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Не удалось записать журнал: " + ex.Message);
            }
        }

        private static SaveEntry SelectSave(List<SaveEntry> entries)
        {
            Console.Write("Введите название сохранения: ");
            string name = Console.ReadLine() ?? "";
            SaveEntry foundEntry = FindByName(entries, name);
            if (foundEntry == null)
                Console.WriteLine("Сохранение не найдено.");
            return foundEntry;
        }

        private static int ReadInt(string prompt, int currentValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                if (string.IsNullOrWhiteSpace(input))
                    return currentValue;
                if (int.TryParse(input, out int value))
                    return value;
                Console.WriteLine("Введите целое число или нажмите Enter, чтобы оставить прежнее значение.");
            }
        }

        private static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("Менеджер сохранений");
            Console.WriteLine("1 — Показать список сохранений");
            Console.WriteLine("2 — Посмотреть данные сохранения");
            Console.WriteLine("3 — Изменить данные персонажа");
            Console.WriteLine("4 — Создать резервную копию");
            Console.WriteLine("5 — Восстановить резервную копию");
            Console.WriteLine("6 — Удалить сохранение");
            Console.WriteLine("0 — Выход");
            Console.Write("Выберите действие: ");
        }

        private static void Main()
        {
            Directory.CreateDirectory(SavesDirectory);
                        Directory.CreateDirectory(BackupsDirectory);

            List<SaveEntry> entries = LoadIndex(IndexPath);
            if (entries == null)
            {
                entries = new List<SaveEntry>();
                SaveIndex(IndexPath, entries);
            }

            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        if (entries.Count == 0)
                        {
                            Console.WriteLine("Сохранений нет.");
                            break;
                        }
                        foreach (SaveEntry item in entries)
                        {
                            Console.WriteLine(item.Name + " | " + item.File + " | " + item.UpdatedAt);
                        }
                        break;

                    case "2":
                        {
                            SaveEntry entry = SelectSave(entries);
                            if (entry != null)
                            {
                                PrintSave(entry, LoadSave(SavesDirectory, entry));
                            }
                            break;
                        }

                    case "3":
                        {
                            SaveEntry entry = SelectSave(entries);
                            if (entry == null)
                                break;

                            SaveData save = LoadSave(SavesDirectory, entry);
                            if (save == null)
                                break;

                            if (save.Position == null)
                                save.Position = new Position();
                            if (save.Inventory == null)
                                save.Inventory = new List<string>();

                            Console.Write("Карта (Enter — оставить " + save.Map + "): ");
                            string map = Console.ReadLine() ?? "";
                            if (!string.IsNullOrWhiteSpace(map))
                                save.Map = map;

                            save.Position.X = ReadInt("Координата X (Enter — оставить " + save.Position.X + "): ", save.Position.X);
                            save.Position.Y = ReadInt("Координата Y (Enter — оставить " + save.Position.Y + "): ", save.Position.Y);
                            save.Health = ReadInt("Здоровье (Enter — оставить " + save.Health + "): ", save.Health);

                            Console.Write("Инвентарь через запятую (Enter — оставить прежний): ");
                            string inventoryInput = Console.ReadLine() ?? "";
                            if (!string.IsNullOrWhiteSpace(inventoryInput))
                            {
                                save.Inventory = inventoryInput.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                    .Select(i => i.Trim())
                                    .Where(i => i.Length > 0)
                                    .ToList();
                            }

                            SaveGame(SavesDirectory, entry, save);
                            entry.UpdatedAt = DateTime.Now.ToString(DateFormat, CultureInfo.InvariantCulture);
                            SaveIndex(IndexPath, entries);
                            LogOperation(entry.Name, "Изменение данных персонажа");
                            Console.WriteLine("Данные сохранены.");
                            break;
                        }

                    case "4":
                        {
                            SaveEntry entry = SelectSave(entries);
                            if (entry != null)
                            {
                                CreateBackup(SavesDirectory, BackupsDirectory, entry);
                                LogOperation(entry.Name, "Создание резервной копии");
                            }
                            break;
                        }

                    case "5":
                        {
                            SaveEntry entry = SelectSave(entries);
                            if (entry != null)
                            {
                                RestoreBackup(SavesDirectory, BackupsDirectory, entry);
                                LogOperation(entry.Name, "Восстановление резервной копии");
                            }
                            break;
                        }

                    case "6":
                        {
                            SaveEntry entry6 = SelectSave(entries);
                            if (entry6 == null)
                                break;

                            Console.Write("Удалить сохранение «" + entry6.Name + "»? (да/нет): ");
                            string confirmation = Console.ReadLine() ?? "";
                            if (string.Equals(confirmation.Trim(), "да", StringComparison.OrdinalIgnoreCase)
                                || string.Equals(confirmation.Trim(), "y", StringComparison.OrdinalIgnoreCase))
                            {
                                DeleteSave(SavesDirectory, IndexPath, entries, entry6);
                            }
                            else
                            {
                                Console.WriteLine("Удаление отменено.");
                            }
                            break;
                        }

                    case "0":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Неизвестный пункт меню. Попробуйте ещё раз.");
                        break;
                }
            }
        }
    }
}
