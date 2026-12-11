
using System.Numerics;

namespace sem_1_lab_12_game_world;

internal abstract class GameObject
{
    public int X { get; }
    public int Y { get; }

    protected GameObject(int x, int y)
    {
        X = x;
        Y = y;
    }

    public abstract char MapSymbol { get; }

    public abstract string Interact(Player player);
}

internal sealed class Monster : GameObject
{
    public override char MapSymbol => 'M';

    public Monster(int x, int y) : base(x, y)
    {
    }

    public override string Interact(Player player)
    {
        bool wasAlive = player.Health > 0;

        player.TakeDamage(10);

        if (!wasAlive)
            return $"Монстр атаковал. Здоровье: {player.Health}.";

        return $"Монстр нанёс 10 урона. Здоровье: {player.Health}.";
    }
}

internal sealed class Campfire : GameObject
{
    public override char MapSymbol => 'F';

    public Campfire(int x, int y) : base(x, y)
    {
    }

    public override string Interact(Player player)
    {
        int oldHealth = player.Health;
        player.Heal(5);

        if (oldHealth == player.Health)
            return "У игрока уже полное здоровье.";

        return $"Костёр восстановил {player.Health - oldHealth} здоровья. " +
               $"Здоровье: {player.Health}.";
    }
}

internal sealed class Chest : GameObject
{
    private bool isOpened;

    public override char MapSymbol => isOpened ? 'c' : 'C';

    public Chest(int x, int y) : base(x, y)
    {
    }

    public override string Interact(Player player)
    {
        if (isOpened)
            return "Сундук уже открыт.";

        isOpened = true;
        return "Сундук открыт.";
    }
}
