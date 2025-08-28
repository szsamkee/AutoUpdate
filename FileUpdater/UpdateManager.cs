namespace FileUpdater
{
    /// <summary>
    /// 更新进度信息
    /// </summary>
    public class UpdateProgress
    {
        public string Message { get; set; } = "";
        public int Percentage { get; set; } = 0;
    }

    /// <summary>
    /// 更新逻辑模块
    /// </summary>
    public class UpdateManager
    {
        private readonly AppConfig _config;
        private readonly HttpManager _httpManager;
        private readonly ProgramLauncher _programLauncher;

        public UpdateManager(AppConfig config)
        {
            _config = config;
            _httpManager = new HttpManager(config);
            _programLauncher = new ProgramLauncher(config);
        }

        /// <summary>
        /// 执行更新流程
        /// </summary>
        public async Task<bool> UpdateFilesAsync(IProgress<string>? progressCallback = null)
        {
            try
            {
                progressCallback?.Report("正在获取服务器文件清单...");
                var serverManifest = await _httpManager.GetServerManifestAsync();
                if (serverManifest == null)
                {
                    LogError("无法获取服务器文件清单");
                    return false;
                }

                progressCallback?.Report("正在读取本地文件清单...");
                var localManifest = ManifestManager.LoadManifest(_config.ManifestFile);

                progressCallback?.Report("正在对比文件清单...");
                var updateList = CompareManifests(serverManifest, localManifest);

                if (updateList.Any())
                {
                    LogInfo($"发现 {updateList.Count} 个文件需要更新");
                    progressCallback?.Report($"正在更新 {updateList.Count} 个文件...");

                    // 下载并更新文件
                    var successCount = 0;
                    for (int i = 0; i < updateList.Count; i++)
                    {
                        var updateInfo = updateList[i];
                        progressCallback?.Report($"正在更新文件 ({i + 1}/{updateList.Count}): {updateInfo.FileName}");

                        if (await DownloadAndUpdateFile(updateInfo))
                        {
                            successCount++;
                        }
                    }

                    LogInfo($"文件更新完成: {successCount}/{updateList.Count} 个文件更新成功");
                    
                    // 更新本地文件清单
                    ManifestManager.SaveManifest(serverManifest, _config.ManifestFile);
                    progressCallback?.Report("本地文件清单已更新");
                }
                else
                {
                    LogInfo("所有文件都是最新版本，无需更新");
                    progressCallback?.Report("所有文件都是最新版本，无需更新");
                }

                // 无论是否有更新，都启动目标程序
                progressCallback?.Report("正在启动目标程序...");
                await _programLauncher.LaunchTargetProgramAsync();

                return true;
            }
            catch (Exception ex)
            {
                LogError($"更新失败: {ex.Message}");
                progressCallback?.Report($"更新失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 检查是否有可用更新
        /// </summary>
        public async Task<bool> CheckForUpdatesAsync()
        {
            try
            {
                var serverManifest = await _httpManager.GetServerManifestAsync();
                if (serverManifest == null)
                {
                    return false;
                }

                var localManifest = ManifestManager.LoadManifest(_config.ManifestFile);
                var updateList = CompareManifests(serverManifest, localManifest);
                
                return updateList.Any();
            }
            catch (Exception ex)
            {
                LogError($"检查更新失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 启动更新流程 - 带进度回调
        /// </summary>
        public async Task<bool> StartUpdateAsync(IProgress<UpdateProgress>? progress = null)
        {
            var stringProgress = progress != null ? new Progress<string>(msg =>
            {
                progress.Report(new UpdateProgress { Message = msg, Percentage = 0 });
            }) : null;

            return await UpdateFilesAsync(stringProgress);
        }

        /// <summary>
        /// 对比文件清单
        /// </summary>
        private List<FileUpdateInfo> CompareManifests(FileManifest serverManifest, FileManifest localManifest)
        {
            var updateList = new List<FileUpdateInfo>();

            foreach (var serverFile in serverManifest.Files)
            {
                string fileName = serverFile.Key;
                string serverMd5 = serverFile.Value;

                if (localManifest.Files.ContainsKey(fileName))
                {
                    string localMd5 = localManifest.Files[fileName];
                    if (serverMd5 != localMd5)
                    {
                        // 需要更新
                        updateList.Add(new FileUpdateInfo
                        {
                            FileName = fileName,
                            ServerMd5 = serverMd5,
                            LocalMd5 = localMd5,
                            Action = UpdateAction.Update
                        });
                    }
                }
                else
                {
                    // 新文件，需要下载
                    updateList.Add(new FileUpdateInfo
                    {
                        FileName = fileName,
                        ServerMd5 = serverMd5,
                        Action = UpdateAction.Download
                    });
                }
            }

            return updateList;
        }

        /// <summary>
        /// 下载并更新单个文件
        /// </summary>
        private async Task<bool> DownloadAndUpdateFile(FileUpdateInfo updateInfo)
        {
            try
            {
                // 使用配置的下载目录或当前目录
                var downloadDir = !string.IsNullOrEmpty(_config.DownloadDirectory) 
                    ? _config.DownloadDirectory 
                    : Directory.GetCurrentDirectory();
                
                var localPath = Path.Combine(downloadDir, updateInfo.FileName);
                
                // 确保目标目录存在（对于子目录中的文件）
                var directory = Path.GetDirectoryName(localPath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                
                // 如果文件被占用，尝试重命名为备份文件
                var backupPath = localPath + ".backup";
                if (File.Exists(localPath))
                {
                    try
                    {
                        if (File.Exists(backupPath))
                            File.Delete(backupPath);
                        File.Move(localPath, backupPath);
                    }
                    catch (Exception ex)
                    {
                        LogError($"无法备份文件 {localPath}: {ex.Message}");
                        return false;
                    }
                }

                // 下载文件
                var progress = new Progress<int>(percentage =>
                {
                    // 可以在这里更新进度条
                });

                if (await _httpManager.DownloadFileAsync(updateInfo.FileName, localPath, progress))
                {
                    // 验证文件MD5
                    if (_httpManager.ValidateFileChecksum(localPath, updateInfo.ServerMd5))
                    {
                        LogInfo($"文件更新成功: {updateInfo.FileName}");
                        
                        // 删除备份文件
                        if (File.Exists(backupPath))
                        {
                            File.Delete(backupPath);
                        }
                        
                        return true;
                    }
                    else
                    {
                        LogError($"文件MD5校验失败: {updateInfo.FileName}");
                        
                        // 恢复备份文件
                        if (File.Exists(backupPath))
                        {
                            File.Delete(localPath);
                            File.Move(backupPath, localPath);
                        }
                        
                        return false;
                    }
                }
                else
                {
                    LogError($"文件下载失败: {updateInfo.FileName}");
                    
                    // 恢复备份文件
                    if (File.Exists(backupPath))
                    {
                        File.Move(backupPath, localPath);
                    }
                    
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogError($"更新文件失败 {updateInfo.FileName}: {ex.Message}");
                return false;
            }
        }

        public void Dispose()
        {
            _httpManager?.Dispose();
        }

        private void LogInfo(string message)
        {
            var logMessage = $"[INFO] {DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}";
            Console.WriteLine(logMessage);
        }

        private void LogError(string message)
        {
            var logMessage = $"[ERROR] {DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}";
            Console.WriteLine(logMessage);
        }
    }
}
