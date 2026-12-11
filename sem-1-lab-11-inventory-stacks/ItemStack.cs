
namespace sem_1_lab_11_inventory_stacks;

internal class ItemStack
{
    private readonly string item;
    private readonly int maxCount;
    private int count;

    public string Item => item;
    public int Count => count;
    public int MaxCount => maxCount;

    public ItemStack(string item, int count)
    {
        if (string.IsNullOrWhiteSpace(item))
            throw new ArgumentException("Название предмета не может быть пустым.");

        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count),
                "Количество предметов должно быть больше нуля.");

        this.item = item;
        maxCount = GetMaxCount(item);

        if (count > maxCount)
            throw new ArgumentOutOfRangeException(nameof(count),
                $"Максимальный размер стопки {item}: {maxCount}.");

        this.count = count;
    }

    // Максимальный размер стопки для разных предметов
    private static int GetMaxCount(string item)
    {
        return item.ToLowerInvariant() switch
        {
            "камень" => 999,
            "факел" => 99,
            "дерево" => 999,
            "железный слиток" => 999,
            _ => 999
        };
    }

    // Объединение двух стопок
    public static ItemStack operator +(ItemStack first, ItemStack second)
    {
        if (first.item != second.item)
            throw new InvalidOperationException(
                "Нельзя объединить разные предметы.");

        int newCount = checked(first.count + second.count);

        if (newCount > first.maxCount)
            throw new InvalidOperationException(
                "Размер стопки превышает допустимый максимум. Используйте SplitWithOverflow.");

        return new ItemStack(first.item, newCount);
    }

    // Разделение стопки на равные части
    public static List<ItemStack> operator /(ItemStack stack, int parts)
    {
        if (parts <= 0)
            throw new ArgumentOutOfRangeException(nameof(parts),
                "Количество частей должно быть больше нуля.");

        if (parts > stack.count)
            throw new InvalidOperationException(
                "Нельзя разделить стопку на большее количество частей, чем предметов.");

        List<ItemStack> result = new List<ItemStack>();

        int baseCount = stack.count / parts;
        int remainder = stack.count % parts;

        for (int i = 0; i < parts; i++)
        {
            int currentCount = baseCount;

            if (i < remainder)
                currentCount++;

            result.Add(new ItemStack(stack.item, currentCount));
        }

        return result;
    }

    // Объединение с автоматическим распределением остатка
    public List<ItemStack> SplitWithOverflow(ItemStack other)
    {
        if (item != other.item)
            throw new InvalidOperationException(
                "Нельзя объединить разные предметы.");

        int totalCount = checked(count + other.count);

        List<ItemStack> result = new List<ItemStack>();

        while (totalCount > 0)
        {
            int currentCount = Math.Min(totalCount, maxCount);

            result.Add(new ItemStack(item, currentCount));

            totalCount -= currentCount;
        }

        return result;
    }

    // Сравнение стопок
    public static bool operator ==(ItemStack? first, ItemStack? second)
    {
        if (ReferenceEquals(first, second))
            return true;

        if (first is null || second is null)
            return false;

        return first.item == second.item &&
               first.count == second.count;
    }

    public static bool operator !=(ItemStack? first, ItemStack? second)
    {
        return !(first == second);
    }

    public override bool Equals(object? obj)
    {
        return obj is ItemStack other && this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(item, count);
    }

    // Информация о стопке
    public override string ToString()
    {
        return $"{item} x{count} (максимум {maxCount})";
    }

    public void ShowInfo()
    {
        Console.WriteLine("\n===== ИНФОРМАЦИЯ О СТОПКЕ =====");
        Console.WriteLine($"Предмет: {item}");
        Console.WriteLine($"Количество: {count}");
        Console.WriteLine($"Максимальный размер: {maxCount}");
    }
}
