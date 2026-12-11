
using System;
using System.IO;

namespace sem_1_lab_07_directory_tree;

internal class Program
{
    private static void Main()
    {
        try
        {
            string path = Path.Combine(
                AppContext.BaseDirectory, "tree.txt");

            if (!File.Exists(path))
            {
                path = Path.Combine(
                    Directory.GetCurrentDirectory(), "tree.txt");
            }

            if (!File.Exists(path))
            {
                Console.WriteLine("Файл tree.txt не найден.");
                Console.WriteLine("Папка запуска: " + AppContext.BaseDirectory);
                Console.ReadLine();
                return;
            }

            string[] lines = File.ReadAllLines(path);

            TreeNode root = TreeBuilder.Build(lines);

            PrintTree(root, "", true, true);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }

        Console.ReadLine();
    }

    private static void PrintTree(
        TreeNode node,
        string indent,
        bool isLast,
        bool isRoot)
    {
        if (isRoot)
        {
            Console.WriteLine(node.Name);
        }
        else
        {
            Console.WriteLine(
                indent + (isLast ? "└─" : "├─") + node.Name);
        }

        for (int i = 0; i < node.Children.Count; i++)
        {
            bool last = i == node.Children.Count - 1;

            string newIndent = indent;

            if (!isRoot)
            {
                newIndent += isLast ? "  " : "│ ";
            }

            PrintTree(node.Children[i], newIndent, last, false);
        }
    }
}
