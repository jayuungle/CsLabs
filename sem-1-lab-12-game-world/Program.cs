using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GameReplay;

internal static class Program
{
    private const string WorldFilePath = "./world.txt";
    private const string InteractionsFilePath = "./interactions.txt";

    private static void Main()
    {
        if (!File.Exists(WorldFilePath) || !File.Exists(InteractionsFilePath))
        {
            Console.WriteLine("Не найдены файлы world.txt или interactions.txt.");
            return;
        }

        try
        {
            World world = World.Load(WorldFilePath);
            IReadOnlyList<ReplayCell> targets = LoadTargets(InteractionsFilePath);
            GameSession session = new GameSession(world, targets);

            ReplayScreen.Run(session);
        }
        catch (FormatException)
        {
            Console.WriteLine("Проверьте формат входных файлов.");
        }
        catch (ArgumentException)
        {
            Console.WriteLine("Некорректные данные в файлах.");
        }
        catch (IOException)
        {
            Console.WriteLine("Ошибка чтения или записи файлов.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Нет доступа к файлам.");
        }
    }

    private static IReadOnlyList<ReplayCell> LoadTargets(string filePath)
    {
        string[] lines = File.ReadAllLines(filePath);
        List<ReplayCell> targets = new List<ReplayCell>();

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (line.Length == 0)
            {
                continue;
            }

            string[] parts = line.Split('|');
            if (parts.Length != 2 ||
                !int.TryParse(parts[0], out int x) ||
                !int.TryParse(parts[1], out int y))
            {
                throw new FormatException();
            }

            targets.Add(new ReplayCell(x, y));
        }

        return targets;
    }
}

public static class StringBuilderExtensions
{
    public static void AppendGameEvent(
        this StringBuilder builder,
        int stepNumber,
        ReplayCell target,
        string resultText)
    {
        builder.Append($"Ход {stepNumber} | ({target.X}, {target.Y}) | ");
        builder.AppendLine(resultText);
    }
}

public class Player
{
    private const int MaxHealth = 30;

    public int X { get; }
    public int Y { get; }
    public int Health { get; private set; }

    public Player(int x, int y, int initialHealth = MaxHealth)
    {
        if (initialHealth < 0 || initialHealth > MaxHealth)
        {
            throw new ArgumentOutOfRangeException(nameof(initialHealth));
        }

        X = x;
        Y = y;
        Health = initialHealth;
    }

    public int TakeDamage(int damage)
    {
        if (damage < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(damage));
        }

        int previousHealth = Health;
        Health = Math.Max(0, Health - damage);
        return previousHealth - Health;
    }

    public int Heal(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }

        int previousHealth = Health;
        Health = Math.Min(MaxHealth, Health + amount);
        return Health - previousHealth;
    }
}

public abstract class GameObject
{
    public int X { get; }
    public int Y { get; }
    public abstract char MapSymbol { get; }

    protected GameObject(int x, int y)
    {
        X = x;
        Y = y;
    }

    public abstract string Interact(Player player);
}

public sealed class Monster : GameObject
{
    private const int DamageAmount = 10;

    public override char MapSymbol => 'M';

    public Monster(int x, int y) : base(x, y)
    {
    }

    public override string Interact(Player player)
    {
        if (player == null)
        {
            throw new ArgumentNullException(nameof(player));
        }

        int dealtDamage = player.TakeDamage(DamageAmount);

        if (player.Health == 0)
        {
            return $"Монстр атаковал. Здоровье: {player.Health}.";
        }

        return $"Монстр нанёс {dealtDamage} урона. Здоровье: {player.Health}.";
    }
}

public sealed class Campfire : GameObject
{
    private const int HealAmount = 5;

    public override char MapSymbol => 'F';

    public Campfire(int x, int y) : base(x, y)
    {
    }

    public override string Interact(Player player)
    {
        if (player == null)
        {
            throw new ArgumentNullException(nameof(player));
        }

        int healed = player.Heal(HealAmount);

        if (healed == 0)
        {
            return "У игрока уже полное здоровье.";
        }

        return $"Костёр восстановил {healed} здоровья. Здоровье: {player.Health}.";
    }
}

public sealed class Chest : GameObject
{
    private bool _isOpened;

    public override char MapSymbol => _isOpened ? 'c' : 'C';

    public Chest(int x, int y) : base(x, y)
    {
    }

    public override string Interact(Player player)
    {
        if (player == null)
        {
            throw new ArgumentNullException(nameof(player));
        }

        if (_isOpened)
        {
            return "Сундук уже открыт.";
        }

        _isOpened = true;
        return "Сундук открыт.";
    }
}

public class World
{
    private readonly char[,] _baseTiles;
    private readonly GameObject?[,] _objects;

    public int Width { get; }
    public int Height { get; }
    public Player Player { get; }

    private World(int width, int height, char[,] baseTiles, GameObject?[,] objects, Player player)
    {
        Width = width;
        Height = height;
        _baseTiles = baseTiles;
        _objects = objects;
        Player = player;
    }

    public static World Load(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException(nameof(filePath));
        }

        string[] rawLines = File.ReadAllLines(filePath);
        List<string> lines = new List<string>();

        for (int i = 0; i < rawLines.Length; i++)
        {
            string trimmed = rawLines[i].Trim();
            if (trimmed.Length > 0)
            {
                lines.Add(trimmed);
            }
        }

        if (lines.Count == 0)
        {
            throw new FormatException();
        }

        string[] sizeParts = lines[0].Split('|');
        if (sizeParts.Length != 2 ||
            !int.TryParse(sizeParts[0], out int width) ||
            !int.TryParse(sizeParts[1], out int height) ||
            width <= 0 ||
            height <= 0 ||
            lines.Count != height + 1)
        {
            throw new FormatException();
        }

        char[,] baseTiles = new char[height, width];
        GameObject?[,] objects = new GameObject?[height, width];
        Player? player = null;

        for (int y = 0; y < height; y++)
        {
            string row = lines[y + 1];
            if (row.Length != width)
            {
                throw new FormatException();
            }

            for (int x = 0; x < width; x++)
            {
                char symbol = row[x];

                switch (symbol)
                {
                    case '#':
                    case '.':
                        baseTiles[y, x] = symbol;
                        break;
                    case 'P':
                        baseTiles[y, x] = '.';
                        player = new Player(x, y);
                        break;
                    case 'M':
                        baseTiles[y, x] = '.';
                        objects[y, x] = new Monster(x, y);
                        break;
                    case 'F':
                        baseTiles[y, x] = '.';
                        objects[y, x] = new Campfire(x, y);
                        break;
                    case 'C':
                        baseTiles[y, x] = '.';
                        objects[y, x] = new Chest(x, y);
                        break;
                    default:
                        throw new FormatException();
                }
            }
        }

        if (player == null)
        {
            throw new FormatException();
        }

        return new World(width, height, baseTiles, objects, player);
    }

    public GameObject? FindAt(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
        {
            return null;
        }

        return _objects[y, x];
    }

    public IReadOnlyList<string> GetMapRows()
    {
        List<string> rows = new List<string>(Height);
        StringBuilder rowBuilder = new StringBuilder(Width);

        for (int y = 0; y < Height; y++)
        {
            rowBuilder.Clear();

            for (int x = 0; x < Width; x++)
            {
                GameObject? currentObject = _objects[y, x];

                if (Player.X == x && Player.Y == y)
                {
                    rowBuilder.Append('P');
                }
                else if (currentObject != null)
                {
                    rowBuilder.Append(currentObject.MapSymbol);
                }
                else
                {
                    rowBuilder.Append(_baseTiles[y, x]);
                }
            }

            rows.Add(rowBuilder.ToString());
        }

        return rows;
    }
}

public sealed class GameSession : IReplaySession
{
    private const string LogFilePath = "./game.log";

    private readonly World _world;
    private readonly IReadOnlyList<ReplayCell> _targets;
    private readonly StringBuilder _logBuilder = new StringBuilder();

    private int _completedSteps;
    private ReplayCell? _lastTarget;

      public GameSession(World world, IReadOnlyList<ReplayCell> targets)
    {
        _world = world ?? throw new ArgumentNullException(nameof(world));
        _targets = targets ?? throw new ArgumentNullException(nameof(targets));
    }

    public ReplayFrame GetFrame()
    {
        return new ReplayFrame(
            _world.GetMapRows(),
            _world.Player.Health,
            _completedSteps,
            _targets.Count,
            _lastTarget,
            _logBuilder.ToString());
    }

    public void Step()
    {
        if (_completedSteps >= _targets.Count)
        {
            return;
        }

        ReplayCell target = _targets[_completedSteps];
        _completedSteps++;
        _lastTarget = target;

        GameObject? targetObject = _world.FindAt(target.X, target.Y);
        string resultText = targetObject != null
            ? targetObject.Interact(_world.Player)
            : "Объект для взаимодействия отсутствует.";

        _logBuilder.AppendGameEvent(_completedSteps, target, resultText);

        if (_completedSteps == _targets.Count)
        {
            _logBuilder.AppendLine($"Итоговое здоровье: {_world.Player.Health}.");
            File.WriteAllText(LogFilePath, _logBuilder.ToString(), Encoding.UTF8);
        }
    }
}