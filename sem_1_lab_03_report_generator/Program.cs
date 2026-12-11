using System;
using System.IO;
using System.Globalization;

namespace sem_1_lab_03_report_generator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] lines = File.ReadAllLines("event_server.log");

            DateTime eventDate = GetEventDate(lines);
            string winner = GetWinner(lines);
            int winnerPoints = GetWinnerPoints(lines, winner);
            string eventItem = GetEventItem(lines, winner);
            string consolationReward = GetConsalationReward(lines);
            int warnings = GetWarnings(lines);
            int errors = GetErrors(lines);

            Console.WriteLine("# Итоги события: Восстание Ледяного Пламени");
            Console.WriteLine(eventDate.ToString("Дата: dd.MM.yyyy"));
            Console.WriteLine("Победитель: " + winner);
            Console.WriteLine("Очки победителя: " + winnerPoints);
            Console.WriteLine("Ивентовый предмет: " + eventItem);
            Console.WriteLine("Утешительная награда: " + consolationReward);
            Console.WriteLine("Предупреждений во время события: " + warnings);
            Console.WriteLine("Ошибок во время события: " + errors);
        }

        static DateTime GetEventDate(string[] lines)
        {
            bool isEventRunning = false;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];

                if (line.Contains("Событие началось:"))
                {
                    isEventRunning = true;

                    string dateText = line.Substring(0, 23);
                    return DateTime.ParseExact(
                        dateText,
                        "yyyy-MM-dd HH:mm:ss.fff",
                        CultureInfo.InvariantCulture
                    );
                }

                if (line.Contains("Событие \"Восстание Ледяного Пламени\" закрыто"))
                    isEventRunning = false;
            }

            return DateTime.MinValue;
        }

        static string GetWinner(string[] lines)
        {
            bool isEventRunning = false;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];

                if (line.Contains("Событие началось:"))
                    isEventRunning = true;

                if (isEventRunning && line.Contains("объявлены победителями события"))
                {
                    int messageStart = line.IndexOf("] ") + 2;
                    int winnerEnd = line.IndexOf(" объявлены победителями");

                    return line.Substring(messageStart, winnerEnd - messageStart);
                }

                if (line.Contains("Событие \"Восстание Ледяного Пламени\" закрыто"))
                    isEventRunning = false;
            }

            return null;
        }

        static int GetWinnerPoints(string[] lines, string winner)
        {
            bool isEventRunning = false;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];

                if (line.Contains("Событие началось:"))
                    isEventRunning = true;

                if (isEventRunning && line.Contains(winner + " получили "))
                {
                    string startText = winner + " получили ";
                    int start = line.IndexOf(startText) + startText.Length;
                    int end = line.IndexOf(" очков", start);

                    return int.Parse(line.Substring(start, end - start));
                }

                if (line.Contains("Событие \"Восстание Ледяного Пламени\" закрыто"))
                    isEventRunning = false;
            }

            return 0;
        }

        static string GetEventItem(string[] lines, string winner)
        {
            bool isEventRunning = false;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];

                if (line.Contains("Событие началось:"))
                    isEventRunning = true;

                string itemText = winner + " получили ивентовый предмет:";

                if (isEventRunning && line.Contains(itemText))
                {
                    int start = line.IndexOf(itemText) + itemText.Length;
                    return line.Substring(start).Trim();
                }

                if (line.Contains("Событие \"Восстание Ледяного Пламени\" закрыто"))
                    isEventRunning = false;
            }

            return null;
        }

        static string GetConsalationReward(string[] lines)
        {
            bool isEventRunning = false;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];

                if (line.Contains("Событие началось:"))
                    isEventRunning = true;

                if (isEventRunning && line.Contains("утешительную награду:"))
                {
                    int messageStart = line.IndexOf("] ") + 2;
                    int clanEnd = line.IndexOf(" получили утешительную награду:");

                    string clan = line.Substring(
                        messageStart,
                        clanEnd - messageStart
                    );

                    int rewardStart = line.IndexOf("утешительную награду:") +
                                      "утешительную награду:".Length;

                    int rewardEnd = line.IndexOf(" очков", rewardStart);

                    string reward = line.Substring(
                        rewardStart,
                        rewardEnd - rewardStart
                    ).Trim();

                    return clan + ": " + reward + " очков";
                }

                if (line.Contains("Событие \"Восстание Ледяного Пламени\" закрыто"))
                    isEventRunning = false;
            }

            return null;
        }

        static int GetWarnings(string[] lines)
        {
            int warnings = 0;
            bool isEventRunning = false;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];

                if (line.Contains("Событие началось:"))
                    isEventRunning = true;

                if (isEventRunning && line.Contains("[Warning]"))
                    warnings++;

                if (line.Contains("Событие \"Восстание Ледяного Пламени\" закрыто"))
                    isEventRunning = false;
            }

            return warnings;
        }

        static int GetErrors(string[] lines)
        {
            int errors = 0;
            bool isEventRunning = false;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];

                if (line.Contains("Событие началось:"))
                    isEventRunning = true;

                if (isEventRunning && line.Contains("[Error]"))
                    errors++;

                if (line.Contains("Событие \"Восстание Ледяного Пламени\" закрыто"))
                    isEventRunning = false;
            }

            return errors;
        }
    }
}