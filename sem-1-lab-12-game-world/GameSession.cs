
using System.Text;
using GameReplay;

namespace sem_1_lab_12_game_world;

internal class GameSession : IReplaySession
{
    private readonly World world;
    private readonly List<(int X, int Y)> targets;
    private readonly StringBuilder log;

    private int completedSteps;
    private ReplayCell? lastTarget;
    private bool logSaved;

    public GameSession(string worldPath, string interactionsPath)
    {
        world = World.Load(worldPath);
        targets = LoadInteractions(interactionsPath);
        log = new StringBuilder();

        completedSteps = 0;
        lastTarget = null;
        logSaved = false;
    }

    private static List<(int X, int Y)> LoadInteractions(string path)
    {
        var result = new List<(int X, int Y)>();

        foreach (string line in File.ReadAllLines(path))
        {
            string[] parts = line.Split('|');

            int x = int.Parse(parts[0]);
            int y = int.Parse(parts[1]);

            result.Add((x, y));
        }

        return result;
    }

    public ReplayFrame GetFrame()
    {
        return new ReplayFrame(
            world.GetMapRows(),
            world.Player.Health,
            completedSteps,
            targets.Count,
            lastTarget,
            log.ToString());
    }

    public void Step()
    {
        if (completedSteps >= targets.Count)
            return;

        var target = targets[completedSteps];

        int x = target.X;
        int y = target.Y;

        lastTarget = new ReplayCell(x, y);

        GameObject? gameObject = world.FindAt(x, y);

        string message;

        if (gameObject == null)
        {
            message = "Объект для взаимодействия отсутствует.";
        }
        else
        {
            message = gameObject.Interact(world.Player);
        }

        completedSteps++;

        log.AppendGameEvent(completedSteps, x, y, message);

        if (completedSteps == targets.Count)
        {
            log.AppendLine($"Итоговое здоровье: {world.Player.Health}.");
            SaveLog();
        }
    }

    private void SaveLog()
    {
        if (logSaved)
            return;

        string path = Path.Combine(
            Directory.GetCurrentDirectory(),
            "game.log");

        File.WriteAllText(path, log.ToString(), Encoding.UTF8);

        logSaved = true;
    }
}
