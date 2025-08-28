using System.Runtime.InteropServices;

namespace FileUpdater
{
    /// <summary>
    /// 程序入口点
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// 应用程序的主入口点
        /// </summary>
        [STAThread]
        public static async Task Main(string[] args)
        {
            bool hasConsole = false;
            
            try
            {
                // 解析命令行参数
                var options = CommandLineParser.Parse(args);

                // 只有在需要显示帮助或生成清单时才创建控制台
                if (options.ShowHelp || options.Generate)
                {
                    ConsoleHelper.EnsureConsole();
                    hasConsole = true;
                }

                if (options.ShowHelp)
                {
                    CommandLineParser.ShowHelp();
                    if (hasConsole)
                    {
                        ConsoleHelper.WaitForInput();
                    }
                    return;
                }

                if (options.Generate)
                {
                    // 命令行模式：生成文件清单
                    ManifestGenerator.GenerateManifest(options);
                    if (hasConsole)
                    {
                        ConsoleHelper.WaitForInput();
                    }
                }
                else
                {
                    // 更新模式：执行自动更新检查
                    var config = AppConfig.Load();
                    var checker = new AutoUpdateChecker(config, options);
                    
                    bool shouldShowGui = await checker.ExecuteAsync();
                    
                    if (shouldShowGui || options.ForceGui)
                    {
                        // 显示图形界面
                        Application.EnableVisualStyles();
                        Application.SetCompatibleTextRenderingDefault(false);
                        Application.Run(new MainForm());
                    }
                    // 如果不需要显示GUI，程序直接退出
                }
            }
            catch (Exception ex)
            {
                if (args.Length > 0)
                {
                    // 确保控制台可用
                    if (!hasConsole)
                    {
                        ConsoleHelper.EnsureConsole();
                        hasConsole = true;
                    }
                    
                    // 命令行模式下输出到控制台
                    Console.WriteLine($"程序执行失败: {ex.Message}");
                    Console.WriteLine($"堆栈跟踪: {ex.StackTrace}");
                    
                    if (hasConsole)
                    {
                        ConsoleHelper.WaitForInput();
                    }
                }
                else
                {
                    // GUI 模式下显示消息框
                    MessageBox.Show(
                        $"程序启动失败: {ex.Message}\n\n详细信息:\n{ex.StackTrace}",
                        "错误",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                // 清理控制台资源
                if (hasConsole)
                {
                    ConsoleHelper.ReleaseConsole();
                }
            }
        }
    }
}
