using System.Text.Json;

namespace FileUpdater
{
    /// <summary>
    /// 文件清单
    /// </summary>
    public class FileManifest
    {
        public string Version { get; set; } = "1.0.0";
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public Dictionary<string, string> Files { get; set; } = new Dictionary<string, string>();
    }

    /// <summary>
    /// 文件更新信息
    /// </summary>
    public class FileUpdateInfo
    {
        public string FileName { get; set; } = string.Empty;
        public string ServerMd5 { get; set; } = string.Empty;
        public string LocalMd5 { get; set; } = string.Empty;
        public UpdateAction Action { get; set; }
    }

    /// <summary>
    /// 更新操作类型
    /// </summary>
    public enum UpdateAction
    {
        None,       // 无需更新
        Download,   // 下载新文件
        Update,     // 更新现有文件
        Delete      // 删除本地文件
    }

    /// <summary>
    /// 文件清单管理器
    /// </summary>
    public static class ManifestManager
    {
        /// <summary>
        /// 保存文件清单
        /// </summary>
        public static void SaveManifest(FileManifest manifest, string filePath)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };

                var json = JsonSerializer.Serialize(manifest, options);
                File.WriteAllText(filePath, json, System.Text.Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"保存文件清单失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 加载文件清单
        /// </summary>
        public static FileManifest LoadManifest(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                    return new FileManifest { Files = new Dictionary<string, string>() };

                var json = File.ReadAllText(filePath, System.Text.Encoding.UTF8);
                return JsonSerializer.Deserialize<FileManifest>(json) ?? new FileManifest();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"加载文件清单失败: {ex.Message}");
                return new FileManifest { Files = new Dictionary<string, string>() };
            }
        }
    }
}
