using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

internal class Program
{
    private const string FilePath = "./tree.txt";

    private static void Main()
    {
        if (!File.Exists(FilePath))
        {
            Console.WriteLine("Файл tree.txt не найден.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(FilePath);
            TreeNode root = TreeBuilder.Build(lines);

            Console.WriteLine(TreeBuilder.FormatTree(root));
            Console.WriteLine();
            Console.WriteLine(TreeBuilder.FormatTree(root, true));
        }
        catch (FormatException)
        {
            Console.WriteLine("Проверьте содержимое файла tree.txt.");
        }
        catch (IOException)
        {
            Console.WriteLine("Не удалось прочитать файл tree.txt.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Нет доступа к файлу tree.txt.");
        }
    }
}

public class TreeNode
{
    public string Name { get; }
    public List<TreeNode> Children { get; } = new List<TreeNode>();

    public TreeNode(string name)
    {
        Name = name;
    }
}

public static class TreeBuilder
{
    public static TreeNode Build(string[] lines)
    {
        if (lines == null)
        {
            throw new ArgumentNullException(nameof(lines));
        }

        int lineIndex = 0;

        while (lineIndex < lines.Length &&
               string.IsNullOrWhiteSpace(lines[lineIndex]))
        {
            lineIndex++;
        }

        if (lineIndex == lines.Length)
        {
            throw new FormatException();
        }

        string rootName = lines[lineIndex].Trim();

        if (rootName == "END" || rootName.StartsWith("BEGIN "))
        {
            throw new FormatException();
        }

        TreeNode root = new TreeNode(rootName);
        lineIndex++;

        ReadChildren(lines, ref lineIndex, root, false);

        return root;
    }

    private static void ReadChildren(
        string[] lines,
        ref int lineIndex,
        TreeNode parent,
        bool isNested)
    {
        while (lineIndex < lines.Length)
        {
            string line = lines[lineIndex].Trim();
            lineIndex++;

            if (line.Length == 0)
            {
                continue;
            }

            if (line == "END")
            {
                if (!isNested)
                {
                    throw new FormatException();
                }

                return;
            }

            if (!line.StartsWith("BEGIN "))
            {
                throw new FormatException();
            }

            string childName = line.Substring("BEGIN ".Length).Trim();

            if (childName.Length == 0)
            {
                throw new FormatException();
            }

            TreeNode child = new TreeNode(childName);
            parent.Children.Add(child);

            ReadChildren(lines, ref lineIndex, child, true);
        }

        if (isNested)
        {
            throw new FormatException();
        }
    }

    public static string FormatTree(TreeNode root, bool showCount = false)
    {
        if (root == null)
        {
            throw new ArgumentNullException(nameof(root));
        }

        StringBuilder result = new StringBuilder();

        AppendNode(result, root, showCount);
        AppendChildren(result, root.Children, "", showCount);

        return result.ToString();
    }

    private static void AppendChildren(
        StringBuilder result,
        List<TreeNode> children,
        string indent,
        bool showCount)
    {
        for (int i = 0; i < children.Count; i++)
        {
            bool isLast = i == children.Count - 1;
            TreeNode child = children[i];

            result.AppendLine();
            result.Append(indent);
            result.Append(isLast ? "└─" : "├─");
            AppendNode(result, child, showCount);

            string childIndent = indent + (isLast ? "  " : "│ ");
            AppendChildren(result, child.Children, childIndent, showCount);
        }
    }

    private static void AppendNode(StringBuilder result, TreeNode node, bool showCount)
    {
        result.Append(node.Name);

        if (showCount)
        {
            result.Append(" (");
            result.Append(node.Children.Count);
            result.Append(')');
        }
    }
}
