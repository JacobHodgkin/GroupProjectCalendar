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
            this.CoordinateMeetingButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.CalendarLabel = new System.Windows.Forms.Label();
            this.CalendarPanel = new System.Windows.Forms.Panel();
            this.LoginPanel = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.IdLoginUpDown = new System.Windows.Forms.NumericUpDown();
            this.LoginButton = new System.Windows.Forms.Button();
            this.LoginPanelBanner = new System.Windows.Forms.Panel();
            this.LoginLabel = new System.Windows.Forms.Label();
            this.TopBannerPanel.SuspendLayout();
            this.CalendarPanel.SuspendLayout();
            this.LoginPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.IdLoginUpDown)).BeginInit();
            this.LoginPanelBanner.SuspendLayout();
            this.SuspendLayout();
            // 
            // TopBannerPanel
            // 
            this.TopBannerPanel.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.TopBannerPanel.Controls.Add(this.CoordinateMeetingButton);
            this.TopBannerPanel.Controls.Add(this.label1);
            this.TopBannerPanel.Controls.Add(this.CalendarLabel);
            this.TopBannerPanel.Location = new System.Drawing.Point(-2, 1);
            this.TopBannerPanel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.TopBannerPanel.Name = "TopBannerPanel";
            this.TopBannerPanel.Size = new System.Drawing.Size(769, 81);
            this.TopBannerPanel.TabIndex = 0;
            // 
            // CoordinateMeetingButton
            // 
            this.CoordinateMeetingButton.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.CoordinateMeetingButton.Location = new System.Drawing.Point(625, 17);
            this.CoordinateMeetingButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.CoordinateMeetingButton.Name = "CoordinateMeetingButton";
            this.CoordinateMeetingButton.Size = new System.Drawing.Size(99, 19);
            this.CoordinateMeetingButton.TabIndex = 2;
            this.CoordinateMeetingButton.Text = "Coordinate Meeting";
            this.CoordinateMeetingButton.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(412, 17);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "User Type: ";
            // 
            // CalendarLabel
            // 
            this.CalendarLabel.AutoSize = true;
            this.CalendarLabel.Font = new System.Drawing.Font("Arial", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CalendarLabel.Location = new System.Drawing.Point(10, 6);
            this.CalendarLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.CalendarLabel.Name = "CalendarLabel";
            this.CalendarLabel.Size = new System.Drawing.Size(262, 33);
            this.CalendarLabel.TabIndex = 0;
            this.CalendarLabel.Text = "Personal Calendar";
            // 
            // CalendarPanel
            // 
            this.CalendarPanel.Controls.Add(this.TopBannerPanel);
            this.CalendarPanel.Location = new System.Drawing.Point(-2, 1);
            this.CalendarPanel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.CalendarPanel.Name = "CalendarPanel";
            this.CalendarPanel.Size = new System.Drawing.Size(766, 419);
            this.CalendarPanel.TabIndex = 1;
            // 
            // LoginPanel
            // 
            this.LoginPanel.AutoSize = true;
            this.LoginPanel.Controls.Add(this.LoginPanelBanner);
            this.LoginPanel.Controls.Add(this.label2);
            this.LoginPanel.Controls.Add(this.IdLoginUpDown);
            this.LoginPanel.Controls.Add(this.LoginButton);
            this.LoginPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LoginPanel.Location = new System.Drawing.Point(0, 0);
            this.LoginPanel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.LoginPanel.Name = "LoginPanel";
            this.LoginPanel.Size = new System.Drawing.Size(762, 422);
            this.LoginPanel.TabIndex = 1;
            this.LoginPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.LoginPanel_Paint);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(216, 187);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(342, 33);
            this.label2.TabIndex = 3;
            this.label2.Text = "Please input Id for Login";
            // 
            // IdLoginUpDown
            // 
            this.IdLoginUpDown.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IdLoginUpDown.Location = new System.Drawing.Point(335, 255);
            this.IdLoginUpDown.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.IdLoginUpDown.Maximum = new decimal(new int[] {
            99,
            0,
            0,
            0});
            this.IdLoginUpDown.Name = "IdLoginUpDown";
            this.IdLoginUpDown.Size = new System.Drawing.Size(55, 39);
            this.IdLoginUpDown.TabIndex = 2;
            // 
            // LoginButton
            // 
            this.LoginButton.BackColor = System.Drawing.SystemColors.ControlDark;
            this.LoginButton.Font = new System.Drawing.Font("Arial", 21F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LoginButton.Location = new System.Drawing.Point(310, 356);
            this.LoginButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.LoginButton.Name = "LoginButton";
            this.LoginButton.Size = new System.Drawing.Size(104, 57);
            this.LoginButton.TabIndex = 1;
            this.LoginButton.Text = "Login";
            this.LoginButton.UseVisualStyleBackColor = false;
            this.LoginButton.Click += new System.EventHandler(this.LoginButton_Click);
            // 
            // LoginPanelBanner
            // 
            this.LoginPanelBanner.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.LoginPanelBanner.Controls.Add(this.LoginLabel);
            this.LoginPanelBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.LoginPanelBanner.Location = new System.Drawing.Point(0, 0);
            this.LoginPanelBanner.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.LoginPanelBanner.Name = "LoginPanelBanner";
            this.LoginPanelBanner.Size = new System.Drawing.Size(762, 81);
            this.LoginPanelBanner.TabIndex = 0;
            // 
            // LoginLabel
            // 
            this.LoginLabel.AutoSize = true;
            this.LoginLabel.Font = new System.Drawing.Font("Arial", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LoginLabel.Location = new System.Drawing.Point(214, 19);
            this.LoginLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LoginLabel.Name = "LoginLabel";
            this.LoginLabel.Size = new System.Drawing.Size(346, 33);
            this.LoginLabel.TabIndex = 0;
            this.LoginLabel.Text = "Personal Calendar Login";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(762, 422);
            this.Controls.Add(this.CalendarPanel);
            this.Controls.Add(this.LoginPanel);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.TopBannerPanel.ResumeLayout(false);
            this.TopBannerPanel.PerformLayout();
            this.CalendarPanel.ResumeLayout(false);
            this.LoginPanel.ResumeLayout(false);
            this.LoginPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.IdLoginUpDown)).EndInit();
            this.LoginPanelBanner.ResumeLayout(false);
            this.LoginPanelBanner.PerformLayout();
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

