
using System;
using System.Collections.Generic;
using System.IO;

namespace sem_1_lab_08_map_editor;

public struct Position
{
    public int X;
    public int Y;

    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }
}

public enum CellType
{
    Ground,
    Wall,
    Water,
    Lava
}

public struct Cell
{
    public CellType Type;

    public Cell(CellType type)
    {
        Type = type;
    }
}

public struct Player
{
    public Position Position;

    public Player(Position position)
    {
        Position = position;
    }
}

public struct Snapshot
{
    public Cell[,] Cells;
    public Player Player;

    public Snapshot(Cell[,] cells, Player player)
    {
        Cells = cells;
        Player = player;
    }
}

public class Map
{
    private Cell[,] cells;
    private Player player;

    private Cell[,] snapshotCells;
    private Player snapshotPlayer;
    private bool hasSnapshot;

    public Dictionary<int, Snapshot> snapshots =
        new Dictionary<int, Snapshot>();

    public Player Player => player;

    public int Width { get; }
    public int Height { get; }

    // Создание новой карты
    public Map(int width, int height)
    {
        if (width <= 0 || height <= 0)
            throw new ArgumentException("Размер карты должен быть больше нуля.");

        Width = width;
        Height = height;

        cells = new Cell[height, width];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                cells[y, x] = new Cell(CellType.Ground);
            }
        }

        player = new Player(new Position(1, 1));
    }

    // Загрузка карты из файла
    public Map(string path)
    {
        string[] lines = File.ReadAllLines(path);

        if (lines.Length < 2)
            throw new FormatException("Файл карты пуст или повреждён.");

        string[] size = lines[0].Split('|');

        if (size.Length != 2 ||
            !int.TryParse(size[0], out int width) ||
            !int.TryParse(size[1], out int height))
        {
            throw new FormatException("Неверный формат размера карты.");
        }

        if (width <= 0 || height <= 0 || lines.Length != height + 1)
            throw new FormatException("Неверные размеры карты.");

        Width = width;
        Height = height;

        cells = new Cell[height, width];
        player = new Player(new Position(0, 0));

        bool playerFound = false;

        for (int y = 0; y < height; y++)
        {
            string row = lines[y + 1];

            if (row.Length != width)
                throw new FormatException("Неверная ширина строки карты.");

            for (int x = 0; x < width; x++)
            {
                char symbol = row[x];

                if (symbol == 'P')
                {
                    if (playerFound)
                        throw new FormatException("На карте несколько игроков.");

                    player = new Player(new Position(x, y));
                    cells[y, x] = new Cell(CellType.Ground);
                    playerFound = true;
                }
                else
                {
                    cells[y, x] = new Cell(ParseCell(symbol));
                }
            }
        }

        if (!playerFound)
            throw new FormatException("На карте нет игрока.");
    }

    // Отображение карты
    public void Display()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (player.Position.X == x &&
                    player.Position.Y == y)
                {
                    Console.Write('P');
                }
                else
                {
                    Console.Write(GetSymbol(cells[y, x]));
                }
            }

            Console.WriteLine();
        }
    }

    // Получение символа клетки
    public char GetSymbol(Cell cell)
    {
        switch (cell.Type)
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

    // Преобразование символа в тип клетки
    public CellType ParseCell(char symbol)
    {
        switch (symbol)
        {
            case '#':
                return CellType.Wall;

            case '.':
                return CellType.Ground;

            case 'W':
            case '~':
                return CellType.Water;

            case '^':
                return CellType.Lava;

            default:
                throw new FormatException(
                    "Неизвестный символ карты: " + symbol);
        }
    }

    // Изменение клетки
    public void ChangeCell(Position position, CellType type)
    {
        if (!IsInside(position))
        {
            Console.WriteLine("Координаты за пределами карты.");
            return;
        }

        cells[position.Y, position.X] = new Cell(type);

        Console.WriteLine("Клетка изменена.");
    }

    // Перемещение игрока
    public void MovePlayer(Position newPosition)
    {
        if (!IsInside(newPosition))
        {
            Console.WriteLine("Нельзя переместиться за пределы карты.");
            return;
        }

        if (cells[newPosition.Y, newPosition.X].Type == CellType.Wall)
        {
            Console.WriteLine("Нельзя переместиться на стену.");
            return;
        }

        player.Position = newPosition;

        Console.WriteLine("Игрок перемещён.");
    }

    // Проверка координат
    private bool IsInside(Position position)
    {
        return position.X >= 0 && position.X < Width &&
               position.Y >= 0 && position.Y < Height;
    }

    // Создание обычного снимка
    public void CreateSnapshot()
    {
        snapshotCells = (Cell[,])cells.Clone();
        snapshotPlayer = player;
        hasSnapshot = true;

        Console.WriteLine("Снимок карты создан.");
    }

    // Восстановление обычного снимка
    public void RestoreSnapshot()
    {
        if (!hasSnapshot)
        {
            Console.WriteLine("Сохранённого снимка нет.");
            return;
        }

        cells = (Cell[,])snapshotCells.Clone();
        player = snapshotPlayer;

        Console.WriteLine("Карта восстановлена.");
    }

    // Создание контрольной точки
    public void SaveCheckpoint(int id)
    {
        Cell[,] copy = (Cell[,])cells.Clone();

        snapshots[id] = new Snapshot(copy, player);

        Console.WriteLine($"Сохранение №{id} создано.");
    }

    // Загрузка контрольной точки
    public void LoadCheckpoint(int id)
    {
        if (!snapshots.ContainsKey(id))
        {
            Console.WriteLine("Такого сохранения нет.");
            return;
        }

        Snapshot snapshot = snapshots[id];

        cells = (Cell[,])snapshot.Cells.Clone();
        player = snapshot.Player;

        Console.WriteLine($"Сохранение №{id} загружено.");
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string path = Path.Combine(
                AppContext.BaseDirectory, "map.txt");

            if (!File.Exists(path))
            {
                path = Path.Combine(
                    Directory.GetCurrentDirectory(), "map.txt");
            }

            Map map;

            if (File.Exists(path))
            {
                map = new Map(path);
                Console.WriteLine("Карта загружена.");
            }
            else
            {
                Console.WriteLine("Файл map.txt не найден.");
                Console.WriteLine("Создана новая карта 10x6.");

                map = new Map(10, 6);
            }

            RunMenu(map);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
            Console.ReadLine();
        }
    }

    static void RunMenu(Map map)
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("=== Редактор карт ===");
            Console.WriteLine("1 - Показать карту");
            Console.WriteLine("2 - Изменить клетку");
            Console.WriteLine("3 - Переместить игрока");
            Console.WriteLine("4 - Создать снимок карты");
            Console.WriteLine("5 - Восстановить снимок");
            Console.WriteLine("6 - Создать контрольную точку");
            Console.WriteLine("7 - Загрузить контрольную точку");
            Console.WriteLine("0 - Выход");
            Console.Write("Выберите команду: ");

            string? input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    map.Display();
                    break;

                case "2":
                    ChangeCell(map);
                    break;

                case "3":
                    MovePlayer(map);
                    break;

                case "4":
                    map.CreateSnapshot();
                    break;

                case "5":
                    map.RestoreSnapshot();
                    break;

                case "6":
                    SaveCheckpoint(map);
                    break;

                case "7":
                    LoadCheckpoint(map);
                    break;

                case "0":
                    running = false;
                    Console.WriteLine("Выход из редактора.");
                    break;

                default:
                    Console.WriteLine("Неизвестная команда.");
                    break;
            }
        }
    }

    static void ChangeCell(Map map)
    {
        Console.Write("Введите координату X: ");
        int x = ReadInt();

        Console.Write("Введите координату Y: ");
        int y = ReadInt();

        Console.WriteLine("Выберите тип клетки:");
        Console.WriteLine("1 - Земля");
        Console.WriteLine("2 - Стена");
        Console.WriteLine("3 - Вода");
        Console.WriteLine("4 - Лава");
        Console.Write("Ваш выбор: ");

        int choice = ReadInt();

        CellType type;

        switch (choice)
        {
            case 1:
                type = CellType.Ground;
                break;

            case 2:
                type = CellType.Wall;
                break;

            case 3:
                type = CellType.Water;
                break;

            case 4:
                type = CellType.Lava;
                break;

            default:
                Console.WriteLine("Неверный тип клетки.");
                return;
        }

        map.ChangeCell(new Position(x, y), type);
    }

    static void MovePlayer(Map map)
    {
        Console.Write("Введите новые координаты X: ");
        int x = ReadInt();

        Console.Write("Введите новые координаты Y: ");
        int y = ReadInt();

        map.MovePlayer(new Position(x, y));
    }

    static void SaveCheckpoint(Map map)
    {
        Console.Write("Введите номер контрольной точки: ");
        int id = ReadInt();

        map.SaveCheckpoint(id);
    }

    static void LoadCheckpoint(Map map)
    {
        Console.Write("Введите номер контрольной точки: ");
        int id = ReadInt();

        map.LoadCheckpoint(id);
    }

    static int ReadInt()
    {
        while (true)
        {
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int number))
                return number;

            Console.Write("Введите целое число: ");
        }
    }
}
