
namespace sem_1_lab_12_game_world;

internal class Player
{
    private const int MaxHealth = 30;
    private int health;

    public int Health => health;

    public Player()
    {
        health = MaxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (damage < 0)
            throw new ArgumentOutOfRangeException(nameof(damage));

        health = Math.Max(0, health - damage);
    }

    public void Heal(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        health = Math.Min(MaxHealth, health + amount);
    }
}
