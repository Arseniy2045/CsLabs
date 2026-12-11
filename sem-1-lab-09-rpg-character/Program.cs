
namespace sem_1_lab_09_rpg_character;

using System;
using System.IO;

internal class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Ищем файл character.txt
            string filePath = Path.Combine(
                AppContext.BaseDirectory,
                "character.txt");

            if (!File.Exists(filePath))
            {
                filePath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "character.txt");
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "Файл character.txt не найден.");
            }

            // Читаем данные персонажа
            string text = File.ReadAllText(filePath);
            string[] parts = text.Trim().Split('|');

            if (parts.Length != 8)
            {
                throw new FormatException(
                    "В файле character.txt должно быть 8 значений.");
            }

            string name = parts[0];
            string characterClass = parts[1];

            int maxHealth = int.Parse(parts[2]);
            int level = int.Parse(parts[3]);
            int experience = int.Parse(parts[4]);
            int gold = int.Parse(parts[5]);
            int strength = int.Parse(parts[6]);
            int defense = int.Parse(parts[7]);

            // Создаём персонажа
            Character character = new Character(
                name,
                characterClass,
                maxHealth,
                level,
                experience,
                gold,
                strength,
                defense
            );

            string choice;

            do
            {
                Console.WriteLine("\n===== МЕНЮ ПЕРСОНАЖА =====");
                Console.WriteLine("1 - Показать информацию о персонаже");
                Console.WriteLine("2 - Получить урон");
                Console.WriteLine("3 - Восстановить здоровье");
                Console.WriteLine("4 - Получить опыт");
                Console.WriteLine("5 - Получить золото");
                Console.WriteLine("6 - Потратить золото");
                Console.WriteLine("7 - Повысить уровень");
                Console.WriteLine("0 - Выход");

                Console.Write("\nВыберите действие: ");
                choice = Console.ReadLine() ?? "";

                try
                {
                    switch (choice)
                    {
                        case "1":
                            character.ShowInfo();
                            break;

                        case "2":
                            Console.Write("Введите количество полученного урона: ");

                            int damage = ReadNumber();
                            character.TakeDamage(damage);

                            Console.WriteLine("Персонаж получил урон.");
                            break;

                        case "3":
                            Console.Write("Введите количество лечения: ");

                            int heal = ReadNumber();
                            character.Heal(heal);

                            Console.WriteLine("Здоровье восстановлено.");
                            break;

                        case "4":
                            Console.Write("Введите количество полученного опыта: ");

                            int expAmount = ReadNumber();
                            character.GainExperience(expAmount);

                            Console.WriteLine("Опыт начислен.");
                            break;

                        case "5":
                            Console.Write("Введите количество полученного золота: ");

                            int goldAmount = ReadNumber();
                            character.AddGold(goldAmount);

                            Console.WriteLine("Золото начислено.");
                            break;

                        case "6":
                            Console.Write("Введите количество золота для траты: ");

                            int spendAmount = ReadNumber();
                            character.SpendGold(spendAmount);

                            Console.WriteLine("Золото потрачено.");
                            break;

                        case "7":
                            character.LevelUp();

                            Console.WriteLine("Уровень повышен!");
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
            Console.WriteLine($"Ошибка загрузки персонажа: {ex.Message}");
        }
    }

    // Безопасное чтение целого числа
    static int ReadNumber()
    {
        string input = Console.ReadLine() ?? "";

        if (!int.TryParse(input, out int number))
        {
            throw new FormatException(
                "Необходимо ввести целое число.");
        }

        return number;
    }
}
