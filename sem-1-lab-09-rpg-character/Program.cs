using System;
using System.IO;
using System.Text;

internal class Program
{
    private const string FilePath = "./character.txt";

    private static void Main()
    {
        Character character;

        try
        {
            character = Character.Load(FilePath);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Файл character.txt не найден.");
            return;
        }
        catch (FormatException)
        {
            Console.WriteLine("Проверьте данные в файле character.txt.");
            return;
        }
        catch (ArgumentException)
        {
            Console.WriteLine("В файле указаны неправильные характеристики.");
            return;
        }
        catch (IOException)
        {
            Console.WriteLine("Не удалось прочитать файл.");
            return;
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Нет доступа к файлу.");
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

            ExecuteCommand(choice, character);
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1 - Показать информацию о персонаже");
        Console.WriteLine("2 - Получить урон");
        Console.WriteLine("3 - Восстановить здоровье");
        Console.WriteLine("4 - Получить опыт");
        Console.WriteLine("5 - Получить золото");
        Console.WriteLine("6 - Потратить золото");
        Console.WriteLine("7 - Повысить уровень");
        Console.WriteLine("0 - Выход");
        Console.Write("> ");
    }

    private static void ExecuteCommand(string choice, Character character)
    {
        try
        {
            switch (choice)
            {
                case "1":
                    Console.WriteLine(character.GetInfo());
                    break;
                case "2":
                    character.TakeDamage(ReadNumber("Введите количество урона: "));
                    Console.WriteLine("Здоровье: " + character.Health + "/" + character.MaxHealth);
                    break;
                case "3":
                    character.Heal(ReadNumber("Введите количество лечения: "));
                    Console.WriteLine("Здоровье: " + character.Health + "/" + character.MaxHealth);
                    break;
                case "4":
                    character.GainExperience(ReadNumber("Введите количество опыта: "));
                    Console.WriteLine("Опыт: " + character.Experience);
                    break;
                case "5":
                    character.GainGold(ReadNumber("Введите количество золота: "));
                    Console.WriteLine("Золото: " + character.Gold);
                    break;
                case "6":
                    character.SpendGold(ReadNumber("Сколько золота потратить: "));
                    Console.WriteLine("Золото: " + character.Gold);
                    break;
                case "7":
                    character.LevelUp();
                    Console.WriteLine("Уровень: " + character.Level);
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
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Нужно ввести неотрицательное число.");
        }
    }

    private static int ReadNumber(string message)
    {
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine();

            if (int.TryParse(input, out int number) && number >= 0)
            {
                return number;
            }

            Console.WriteLine("Введите целое число не меньше нуля.");
        }
    }
}

public class Character
{
    private readonly string _name;
    private readonly int _maxHealth;

    public string Name => _name;
    public string CharacterClass { get; }
    public int MaxHealth => _maxHealth;
    public int Health { get; private set; }
    public int Level { get; private set; }
    public int Experience { get; private set; }
    public int Gold { get; private set; }
    public int Strength { get; private set; }
    public int Defense { get; private set; }

    public Character(string name, int maxHealth)
        : this(name, "Adventurer", maxHealth, 1, 0, 0, 1, 0)
    {
    }

    public Character(
        string name,
        string characterClass,
        int maxHealth,
        int level,
        int experience,
        int gold,
        int strength,
        int defense)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя не может быть пустым.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(characterClass))
        {
            throw new ArgumentException("Класс не может быть пустым.", nameof(characterClass));
        }

        if (maxHealth <= 0 || level < 1 || experience < 0 ||
            gold < 0 || strength < 0 || defense < 0)
        {
            throw new ArgumentOutOfRangeException();
        }

        _name = name.Trim();
        CharacterClass = characterClass.Trim();
        _maxHealth = maxHealth;
        Health = maxHealth;
        Level = level;
        Experience = experience;
        Gold = gold;
        Strength = strength;
        Defense = defense;
    }

    public static Character Load(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Не указан путь к файлу.", nameof(filePath));
        }

        string[] lines = File.ReadAllLines(filePath);

        if (lines.Length == 0 || string.IsNullOrWhiteSpace(lines[0]))
        {
            throw new FormatException();
        }

        string[] parts = lines[0].Trim().Split('|');

        if (parts.Length != 8)
        {
            throw new FormatException();
        }

        if (!int.TryParse(parts[2], out int maxHealth) ||
            !int.TryParse(parts[3], out int level) ||
            !int.TryParse(parts[4], out int experience) ||
            !int.TryParse(parts[5], out int gold) ||
            !int.TryParse(parts[6], out int strength) ||
            !int.TryParse(parts[7], out int defense))
        {
            throw new FormatException();
        }

        return new Character(
            parts[0],
            parts[1],
            maxHealth,
            level,
            experience,
            gold,
            strength,
            defense);
    }

    public void TakeDamage(int damage)
    {
        if (damage < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(damage));
        }

        if (damage >= Health)
        {
            Health = 0;
        }
        else
        {
            Health -= damage;
        }
    }

    public void Heal(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }

        if (Health == 0)
        {
            throw new InvalidOperationException("Персонаж не может восстановить здоровье.");
        }

        if (amount > _maxHealth - Health)
        {
            Health = _maxHealth;
        }
        else
        {
            Health += amount;
        }
    }

    public void GainExperience(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }

        if (amount > int.MaxValue - Experience)
        {
            throw new InvalidOperationException("Слишком большое количество опыта.");
        }

        Experience += amount;
    }

    public void GainGold(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }

        if (amount > int.MaxValue - Gold)
        {
            throw new InvalidOperationException("Слишком большое количество золота.");
        }

        Gold += amount;
    }

    public void SpendGold(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }

        if (amount > Gold)
        {
            throw new InvalidOperationException("Недостаточно золота.");
        }

        Gold -= amount;
    }

    public void LevelUp()
    {
        if (Level == int.MaxValue || Strength > int.MaxValue - 2 ||
            Defense == int.MaxValue)
        {
            throw new InvalidOperationException("Нельзя повысить характеристики дальше.");
        }

        Level++;
        Strength += 2;
        Defense++;
    }

    public string GetInfo()
    {
        StringBuilder result = new StringBuilder();

        result.AppendLine("Имя: " + Name);
        result.AppendLine("Класс: " + CharacterClass);
        result.AppendLine("Уровень: " + Level);
        result.AppendLine("Опыт: " + Experience);
        result.AppendLine("Здоровье: " + Health + "/" + MaxHealth);
        result.AppendLine("Золото: " + Gold);
        result.AppendLine("Сила: " + Strength);
        result.Append("Защита: " + Defense);

        return result.ToString();
    }
}
