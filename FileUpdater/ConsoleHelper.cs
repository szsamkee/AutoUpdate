using System.Runtime.InteropServices;

namespace FileUpdater
{
    /// <summary>
    /// 控制台工具类 - 用于确保命令行模式正常工作
    /// </summary>
    public static class ConsoleHelper
    {
        [DllImport("kernel32.dll")]
        private static extern bool AllocConsole();

        [DllImport("kernel32.dll")]
        private static extern bool FreeConsole();

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetConsoleWindow();

        [DllImport("kernel32.dll")]
        private static extern bool AttachConsole(int dwProcessId);

        private const int ATTACH_PARENT_PROCESS = -1;
        
        private static bool _consoleAllocatedByUs = false;

        /// <summary>
        /// 确保控制台可用
        /// </summary>
        public static void EnsureConsole()
        {
            // 检查是否已经有控制台
            if (GetConsoleWindow() != IntPtr.Zero)
            {
                return; // 已经有控制台了
            }

            // 尝试附加到父进程的控制台
            if (!AttachConsole(ATTACH_PARENT_PROCESS))
            {
                // 如果失败，分配新的控制台
                if (AllocConsole())
                {
                    _consoleAllocatedByUs = true;
                }
            }
        }

        /// <summary>
        /// 释放控制台
        /// </summary>
        public static void ReleaseConsole()
        {
            if (GetConsoleWindow() != IntPtr.Zero && _consoleAllocatedByUs)
            {
                FreeConsole();
                _consoleAllocatedByUs = false;
            }
        }

        /// <summary>
        /// 等待用户输入（仅在新分配的控制台中）
        /// </summary>
        public static void WaitForInput()
        {
            // 只有当控制台是我们分配的时候才等待输入
            // 如果是从命令行启动的，不需要等待
            if (!_consoleAllocatedByUs)
            {
                return; // 从命令行启动，不等待
            }
            
            try
            {
                if (Console.KeyAvailable)
                {
                    Console.ReadKey(true); // 清除缓冲区
                }
                Console.WriteLine("按任意键继续...");
                Console.ReadKey(true);
            }
            catch
            {
                // 忽略错误，可能是因为没有控制台或其他问题
            }
        }

        /// <summary>
        /// 自动关闭控制台（如果是我们分配的）
        /// </summary>
        public static void AutoCloseConsole()
        {
            if (_consoleAllocatedByUs)
            {
                // 如果是我们分配的控制台，自动关闭
                ReleaseConsole();
            }
            // 如果是从命令行启动的，控制台会自动返回命令行
        }
    }
}
