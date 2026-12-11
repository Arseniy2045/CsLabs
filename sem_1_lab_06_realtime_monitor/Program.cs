
using System;

namespace sem_1_lab_06_realtime_monitor
{
    public class Program
    {
        static double[] CPU = new double[20];
        static double[] RAM = new double[20];
        static double[] TEMP = new double[20];

        private static int count = 0;

        static void Main(string[] args)
        {
            var monitor = new ServerMonitor();

            monitor.DataReceived += OnDataReceived;

            Console.WriteLine("Мониторинг запущен.");
            Console.WriteLine("Нажмите Enter для завершения.");

            monitor.Start();

            Console.ReadLine();

            monitor.Stop();
            monitor.DataReceived -= OnDataReceived;

            Console.WriteLine("Мониторинг завершён.");
        }

        public static string CreateBar(double value)
        {
            int filled = (int)Math.Round(value / 5);

            if (filled < 0)
                filled = 0;

            if (filled > 20)
                filled = 20;

            int dots = 20 - filled;

            return new string('#', filled) +
                   new string('.', dots);
        }

        public static string TemperatureBar(double temperature)
        {
            int filled = (int)Math.Round(
                ((temperature - 30) / 65) * 20);

            if (filled < 0)
                filled = 0;

            if (filled > 20)
                filled = 20;

            int dots = 20 - filled;

            return new string('#', filled) +
                   new string('.', dots);
        }

        public static void OnDataReceived(
            double cpu,
            double ram,
            double temperature)
        {
            if (count < 20)
            {
                CPU[count] = cpu;
                RAM[count] = ram;
                TEMP[count] = temperature;

                count++;
            }
            else
            {
                for (int i = 0; i < 19; i++)
                {
                    CPU[i] = CPU[i + 1];
                    RAM[i] = RAM[i + 1];
                    TEMP[i] = TEMP[i + 1];
                }

                CPU[19] = cpu;
                RAM[19] = ram;
                TEMP[19] = temperature;
            }

            Console.Clear();

            Console.WriteLine("МОНИТОРИНГ СЕРВЕРА");
            Console.WriteLine("Нажмите Enter для завершения.\n");

            Console.WriteLine($"CPU: {cpu}%");
            Console.WriteLine($"RAM: {ram}%");
            Console.WriteLine($"Temperature: {temperature} °C\n");

            Console.WriteLine("ГРАФИКИ (20 символов)");
            Console.WriteLine($"CPU:         {CreateBar(cpu)}");
            Console.WriteLine($"RAM:         {CreateBar(ram)}");
            Console.WriteLine($"Temperature: {TemperatureBar(temperature)}");

            DrawGraph(CPU, "CPU (%)", 100, 5, 5);
            DrawGraph(RAM, "RAM (%)", 100, 5, 5);
            DrawGraph(TEMP, "Temperature (°C)", 95, 30, 5);
        }

        public static void DrawGraph(
            double[] data,
            string title,
            int maxLevel,
            int minLevel,
            int step)
        {
            Console.WriteLine($"\nИстория {title}:");

            for (int level = maxLevel;
                 level >= minLevel;
                 level -= step)
            {
                Console.Write($"{level,3} | ");

                for (int i = 0; i < count; i++)
                {
                    if (Math.Round(data[i]) >= level)
                    {
                        Console.Write('#');
                    }
                    else
                    {
                        Console.Write('.');
                    }
                }

                Console.WriteLine();
            }

            Console.Write("    +");

            for (int i = 0; i < count; i++)
            {
                Console.Write('-');
            }

            Console.WriteLine();
        }
    }
}
