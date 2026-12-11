
using System.Numerics;
using System.Text;

namespace sem_1_lab_12_game_world;

internal class World
{
    private readonly char[,] terrain;
    private readonly GameObject?[,] objects;

    public int Width { get; }
    public int Height { get; }
    public Player Player { get; }

    private World(int width, int height)
    {
        Width = width;
        Height = height;

        terrain = new char[height, width];
        objects = new GameObject?[height, width];
        Player = new Player();
    }

    public static World Load(string path)
    {
        string[] lines = File.ReadAllLines(path);

        string[] size = lines[0].Split('|');
        int width = int.Parse(size[0]);
        int height = int.Parse(size[1]);

        if (lines.Length != height + 1)
            throw new FormatException("Неверное количество строк карты.");

        var world = new World(width, height);

        for (int y = 0; y < height; y++)
        {
            string row = lines[y + 1];

            if (row.Length != width)
                throw new FormatException("Неверная ширина строки карты.");

            for (int x = 0; x < width; x++)
            {
                char symbol = row[x];

                switch (symbol)
                {
                    case '#':
                    case '.':
                        world.terrain[y, x] = symbol;
                        break;

                    case 'P':
                        world.terrain[y, x] = '.';
                        break;

                    case 'M':
                        world.terrain[y, x] = '.';
                        world.objects[y, x] = new Monster(x, y);
                        break;

                    case 'F':
                        world.terrain[y, x] = '.';
                        world.objects[y, x] = new Campfire(x, y);
                        break;

                    case 'C':
                        world.terrain[y, x] = '.';
                        world.objects[y, x] = new Chest(x, y);
                        break;

                    default:
                        throw new FormatException(
                            $"Неизвестный символ карты: {symbol}");
                }

                if (symbol == 'P')
                {
                    // Координаты игрока запоминаются отдельно.
                    world.playerX = x;
                    world.playerY = y;
                }
            }
        }

        return world;
    }

    private int playerX;
    private int playerY;

    public GameObject? FindAt(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
            return null;

        return objects[y, x];
    }

    public IReadOnlyList<string> GetMapRows()
    {
        var rows = new List<string>();

        for (int y = 0; y < Height; y++)
        {
            var row = new StringBuilder();

            for (int x = 0; x < Width; x++)
            {
                if (x == playerX && y == playerY)
                {
                    row.Append('P');
                }
                else if (objects[y, x] != null)
                {
                    row.Append(objects[y, x]!.MapSymbol);
                }
                else
                {
                    row.Append(terrain[y, x]);
                }
            }

            rows.Add(row.ToString());
        }

        return rows;
    }
}
