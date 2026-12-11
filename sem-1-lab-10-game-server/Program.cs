
namespace sem_1_lab_10_game_server;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

internal class Program
{
    // Список нужен для последовательного вывода игроков.
    static List<Player> players = new List<Player>();

    // Словарь нужен для быстрого поиска по логину.
    static Dictionary<string, Player> playersByLogin =
        new Dictionary<string, Player>(StringComparer.OrdinalIgnoreCase);

    static void Main(string[] args)
    {
        try
        {
            LoadPlayers();

            Console.WriteLine($"Загружено игроков: {players.Count}");

            string choice;

            do
            {
                Console.WriteLine("\n===== ИГРОВОЙ СЕРВЕР =====");
                Console.WriteLine("1 - Подключить нового игрока");
                Console.WriteLine("2 - Отключить игрока");
                Console.WriteLine("3 - Показать всех игроков");
                Console.WriteLine("4 - Найти игрока");
                Console.WriteLine("5 - Изменить характеристики");
                Console.WriteLine("6 - Показать информацию");
                Console.WriteLine("7 - Сравнить скорость поиска");
                Console.WriteLine("0 - Выход");

                Console.Write("\nВыберите действие: ");
                choice = Console.ReadLine() ?? "";

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddPlayer();
                            break;

                        case "2":
                            DisconnectPlayer();
                            break;

                        case "3":
                            ShowAllPlayers();
                            break;

                        case "4":
                            FindPlayer();
                            break;

                        case "5":
                            ChangePlayer();
                            break;

                        case "6":
                            ShowPlayerInfo();
                            break;

                        case "7":
                            CompareSearchSpeed();
                            break;

                        case "0":
                            Console.WriteLine("Завершение работы сервера.");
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
            Console.WriteLine($"Ошибка загрузки игроков: {ex.Message}");
        }
    }

    // Загрузка игроков из файла
    static void LoadPlayers()
    {
        string filePath = Path.Combine(
            AppContext.BaseDirectory,
            "players.csv");

        if (!File.Exists(filePath))
        {
            filePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "players.csv");
        }

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                "Файл players.csv не найден.");
        }

        string[] lines = File.ReadAllLines(filePath);

        for (int i = 0; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
                continue;

            string[] parts = lines[i].Split('|');

            if (parts.Length != 4)
            {
                throw new FormatException(
                    $"Неверный формат строки {i + 1}.");
            }

            string login = parts[0].Trim();
            int level = int.Parse(parts[1]);
            int health = int.Parse(parts[2]);

            if (!bool.TryParse(parts[3], out bool isOnline))
            {
                throw new FormatException(
                    $"Неверный статус игрока в строке {i + 1}.");
            }

            Player player = new Player(
                login,
                level,
                health,
                isOnline
            );

            if (playersByLogin.ContainsKey(login))
            {
                throw new InvalidOperationException(
                    $"Повторяющийся логин: {login}");
            }

            players.Add(player);
            playersByLogin.Add(login, player);
        }
    }

    // Подключение нового игрока
    static void AddPlayer()
    {
        Console.Write("Введите логин нового игрока: ");
        string login = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(login))
            throw new ArgumentException("Логин не может быть пустым.");

        if (playersByLogin.ContainsKey(login))
            throw new InvalidOperationException("Такой логин уже существует.");

        Console.Write("Введите уровень: ");
        int level = ReadNumber();

        Console.Write("Введите здоровье: ");
        int health = ReadNumber();

        Player player = new Player(login, level, health, true);

        players.Add(player);
        playersByLogin.Add(login, player);

        Console.WriteLine("Игрок успешно подключён.");
    }

    // Отключение игрока
    static void DisconnectPlayer()
    {
        Console.Write("Введите логин игрока: ");
        string login = Console.ReadLine() ?? "";

        Player player = FindPlayerByLogin(login);

        player.Disconnect();

        Console.WriteLine("Игрок отключён.");
    }

    // Вывод всех игроков
    static void ShowAllPlayers()
    {
        if (players.Count == 0)
        {
            Console.WriteLine("Список игроков пуст.");
            return;
        }

        Console.WriteLine("\n===== СПИСОК ИГРОКОВ =====");

        foreach (Player player in players)
        {
            Console.WriteLine(
                $"{player.Login} | Уровень: {player.Level} | " +
                $"Здоровье: {player.Health} | " +
                $"Статус: {(player.IsOnline ? "В сети" : "Не в сети")}");
        }
    }

    // Поиск игрока через словарь
    static void FindPlayer()
    {
        Console.Write("Введите логин игрока: ");
        string login = Console.ReadLine() ?? "";

        Player player = FindPlayerByLogin(login);

        Console.WriteLine("Игрок найден.");
        player.ShowInfo();
    }

    // Изменение характеристик
    static void ChangePlayer()
    {
        Console.Write("Введите логин игрока: ");
        string login = Console.ReadLine() ?? "";

        Player player = FindPlayerByLogin(login);

        Console.WriteLine("\n1 - Изменить уровень");
        Console.WriteLine("2 - Изменить здоровье");

        Console.Write("Выберите характеристику: ");
        string choice = Console.ReadLine() ?? "";

        switch (choice)
        {
            case "1":
                Console.Write("Введите новый уровень: ");
                int level = ReadNumber();

                player.ChangeLevel(level);

                Console.WriteLine("Уровень изменён.");
                break;

            case "2":
                Console.Write("Введите новое здоровье: ");
                int health = ReadNumber();

                player.ChangeHealth(health);

                Console.WriteLine("Здоровье изменено.");
                break;

            default:
                Console.WriteLine("Неизвестная команда.");
                break;
        }
    }

    // Отображение информации об игроке
    static void ShowPlayerInfo()
    {
        Console.Write("Введите логин игрока: ");
        string login = Console.ReadLine() ?? "";

        Player player = FindPlayerByLogin(login);

        player.ShowInfo();
    }

    // Поиск в словаре
    static Player FindPlayerByLogin(string login)
    {
        if (string.IsNullOrWhiteSpace(login))
            throw new ArgumentException("Логин не может быть пустым.");

        if (!playersByLogin.TryGetValue(login, out Player? player))
            throw new KeyNotFoundException("Игрок не найден.");

        return player;
    }

    // Поиск в списке
    static Player? FindPlayerInList(string login)
    {
        return players.FirstOrDefault(
            player => string.Equals(
                player.Login,
                login,
                StringComparison.OrdinalIgnoreCase));
    }

    // Сравнение скорости поиска
    static void CompareSearchSpeed()
    {
        if (players.Count == 0)
        {
            Console.WriteLine("Нет игроков для проверки.");
            return;
        }

        // Берём последнего игрока, чтобы поиск в списке
        // проверял практически все элементы.
        string login = players[players.Count - 1].Login;

        const int repetitions = 10000;

        Player? result = null;

        // Прогрев перед измерением
        for (int i = 0; i < 100; i++)
        {
            result = FindPlayerInList(login);
            result = FindPlayerByLogin(login);
        }

        // Измеряем поиск в списке
        Stopwatch listWatch = Stopwatch.StartNew();

        for (int i = 0; i < repetitions; i++)
        {
            result = FindPlayerInList(login);
        }

        listWatch.Stop();

        // Измеряем поиск в словаре
        Stopwatch dictionaryWatch = Stopwatch.StartNew();

        for (int i = 0; i < repetitions; i++)
        {
            result = FindPlayerByLogin(login);
        }

        dictionaryWatch.Stop();

        GC.KeepAlive(result);

        Console.WriteLine("\n===== РЕЗУЛЬТАТЫ ИЗМЕРЕНИЯ =====");
        Console.WriteLine($"Количество игроков: {players.Count}");
        Console.WriteLine($"Количество поисков: {repetitions}");

        Console.WriteLine(
            $"Список: {listWatch.Elapsed.TotalMilliseconds:F4} мс");

        Console.WriteLine(
            $"Словарь: {dictionaryWatch.Elapsed.TotalMilliseconds:F4} мс");

        if (dictionaryWatch.ElapsedTicks > 0)
        {
            double difference =
                (double)listWatch.ElapsedTicks /
                dictionaryWatch.ElapsedTicks;

            Console.WriteLine(
                $"Словарь быстрее примерно в {difference:F2} раз.");
        }
    }

    // Безопасное чтение числа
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
