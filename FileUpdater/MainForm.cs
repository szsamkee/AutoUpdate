namespace FileUpdater
{
    /// <summary>
    /// 主窗体
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly AppConfig _config;
        private UpdateManager? _updateManager;
        private bool _isUpdating = false;

        public MainForm()
        {
            InitializeComponent();
            _config = AppConfig.Load();
            InitializeForm();
        }

        private void InitializeForm()
        {
            // 设置服务器地址
            txtServerUrl.Text = _config.ServerBaseUrl;

            // 添加日志
            AddLog("程序启动完成");
            AddLog($"配置文件加载完成，目标程序: {_config.TargetProgram}");
        }

        private async void BtnCheckUpdate_Click(object sender, EventArgs e)
        {
            if (_isUpdating) return;

            try
            {
                SetControlsEnabled(false);
                progressBar.Value = 0;
                lblProgress.Text = "进度: 检查更新中...";

                // 更新配置中的服务器地址
                _config.ServerBaseUrl = txtServerUrl.Text.Trim();
                _config.Save();

                _updateManager = new UpdateManager(_config);

                AddLog("正在检查服务器更新...");

                // 这里只检查，不下载
                var httpManager = new HttpManager(_config);
                var serverManifest = await httpManager.GetServerManifestAsync();
                
                if (serverManifest != null)
                {
                    lblLatestVersion.Text = $"最新版本: {serverManifest.Version}";
                    
                    var localManifest = ManifestManager.LoadManifest(_config.LocalManifestFile);
                    var updateList = CompareManifestsForCheck(serverManifest, localManifest);
                    
                    if (updateList.Any())
                    {
                        AddLog($"发现 {updateList.Count} 个文件需要更新");
                        btnStartUpdate.Enabled = true;
                        
                        // 显示需要更新的文件
                        foreach (var file in updateList.Take(5))
                        {
                            AddLog($"  - {file.FileName}");
                        }
                        if (updateList.Count > 5)
                        {
                            AddLog($"  ... 还有 {updateList.Count - 5} 个文件");
                        }
                    }
                    else
                    {
                        AddLog("所有文件都是最新版本");
                        btnStartUpdate.Enabled = true; // 仍然允许启动目标程序
                    }
                }

                httpManager.Dispose();
                lblProgress.Text = "进度: 检查完成";
                progressBar.Value = 100;
            }
            catch (Exception ex)
            {
                AddLog($"检查更新失败: {ex.Message}");
                lblLatestVersion.Text = "最新版本: 检查失败";
                lblProgress.Text = "进度: 检查失败";
            }
            finally
            {
                SetControlsEnabled(true);
            }
        }

        private async void BtnStartUpdate_Click(object sender, EventArgs e)
        {
            if (_isUpdating) return;

            try
            {
                _isUpdating = true;
                SetControlsEnabled(false);
                progressBar.Value = 0;

                if (_updateManager == null)
                {
                    _updateManager = new UpdateManager(_config);
                }

                var progress = new Progress<string>(message =>
                {
                    if (InvokeRequired)
                    {
                        Invoke(new Action(() =>
                        {
                            AddLog(message);
                            lblProgress.Text = $"进度: {message}";
                        }));
                    }
                    else
                    {
                        AddLog(message);
                        lblProgress.Text = $"进度: {message}";
                    }
                });

                var success = await _updateManager.UpdateFilesAsync(progress);

                if (success)
                {
                    AddLog("更新流程完成");
                    lblProgress.Text = "进度: 更新完成";
                    progressBar.Value = 100;
                    
                    // 延时后关闭程序
                    await Task.Delay(2000);
                    Application.Exit();
                }
                else
                {
                    AddLog("更新失败");
                    lblProgress.Text = "进度: 更新失败";
                }
            }
            catch (Exception ex)
            {
                AddLog($"更新过程出错: {ex.Message}");
                lblProgress.Text = "进度: 更新出错";
            }
            finally
            {
                _isUpdating = false;
                SetControlsEnabled(true);
            }
        }

        private void BtnSettings_Click(object sender, EventArgs e)
        {
            var settingsForm = new SettingsForm(_config);
            if (settingsForm.ShowDialog() == DialogResult.OK)
            {
                // 重新加载配置
                _config.Save();
                AddLog("配置已保存");
            }
        }

        private void BtnAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "文件自动更新工具 v1.0\n\n" +
                "功能特性:\n" +
                "- 自动检查服务器文件更新\n" +
                "- MD5校验确保文件完整性\n" +
                "- 支持断点续传和错误恢复\n" +
                "- 更新完成后自动启动目标程序\n\n" +
                "技术栈: .NET 6, WinForms\n" +
                "创建日期: 2025年8月27日",
                "关于",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void AddLog(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => AddLogInternal(message)));
            }
            else
            {
                AddLogInternal(message);
            }
        }

        private void AddLogInternal(string message)
        {
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var logEntry = $"[{timestamp}] {message}";
            
            txtLog.AppendText(logEntry + Environment.NewLine);
            txtLog.ScrollToCaret();
        }

        private void SetControlsEnabled(bool enabled)
        {
            btnCheckUpdate.Enabled = enabled;
            if (!_isUpdating)
            {
                btnStartUpdate.Enabled = enabled;
            }
            btnSettings.Enabled = enabled;
            txtServerUrl.Enabled = enabled;
        }

        private List<FileUpdateInfo> CompareManifestsForCheck(FileManifest serverManifest, FileManifest localManifest)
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

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_isUpdating)
            {
                e.Cancel = true;
                MessageBox.Show("正在更新中，请等待更新完成", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _updateManager?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
