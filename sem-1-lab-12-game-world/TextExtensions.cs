
using System.Text;

namespace sem_1_lab_12_game_world;

internal static class TextExtensions
{
    public static void AppendGameEvent(
        this StringBuilder builder,
        int step,
        int x,
        int y,
        string message)
    {
        builder.AppendLine(
            $"Ход {step} | ({x}, {y}) | {message}");
    }
}
