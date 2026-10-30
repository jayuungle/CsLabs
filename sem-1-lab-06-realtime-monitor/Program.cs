using System;

namespace ServerRealtimeMonitor
{
    public class Monitor
    {
        public static string RenderGraph(double[] historyValues)
        {
            char[] graph = new char[20];

            for (int i = 0; i < graph.Length; i++)
            {
                graph[i] = '.';
            }

            int count = historyValues.Length;
            if (count > 20)
            {
                count = 20;
            }

            int graphIndex = 19;
            int historyIndex = historyValues.Length - 1;

            for (int i = 0; i < count; i++)
            {
                if (historyValues[historyIndex] > 0)
                {
                    graph[graphIndex] = '#';
                }

                graphIndex--;
                historyIndex--;
            }

            return new string(graph);
        }

        public static string RenderGraph(int[] historyValues)
        {
            double[] doubleValues = new double[historyValues.Length];
            for (int i = 0; i < historyValues.Length; i++)
            {
                doubleValues[i] = historyValues[i];
            }
            return RenderGraph(doubleValues);
        }
    }

    public class Program
    {
        private const int HistorySize = 20;

        private static double[] cpuHistory = new double[HistorySize];
        private static double[] ramHistory = new double[HistorySize];
        private static double[] tempHistory = new double[HistorySize];

        public static void Main()
        {
            Console.Clear();

            ServerMonitor monitor = new ServerMonitor();
            monitor.DataReceived += OnDataReceived;
            monitor.Start();

            Console.ReadLine();
            monitor.Stop();
        }

        private static void OnDataReceived(double cpu, double ram, double temperature)
        {
            try
            {
                UpdateHistory(cpuHistory, cpu);
                UpdateHistory(ramHistory, ram);
                UpdateHistory(tempHistory, temperature);

                Console.SetCursorPosition(0, 0);

                Console.WriteLine("Мониторинг сервера...".PadRight(50));
                Console.WriteLine($"Текущие: CPU {cpu}% | RAM {ram}% | Temp {temperature}°C".PadRight(50));
                Console.WriteLine("".PadRight(50));

                string cpuGraph = Monitor.RenderGraph(cpuHistory);
                string ramGraph = Monitor.RenderGraph(ramHistory);
                string tempGraph = Monitor.RenderGraph(tempHistory);

                Console.WriteLine($"CPU  | {cpuGraph} | {(int)Math.Round(cpu)}%".PadRight(50));
                Console.WriteLine($"RAM  | {ramGraph} | {(int)Math.Round(ram)}%".PadRight(50));
                Console.WriteLine($"Temp | {tempGraph} | {(int)Math.Round(temperature)}°C".PadRight(50));
                
                Console.WriteLine("".PadRight(50));
                Console.WriteLine("[Enter для выхода]".PadRight(50));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        public static void UpdateHistory(double[] history, double newValue)
        {
            for (int i = 0; i < history.Length - 1; i++)
            {
                history[i] = history[i + 1];
            }
            history[history.Length - 1] = newValue;
        }
    }
}