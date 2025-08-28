namespace FileUpdater
{
    /// <summary>
    /// 设置窗体
    /// </summary>
    public partial class SettingsForm : Form
    {
        private readonly AppConfig _config;

        public SettingsForm(AppConfig config)
        {
            InitializeComponent();
            _config = config;
            LoadSettings();
        }

        private void LoadSettings()
        {
            txtTargetProgram.Text = _config.TargetProgram;
            chkLaunchAfterUpdate.Checked = _config.LaunchAfterUpdate;
            numTimeout.Value = _config.TimeoutSeconds;
            numRetryCount.Value = _config.MaxRetryCount;
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            try
            {
                // 验证目标程序路径
                if (string.IsNullOrWhiteSpace(txtTargetProgram.Text))
                {
                    MessageBox.Show("请输入目标程序路径", "验证错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTargetProgram.Focus();
                    return;
                }

                // 保存设置
                _config.TargetProgram = txtTargetProgram.Text.Trim();
                _config.LaunchAfterUpdate = chkLaunchAfterUpdate.Checked;
                _config.TimeoutSeconds = (int)numTimeout.Value;
                _config.MaxRetryCount = (int)numRetryCount.Value;

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存设置失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            using var openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "选择目标程序";
            openFileDialog.Filter = "可执行文件 (*.exe)|*.exe|所有文件 (*.*)|*.*";
            openFileDialog.InitialDirectory = Directory.GetCurrentDirectory();

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // 转换为相对路径
                var relativePath = Path.GetRelativePath(Directory.GetCurrentDirectory(), openFileDialog.FileName);
                txtTargetProgram.Text = relativePath;
            }
        }
    }
}
