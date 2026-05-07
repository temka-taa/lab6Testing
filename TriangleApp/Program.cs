using Serilog;
using System;

namespace TriangleApp 
{
    class Program 
    {
        static void Main(String[] args)
        {
            string template = "{Timestamp:HH:mm:ss} | [{Level:u3}] | {Message:lj}{NewLine}{Exception}";
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console(outputTemplate: template)
                .WriteTo.File("logs/file_.txt", outputTemplate: template, rollingInterval: RollingInterval.Day)
                .CreateLogger();
            Log.Information("приложение запущено для выхода введите exit");

            while (true)
            {
                Console.WriteLine("\nвведите длины трёх сторон (через пробел или по отдельности):");
                Console.Write("сторона A: ");
                string inputA = Console.ReadLine();
                if (inputA == "exit") break;

                Console.Write("сторона B: ");
                string inputB = Console.ReadLine();
                if (inputB == "exit") break;

                Console.Write("сторона C: ");
                string inputC = Console.ReadLine();
                if (inputC == "exit") break;
                var result = TriangleCalculator.ProcessTriangle(inputA, inputB, inputC);

                string type = result.type;
                int x1 = result.x1, y1 = result.y1;
                int x2 = result.x2, y2 = result.y2;
                int x3 = result.x3, y3 = result.y3;

                Console.WriteLine("тип треугольника: " + type);
                Console.WriteLine("координаты вершин:");
                Console.WriteLine("вершина 1: (" + x1 + ", " + y1 + ")");
                Console.WriteLine("вершина 2: (" + x2 + ", " + y2 + ")");
                Console.WriteLine("вершина 3: (" + x3 + ", " + y3 + ")");
                Console.WriteLine();

                
            }
        }
    }
}
