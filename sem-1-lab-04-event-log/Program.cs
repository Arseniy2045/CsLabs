
using System;
using System.IO;
using System.Collections.Generic;

namespace sem_1_lab_04_event_log
{
    public class Program
    {
        static void Main(string[] args)
        {
            string[] lines = File.ReadAllLines("event_server.log");

            LogEntry[] entries = ParseLog(lines);

            Console.WriteLine(GetServerStatus(entries));
            Console.WriteLine("Ошибок: " + CountByLevel(entries, "Error"));

            LogEntry[] errors = FilterByLevel(entries, "Error");
            LogEntry[] server = FilterByCategory(entries, "Server");
            LogEntry[] date = FilterByDate(entries, new DateTime(2026, 9, 2));
            LogEntry[] search = Search(entries, "сервер");

            Console.WriteLine("Записей Error: " + errors.Length);
            Console.WriteLine("Записей Server: " + server.Length);
            Console.WriteLine("Записей за 2 сентября: " + date.Length);
            Console.WriteLine("Результатов поиска: " + search.Length);

            ExportFiltered("filtered_errors.log", errors);
        }

        public static LogEntry[] ParseLog(string[] lines)
        {
            LogEntry[] entries = new LogEntry[lines.Length];

            for (int i = 0; i < lines.Length; i++)
            {
                LogEntry entry = new LogEntry();

                entry.Timestamp = DateTime.Parse(lines[i].Substring(0, 23));

                int first = lines[i].IndexOf('[');
                int second = lines[i].IndexOf(']', first);
                int third = lines[i].IndexOf('[', second);
                int fourth = lines[i].IndexOf(']', third);

                entry.Level = lines[i].Substring(first + 1, second - first - 1);
                entry.Category = lines[i].Substring(third + 1, fourth - third - 1);
                entry.Message = lines[i].Substring(fourth + 2);

                entries[i] = entry;
            }

            return entries;
        }

        public static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
        {
            List<LogEntry> result = new List<LogEntry>();

            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].Timestamp.Date == date.Date)
                    result.Add(entries[i]);
            }

            return result.ToArray();
        }

        public static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
        {
            List<LogEntry> result = new List<LogEntry>();

            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].Level == level)
                    result.Add(entries[i]);
            }

            return result.ToArray();
        }

        public static LogEntry[] FilterByCategory(LogEntry[] entries, string category)
        {
            List<LogEntry> result = new List<LogEntry>();

            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].Category == category)
                    result.Add(entries[i]);
            }

            return result.ToArray();
        }

        public static LogEntry[] Search(LogEntry[] entries, string text)
        {
            List<LogEntry> result = new List<LogEntry>();

            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].Message.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
                    result.Add(entries[i]);
            }

            return result.ToArray();
        }

        public static int CountByLevel(LogEntry[] entries, string level)
        {
            int count = 0;

            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].Level == level)
                    count++;
            }

            return count;
        }

        public static string GetServerStatus(LogEntry[] entries)
        {
            bool hasErrors = false;

            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].Level == "Fatal" && entries[i].Category == "Server")
                    return "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен";

                if (entries[i].Level == "Error")
                    hasErrors = true;
            }

            if (hasErrors)
                return "Есть ошибки: требуется проверка";

            return "Сервер работает штатно";
        }

        public static void ExportFiltered(string path, LogEntry[] entries)
        {
            StreamWriter writer = new StreamWriter(path);

            for (int i = 0; i < entries.Length; i++)
            {
                writer.WriteLine(
                    entries[i].Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff")
                    + " [" + entries[i].Level + "]"
                    + "[" + entries[i].Category + "] "
                    + entries[i].Message
                );
            }

            writer.Close();
        }
    }

    public class LogEntry
    {
        public DateTime Timestamp;
        public string Level = "";
        public string Category = "";
        public string Message = "";
    }
}
