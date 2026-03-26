using PseudoOSCons.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PseudoOSCons
{
    public static class Program
    {
        public static string envType = "local";
        public static string currentDir = Environment.CurrentDirectory;

        public static int currentVersion = 1;
        public static int sdkVersion = 1;

        public static bool isStableRelease = false;

        // Состояние процесса создания Pseudo-OS
        public static bool isInitialized = false;
        public static bool isBaseCreated = false;
        public static bool isApplied = false;
        public static string osName = "";
        public static bool isRunning = false;

        public static void Main()
        {
            Styles.NormalText("Welcome to FabX PseudoOS Construct!");
            Styles.NormalText("Type \"fabx -help\" to check more commands.");
            Styles.PlayStartup();
            while (true)
            {
                UpdateTerminal();
            }
        }

        public static void UpdateTerminal()
        {
            Console.Write($"{currentDir} $ {envType} >> ");
            string input = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(input))
                return;

            // Обработка команды с аргументами
            if (input.StartsWith("fabx -name", StringComparison.OrdinalIgnoreCase))
            {
                Commands.NameOS(input);
                return;
            }

            if (input.StartsWith("fabx -run", StringComparison.OrdinalIgnoreCase))
            {
                Commands.RunOS(input);
                return;
            }

            switch (input.ToLower())
            {
                default:
                    Styles.Error($"{input}: Unknown command");
                    Console.Beep(400, 200);
                    Console.Beep(200, 200);
                    break;

                case "fabx":
                    Console.Clear();
                    break;

                case "fabx -help":
                    Commands.ShowHelp();
                    break;

                case "fabx -exit":
                case "exit":
                    if (Program.isRunning)
                    {
                        Styles.Error("Please stop your OS first using 'fabx -stop'");
                        break;
                    }
                    Styles.NormalText("Goodbye!");
                    Environment.Exit(0);
                    break;

                case "fabx -clear":
                case "clear":
                    Console.Clear();
                    break;

                case "fabx -init":
                    Commands.InitializeEnvironment();
                    break;

                case "fabx -base --none":
                    Commands.CreateBase();
                    break;

                case "fabx -apply":
                    Commands.ApplyChanges();
                    break;

                case "fabx -stop":
                    Commands.StopOS();
                    break;
            }
        }
    }
}