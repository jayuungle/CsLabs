using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

internal class Program
{
    private const string FilePath = "./players.csv";

    private static void Main()
    {
        GameServer server;

        try
        {
            server = GameServer.Load(FilePath);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Файл players.csv не найден.");
            return;
        }
        catch (FormatException)
        {
            Console.WriteLine("Проверьте данные в файле players.csv.");
            return;
        }
        catch (ArgumentException)
        {
            Console.WriteLine("В файле указаны некорректные данные игроков.");
            return;
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine("В файле players.csv обнаружены повторяющиеся логины.");
            return;
        }
        catch (IOException)
        {
            Console.WriteLine("Не удалось прочитать файл players.csv.");
            return;
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Нет доступа к файлу players.csv.");
            return;
        }

        while (true)
        {
            PrintMenu();
            string choice = Console.ReadLine();

            if (choice == "0")
            {
                break;
            }

            ExecuteCommand(choice, server);
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1 - Подключить игрока");
        Console.WriteLine("2 - Отключить игрока");
        Console.WriteLine("3 - Показать всех игроков");
        Console.WriteLine("4 - Найти игрока");
        Console.WriteLine("5 - Изменить характеристики");
        Console.WriteLine("6 - Показать информацию");
        Console.WriteLine("7 - Сравнить скорость поиска (List vs Dictionary)");
        Console.WriteLine("0 - Выход");
        Console.Write("> ");
    }

    private static void ExecuteCommand(string choice, GameServer server)
    {
        try
        {
            switch (choice)
            {
                case "1":
                    HandleConnectPlayer(server);
                    break;
                case "2":
                    HandleDisconnectPlayer(server);
                    break;
                case "3":
                    Console.WriteLine();
                    Console.WriteLine(server.GetAllPlayersInfo());
                    break;
                case "4":
                    HandleFindPlayer(server);
                    break;
                case "5":
                    HandleUpdateStats(server);
                    break;
                case "6":
                    HandleShowInfo(server);
                    break;
                case "7":
                    RunBenchmark(server);
                    break;
                default:
                    Console.WriteLine("Такой команды нет.");
                    break;
            }
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine("Операция невозможна: " + exception.Message);
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine("Некорректные данные: " + exception.Message);
        }
    }

    private static void HandleConnectPlayer(GameServer server)
    {
        string login = ReadNonEmptyString("Введите логин игрока: ");
        Player existing = server.FindByLogin(login);

        if (existing != null)
        {
            server.ConnectPlayer(login);
            Console.WriteLine("Игрок " + login + " подключён.");
            return;
        }

        int level = ReadInt("Введите уровень (от 1): ", 1);
        int health = ReadInt("Введите здоровье (от 0): ", 0);

        server.AddPlayer(new Player(login, level, health, true));
        Console.WriteLine("Новый игрок подключён.");
    }

    private static void HandleDisconnectPlayer(GameServer server)
    {
        string login = ReadNonEmptyString("Введите логин игрока: ");
        server.DisconnectPlayer(login);
        Console.WriteLine("Игрок " + login + " отключён.");
    }

    private static void HandleFindPlayer(GameServer server)
    {
        string login = ReadNonEmptyString("Введите логин для поиска: ");
        Player player = server.FindByLogin(login);

        if (player == null)
        {
            Console.WriteLine("Игрок не найден.");
            return;
        }

        Console.WriteLine("Найден: " + player.GetShortInfo());
    }

    private static void HandleUpdateStats(GameServer server)
    {
        string login = ReadNonEmptyString("Введите логин игрока: ");
        Player player = server.FindByLogin(login);

        if (player == null)
        {
            Console.WriteLine("Игрок не найден.");
            return;
        }

        int level = ReadInt("Введите новый уровень (от 1): ", 1);
        int health = ReadInt("Введите новое здоровье (от 0): ", 0);

        player.SetLevel(level);
        player.SetHealth(health);
        Console.WriteLine("Характеристики обновлены.");
    }

    private static void HandleShowInfo(GameServer server)
    {
        string login = ReadNonEmptyString("Введите логин игрока: ");
        Player player = server.FindByLogin(login);

        if (player == null)
        {
            Console.WriteLine("Игрок не найден.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine(player.GetDetailedInfo());
    }

    private static void RunBenchmark(GameServer server)
    {
        if (server.Count == 0)
        {
            Console.WriteLine("На сервере нет загруженных игроков для теста.");
            return;
        }

        const int iterations = 10000;
        string targetLogin = server.GetLastPlayerLogin();

        Stopwatch listStopwatch = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            server.FindInListByLogin(targetLogin);
        }
        listStopwatch.Stop();

        Stopwatch dictStopwatch = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            server.FindByLogin(targetLogin);
        }
        dictStopwatch.Stop();

        Console.WriteLine($"Загружено игроков: {server.Count}. Поиск '{targetLogin}' выполнен {iterations} раз.");
        Console.WriteLine($"Время поиска в List: {listStopwatch.Elapsed.TotalMilliseconds:F4} мс");
        Console.WriteLine($"Время поиска в Dictionary: {dictStopwatch.Elapsed.TotalMilliseconds:F4} мс");
    }

    private static string ReadNonEmptyString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.WriteLine("Значение не может быть пустым.");
        }
    }

    private static int ReadInt(string prompt, int minValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (int.TryParse(input, out int number) && number >= minValue)
            {
                return number;
            }

            Console.WriteLine($"Введите целое число не меньше {minValue}.");
        }
    }
}

public class Player
{
    private readonly string _login;

    public string Login => _login;
    public int Level { get; private set; }
    public int Health { get; private set; }
    public bool IsOnline { get; private set; }

    public Player(string login, int level, int health, bool isOnline)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ArgumentException("Логин не может быть пустым.", nameof(login));
        }

        if (level < 1 || health < 0)
        {
            throw new ArgumentOutOfRangeException();
        }

        _login = login.Trim();
        Level = level;
        Health = health;
        IsOnline = isOnline;
    }

    public void SetLevel(int level)
    {
        if (level < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(level));
        }

        Level = level;
    }

    public void SetHealth(int health)
    {
        if (health < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(health));
        }

        Health = health;
    }

    public void Connect()
    {
        IsOnline = true;
    }

    public void Disconnect()
    {
        IsOnline = false;
    }

    public string GetShortInfo()
    {
        string status = IsOnline ? "в сети" : "не в сети";
        return $"{Login} | Уровень: {Level} | Здоровье: {Health} | Статус: {status}";
    }

    public string GetDetailedInfo()
    {
        StringBuilder result = new StringBuilder();
        result.AppendLine("Логин: " + Login);
        result.AppendLine("Уровень: " + Level);
        result.AppendLine("Здоровье: " + Health);
        result.Append("Статус: " + (IsOnline ? "в сети" : "не в сети"));
        return result.ToString();
    }
}

public class GameServer
{
    private readonly List<Player> _playersList = new List<Player>();
    private readonly Dictionary<string, Player> _playersByLogin = new Dictionary<string, Player>();

    public int Count => _playersList.Count;

    public static GameServer Load(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Не указан путь к файлу.", nameof(filePath));
        }

        string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
        GameServer server = new GameServer();

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();

            if (line.Length == 0)
            {
                continue;
            }

            string[] parts = line.Split('|');

                        if (parts.Length != 4 ||
                !int.TryParse(parts[1], out int level) ||
                !int.TryParse(parts[2], out int health) ||
                !bool.TryParse(parts[3], out bool isOnline))
            {
                throw new FormatException();
            }

            server.AddPlayer(new Player(parts[0], level, health, isOnline));
        }

        return server;
    }

    public void AddPlayer(Player player)
    {
        if (player == null)
        {
            throw new ArgumentNullException(nameof(player));
        }

        if (_playersByLogin.ContainsKey(player.Login))
        {
            throw new InvalidOperationException("Игрок с таким логином уже существует.");
        }

        _playersList.Add(player);
        _playersByLogin.Add(player.Login, player);
    }

    public void ConnectPlayer(string login)
    {
        GetExistingPlayer(login).Connect();
    }

    public void DisconnectPlayer(string login)
    {
        GetExistingPlayer(login).Disconnect();
    }

    public Player FindByLogin(string login)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            return null;
        }

        _playersByLogin.TryGetValue(login.Trim(), out Player player);
        return player;
    }

    public Player FindInListByLogin(string login)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            return null;
        }

        string cleanLogin = login.Trim();

        for (int i = 0; i < _playersList.Count; i++)
        {
            if (_playersList[i].Login == cleanLogin)
            {
                return _playersList[i];
            }
        }

        return null;
    }

    public string GetLastPlayerLogin()
    {
        if (_playersList.Count == 0)
        {
            return string.Empty;
        }

        return _playersList[_playersList.Count - 1].Login;
    }

    public string GetAllPlayersInfo()
    {
        if (_playersList.Count == 0)
        {
            return "Список игроков пуст.";
        }

        StringBuilder result = new StringBuilder();

        for (int i = 0; i < _playersList.Count; i++)
        {
            if (i > 0)
            {
                result.AppendLine();
            }

            result.Append(_playersList[i].GetShortInfo());
        }

        return result.ToString();
    }

    private Player GetExistingPlayer(string login)
    {
        Player player = FindByLogin(login);

        if (player == null)
        {
            throw new InvalidOperationException("Игрок не найден.");
        }

        return player;
    }
}
