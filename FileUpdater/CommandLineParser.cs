using System.Text;
using System.Text.Json;

namespace FileUpdater
{
    /// <summary>
    /// 命令行参数类
    /// </summary>
    public class CommandLineOptions
    {
        public bool Generate { get; set; }
        public string OutputFile { get; set; } = "文件清单.json";
        public bool Recursive { get; set; }
        public bool ShowHelp { get; set; }
        
        // 更新相关参数
        public string? ServerUrl { get; set; }
        public string? TargetProgram { get; set; }
        public bool CheckOnly { get; set; } = false;  // 只检查更新，有更新才显示界面
        public bool ForceGui { get; set; } = false;   // 强制显示界面
        public bool AutoUpdate { get; set; } = false; // 自动更新模式
        public string? ConfigFile { get; set; }

        /// <summary>
        /// 从JSON文件加载配置
        /// </summary>
        public static CommandLineOptions LoadFromFile(string configPath)
        {
            try
            {
                if (!File.Exists(configPath))
                {
                    Console.WriteLine($"配置文件不存在: {configPath}，使用默认配置");
                    return new CommandLineOptions();
                }

                var json = File.ReadAllText(configPath, Encoding.UTF8);
                
                // 先尝试解析为通用的JsonElement，然后手动映射
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;
                
                var options = new CommandLineOptions();

                // 映射服务器地址 - 优先使用ServerUrl，如果没有则使用serverBaseUrl
                if (root.TryGetProperty("ServerUrl", out var serverUrlProp))
                {
                    options.ServerUrl = serverUrlProp.GetString();
                }
                else if (root.TryGetProperty("serverBaseUrl", out var serverBaseUrlProp))
                {
                    options.ServerUrl = serverBaseUrlProp.GetString();
                }

                // 映射目标程序 - 优先使用TargetProgram，如果没有则使用targetProgram
                if (root.TryGetProperty("TargetProgram", out var targetProgramProp))
                {
                    options.TargetProgram = targetProgramProp.GetString();
                }
                else if (root.TryGetProperty("targetProgram", out var targetProgramLowerProp))
                {
                    options.TargetProgram = targetProgramLowerProp.GetString();
                }

                // 映射其他配置项
                if (root.TryGetProperty("AutoUpdate", out var autoUpdateProp) && autoUpdateProp.ValueKind == JsonValueKind.True)
                    options.AutoUpdate = true;

                if (root.TryGetProperty("CheckOnly", out var checkOnlyProp) && checkOnlyProp.ValueKind == JsonValueKind.True)
                    options.CheckOnly = true;

                if (root.TryGetProperty("ForceGui", out var forceGuiProp) && forceGuiProp.ValueKind == JsonValueKind.True)
                    options.ForceGui = true;

                if (root.TryGetProperty("Generate", out var generateProp) && generateProp.ValueKind == JsonValueKind.True)
                    options.Generate = true;

                if (root.TryGetProperty("Recursive", out var recursiveProp) && recursiveProp.ValueKind == JsonValueKind.True)
                    options.Recursive = true;

                if (root.TryGetProperty("OutputFile", out var outputFileProp))
                    options.OutputFile = outputFileProp.GetString() ?? "文件清单.json";

                Console.WriteLine($"✅ 已加载配置文件: {configPath}");
                return options;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ 加载配置文件失败: {ex.Message}，使用默认配置");
                return new CommandLineOptions();
            }
        }

        /// <summary>
        /// 保存配置到JSON文件
        /// </summary>
        public void SaveToFile(string configPath)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };

                var json = JsonSerializer.Serialize(this, options);
                File.WriteAllText(configPath, json, Encoding.UTF8);
                Console.WriteLine($"✅ 配置已保存到: {configPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ 保存配置文件失败: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// 命令行参数解析器
    /// </summary>
    public class CommandLineParser
    {
        public static CommandLineOptions Parse(string[] args)
        {
            // 第一步：解析命令行参数
            var tempOptions = new CommandLineOptions();
            string? configFilePath = null;

            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i].ToLower())
                {
                    case "--config":
                    case "-cfg":
                        if (i + 1 < args.Length)
                            configFilePath = args[++i];
                        break;
                    case "--generate":
                    case "-g":
                        tempOptions.Generate = true;
                        break;
                    case "--output":
                    case "-o":
                        if (i + 1 < args.Length)
                            tempOptions.OutputFile = args[++i];
                        break;
                    case "--recursive":
                    case "-r":
                        tempOptions.Recursive = true;
                        break;
                    case "--server":
                    case "-s":
                        if (i + 1 < args.Length)
                            tempOptions.ServerUrl = args[++i];
                        break;
                    case "--target":
                    case "-t":
                        if (i + 1 < args.Length)
                            tempOptions.TargetProgram = args[++i];
                        break;
                    case "--check-only":
                    case "-c":
                        tempOptions.CheckOnly = true;
                        break;
                    case "--force-gui":
                    case "-fg":
                        tempOptions.ForceGui = true;
                        break;
                    case "--auto-update":
                    case "-au":
                        tempOptions.AutoUpdate = true;
                        break;
                    case "--help":
                    case "-h":
                        tempOptions.ShowHelp = true;
                        break;
                }
            }

            // 第二步：确定配置文件路径
            if (string.IsNullOrEmpty(configFilePath))
            {
                // 查找默认配置文件
                configFilePath = "FileUpdater.json";
            }

            // 第三步：加载配置文件
            CommandLineOptions options;
            if (File.Exists(configFilePath))
            {
                options = CommandLineOptions.LoadFromFile(configFilePath);
            }
            else
            {
                options = new CommandLineOptions();
                if (configFilePath != "FileUpdater.json")
                {
                    Console.WriteLine($"指定的配置文件不存在: {configFilePath}，使用默认配置");
                }
            }

            // 第四步：命令行参数覆盖配置文件参数
            if (tempOptions.Generate)
                options.Generate = tempOptions.Generate;
            
            if (!string.IsNullOrEmpty(tempOptions.OutputFile) && tempOptions.OutputFile != "文件清单.json")
                options.OutputFile = tempOptions.OutputFile;
            
            if (tempOptions.Recursive)
                options.Recursive = tempOptions.Recursive;
            
            if (!string.IsNullOrEmpty(tempOptions.ServerUrl))
                options.ServerUrl = tempOptions.ServerUrl;
            
            if (!string.IsNullOrEmpty(tempOptions.TargetProgram))
                options.TargetProgram = tempOptions.TargetProgram;
            
            if (tempOptions.CheckOnly)
                options.CheckOnly = tempOptions.CheckOnly;
            
            if (tempOptions.ForceGui)
                options.ForceGui = tempOptions.ForceGui;
            
            if (tempOptions.AutoUpdate)
                options.AutoUpdate = tempOptions.AutoUpdate;
            
            if (tempOptions.ShowHelp)
                options.ShowHelp = tempOptions.ShowHelp;

            options.ConfigFile = configFilePath;
            return options;
        }

        public static void ShowHelp()
        {
            Console.WriteLine("文件自动更新器 v1.1");
            Console.WriteLine();
            Console.WriteLine("用法:");
            Console.WriteLine("  FileUpdater.exe                              启动图形界面 (默认)");
            Console.WriteLine("  FileUpdater.exe [选项]                      使用指定参数运行");
            Console.WriteLine();
            Console.WriteLine("配置选项:");
            Console.WriteLine("  -cfg, --config <路径>         指定配置文件路径");
            Console.WriteLine();
            Console.WriteLine("文件清单生成选项:");
            Console.WriteLine("  -g, --generate                生成当前目录文件清单");
            Console.WriteLine("  -o, --output <文件名>         指定输出文件名 (默认: 文件清单.json)");
            Console.WriteLine("  -r, --recursive               包含子目录");
            Console.WriteLine();
            Console.WriteLine("更新检查选项:");
            Console.WriteLine("  -s, --server <URL>            指定服务器地址");
            Console.WriteLine("  -t, --target <程序名>         指定目标程序");
            Console.WriteLine("  -c, --check-only              只检查更新，有更新才显示界面");
            Console.WriteLine("  -fg, --force-gui              强制显示图形界面");
            Console.WriteLine("  -au, --auto-update            自动更新模式 (静默更新)");
            Console.WriteLine();
            Console.WriteLine("其他选项:");
            Console.WriteLine("  -h, --help                    显示帮助信息");
            Console.WriteLine();
            Console.WriteLine("配置文件优先级:");
            Console.WriteLine("  1. 命令行参数 (最高优先级)");
            Console.WriteLine("  2. 指定的配置文件 (-cfg 参数)");
            Console.WriteLine("  3. 默认配置文件 (FileUpdater.json)");
            Console.WriteLine("  4. 内置默认值 (最低优先级)");
            Console.WriteLine();
            Console.WriteLine("示例:");
            Console.WriteLine("  FileUpdater.exe -g -r                                    生成文件清单");
            Console.WriteLine("  FileUpdater.exe -cfg \"my-config.json\"                  使用指定配置文件");
            Console.WriteLine("  FileUpdater.exe -s \"http://myserver:8080\" -c            检查指定服务器更新");
            Console.WriteLine("  FileUpdater.exe -s \"http://localhost:5000\" -au         自动更新模式");
            Console.WriteLine("  FileUpdater.exe -cfg \"config.json\" -t \"MyApp.exe\"     配置文件+命令行参数");
            Console.WriteLine();
            Console.WriteLine("配置文件格式 (JSON):");
            Console.WriteLine("  {");
            Console.WriteLine("    \"ServerUrl\": \"http://localhost:5000\",");
            Console.WriteLine("    \"TargetProgram\": \"MyApp.exe\",");
            Console.WriteLine("    \"AutoUpdate\": true,");
            Console.WriteLine("    \"CheckOnly\": false,");
            Console.WriteLine("    \"ForceGui\": false");
            Console.WriteLine("  }");
            Console.WriteLine();
            Console.WriteLine("运行模式说明:");
            Console.WriteLine("  默认模式: 启动时立即检查更新，有更新显示界面，无更新启动目标程序");
            Console.WriteLine("  检查模式(-c): 有更新才显示界面，无更新直接启动目标程序");
            Console.WriteLine("  强制界面(-fg): 总是显示图形界面");
            Console.WriteLine("  自动更新(-au): 静默检查和更新，完成后启动目标程序");
        }
    }
}
