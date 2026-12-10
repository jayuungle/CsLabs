using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

internal class Program
{
    private const string FilePath = "./stacks.txt";

    private static void Main()
    {
        List<ItemStack> stacks;

        try
        {
            stacks = ItemStack.LoadAll(FilePath);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Файл stacks.txt не найден.");
            return;
        }
        catch (FormatException)
        {
            Console.WriteLine("Проверьте данные в файле stacks.txt.");
            return;
        }
        catch (ArgumentException)
        {
            Console.WriteLine("Некорректные данные в файле stacks.txt.");
            return;
        }
        catch (IOException)
        {
            Console.WriteLine("Не удалось прочитать файл stacks.txt.");
            return;
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Нет доступа к файлу stacks.txt.");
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

            ExecuteCommand(choice, stacks);
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1 - Создать стопку");
        Console.WriteLine("2 - Объединить стопки");
        Console.WriteLine("3 - Разделить стопку");
        Console.WriteLine("4 - Сравнить стопки");
        Console.WriteLine("5 - Показать все стопки");
        Console.WriteLine("0 - Выход");
        Console.Write("> ");
    }

    private static void ExecuteCommand(string choice, List<ItemStack> stacks)
    {
        try
        {
            switch (choice)
            {
                case "1":
                    HandleCreateStack(stacks);
                    break;
                case "2":
                    HandleMergeStacks(stacks);
                    break;
                case "3":
                    HandleSplitStack(stacks);
                    break;
                case "4":
                    HandleCompareStacks(stacks);
                    break;
                case "5":
                    PrintAllStacks(stacks);
                    break;
                default:
                    Console.WriteLine("Такой команды нет.");
                    break;
            }
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine("Операция невозможна.");
        }
        catch (ArgumentException)
        {
            Console.WriteLine("Некорректные данные.");
        }
    }

    private static void HandleCreateStack(List<ItemStack> stacks)
    {
        string item = ReadNonEmptyString("Введите название предмета: ");
        int count = ReadInt("Введите количество (от 1): ", 1, int.MaxValue);

        ItemStack created = new ItemStack(item, count);
        stacks.Add(created);
        Console.WriteLine("Создана стопка: " + created);
    }

    private static void HandleMergeStacks(List<ItemStack> stacks)
    {
        if (stacks.Count < 2)
        {
            Console.WriteLine("Нужно минимум две стопки.");
            return;
        }

        PrintAllStacks(stacks);
        int firstIndex = ReadInt($"Номер первой стопки (1..{stacks.Count}): ", 1, stacks.Count) - 1;
        int secondIndex = ReadInt($"Номер второй стопки (1..{stacks.Count}): ", 1, stacks.Count) - 1;

        if (firstIndex == secondIndex)
        {
            Console.WriteLine("Выберите две разные стопки.");
            return;
        }

        ItemStack merged = stacks[firstIndex] + stacks[secondIndex];

        stacks.RemoveAt(Math.Max(firstIndex, secondIndex));
        stacks.RemoveAt(Math.Min(firstIndex, secondIndex));
        stacks.Add(merged);

        Console.WriteLine("Результат: " + merged);
    }

    private static void HandleSplitStack(List<ItemStack> stacks)
    {
        if (stacks.Count == 0)
        {
            Console.WriteLine("Инвентарь пуст.");
            return;
        }

        PrintAllStacks(stacks);
        int index = ReadInt($"Номер стопки (1..{stacks.Count}): ", 1, stacks.Count) - 1;
        ItemStack target = stacks[index];

        if (target.Count < 2)
        {
            Console.WriteLine("Эту стопку нельзя разделить.");
            return;
        }

        int partsCount = ReadInt($"На сколько частей разделить (2..{target.Count}): ", 2, target.Count);
        List<ItemStack> parts = target.Split(partsCount);

        stacks.RemoveAt(index);
        stacks.InsertRange(index, parts);

        Console.WriteLine("Результат разделения:");
        for (int i = 0; i < parts.Count; i++)
        {
            Console.WriteLine(parts[i]);
        }
    }

    private static void HandleCompareStacks(List<ItemStack> stacks)
    {
        if (stacks.Count < 2)
        {
            Console.WriteLine("Нужно минимум две стопки.");
            return;
        }

        PrintAllStacks(stacks);
        int firstIndex = ReadInt($"Номер первой стопки (1..{stacks.Count}): ", 1, stacks.Count) - 1;
        int secondIndex = ReadInt($"Номер второй стопки (1..{stacks.Count}): ", 1, stacks.Count) - 1;

        Console.WriteLine(stacks[firstIndex] == stacks[secondIndex]
            ? "Стопки одинаковые."
            : "Стопки различаются.");
    }

    private static void PrintAllStacks(List<ItemStack> stacks)
    {
        if (stacks.Count == 0)
        {
            Console.WriteLine("Инвентарь пуст.");
            return;
        }

        Console.WriteLine();
        for (int i = 0; i < stacks.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {stacks[i]}");
        }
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

            Console.WriteLine("Название не может быть пустым.");
        }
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

public class ItemStack
{
    private readonly string _item;
    private readonly int _count;

    public string Item => _item;
    public int Count => _count;

    public ItemStack(string item, int count)
    {
        if (string.IsNullOrWhiteSpace(item))
        {
            throw new ArgumentException(nameof(item));
        }

        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }

        _item = item.Trim();
        _count = count;
    }

    public static List<ItemStack> LoadAll(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException(nameof(filePath));
        }

        string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
        List<ItemStack> result = new List<ItemStack>();

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();

            if (line.Length == 0)
            {
                continue;
            }

            string[] parts = line.Split('|');

            if (parts.Length != 2 || !int.TryParse(parts[1], out int count))
            {
                throw new FormatException();
            }

            result.Add(new ItemStack(parts[0], count));
        }

        return result;
    }

    public List<ItemStack> Split(int partsCount)
    {
        if (partsCount < 2 || partsCount > _count)
        {
            throw new ArgumentOutOfRangeException(nameof(partsCount));
        }

        int baseAmount = _count / partsCount;
        int remainder = _count % partsCount;

        List<ItemStack> parts = new List<ItemStack>(partsCount);

        for (int i = 0; i < partsCount; i++)
        {
            int partCount = i < remainder ? baseAmount + 1 : baseAmount;
            parts.Add(new ItemStack(_item, partCount));
        }

        return parts;
    }

    public static ItemStack operator +(ItemStack left, ItemStack right)
    {
        if (left is null || right is null)
        {
            throw new ArgumentNullException();
        }

        if (left._item != right._item)
        {
            throw new InvalidOperationException();
        }

        if (left._count > int.MaxValue - right._count)
        {
            throw new InvalidOperationException();
        }

        return new ItemStack(left._item, left._count + right._count);
    }

    public static ItemStack operator -(ItemStack stack, int amount)
    {
        if (stack is null)
        {
            throw new ArgumentNullException(nameof(stack));
        }

        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }

        if (amount >= stack._count)
        {
            throw new InvalidOperationException();
        }

        return new ItemStack(stack._item, stack._count - amount);
    }

    public static bool operator ==(ItemStack left, ItemStack right)
    {
        if (ReferenceEquals(left, right))
        {
            return true;
        }

        if (left is null || right is null)
        {
            return false;
        }

        return left._item == right._item && left._count == right._count;
    }

    public static bool operator !=(ItemStack left, ItemStack right)
    {
        return !(left == right);
    }

        public override bool Equals(object obj)
    {
        return obj is ItemStack other && this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(_item, _count);
    }

    public override string ToString()
    {
        return $"{_item} x{_count}";
    }
}