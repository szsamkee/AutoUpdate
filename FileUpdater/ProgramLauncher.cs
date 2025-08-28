using System.Diagnostics;

namespace FileUpdater
{
    /// <summary>
    /// 程序启动器
    /// </summary>
    public class ProgramLauncher
    {
        private readonly AppConfig _config;

        public ProgramLauncher(AppConfig config)
        {
            _config = config;
        }

        /// <summary>
        /// 启动目标程序
        /// </summary>
        public async Task<bool> LaunchTargetProgramAsync()
        {
            try
            {
                if (!_config.LaunchAfterUpdate)
                {
                    LogInfo("配置为不启动目标程序");
                    return true;
                }

                // 支持绝对路径和相对路径
                var targetPath = Path.IsPathRooted(_config.TargetProgram) 
                    ? _config.TargetProgram 
                    : Path.Combine(Directory.GetCurrentDirectory(), _config.TargetProgram);

                if (!File.Exists(targetPath))
                {
                    LogError($"目标程序不存在: {targetPath}");
                    return false;
                }

                // 获取目标程序所在的目录作为工作目录
                var targetDirectory = Path.GetDirectoryName(targetPath) ?? Directory.GetCurrentDirectory();

                var startInfo = new ProcessStartInfo
                {
                    FileName = targetPath,
                    UseShellExecute = true,
                    WorkingDirectory = targetDirectory  // 设置为目标程序所在的目录
                };

                LogInfo($"正在启动目标程序: {_config.TargetProgram}");
                LogInfo($"目标程序路径: {targetPath}");
                LogInfo($"工作目录: {targetDirectory}");
                
                var process = Process.Start(startInfo);

                if (process != null)
                {
                    LogInfo($"目标程序已启动: {_config.TargetProgram}");
                    // 等待一秒确保程序启动
                    await Task.Delay(1000);
                    return true;
                }

                LogError("启动目标程序失败: Process.Start 返回 null");
                return false;
            }
            catch (Exception ex)
            {
                LogError($"启动目标程序失败: {ex.Message}");
                return false;
            }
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
    }
}
