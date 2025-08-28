namespace FileUpdater
{
    partial class SettingsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTargetProgram = new Label();
            this.txtTargetProgram = new TextBox();
            this.chkLaunchAfterUpdate = new CheckBox();
            this.lblTimeout = new Label();
            this.numTimeout = new NumericUpDown();
            this.lblRetryCount = new Label();
            this.numRetryCount = new NumericUpDown();
            this.btnOK = new Button();
            this.btnCancel = new Button();
            this.btnBrowse = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRetryCount)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTargetProgram
            // 
            this.lblTargetProgram.AutoSize = true;
            this.lblTargetProgram.Location = new Point(12, 15);
            this.lblTargetProgram.Name = "lblTargetProgram";
            this.lblTargetProgram.Size = new Size(68, 17);
            this.lblTargetProgram.TabIndex = 0;
            this.lblTargetProgram.Text = "目标程序:";
            // 
            // txtTargetProgram
            // 
            this.txtTargetProgram.Location = new Point(86, 12);
            this.txtTargetProgram.Name = "txtTargetProgram";
            this.txtTargetProgram.Size = new Size(250, 23);
            this.txtTargetProgram.TabIndex = 1;
            // 
            // chkLaunchAfterUpdate
            // 
            this.chkLaunchAfterUpdate.AutoSize = true;
            this.chkLaunchAfterUpdate.Location = new Point(12, 50);
            this.chkLaunchAfterUpdate.Name = "chkLaunchAfterUpdate";
            this.chkLaunchAfterUpdate.Size = new Size(147, 21);
            this.chkLaunchAfterUpdate.TabIndex = 3;
            this.chkLaunchAfterUpdate.Text = "更新完成后启动程序";
            this.chkLaunchAfterUpdate.UseVisualStyleBackColor = true;
            // 
            // lblTimeout
            // 
            this.lblTimeout.AutoSize = true;
            this.lblTimeout.Location = new Point(12, 85);
            this.lblTimeout.Name = "lblTimeout";
            this.lblTimeout.Size = new Size(92, 17);
            this.lblTimeout.TabIndex = 4;
            this.lblTimeout.Text = "超时时间(秒):";
            // 
            // numTimeout
            // 
            this.numTimeout.Location = new Point(110, 83);
            this.numTimeout.Maximum = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.numTimeout.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numTimeout.Name = "numTimeout";
            this.numTimeout.Size = new Size(100, 23);
            this.numTimeout.TabIndex = 5;
            this.numTimeout.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // lblRetryCount
            // 
            this.lblRetryCount.AutoSize = true;
            this.lblRetryCount.Location = new Point(12, 120);
            this.lblRetryCount.Name = "lblRetryCount";
            this.lblRetryCount.Size = new Size(68, 17);
            this.lblRetryCount.TabIndex = 6;
            this.lblRetryCount.Text = "重试次数:";
            // 
            // numRetryCount
            // 
            this.numRetryCount.Location = new Point(86, 118);
            this.numRetryCount.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numRetryCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numRetryCount.Name = "numRetryCount";
            this.numRetryCount.Size = new Size(100, 23);
            this.numRetryCount.TabIndex = 7;
            this.numRetryCount.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // btnOK
            // 
            this.btnOK.DialogResult = DialogResult.OK;
            this.btnOK.Location = new Point(180, 160);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new Size(75, 30);
            this.btnOK.TabIndex = 8;
            this.btnOK.Text = "确定";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new EventHandler(this.BtnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = DialogResult.Cancel;
            this.btnCancel.Location = new Point(270, 160);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(75, 30);
            this.btnCancel.TabIndex = 9;
            this.btnCancel.Text = "取消";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnBrowse
            // 
            this.btnBrowse.Location = new Point(342, 12);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new Size(30, 23);
            this.btnBrowse.TabIndex = 2;
            this.btnBrowse.Text = "...";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new EventHandler(this.BtnBrowse_Click);
            // 
            // SettingsForm
            // 
            this.AcceptButton = this.btnOK;
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new Size(384, 202);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.numRetryCount);
            this.Controls.Add(this.lblRetryCount);
            this.Controls.Add(this.numTimeout);
            this.Controls.Add(this.lblTimeout);
            this.Controls.Add(this.chkLaunchAfterUpdate);
            this.Controls.Add(this.txtTargetProgram);
            this.Controls.Add(this.lblTargetProgram);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingsForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "设置";
            ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRetryCount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label lblTargetProgram;
        private TextBox txtTargetProgram;
        private CheckBox chkLaunchAfterUpdate;
        private Label lblTimeout;
        private NumericUpDown numTimeout;
        private Label lblRetryCount;
        private NumericUpDown numRetryCount;
        private Button btnOK;
        private Button btnCancel;
        private Button btnBrowse;
    }
}
