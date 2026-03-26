using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PseudoOSCons.Resources
{
    public static class Commands
    {
        public static void ShowHelp()
        {
            Console.Beep(800, 150);
            Styles.Info("How to create Pseudo-OS");
            Console.WriteLine();
            Console.WriteLine("       I. Initialize Environment: \"fabx -init\"");
            Console.WriteLine("       II. Create a base with none custom changes: \"fabx -base --none\"");
            Console.WriteLine("       III. Apply Changes: \"fabx -apply\"");
            Console.WriteLine("       IV. Name your OS: \"fabx -name 'ur nameOS'\"");
            Console.WriteLine("       V. Done! We created our environment. But we don't run this...");
            Styles.NormalText("RUNNING OUR OS");
            Console.WriteLine("       VI. Type this: \"fabx -run 'ur nameOS'\"");
            Console.WriteLine("       VII. Wait about 3-5 seconds");
            Console.WriteLine("       VIII. We did it!");
            Console.WriteLine();
            Styles.Info("Additional Commands:");
            Console.WriteLine("       - \"fabx -stop\" - Stop running OS");
            Console.WriteLine("       - \"fabx -clear\" - Clear screen");
            Console.WriteLine("       - \"fabx -exit\" - Exit program");
            Console.WriteLine();

            // Показываем текущий статус
            Styles.Info("Current Status:");
            Console.WriteLine($"       Environment: {(Program.isInitialized ? "✓ Initialized" : "✗ Not initialized")}");
            Console.WriteLine($"       Base: {(Program.isBaseCreated ? "✓ Created" : "✗ Not created")}");
            Console.WriteLine($"       Applied: {(Program.isApplied ? "✓ Applied" : "✗ Not applied")}");
            Console.WriteLine($"       OS Name: {(string.IsNullOrEmpty(Program.osName) ? "✗ Not named" : $"✓ {Program.osName}")}");
            Console.WriteLine($"       Running: {(Program.isRunning ? "✓ Yes" : "✗ No")}");
        }

        public static void InitializeEnvironment()
        {
            if (Program.isInitialized)
            {
                Styles.Error("Environment is already initialized!");
                return;
            }

            try
            {
                Styles.Info("Initializing Pseudo-OS environment...");
                Console.Beep(400, 100);

                // Создаем структуру директорий
                string pseudoOSDir = Path.Combine(Program.currentDir, ".pseudoos");
                string configDir = Path.Combine(pseudoOSDir, "config");
                string tempDir = Path.Combine(pseudoOSDir, "temp");
                string envDir = Path.Combine(pseudoOSDir, "environments", Program.envType);
                string osDir = Path.Combine(pseudoOSDir, "os_images");

                Directory.CreateDirectory(pseudoOSDir);
                Directory.CreateDirectory(configDir);
                Directory.CreateDirectory(tempDir);
                Directory.CreateDirectory(envDir);
                Directory.CreateDirectory(osDir);

                // Создаем конфигурационный файл
                string configFile = Path.Combine(configDir, "config.json");
                string initialConfig = @$"{{
    ""version"": {Program.currentVersion},
    ""sdkVersion"": {Program.sdkVersion},
    ""environment"": ""{Program.envType}"",
    ""isStable"": {Program.isStableRelease.ToString().ToLower()},
    ""initialized"": ""{DateTime.Now}""
}}";

                File.WriteAllText(configFile, initialConfig);

                // Создаем файл состояния
                string stateFile = Path.Combine(pseudoOSDir, "state.txt");
                File.WriteAllText(stateFile, $"Initialized: {DateTime.Now}\nEnvironment: {Program.envType}");

                Program.isInitialized = true;

                Console.Beep(800, 200);
                Styles.NormalText("Environment initialized successfully!");
                Styles.Info($"Created directory: {pseudoOSDir}");
            }
            catch (Exception ex)
            {
                Styles.Error($"Failed to initialize environment: {ex.Message}");
                Console.Beep(200, 500);
            }
        }

        public static void CreateBase()
        {
            if (!Program.isInitialized)
            {
                Styles.Error("Please initialize environment first using 'fabx -init'");
                Console.Beep(400, 200);
                return;
            }

            if (Program.isBaseCreated)
            {
                Styles.Error("Base is already created!");
                return;
            }

            try
            {
                Styles.Info("Creating base Pseudo-OS structure (no custom changes)...");
                Console.Beep(400, 100);

                string pseudoOSDir = Path.Combine(Program.currentDir, ".pseudoos");
                string baseDir = Path.Combine(pseudoOSDir, "base");
                string systemDir = Path.Combine(baseDir, "system");
                string modulesDir = Path.Combine(baseDir, "modules");
                string configDir = Path.Combine(pseudoOSDir, "config");

                Directory.CreateDirectory(baseDir);
                Directory.CreateDirectory(systemDir);
                Directory.CreateDirectory(modulesDir);

                // Создаем базовые файлы системы
                string kernelFile = Path.Combine(systemDir, "kernel.psos");
                string kernelContent = @"; PseudoOS Kernel
[Version]
1.0.0

[Settings]
BootMode=Normal
MemorySize=256MB

[Modules]
CoreModules=loader,init,shell
";
                File.WriteAllText(kernelFile, kernelContent);

                string manifestFile = Path.Combine(baseDir, "manifest.json");
                string manifestContent = @$"{{
    ""name"": ""PseudoOS Base"",
    ""version"": ""{Program.currentVersion}.0.0"",
    ""type"": ""base"",
    ""custom"": false,
    ""created"": ""{DateTime.Now}"",
    ""environment"": ""{Program.envType}""
}}";
                File.WriteAllText(manifestFile, manifestContent);

                // Обновляем конфиг
                string configFile = Path.Combine(configDir, "config.json");
                if (File.Exists(configFile))
                {
                    string existingConfig = File.ReadAllText(configFile);
                    File.AppendAllText(configFile, $"\n// Base created: {DateTime.Now}");
                }

                Program.isBaseCreated = true;

                Console.Beep(600, 150);
                Console.Beep(800, 200);
                Styles.NormalText("Base Pseudo-OS created successfully!");
                Styles.Info($"Base location: {baseDir}");
                Styles.Info("No custom changes were applied (--none mode)");
            }
            catch (Exception ex)
            {
                Styles.Error($"Failed to create base: {ex.Message}");
                Console.Beep(200, 500);
            }
        }

        public static void ApplyChanges()
        {
            if (!Program.isInitialized)
            {
                Styles.Error("Please initialize environment first using 'fabx -init'");
                Console.Beep(400, 200);
                return;
            }

            if (!Program.isBaseCreated)
            {
                Styles.Error("Please create base first using 'fabx -base --none'");
                Console.Beep(400, 200);
                return;
            }

            if (Program.isApplied)
            {
                Styles.Error("Changes have already been applied!");
                return;
            }

            try
            {
                Styles.Info("Applying changes to Pseudo-OS...");
                Console.Beep(400, 100);
                Thread.Sleep(200);
                Console.Beep(500, 100);
                Thread.Sleep(200);
                Console.Beep(600, 100);

                string pseudoOSDir = Path.Combine(Program.currentDir, ".pseudoos");
                string buildDir = Path.Combine(pseudoOSDir, "build");
                string envDir = Path.Combine(pseudoOSDir, "environments", Program.envType);

                Directory.CreateDirectory(buildDir);

                // Копируем базовые файлы в билд
                string baseDir = Path.Combine(pseudoOSDir, "base");
                CopyDirectory(baseDir, buildDir, true);

                // Копируем конфигурацию окружения
                string configFile = Path.Combine(pseudoOSDir, "config", "config.json");
                string buildConfig = Path.Combine(buildDir, "config.json");
                if (File.Exists(configFile))
                {
                    File.Copy(configFile, buildConfig, true);
                }

                // Создаем файл билда
                string buildInfo = Path.Combine(buildDir, "build.info");
                string buildContent = $@"
Build Information
-----------------
Build Date: {DateTime.Now}
Environment: {Program.envType}
Version: {Program.currentVersion}.0.0
SDK Version: {Program.sdkVersion}
Stable Release: {Program.isStableRelease}
Status: APPLIED
";
                File.WriteAllText(buildInfo, buildContent);

                Program.isApplied = true;

                Console.Beep(800, 200);
                Console.Beep(1000, 300);
                Styles.NormalText("Changes applied successfully!");
                Styles.Info($"Build completed at: {buildDir}");
                Styles.NormalText("Pseudo-OS is now ready to be named and run!");

                // Показываем статистику
                Console.WriteLine();
                Styles.Info("Build Statistics:");
                Console.WriteLine($"       Total files: {Directory.GetFiles(buildDir, "*", SearchOption.AllDirectories).Length}");
                Console.WriteLine($"       Directories: {Directory.GetDirectories(buildDir, "*", SearchOption.AllDirectories).Length}");
                Console.WriteLine($"       Build size: {CalculateDirectorySize(buildDir)} KB");
            }
            catch (Exception ex)
            {
                Styles.Error($"Failed to apply changes: {ex.Message}");
                Console.Beep(200, 500);
            }
        }

        public static void NameOS(string input)
        {
            if (!Program.isApplied)
            {
                Styles.Error("Please apply changes first using 'fabx -apply'");
                Console.Beep(400, 200);
                return;
            }

            if (!string.IsNullOrEmpty(Program.osName))
            {
                Styles.Error($"OS is already named '{Program.osName}'! Use 'fabx -rename' to change it.");
                Console.Beep(400, 200);
                return;
            }

            // Извлекаем имя из команды
            string[] parts = input.Split(new char[] { ' ' }, 3, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 3)
            {
                Styles.Error("Usage: fabx -name 'Your OS Name'");
                Styles.Info("Example: fabx -name 'MyAwesomeOS'");
                Console.Beep(400, 200);
                return;
            }

            string osName = parts[2].Trim('\'', '"');
            if (string.IsNullOrWhiteSpace(osName))
            {
                Styles.Error("OS name cannot be empty!");
                return;
            }

            try
            {
                Styles.Info($"Naming your OS: {osName}...");
                Console.Beep(500, 100);

                Program.osName = osName;

                // Сохраняем имя в конфиг
                string pseudoOSDir = Path.Combine(Program.currentDir, ".pseudoos");
                string osInfoFile = Path.Combine(pseudoOSDir, "os_info.json");

                var osInfo = new
                {
                    name = osName,
                    named_date = DateTime.Now.ToString(),
                    version = Program.currentVersion
                };

                string jsonContent = System.Text.Json.JsonSerializer.Serialize(osInfo, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(osInfoFile, jsonContent);

                // Обновляем манифест в билде
                string buildDir = Path.Combine(pseudoOSDir, "build");
                string manifestFile = Path.Combine(buildDir, "manifest.json");
                if (File.Exists(manifestFile))
                {
                    string manifestContent = File.ReadAllText(manifestFile);
                    manifestContent = manifestContent.Replace("\"PseudoOS Base\"", $"\"{osName}\"");
                    File.WriteAllText(manifestFile, manifestContent);
                }

                Console.Beep(800, 200);
                Styles.NormalText($"OS successfully named: {osName}!");
                Styles.Info("Your OS now has an identity. Ready to run!");
            }
            catch (Exception ex)
            {
                Styles.Error($"Failed to name OS: {ex.Message}");
                Console.Beep(200, 500);
            }
        }

        public static void RunOS(string input)
        {
            if (!Program.isApplied)
            {
                Styles.Error("Please apply changes first using 'fabx -apply'");
                Console.Beep(400, 200);
                return;
            }

            if (string.IsNullOrEmpty(Program.osName))
            {
                Styles.Error("Please name your OS first using 'fabx -name \"Your OS Name\"'");
                Console.Beep(400, 200);
                return;
            }

            if (Program.isRunning)
            {
                Styles.Error($"OS '{Program.osName}' is already running!");
                Styles.Info("Use 'fabx -stop' to stop it first.");
                Console.Beep(400, 200);
                return;
            }

            // Проверяем, указано ли имя в команде
            string[] parts = input.Split(new char[] { ' ' }, 3, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 3)
            {
                string requestedName = parts[2].Trim('\'', '"');
                if (!requestedName.Equals(Program.osName, StringComparison.OrdinalIgnoreCase))
                {
                    Styles.Error($"OS '{requestedName}' not found! Your OS is named '{Program.osName}'");
                    Console.Beep(400, 200);
                    return;
                }
            }

            try
            {
                Styles.NormalText($"RUNNING OUR OS: {Program.osName}");
                Console.Beep(600, 100);

                Styles.Info("Starting Pseudo-OS kernel...");
                Thread.Sleep(500);
                Console.Beep(700, 100);

                Styles.Info("Loading system modules...");
                Thread.Sleep(800);
                Console.Beep(800, 100);

                Styles.Info("Initializing environment...");
                Thread.Sleep(600);
                Console.Beep(900, 100);

                Styles.Info("Mounting file system...");
                Thread.Sleep(400);
                Console.Beep(1000, 150);

                Styles.Info("Starting services...");
                Thread.Sleep(500);
                Console.Beep(800, 200);

                // Анимация загрузки
                Console.WriteLine();
                Styles.Info("Booting");
                for (int i = 0; i < 3; i++)
                {
                    Thread.Sleep(800);
                    Console.Write(".");
                    Console.Beep(600 + (i * 100), 50);
                }
                Console.WriteLine();

                Thread.Sleep(500);
                Console.Beep(1000, 300);
                Console.Beep(1200, 200);

                Program.isRunning = true;

                Console.WriteLine();
                Styles.NormalText($"╔════════════════════════════════════╗");
                Styles.NormalText($"║     {Program.osName} v{Program.currentVersion}.0     ║");
                Styles.NormalText($"║         Successfully Booted!        ║");
                Styles.NormalText($"╚════════════════════════════════════╝");
                Console.WriteLine();

                Styles.Info($"Welcome to {Program.osName}!");
                Styles.NormalText("Your Pseudo-OS is now running!");
                Styles.Info("Type 'fabx -stop' to shutdown the OS");

                // Создаем лог запуска
                string pseudoOSDir = Path.Combine(Program.currentDir, ".pseudoos");
                string bootLog = Path.Combine(pseudoOSDir, "boot.log");
                File.AppendAllText(bootLog, $"[{DateTime.Now}] OS '{Program.osName}' started successfully\n");
            }
            catch (Exception ex)
            {
                Styles.Error($"Failed to run OS: {ex.Message}");
                Console.Beep(200, 500);
                Program.isRunning = false;
            }
        }

        public static void StopOS()
        {
            if (!Program.isRunning)
            {
                Styles.Error("No OS is currently running!");
                Console.Beep(400, 200);
                return;
            }

            try
            {
                Styles.Info($"Shutting down {Program.osName}...");
                Console.Beep(800, 100);
                Thread.Sleep(300);

                Styles.Info("Saving system state...");
                Console.Beep(700, 100);
                Thread.Sleep(400);

                Styles.Info("Stopping services...");
                Console.Beep(600, 100);
                Thread.Sleep(300);

                Styles.Info("Unmounting file systems...");
                Console.Beep(500, 100);
                Thread.Sleep(400);

                Styles.Info("Powering off...");
                Console.Beep(400, 200);
                Console.Beep(300, 300);

                Thread.Sleep(500);

                Program.isRunning = false;

                Console.WriteLine();
                Styles.NormalText($"{Program.osName} has been shut down successfully!");
                Styles.Info("You can start it again with 'fabx -run'");

                // Создаем лог остановки
                string pseudoOSDir = Path.Combine(Program.currentDir, ".pseudoos");
                string bootLog = Path.Combine(pseudoOSDir, "boot.log");
                File.AppendAllText(bootLog, $"[{DateTime.Now}] OS '{Program.osName}' stopped\n");
            }
            catch (Exception ex)
            {
                Styles.Error($"Failed to stop OS: {ex.Message}");
                Console.Beep(200, 500);
            }
        }

        // Вспомогательные методы
        private static void CopyDirectory(string sourceDir, string destDir, bool recursive)
        {
            Directory.CreateDirectory(destDir);

            foreach (string file in Directory.GetFiles(sourceDir))
            {
                string destFile = Path.Combine(destDir, Path.GetFileName(file));
                File.Copy(file, destFile, true);
            }

            if (recursive)
            {
                foreach (string subDir in Directory.GetDirectories(sourceDir))
                {
                    string destSubDir = Path.Combine(destDir, Path.GetFileName(subDir));
                    CopyDirectory(subDir, destSubDir, true);
                }
            }
        }

        private static long CalculateDirectorySize(string directory)
        {
            long size = 0;
            foreach (string file in Directory.GetFiles(directory, "*", SearchOption.AllDirectories))
            {
                size += new FileInfo(file).Length;
            }
            return size / 1024;
        }
    }
}