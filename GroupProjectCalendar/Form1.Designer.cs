namespace GroupProjectCalendar
{
    partial class Form1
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
            this.TopBannerPanel = new System.Windows.Forms.Panel();
            this.CalendarLabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.CoordinateMeetingButton = new System.Windows.Forms.Button();
            this.CalendarPanel = new System.Windows.Forms.Panel();
            this.LoginPanel = new System.Windows.Forms.Panel();
            this.LoginPanelBanner = new System.Windows.Forms.Panel();
            this.LoginLabel = new System.Windows.Forms.Label();
            this.LoginButton = new System.Windows.Forms.Button();
            this.IdLoginUpDown = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.TopBannerPanel.SuspendLayout();
            this.CalendarPanel.SuspendLayout();
            this.LoginPanel.SuspendLayout();
            this.LoginPanelBanner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.IdLoginUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // TopBannerPanel
            // 
            this.TopBannerPanel.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.TopBannerPanel.Controls.Add(this.CoordinateMeetingButton);
            this.TopBannerPanel.Controls.Add(this.label1);
            this.TopBannerPanel.Controls.Add(this.CalendarLabel);
            this.TopBannerPanel.Location = new System.Drawing.Point(-2, 1);
            this.TopBannerPanel.Name = "TopBannerPanel";
            this.TopBannerPanel.Size = new System.Drawing.Size(1025, 100);
            this.TopBannerPanel.TabIndex = 0;
            // 
            // CalendarLabel
            // 
            this.CalendarLabel.AutoSize = true;
            this.CalendarLabel.Font = new System.Drawing.Font("Arial", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CalendarLabel.Location = new System.Drawing.Point(14, 8);
            this.CalendarLabel.Name = "CalendarLabel";
            this.CalendarLabel.Size = new System.Drawing.Size(318, 41);
            this.CalendarLabel.TabIndex = 0;
            this.CalendarLabel.Text = "Personal Calendar";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(549, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 24);
            this.label1.TabIndex = 1;
            this.label1.Text = "User Type: ";
            // 
            // CoordinateMeetingButton
            // 
            this.CoordinateMeetingButton.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.CoordinateMeetingButton.Location = new System.Drawing.Point(833, 21);
            this.CoordinateMeetingButton.Name = "CoordinateMeetingButton";
            this.CoordinateMeetingButton.Size = new System.Drawing.Size(132, 23);
            this.CoordinateMeetingButton.TabIndex = 2;
            this.CoordinateMeetingButton.Text = "Coordinate Meeting";
            this.CoordinateMeetingButton.UseVisualStyleBackColor = false;
            // 
            // CalendarPanel
            // 
            this.CalendarPanel.Controls.Add(this.TopBannerPanel);
            this.CalendarPanel.Location = new System.Drawing.Point(-2, 1);
            this.CalendarPanel.Name = "CalendarPanel";
            this.CalendarPanel.Size = new System.Drawing.Size(1022, 516);
            this.CalendarPanel.TabIndex = 1;
            // 
            // LoginPanel
            // 
            this.LoginPanel.AutoSize = true;
            this.LoginPanel.Controls.Add(this.label2);
            this.LoginPanel.Controls.Add(this.IdLoginUpDown);
            this.LoginPanel.Controls.Add(this.LoginButton);
            this.LoginPanel.Controls.Add(this.LoginPanelBanner);
            this.LoginPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LoginPanel.Location = new System.Drawing.Point(0, 0);
            this.LoginPanel.Name = "LoginPanel";
            this.LoginPanel.Size = new System.Drawing.Size(1016, 520);
            this.LoginPanel.TabIndex = 1;
            this.LoginPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.LoginPanel_Paint);
            // 
            // LoginPanelBanner
            // 
            this.LoginPanelBanner.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.LoginPanelBanner.Controls.Add(this.LoginLabel);
            this.LoginPanelBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.LoginPanelBanner.Location = new System.Drawing.Point(0, 0);
            this.LoginPanelBanner.Name = "LoginPanelBanner";
            this.LoginPanelBanner.Size = new System.Drawing.Size(1016, 100);
            this.LoginPanelBanner.TabIndex = 0;
            // 
            // LoginLabel
            // 
            this.LoginLabel.AutoSize = true;
            this.LoginLabel.Font = new System.Drawing.Font("Arial", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LoginLabel.Location = new System.Drawing.Point(285, 23);
            this.LoginLabel.Name = "LoginLabel";
            this.LoginLabel.Size = new System.Drawing.Size(420, 41);
            this.LoginLabel.TabIndex = 0;
            this.LoginLabel.Text = "Personal Calendar Login";
            // 
            // LoginButton
            // 
            this.LoginButton.BackColor = System.Drawing.SystemColors.ControlDark;
            this.LoginButton.Font = new System.Drawing.Font("Arial", 21F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LoginButton.Location = new System.Drawing.Point(414, 438);
            this.LoginButton.Name = "LoginButton";
            this.LoginButton.Size = new System.Drawing.Size(139, 70);
            this.LoginButton.TabIndex = 1;
            this.LoginButton.Text = "Login";
            this.LoginButton.UseVisualStyleBackColor = false;
            this.LoginButton.Click += new System.EventHandler(this.LoginButton_Click);
            // 
            // IdLoginUpDown
            // 
            this.IdLoginUpDown.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IdLoginUpDown.Location = new System.Drawing.Point(447, 314);
            this.IdLoginUpDown.Maximum = new decimal(new int[] {
            99,
            0,
            0,
            0});
            this.IdLoginUpDown.Name = "IdLoginUpDown";
            this.IdLoginUpDown.Size = new System.Drawing.Size(73, 47);
            this.IdLoginUpDown.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(288, 230);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(417, 41);
            this.label2.TabIndex = 3;
            this.label2.Text = "Please input Id for Login";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1016, 520);
            this.Controls.Add(this.LoginPanel);
            this.Controls.Add(this.CalendarPanel);
            this.Name = "Form1";
            this.Text = "Form1";
            this.TopBannerPanel.ResumeLayout(false);
            this.TopBannerPanel.PerformLayout();
            this.CalendarPanel.ResumeLayout(false);
            this.LoginPanel.ResumeLayout(false);
            this.LoginPanel.PerformLayout();
            this.LoginPanelBanner.ResumeLayout(false);
            this.LoginPanelBanner.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.IdLoginUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel TopBannerPanel;
        private System.Windows.Forms.Button CoordinateMeetingButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label CalendarLabel;
        private System.Windows.Forms.Panel CalendarPanel;
        private System.Windows.Forms.Panel LoginPanel;
        private System.Windows.Forms.Panel LoginPanelBanner;
        private System.Windows.Forms.Label LoginLabel;
        private System.Windows.Forms.NumericUpDown IdLoginUpDown;
        private System.Windows.Forms.Button LoginButton;
        private System.Windows.Forms.Label label2;
    }
}

