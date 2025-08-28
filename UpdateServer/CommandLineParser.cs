using System.Text;
using System.Text.Json;

namespace UpdateServer
{
    /// <summary>
    /// 服务器配置类
    /// </summary>
    public class ServerConfig
    {
        public string FilesDirectory { get; set; } = "files";
        public bool IncludeSubDirectories { get; set; } = false;
        public string ManifestFileName { get; set; } = "manifest.json";
        public int ApiPort { get; set; } = 5000;
        public int AdminPort { get; set; } = 5001;
        public string BindAddress { get; set; } = "localhost";  // 新增：绑定地址
        public string[] ExcludePatterns { get; set; } = { "*.log", "*.tmp" };  // 新增：排除模式
        public string? AdminPassword { get; set; }
        public bool Debug { get; set; } = false;  // 新增：调试模式
        public bool ShowHelp { get; set; } = false;
        public string? ConfigFile { get; set; }

        /// <summary>
        /// 从JSON文件加载配置
        /// </summary>
        public static ServerConfig LoadFromFile(string configPath)
        {
            try
            {
                if (!File.Exists(configPath))
                {
                    Console.WriteLine($"配置文件不存在: {configPath}，使用默认配置");
                    return new ServerConfig();
                }

                var json = File.ReadAllText(configPath, Encoding.UTF8);
                var config = JsonSerializer.Deserialize<ServerConfig>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    ReadCommentHandling = JsonCommentHandling.Skip,
                    AllowTrailingCommas = true
                }) ?? new ServerConfig();

                Console.WriteLine($"✅ 已加载配置文件: {configPath}");
                return config;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ 加载配置文件失败: {ex.Message}，使用默认配置");
                return new ServerConfig();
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
    public static class CommandLineParser
    {
        public static ServerConfig Parse(string[] args)
        {
            // 第一步：解析命令行参数
            var tempConfig = new ServerConfig();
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
                    case "--directory":
                    case "-d":
                        if (i + 1 < args.Length)
                            tempConfig.FilesDirectory = args[++i];
                        break;
                    case "--recursive":
                    case "-r":
                        tempConfig.IncludeSubDirectories = true;
                        break;
                    case "--manifest":
                    case "-m":
                        if (i + 1 < args.Length)
                            tempConfig.ManifestFileName = args[++i];
                        break;
                    case "--api-port":
                    case "-p":
                        if (i + 1 < args.Length && int.TryParse(args[++i], out int apiPort))
                            tempConfig.ApiPort = apiPort;
                        break;
                    case "--admin-port":
                    case "-ap":
                        if (i + 1 < args.Length && int.TryParse(args[++i], out int adminPort))
                            tempConfig.AdminPort = adminPort;
                        break;
                    case "--admin-password":
                    case "-pwd":
                        if (i + 1 < args.Length)
                            tempConfig.AdminPassword = args[++i];
                        break;
                    case "--bind":
                    case "-b":
                        if (i + 1 < args.Length)
                            tempConfig.BindAddress = args[++i];
                        break;
                    case "--debug":
                    case "-D":
                        tempConfig.Debug = true;
                        break;
                    case "--help":
                    case "-h":
                        tempConfig.ShowHelp = true;
                        break;
                }
            }

            // 第二步：确定配置文件路径
            if (string.IsNullOrEmpty(configFilePath))
            {
                // 查找默认配置文件
                configFilePath = "UpdateServer.json";
            }

            // 第三步：加载配置文件
            ServerConfig config;
            if (File.Exists(configFilePath))
            {
                config = ServerConfig.LoadFromFile(configFilePath);
            }
            else
            {
                config = new ServerConfig();
                if (configFilePath != "UpdateServer.json")
                {
                    Console.WriteLine($"指定的配置文件不存在: {configFilePath}，使用默认配置");
                }
            }

            // 第四步：命令行参数覆盖配置文件参数
            if (!string.IsNullOrEmpty(tempConfig.FilesDirectory) && tempConfig.FilesDirectory != "files")
                config.FilesDirectory = tempConfig.FilesDirectory;
            
            if (tempConfig.IncludeSubDirectories)
                config.IncludeSubDirectories = tempConfig.IncludeSubDirectories;
            
            if (!string.IsNullOrEmpty(tempConfig.ManifestFileName) && tempConfig.ManifestFileName != "manifest.json")
                config.ManifestFileName = tempConfig.ManifestFileName;
            
            if (tempConfig.ApiPort != 5000)
                config.ApiPort = tempConfig.ApiPort;
            
            if (tempConfig.AdminPort != 5001)
                config.AdminPort = tempConfig.AdminPort;
            
            if (!string.IsNullOrEmpty(tempConfig.BindAddress) && tempConfig.BindAddress != "localhost")
                config.BindAddress = tempConfig.BindAddress;
            
            if (!string.IsNullOrEmpty(tempConfig.AdminPassword))
                config.AdminPassword = tempConfig.AdminPassword;
            
            if (tempConfig.Debug)
                config.Debug = tempConfig.Debug;
            
            if (tempConfig.ShowHelp)
                config.ShowHelp = tempConfig.ShowHelp;

            // 第五步：如果没有指定管理密码，生成随机密码
            if (string.IsNullOrEmpty(config.AdminPassword))
            {
                config.AdminPassword = GenerateRandomPassword();
            }

            config.ConfigFile = configFilePath;
            return config;
        }

        public static void ShowHelp()
        {
            Console.WriteLine("文件自动更新服务器 v1.1");
            Console.WriteLine();
            Console.WriteLine("用法:");
            Console.WriteLine("  UpdateServer.exe                                  使用默认参数启动");
            Console.WriteLine("  UpdateServer.exe [选项]                          使用指定参数启动");
            Console.WriteLine();
            Console.WriteLine("配置选项:");
            Console.WriteLine("  -cfg, --config <路径>         指定配置文件路径");
            Console.WriteLine();
            Console.WriteLine("服务器选项:");
            Console.WriteLine("  -d, --directory <路径>        指定文件目录 (默认: files)");
            Console.WriteLine("  -r, --recursive               包含子目录 (默认: false)");
            Console.WriteLine("  -m, --manifest <文件名>       指定清单文件名 (默认: manifest.json)");
            Console.WriteLine("  -p, --api-port <端口>         指定API端口 (默认: 5000)");
            Console.WriteLine("  -ap, --admin-port <端口>      指定管理端口 (默认: 5001)");
            Console.WriteLine("  -pwd, --admin-password <密码> 指定管理密码 (默认: 随机生成)");
            Console.WriteLine("  -b, --bind <地址>             指定绑定地址 (默认: localhost)");
            Console.WriteLine("                                使用 0.0.0.0 监听所有网络接口");
            Console.WriteLine("  -D, --debug                   启用调试模式 (显示详细日志)");
            Console.WriteLine("  -h, --help                    显示帮助信息");
            Console.WriteLine();
            Console.WriteLine("配置文件优先级:");
            Console.WriteLine("  1. 命令行参数 (最高优先级)");
            Console.WriteLine("  2. 指定的配置文件 (-cfg 参数)");
            Console.WriteLine("  3. 默认配置文件 (UpdateServer.json)");
            Console.WriteLine("  4. 内置默认值 (最低优先级)");
            Console.WriteLine();
            Console.WriteLine("示例:");
            Console.WriteLine("  UpdateServer.exe -d \"C:\\MyFiles\" -r --api-port 8080");
            Console.WriteLine("  UpdateServer.exe --config \"custom.json\"");
            Console.WriteLine("  UpdateServer.exe -cfg \"server.json\" --admin-password \"override123\"");
            Console.WriteLine("  UpdateServer.exe --bind 0.0.0.0 --api-port 6000 --admin-port 6001 --debug");
            Console.WriteLine();
            Console.WriteLine("配置文件格式 (JSON):");
            Console.WriteLine("  {");
            Console.WriteLine("    \"FilesDirectory\": \"files\",");
            Console.WriteLine("    \"IncludeSubDirectories\": false,");
            Console.WriteLine("    \"ManifestFileName\": \"manifest.json\",");
            Console.WriteLine("    \"ApiPort\": 5000,");
            Console.WriteLine("    \"AdminPort\": 5001,");
            Console.WriteLine("    \"AdminPassword\": \"your-password\"");
            Console.WriteLine("  }");
        }

        private static string GenerateRandomPassword()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";
            var random = new Random();
            var password = new StringBuilder();
            
            for (int i = 0; i < 8; i++)
            {
                password.Append(chars[random.Next(chars.Length)]);
            }
            
            return password.ToString();
        }
    }
}
