
namespace sem_1_lab_11_inventory_stacks;

using System;
using System.Collections.Generic;
using System.IO;

internal class Program
{
    static List<ItemStack> stacks = new List<ItemStack>();

    static void Main(string[] args)
    {
        try
        {
            LoadStacks();

            Console.WriteLine($"Загружено стопок: {stacks.Count}");

            string choice;

            do
            {
                Console.WriteLine("\n===== ИНВЕНТАРЬ =====");
                Console.WriteLine("1 - Создать новую стопку");
                Console.WriteLine("2 - Объединить две стопки");
                Console.WriteLine("3 - Разделить стопку");
                Console.WriteLine("4 - Сравнить две стопки");
                Console.WriteLine("5 - Показать информацию о стопке");
                Console.WriteLine("6 - Объединить стопки с переполнением");
                Console.WriteLine("7 - Показать все стопки");
                Console.WriteLine("0 - Выход");

                Console.Write("\nВыберите действие: ");
                choice = Console.ReadLine() ?? "";

                try
                {
                    switch (choice)
                    {
                        case "1":
                            CreateStack();
                            break;

                        case "2":
                            MergeStacks();
                            break;

                        case "3":
                            SplitStack();
                            break;

                        case "4":
                            CompareStacks();
                            break;

                        case "5":
                            ShowStackInfo();
                            break;

                        case "6":
                            MergeWithOverflow();
                            break;

                        case "7":
                            ShowAllStacks();
                            break;

                        case "0":
                            Console.WriteLine("Выход из программы.");
                            break;

                        default:
                            Console.WriteLine("Неизвестная команда.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }

            } while (choice != "0");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка загрузки стопок: {ex.Message}");
        }
    }

    // Загрузка стопок из файла
    static void LoadStacks()
    {
        string filePath = Path.Combine(
            AppContext.BaseDirectory,
            "stacks.txt");

        if (!File.Exists(filePath))
        {
            filePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "stacks.txt");
        }

        if (!File.Exists(filePath))
            throw new FileNotFoundException("Файл stacks.txt не найден.");

        string[] lines = File.ReadAllLines(filePath);

        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] parts = line.Split('|');

            if (parts.Length != 2)
                throw new FormatException("Неверный формат строки: " + line);

            string item = parts[0].Trim();

            if (!int.TryParse(parts[1], out int count))
                throw new FormatException("Неверное количество предметов: " + line);

            ItemStack stack = new ItemStack(item, count);
            stacks.Add(stack);
        }
    }

    // Создание новой стопки
    static void CreateStack()
    {
        Console.Write("Введите название предмета: ");
        string item = Console.ReadLine() ?? "";

        Console.Write("Введите количество предметов: ");
        int count = ReadNumber();

        ItemStack stack = new ItemStack(item, count);

        stacks.Add(stack);

        Console.WriteLine("Стопка создана: " + stack);
    }

    // Объединение двух стопок через оператор +
    static void MergeStacks()
    {
        ShowAllStacks();

        Console.Write("\nВведите номер первой стопки: ");
        int firstIndex = ReadIndex();

        Console.Write("Введите номер второй стопки: ");
        int secondIndex = ReadIndex();

        if (firstIndex == secondIndex)
            throw new InvalidOperationException(
                "Нужно выбрать две разные стопки.");

        ItemStack first = stacks[firstIndex];
        ItemStack second = stacks[secondIndex];

        ItemStack result = first + second;

        stacks.RemoveAt(Math.Max(firstIndex, secondIndex));
        stacks.RemoveAt(Math.Min(firstIndex, secondIndex));

        stacks.Add(result);

        Console.WriteLine("Стопки объединены:");
        Console.WriteLine(result);
    }

    // Разделение через оператор /
    static void SplitStack()
    {
        ShowAllStacks();

        Console.Write("\nВведите номер стопки: ");
        int index = ReadIndex();

        Console.Write("На сколько частей разделить стопку: ");
        int parts = ReadNumber();

        ItemStack original = stacks[index];

        List<ItemStack> result = original / parts;

        stacks.RemoveAt(index);
        stacks.AddRange(result);

        Console.WriteLine("\nПолучившиеся стопки:");

        foreach (ItemStack stack in result)
        {
            Console.WriteLine(stack);
        }
    }

    // Сравнение двух стопок через операторы == и !=
    static void CompareStacks()
    {
        ShowAllStacks();

        Console.Write("\nВведите номер первой стопки: ");
        int firstIndex = ReadIndex();

        Console.Write("Введите номер второй стопки: ");
        int secondIndex = ReadIndex();

        ItemStack first = stacks[firstIndex];
        ItemStack second = stacks[secondIndex];

        if (first == second)
        {
            Console.WriteLine("Стопки одинаковые.");
        }
        else
        {
            Console.WriteLine("Стопки отличаются.");
        }
    }

    // Информация о выбранной стопке
    static void ShowStackInfo()
    {
        ShowAllStacks();

        Console.Write("\nВведите номер стопки: ");
        int index = ReadIndex();

        stacks[index].ShowInfo();
    }

    // Объединение с автоматическим переполнением
    static void MergeWithOverflow()
    {
        ShowAllStacks();

        Console.Write("\nВведите номер первой стопки: ");
        int firstIndex = ReadIndex();

        Console.Write("Введите номер второй стопки: ");
        int secondIndex = ReadIndex();

        if (firstIndex == secondIndex)
            throw new InvalidOperationException(
                "Нужно выбрать две разные стопки.");

        ItemStack first = stacks[firstIndex];
        ItemStack second = stacks[secondIndex];

        List<ItemStack> result = first.SplitWithOverflow(second);

        stacks.RemoveAt(Math.Max(firstIndex, secondIndex));
        stacks.RemoveAt(Math.Min(firstIndex, secondIndex));

        stacks.AddRange(result);

        Console.WriteLine("\nПолучившиеся стопки:");

        foreach (ItemStack stack in result)
        {
            Console.WriteLine(stack);
        }
    }

    // Вывод всех стопок
    static void ShowAllStacks()
    {
        if (stacks.Count == 0)
        {
            Console.WriteLine("Инвентарь пуст.");
            return;
        }

        Console.WriteLine("\n===== ВСЕ СТОПКИ =====");

        for (int i = 0; i < stacks.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {stacks[i]}");
        }
    }

    // Чтение числа
    static int ReadNumber()
    {
        string input = Console.ReadLine() ?? "";

        if (!int.TryParse(input, out int number))
            throw new FormatException("Введите целое число.");

        return number;
    }

    // Чтение номера стопки
    static int ReadIndex()
    {
        int index = ReadNumber() - 1;

        if (index < 0 || index >= stacks.Count)
            throw new ArgumentOutOfRangeException(
                nameof(index), "Стопки с таким номером нет.");

        return index;
    }
}
