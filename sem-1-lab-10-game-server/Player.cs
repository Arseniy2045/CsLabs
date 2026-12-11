
namespace sem_1_lab_10_game_server;

internal class Player
{
    private readonly string login;
    private int level;
    private int health;
    private bool isOnline;

    public string Login => login;
    public int Level => level;
    public int Health => health;
    public bool IsOnline => isOnline;

    public Player(string login, int level, int health, bool isOnline)
    {
        if (string.IsNullOrWhiteSpace(login))
            throw new ArgumentException("Логин не может быть пустым.");

        if (level < 1)
            throw new ArgumentOutOfRangeException(nameof(level),
                "Уровень должен быть не меньше 1.");

        if (health < 0)
            throw new ArgumentOutOfRangeException(nameof(health),
                "Здоровье не может быть отрицательным.");

        this.login = login;
        this.level = level;
        this.health = health;
        this.isOnline = isOnline;
    }

    public void Connect()
    {
        if (isOnline)
            throw new InvalidOperationException("Игрок уже в сети.");

        isOnline = true;
    }

    public void Disconnect()
    {
        if (!isOnline)
            throw new InvalidOperationException("Игрок уже не в сети.");

        isOnline = false;
    }

    public void ChangeLevel(int newLevel)
    {
        if (newLevel < 1)
            throw new ArgumentOutOfRangeException(nameof(newLevel),
                "Уровень должен быть не меньше 1.");

        level = newLevel;
    }

    public void ChangeHealth(int newHealth)
    {
        if (newHealth < 0)
            throw new ArgumentOutOfRangeException(nameof(newHealth),
                "Здоровье не может быть отрицательным.");

        health = newHealth;
    }

    public void ShowInfo()
    {
        Console.WriteLine("\n===== ИНФОРМАЦИЯ ОБ ИГРОКЕ =====");
        Console.WriteLine($"Логин: {Login}");
        Console.WriteLine($"Уровень: {Level}");
        Console.WriteLine($"Здоровье: {Health}");
        Console.WriteLine($"Статус: {(IsOnline ? "В сети" : "Не в сети")}");
    }
}
