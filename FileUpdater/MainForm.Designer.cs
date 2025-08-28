namespace FileUpdater
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblServerUrl = new Label();
            this.txtServerUrl = new TextBox();
            this.lblCurrentVersion = new Label();
            this.lblLatestVersion = new Label();
            this.btnCheckUpdate = new Button();
            this.btnStartUpdate = new Button();
            this.btnSettings = new Button();
            this.btnAbout = new Button();
            this.txtLog = new TextBox();
            this.progressBar = new ProgressBar();
            this.lblProgress = new Label();
            this.SuspendLayout();
            // 
            // lblServerUrl
            // 
            this.lblServerUrl.AutoSize = true;
            this.lblServerUrl.Location = new Point(12, 15);
            this.lblServerUrl.Name = "lblServerUrl";
            this.lblServerUrl.Size = new Size(80, 17);
            this.lblServerUrl.TabIndex = 0;
            this.lblServerUrl.Text = "服务器地址:";
            // 
            // txtServerUrl
            // 
            this.txtServerUrl.Location = new Point(98, 12);
            this.txtServerUrl.Name = "txtServerUrl";
            this.txtServerUrl.Size = new Size(350, 23);
            this.txtServerUrl.TabIndex = 1;
            this.txtServerUrl.Text = "https://update.example.com";
            // 
            // lblCurrentVersion
            // 
            this.lblCurrentVersion.AutoSize = true;
            this.lblCurrentVersion.Location = new Point(12, 50);
            this.lblCurrentVersion.Name = "lblCurrentVersion";
            this.lblCurrentVersion.Size = new Size(80, 17);
            this.lblCurrentVersion.TabIndex = 2;
            this.lblCurrentVersion.Text = "当前版本: v1.0.0";
            // 
            // lblLatestVersion
            // 
            this.lblLatestVersion.AutoSize = true;
            this.lblLatestVersion.Location = new Point(250, 50);
            this.lblLatestVersion.Name = "lblLatestVersion";
            this.lblLatestVersion.Size = new Size(80, 17);
            this.lblLatestVersion.TabIndex = 3;
            this.lblLatestVersion.Text = "最新版本: 检查中...";
            // 
            // btnCheckUpdate
            // 
            this.btnCheckUpdate.Location = new Point(12, 85);
            this.btnCheckUpdate.Name = "btnCheckUpdate";
            this.btnCheckUpdate.Size = new Size(100, 30);
            this.btnCheckUpdate.TabIndex = 4;
            this.btnCheckUpdate.Text = "检查更新";
            this.btnCheckUpdate.UseVisualStyleBackColor = true;
            this.btnCheckUpdate.Click += new EventHandler(this.BtnCheckUpdate_Click);
            // 
            // btnStartUpdate
            // 
            this.btnStartUpdate.Enabled = false;
            this.btnStartUpdate.Location = new Point(130, 85);
            this.btnStartUpdate.Name = "btnStartUpdate";
            this.btnStartUpdate.Size = new Size(100, 30);
            this.btnStartUpdate.TabIndex = 5;
            this.btnStartUpdate.Text = "开始更新";
            this.btnStartUpdate.UseVisualStyleBackColor = true;
            this.btnStartUpdate.Click += new EventHandler(this.BtnStartUpdate_Click);
            // 
            // btnSettings
            // 
            this.btnSettings.Location = new Point(248, 85);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new Size(100, 30);
            this.btnSettings.TabIndex = 6;
            this.btnSettings.Text = "设置";
            this.btnSettings.UseVisualStyleBackColor = true;
            this.btnSettings.Click += new EventHandler(this.BtnSettings_Click);
            // 
            // btnAbout
            // 
            this.btnAbout.Location = new Point(366, 85);
            this.btnAbout.Name = "btnAbout";
            this.btnAbout.Size = new Size(100, 30);
            this.btnAbout.TabIndex = 7;
            this.btnAbout.Text = "关于";
            this.btnAbout.UseVisualStyleBackColor = true;
            this.btnAbout.Click += new EventHandler(this.BtnAbout_Click);
            // 
            // txtLog
            // 
            this.txtLog.Location = new Point(12, 125);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = ScrollBars.Vertical;
            this.txtLog.Size = new Size(454, 200);
            this.txtLog.TabIndex = 8;
            // 
            // progressBar
            // 
            this.progressBar.Location = new Point(12, 355);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new Size(454, 23);
            this.progressBar.TabIndex = 9;
            // 
            // lblProgress
            // 
            this.lblProgress.AutoSize = true;
            this.lblProgress.Location = new Point(12, 335);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new Size(44, 17);
            this.lblProgress.TabIndex = 10;
            this.lblProgress.Text = "进度: ";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(484, 391);
            this.Controls.Add(this.lblProgress);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.btnAbout);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.btnStartUpdate);
            this.Controls.Add(this.btnCheckUpdate);
            this.Controls.Add(this.lblLatestVersion);
            this.Controls.Add(this.lblCurrentVersion);
            this.Controls.Add(this.txtServerUrl);
            this.Controls.Add(this.lblServerUrl);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "文件自动更新工具 v1.0";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label lblServerUrl;
        private TextBox txtServerUrl;
        private Label lblCurrentVersion;
        private Label lblLatestVersion;
        private Button btnCheckUpdate;
        private Button btnStartUpdate;
        private Button btnSettings;
        private Button btnAbout;
        private TextBox txtLog;
        private ProgressBar progressBar;
        private Label lblProgress;
    }
}
