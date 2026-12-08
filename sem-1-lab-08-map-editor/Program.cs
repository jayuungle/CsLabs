using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

internal class Program
{
    private const string FilePath = "./map.txt";

    private static void Main()
    {
        Map map = InitializeMap();
        if (map == null)
        {
            return;
        }

        List<MapSnapshot> snapshots = new List<MapSnapshot>();

        while (true)
        {
            PrintMenu();
            string choice = Console.ReadLine();

            if (choice == "0")
            {
                return;
            }

            switch (choice)
            {
                case "1":
                    Console.WriteLine();
                    Console.WriteLine(map.Render());
                    break;
                case "2":
                    HandleChangeCell(map);
                    break;
                case "3":
                    HandleMovePlayer(map);
                    break;
                case "4":
                    snapshots.Add(map.CreateSnapshot());
                    Console.WriteLine($"Снимок #{snapshots.Count} сохранён.");
                    break;
                case "5":
                    HandleRestoreSnapshot(map, snapshots);
                    break;
                case "6":
                    map = HandleCreateNewMap(snapshots);
                    break;
                default:
                    Console.WriteLine("Неизвестная команда.");
                    break;
            }
        }
    }

    private static Map InitializeMap()
    {
        if (!File.Exists(FilePath))
        {
            Console.WriteLine("Файл map.txt не найден.");
            return null;
        }

        try
        {
            return Map.Load(FilePath);
        }
        catch (FormatException)
        {
            Console.WriteLine("Проверьте содержимое файла map.txt.");
            return null;
        }
        catch (IOException)
        {
            Console.WriteLine("Не удалось прочитать файл map.txt.");
            return null;
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Нет доступа к файлу map.txt.");
            return null;
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1 - Показать карту");
        Console.WriteLine("2 - Изменить клетку");
        Console.WriteLine("3 - Переместить игрока");
        Console.WriteLine("4 - Создать снимок карты");
        Console.WriteLine("5 - Восстановить снимок");
        Console.WriteLine("6 - Создать новую карту");
        Console.WriteLine("0 - Выход");
        Console.Write("> ");
    }

    private static void HandleChangeCell(Map map)
    {
        int x = ReadInt($"Введите координату X (0..{map.Width - 1}): ", 0, map.Width - 1);
        int y = ReadInt($"Введите координату Y (0..{map.Height - 1}): ", 0, map.Height - 1);

        Console.WriteLine("Выберите новый тип клетки:");
        Console.WriteLine("1 - Земля");
        Console.WriteLine("2 - Стена");
        Console.WriteLine("3 - Вода");
        Console.WriteLine("4 - Лава");

        int cellOption = ReadInt("> ", 1, 4);
        CellType cellType = (CellType)(cellOption - 1);

        map.SetCell(new Position(x, y), cellType);
        Console.WriteLine("Клетка изменена.");
    }

    private static void HandleMovePlayer(Map map)
    {
        Console.WriteLine("Введите новые координаты игрока:");
        int x = ReadInt($"X (0..{map.Width - 1}): ", 0, map.Width - 1);
        int y = ReadInt($"Y (0..{map.Height - 1}): ", 0, map.Height - 1);

        if (map.MovePlayer(new Position(x, y)))
        {
            Console.WriteLine("Игрок перемещён.");
            return;
        }

        Console.WriteLine("Не удалось переместить игрока.");
    }

    private static void HandleRestoreSnapshot(Map map, List<MapSnapshot> snapshots)
    {
        if (snapshots.Count == 0)
        {
            Console.WriteLine("Нет сохранённых снимков.");
            return;
        }

        int snapshotIndex = 0;

        if (snapshots.Count > 1)
        {
            snapshotIndex = ReadInt($"Введите номер снимка (1..{snapshots.Count}): ", 1, snapshots.Count) - 1;
        }

        map.Restore(snapshots[snapshotIndex]);
        Console.WriteLine($"Снимок #{snapshotIndex + 1} восстановлен.");
    }

    private static Map HandleCreateNewMap(List<MapSnapshot> snapshots)
    {
        int width = ReadInt("Введите ширину карты (2..50): ", 2, 50);
        int height = ReadInt("Введите высоту карты (2..50): ", 2, 50);

        snapshots.Clear();
        Console.WriteLine("Новая карта создана.");
        return new Map(width, height);
    }

    private static int ReadInt(string prompt, int minValue, int maxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (int.TryParse(input, out int number) && number >= minValue && number <= maxValue)
            {
                return number;
            }

            Console.WriteLine($"Введите целое число от {minValue} до {maxValue}.");
        }
    }
}

public enum CellType
{
    Ground,
    Wall,
    Water,
    Lava
}

public struct Position
{
    public int X { get; }
    public int Y { get; }

    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }
}

public struct Cell
{
    public CellType Type { get; set; }

    public Cell(CellType type)
    {
        Type = type;
    }

    public char GetSymbol()
    {
        switch (Type)
        {
            case CellType.Ground:
                return '.';
            case CellType.Wall:
                return '#';
            case CellType.Water:
                return '~';
            case CellType.Lava:
                return '^';
            default:
                return '?';
        }
    }
}

public struct Player
{
    public Position Position { get; set; }
    public bool IsPlaced { get; set; }

    public Player(Position position, bool isPlaced = true)
    {
        Position = position;
        IsPlaced = isPlaced;
    }
}

public class MapSnapshot
{
    public Cell[,] Cells { get; }
    public Player Player { get; }
    public Position PlayerPosition => Player.Position;

    public MapSnapshot(Cell[,] cells, Player player)
    {
        Cells = cells;
        Player = player;
    }
}

public class Map
{
    private Cell[,] _cells;
    private Player _player;

    public int Width { get; }
    public int Height { get; }
    public Player Player => _player;

    public Map(int width, int height)
    {
        if (width <= 0 || height <= 0)
        {
            throw new ArgumentException(nameof(width));
        }

        Width = width;
        Height = height;
        _cells = new Cell[height, width];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                _cells[y, x] = new Cell(CellType.Ground);
            }
        }

        _player = new Player(new Position(0, 0), false);
    }

    public static Map Load(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException(nameof(filePath));
        }

        string[] lines = File.ReadAllLines(filePath);

        if (lines.Length == 0)
        {
            throw new FormatException();
        }

        string[] dimensions = lines[0].Trim().Split('|');

        if (dimensions.Length != 2 ||
            !int.TryParse(dimensions[0], out int width) ||
            !int.TryParse(dimensions[1], out int height) ||
            width <= 0 ||
            height <= 0)
        {
            throw new FormatException();
        }

        if (lines.Length < height + 1)
        {
            throw new FormatException();
        }

        Map map = new Map(width, height);

        for (int y = 0; y < height; y++)
        {
            string row = lines[y + 1].Trim();

            if (row.Length != width)
            {
                throw new FormatException();
            }

            for (int x = 0; x < width; x++)
            {
                char symbol = row[x];
                Position position = new Position(x, y);

                if (symbol == 'P')
                {
                    map._cells[y, x] = new Cell(CellType.Ground);
                    map.PlacePlayer(position);
                    continue;
                }

                map._cells[y, x] = new Cell(ParseSymbol(symbol));
            }
        }

        return map;
    }

    private static CellType ParseSymbol(char symbol)
    {
        switch (symbol)
        {
            case '.':
                return CellType.Ground;
            case '#':
                return CellType.Wall;
            case 'W':
            case '~':
                return CellType.Water;
            case '^':
                return CellType.Lava;
            default:
                throw new FormatException();
        }
    }

    public Cell GetCell(Position position)
    {
        ValidatePosition(position);
        return _cells[position.Y, position.X];
    }

    public void SetCell(Position position, CellType cellType)
    {
        ValidatePosition(position);
        _cells[position.Y, position.X] = new Cell(cellType);
    }

    public void PlacePlayer(Position position)
    {
        ValidatePosition(position);
        _player = new Player(position, true);
    }

    public bool MovePlayer(Position newPosition)
    {
        if (!IsInsideBounds(newPosition))
        {
            return false;
        }

        _player.Position = newPosition;
        _player.IsPlaced = true;
        return true;
    }

    public MapSnapshot CreateSnapshot()
    {
        Cell[,] cellsCopy = CopyCells(_cells);
        return new MapSnapshot(cellsCopy, _player);
    }

        public void Restore(MapSnapshot snapshot)
    {
        if (snapshot == null)
        {
            throw new ArgumentNullException(nameof(snapshot));
        }

        if (snapshot.Cells.GetLength(0) != Height ||
            snapshot.Cells.GetLength(1) != Width)
        {
            throw new ArgumentException(nameof(snapshot));
        }

        _cells = CopyCells(snapshot.Cells);
        _player = snapshot.Player;
    }

    public string Render()
    {
        StringBuilder result = new StringBuilder();

        for (int y = 0; y < Height; y++)
        {
            if (y > 0)
            {
                result.AppendLine();
            }

            for (int x = 0; x < Width; x++)
            {
                bool isPlayerHere = _player.IsPlaced &&
                                    _player.Position.X == x &&
                                    _player.Position.Y == y;

                result.Append(isPlayerHere ? 'P' : _cells[y, x].GetSymbol());
            }
        }

        return result.ToString();
    }

    private Cell[,] CopyCells(Cell[,] source)
    {
        Cell[,] copy = new Cell[Height, Width];

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                copy[y, x] = source[y, x];
            }
        }

        return copy;
    }

    private bool IsInsideBounds(Position position)
    {
        return position.X >= 0 &&
               position.X < Width &&
               position.Y >= 0 &&
               position.Y < Height;
    }

    private void ValidatePosition(Position position)
    {
        if (!IsInsideBounds(position))
        {
            throw new ArgumentOutOfRangeException(nameof(position));
        }
    }
}
