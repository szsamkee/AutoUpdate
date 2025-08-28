using System.Text.Json;

namespace FileUpdater
{
    /// <summary>
    /// 应用配置类
    /// </summary>
    public class AppConfig
    {
        public string ServerBaseUrl { get; set; } = "https://update.example.com";
        public string ManifestUrl { get; set; } = "/api/manifest.json";
        public string DownloadUrl { get; set; } = "/api/files/";
        public string LocalManifestFile { get; set; } = "文件清单.json";
        public string TargetProgram { get; set; } = "MainApp.exe";
        public bool LaunchAfterUpdate { get; set; } = true;
        public int CheckInterval { get; set; } = 3600;
        public int MaxRetryCount { get; set; } = 3;
        public int TimeoutSeconds { get; set; } = 30;
        public CommandLineConfig CommandLine { get; set; } = new CommandLineConfig();

        /// <summary>
        /// 从配置文件加载配置
        /// </summary>
        public static AppConfig Load(string configPath = "FileUpdater.json")
        {
            try
            {
                if (File.Exists(configPath))
                {
                    var json = File.ReadAllText(configPath, System.Text.Encoding.UTF8);
                    return JsonSerializer.Deserialize<AppConfig>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        ReadCommentHandling = JsonCommentHandling.Skip,
                        AllowTrailingCommas = true
                    }) ?? new AppConfig();
                }
                
                // 如果配置文件不存在，创建默认配置
                var defaultConfig = new AppConfig();
                defaultConfig.Save(configPath);
                return defaultConfig;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"加载配置文件失败: {ex.Message}，使用默认配置");
                return new AppConfig();
            }
        }

        /// <summary>
        /// 保存配置到文件
        /// </summary>
        public void Save(string configPath = "FileUpdater.json")
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };
                var json = JsonSerializer.Serialize(this, options);
                File.WriteAllText(configPath, json, System.Text.Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"保存配置文件失败: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// 命令行配置
    /// </summary>
    public class CommandLineConfig
    {
        public string DefaultOutputFile { get; set; } = "文件清单.json";
        public string[] ExcludePatterns { get; set; } = { "*.log", "*.tmp", "*.json" };
        public bool IncludeHiddenFiles { get; set; } = false;
    }
}
