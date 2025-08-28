namespace FileUpdater
{
    /// <summary>
    /// 自动更新检查器
    /// </summary>
    public class AutoUpdateChecker
    {
        private readonly AppConfig _config;
        private readonly HttpManager _httpManager;
        private readonly UpdateManager _updateManager;
        private readonly CommandLineOptions _options;

        public AutoUpdateChecker(AppConfig config, CommandLineOptions options)
        {
            _config = config;
            _options = options;
            
            // 应用命令行参数覆盖配置
            if (!string.IsNullOrEmpty(_options.ServerUrl))
            {
                _config.ServerBaseUrl = _options.ServerUrl;
            }
            
            if (!string.IsNullOrEmpty(_options.TargetProgram))
            {
                _config.TargetProgram = _options.TargetProgram;
            }
            
            _httpManager = new HttpManager(_config);
            _updateManager = new UpdateManager(_config);
        }

        /// <summary>
        /// 执行自动更新检查逻辑
        /// </summary>
        public async Task<bool> ExecuteAsync()
        {
            try
            {
                // 自动更新模式：完全静默，不显示任何控制台
                if (_options.AutoUpdate)
                {
                    return await ExecuteSilentUpdateAsync();
                }
                
                // 其他模式：需要用户交互，创建控制台
                ConsoleHelper.EnsureConsole();
                
                Console.WriteLine($"文件自动更新器 v1.1");
                Console.WriteLine($"服务器地址: {_config.ServerBaseUrl}");
                Console.WriteLine($"目标程序: {_config.TargetProgram}");
                Console.WriteLine();

                // 检查更新
                Console.WriteLine("正在检查更新...");
                var hasUpdates = await _updateManager.CheckForUpdatesAsync();

                if (!hasUpdates)
                {
                    Console.WriteLine("✅ 已是最新版本，无需更新");
                    
                    // 如果强制显示GUI，仍然显示界面
                    if (_options.ForceGui)
                    {
                        Console.WriteLine("强制显示图形界面...");
                        return true; // 返回true表示需要显示GUI
                    }
                    
                    // 直接启动目标程序
                    return await LaunchTargetProgramAsync(showConsole: true);
                }

                Console.WriteLine("🔄 发现可用更新");

                // 检查模式：有更新才显示界面
                if (_options.CheckOnly)
                {
                    Console.WriteLine("检测到更新，显示图形界面...");
                    return true; // 显示GUI
                }

                // 默认模式：有更新就显示界面
                Console.WriteLine("显示图形界面进行更新...");
                return true; // 显示GUI
            }
            catch (Exception ex)
            {
                // 有错误时创建控制台显示错误
                ConsoleHelper.EnsureConsole();
                Console.WriteLine($"❌ 更新检查失败: {ex.Message}");
                
                if (_options.ForceGui)
                {
                    Console.WriteLine("显示图形界面进行手动处理...");
                    return true;
                }
                
                // 检查失败时启动目标程序
                Console.WriteLine("尝试启动目标程序...");
                return await LaunchTargetProgramAsync(showConsole: true);
            }
        }

        /// <summary>
        /// 静默自动更新模式
        /// </summary>
        private async Task<bool> ExecuteSilentUpdateAsync()
        {
            try
            {
                // 检查更新
                var hasUpdates = await _updateManager.CheckForUpdatesAsync();

                if (!hasUpdates)
                {
                    // 无更新，直接启动目标程序（静默）
                    return await LaunchTargetProgramAsync(showConsole: false);
                }

                // 有更新，执行自动更新
                var updateSuccess = await PerformAutoUpdateAsync();
                
                if (updateSuccess)
                {
                    // 更新成功，启动目标程序（静默）
                    return await LaunchTargetProgramAsync(showConsole: false);
                }
                else
                {
                    // 更新失败，显示界面让用户处理
                    return true;
                }
            }
            catch (Exception)
            {
                // 静默模式出错时，尝试启动目标程序
                return await LaunchTargetProgramAsync(showConsole: false);
            }
        }

        /// <summary>
        /// 执行自动更新
        /// </summary>
        private async Task<bool> PerformAutoUpdateAsync()
        {
            try
            {
                // 静默更新，不显示进度
                return await _updateManager.UpdateFilesAsync();
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 启动目标程序
        /// </summary>
        private async Task<bool> LaunchTargetProgramAsync(bool showConsole = true)
        {
            try
            {
                if (string.IsNullOrEmpty(_config.TargetProgram))
                {
                    if (showConsole)
                    {
                        ConsoleHelper.EnsureConsole();
                        Console.WriteLine("⚠️ 未配置目标程序");
                        ConsoleHelper.WaitForInput();
                    }
                    return false; // 不显示GUI，直接退出
                }

                if (!File.Exists(_config.TargetProgram))
                {
                    if (showConsole)
                    {
                        ConsoleHelper.EnsureConsole();
                        Console.WriteLine($"❌ 目标程序不存在: {_config.TargetProgram}");
                        ConsoleHelper.WaitForInput();
                    }
                    return false;
                }

                if (showConsole)
                {
                    Console.WriteLine($"🚀 启动目标程序: {_config.TargetProgram}");
                }
                
                var launcher = new ProgramLauncher(_config);
                var launchSuccess = await launcher.LaunchTargetProgramAsync();
                
                if (launchSuccess)
                {
                    if (showConsole)
                    {
                        Console.WriteLine("✅ 目标程序启动成功");
                    }
                    
                    // 给程序一点时间启动，然后自动关闭控制台
                    await Task.Delay(1000);
                    
                    // 自动关闭控制台
                    ConsoleHelper.AutoCloseConsole();
                }
                else
                {
                    if (showConsole)
                    {
                        Console.WriteLine("❌ 目标程序启动失败");
                        ConsoleHelper.WaitForInput();
                    }
                }
                
                return false; // 不显示GUI，任务完成
            }
            catch (Exception ex)
            {
                if (showConsole)
                {
                    ConsoleHelper.EnsureConsole();
                    Console.WriteLine($"❌ 启动目标程序失败: {ex.Message}");
                    ConsoleHelper.WaitForInput();
                }
                return false;
            }
        }
    }
}
