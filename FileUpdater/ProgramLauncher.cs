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

                var targetPath = Path.Combine(Directory.GetCurrentDirectory(), _config.TargetProgram);

                if (!File.Exists(targetPath))
                {
                    LogError($"目标程序不存在: {targetPath}");
                    return false;
                }

                var startInfo = new ProcessStartInfo
                {
                    FileName = targetPath,
                    UseShellExecute = true,
                    WorkingDirectory = Directory.GetCurrentDirectory()
                };

                LogInfo($"正在启动目标程序: {_config.TargetProgram}");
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
