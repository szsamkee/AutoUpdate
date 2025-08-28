using System.Security.Cryptography;
using System.Text.Json;

namespace FileUpdater
{
    /// <summary>
    /// 文件清单生成器
    /// </summary>
    public class ManifestGenerator
    {
        private readonly AppConfig _config;

        public ManifestGenerator(AppConfig? config = null)
        {
            _config = config ?? AppConfig.Load();
        }

        /// <summary>
        /// 生成文件清单
        /// </summary>
        public FileManifest Generate(string directory, bool recursive)
        {
            var manifest = new FileManifest
            {
                Version = "1.0.0",
                Timestamp = DateTime.UtcNow,
                Files = new Dictionary<string, string>()
            };

            var searchOption = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
            var files = Directory.GetFiles(directory, "*", searchOption);

            foreach (var file in files)
            {
                try
                {
                    // 跳过文件清单本身
                    var fileName = Path.GetFileName(file);
                    if (IsExcludedFile(fileName))
                        continue;

                    // 计算相对路径作为key
                    var relativePath = Path.GetRelativePath(directory, file);
                    var md5 = CalculateMD5(file);

                    manifest.Files[relativePath] = md5;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"处理文件 {file} 时出错: {ex.Message}");
                }
            }

            return manifest;
        }

        /// <summary>
        /// 判断是否为排除的文件
        /// </summary>
        private bool IsExcludedFile(string fileName)
        {
            var excludePatterns = _config.CommandLine.ExcludePatterns;
            
            foreach (var pattern in excludePatterns)
            {
                if (IsMatch(fileName, pattern))
                    return true;
            }

            // 跳过文件清单本身
            if (fileName.EndsWith(".json") && fileName.Contains("清单"))
                return true;

            return false;
        }

        /// <summary>
        /// 简单的通配符匹配
        /// </summary>
        private bool IsMatch(string fileName, string pattern)
        {
            if (pattern.StartsWith("*."))
            {
                var extension = pattern.Substring(1);
                return fileName.EndsWith(extension, StringComparison.OrdinalIgnoreCase);
            }
            
            return fileName.Equals(pattern, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 计算文件MD5值
        /// </summary>
        public static string CalculateMD5(string filePath)
        {
            try
            {
                using var md5 = MD5.Create();
                using var stream = File.OpenRead(filePath);
                var hash = md5.ComputeHash(stream);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"计算文件 {filePath} 的MD5失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 生成文件清单到控制台模式
        /// </summary>
        public static void GenerateManifest(CommandLineOptions options)
        {
            try
            {
                Console.WriteLine($"正在生成文件清单: {options.OutputFile}");
                Console.WriteLine($"包含子目录: {(options.Recursive ? "是" : "否")}");

                var generator = new ManifestGenerator();
                var manifest = generator.Generate(Directory.GetCurrentDirectory(), options.Recursive);

                var jsonOptions = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };

                var json = JsonSerializer.Serialize(manifest, jsonOptions);
                File.WriteAllText(options.OutputFile, json, System.Text.Encoding.UTF8);

                Console.WriteLine($"文件清单已生成: {options.OutputFile}");
                Console.WriteLine($"包含 {manifest.Files.Count} 个文件");
                
                // 显示文件列表
                foreach (var file in manifest.Files.Take(10))
                {
                    Console.WriteLine($"  {file.Key} : {file.Value}");
                }
                
                if (manifest.Files.Count > 10)
                {
                    Console.WriteLine($"  ... 还有 {manifest.Files.Count - 10} 个文件");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"生成文件清单失败: {ex.Message}");
            }
        }
    }
}
