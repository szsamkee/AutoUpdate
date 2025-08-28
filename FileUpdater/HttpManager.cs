using System.Text.Json;

namespace FileUpdater
{
    /// <summary>
    /// HTTP 通信模块
    /// </summary>
    public class HttpManager
    {
        private readonly AppConfig _config;
        private readonly HttpClient _httpClient;

        public HttpManager(AppConfig config)
        {
            _config = config;
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(_config.TimeoutSeconds);
        }

        /// <summary>
        /// 获取服务器文件清单
        /// </summary>
        public async Task<FileManifest?> GetServerManifestAsync()
        {
            try
            {
                var manifestUrl = _config.ServerBaseUrl.TrimEnd('/') + _config.ManifestUrl;
                LogInfo($"正在获取服务器文件清单: {manifestUrl}");

                var response = await _httpClient.GetStringAsync(manifestUrl);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };
                var manifest = JsonSerializer.Deserialize<FileManifest>(response, options);
                
                if (manifest != null)
                {
                    LogInfo($"成功获取服务器文件清单，包含 {manifest.Files.Count} 个文件");
                }
                
                return manifest;
            }
            catch (HttpRequestException ex)
            {
                LogError($"网络请求失败: {ex.Message}");
                throw;
            }
            catch (JsonException ex)
            {
                LogError($"JSON解析失败: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                LogError($"获取服务器文件清单失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 下载文件
        /// </summary>
        public async Task<bool> DownloadFileAsync(string fileName, string localPath, IProgress<int>? progress = null)
        {
            try
            {
                // 正确处理子目录文件的URL构建
                // 将Windows路径分隔符转换为URL路径分隔符
                var urlFileName = fileName.Replace('\\', '/');
                var fileUrl = _config.ServerBaseUrl.TrimEnd('/') + _config.DownloadUrl.TrimEnd('/') + "/" + urlFileName;
                LogInfo($"正在下载文件: {fileName} -> {localPath}");

                using var response = await _httpClient.GetAsync(fileUrl, HttpCompletionOption.ResponseHeadersRead);
                response.EnsureSuccessStatusCode();

                var totalBytes = response.Content.Headers.ContentLength ?? 0;
                var downloadedBytes = 0L;

                // 确保目录存在
                var directory = Path.GetDirectoryName(localPath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                using var contentStream = await response.Content.ReadAsStreamAsync();
                using var fileStream = File.Create(localPath);
                
                var buffer = new byte[8192];
                int bytesRead;
                
                while ((bytesRead = await contentStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                {
                    await fileStream.WriteAsync(buffer, 0, bytesRead);
                    downloadedBytes += bytesRead;
                    
                    if (totalBytes > 0 && progress != null)
                    {
                        var progressPercentage = (int)((downloadedBytes * 100) / totalBytes);
                        progress.Report(progressPercentage);
                    }
                }

                LogInfo($"文件下载完成: {fileName}");
                return true;
            }
            catch (Exception ex)
            {
                LogError($"下载文件失败 {fileName}: {ex.Message}");
                
                // 删除不完整的文件
                if (File.Exists(localPath))
                {
                    try
                    {
                        File.Delete(localPath);
                    }
                    catch { }
                }
                
                throw;
            }
        }

        /// <summary>
        /// 验证下载文件的MD5
        /// </summary>
        public bool ValidateFileChecksum(string filePath, string expectedMd5)
        {
            try
            {
                var actualMd5 = CalculateMD5(filePath);
                var isValid = actualMd5.Equals(expectedMd5, StringComparison.OrdinalIgnoreCase);
                
                if (!isValid)
                {
                    LogError($"文件MD5校验失败 {filePath}: 期望 {expectedMd5}, 实际 {actualMd5}");
                }
                
                return isValid;
            }
            catch (Exception ex)
            {
                LogError($"验证文件MD5失败 {filePath}: {ex.Message}");
                return false;
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }

        private void LogInfo(string message)
        {
            if (_config.Debug)
            {
                var logMessage = $"[INFO] {DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}";
                Console.WriteLine(logMessage);
            }
        }

        private void LogError(string message)
        {
            var logMessage = $"[ERROR] {DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}";
            Console.WriteLine(logMessage);
        }

        /// <summary>
        /// 计算文件MD5值
        /// </summary>
        private string CalculateMD5(string filePath)
        {
            using var md5 = System.Security.Cryptography.MD5.Create();
            using var stream = File.OpenRead(filePath);
            var hash = md5.ComputeHash(stream);
            return BitConverter.ToString(hash).Replace("-", "").ToLower();
        }
    }
}
