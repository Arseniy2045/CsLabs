
namespace sem_1_lab_09_rpg_character;

internal class Character
{
    // Эти характеристики задаются при создании персонажа
    // и больше не изменяются.
    private readonly string name;
    private readonly string characterClass;
    private readonly int maxHealth;
    private readonly int strength;
    private readonly int defense;

    // Остальные характеристики изменяются только методами класса.
    private int health;
    private int level;
    private int experience;
    private int gold;

    public string Name => name;
    public string CharacterClass => characterClass;
    public int MaxHealth => maxHealth;
    public int Health => health;
    public int Level => level;
    public int Experience => experience;
    public int Gold => gold;
    public int Strength => strength;
    public int Defense => defense;

    public Character(
        string name,
        string characterClass,
        int maxHealth,
        int level,
        int experience,
        int gold,
        int strength,
        int defense)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя персонажа не может быть пустым.");

        if (string.IsNullOrWhiteSpace(characterClass))
            throw new ArgumentException("Класс персонажа не может быть пустым.");

        if (maxHealth <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxHealth),
                "Максимальное здоровье должно быть больше нуля.");

        if (level < 1)
            throw new ArgumentOutOfRangeException(nameof(level),
                "Уровень должен быть не меньше 1.");

        if (experience < 0)
            throw new ArgumentOutOfRangeException(nameof(experience),
                "Опыт не может быть отрицательным.");

        if (gold < 0)
            throw new ArgumentOutOfRangeException(nameof(gold),
                "Золото не может быть отрицательным.");

        if (strength < 0)
            throw new ArgumentOutOfRangeException(nameof(strength),
                "Сила не может быть отрицательной.");

        if (defense < 0)
            throw new ArgumentOutOfRangeException(nameof(defense),
                "Защита не может быть отрицательной.");

        this.name = name;
        this.characterClass = characterClass;
        this.maxHealth = maxHealth;
        this.level = level;
        this.experience = experience;
        this.gold = gold;
        this.strength = strength;
        this.defense = defense;

        // При создании здоровье полностью восстановлено.
        health = maxHealth;
    }

    // Вывод информации о персонаже
    public void ShowInfo()
    {
        Console.WriteLine("\n===== ИНФОРМАЦИЯ О ПЕРСОНАЖЕ =====");
        Console.WriteLine($"Имя: {Name}");
        Console.WriteLine($"Класс: {CharacterClass}");
        Console.WriteLine($"Уровень: {Level}");
        Console.WriteLine($"Опыт: {Experience}");
        Console.WriteLine($"Здоровье: {Health}/{MaxHealth}");
        Console.WriteLine($"Золото: {Gold}");
        Console.WriteLine($"Сила: {Strength}");
        Console.WriteLine($"Защита: {Defense}");
    }

    // Получение урона
    public void TakeDamage(int damage)
    {
        if (damage <= 0)
            throw new ArgumentOutOfRangeException(nameof(damage),
                "Урон должен быть больше нуля.");

        if (health == 0)
            throw new InvalidOperationException(
                "Персонаж уже потерял всё здоровье.");

        health -= damage;

        if (health < 0)
            health = 0;
    }

    // Восстановление здоровья
    public void Heal(int amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount),
                "Количество лечения должно быть больше нуля.");

        if (health == maxHealth)
            throw new InvalidOperationException(
                "Здоровье уже полностью восстановлено.");

        health += amount;

        if (health > maxHealth)
            health = maxHealth;
    }

    // Получение опыта
    public void GainExperience(int amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount),
                "Количество опыта должно быть больше нуля.");

        experience = checked(experience + amount);
    }

    // Повышение уровня
    public void LevelUp()
    {
        int requiredExperience = checked(level * 100);

        if (experience < requiredExperience)
            throw new InvalidOperationException(
                $"Недостаточно опыта. Нужно: {requiredExperience}, имеется: {experience}.");

        experience -= requiredExperience;
        level = checked(level + 1);
    }

    // Получение золота
    public void AddGold(int amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount),
                "Количество золота должно быть больше нуля.");

        gold = checked(gold + amount);
    }

    // Трата золота
    public void SpendGold(int amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount),
                "Количество золота должно быть больше нуля.");

        if (amount > gold)
            throw new InvalidOperationException(
                "Недостаточно золота.");

        gold -= amount;
    }
}
