namespace Electronic_Journal.Forms.Pages
{
    partial class StudentHomePage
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblDate = new Label();
            lblWelcome = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(27, 27);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(226, 65);
            lblTitle.TabIndex = 20;
            lblTitle.Text = "Вітаємо!";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDate.ForeColor = Color.FromArgb(30, 41, 59);
            lblDate.Location = new Point(32, 92);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(378, 30);
            lblDate.TabIndex = 21;
            lblDate.Text = "Сьогодні, 28 листопада 2026 року";
            lblDate.Click += lblDate_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(30, 41, 59);
            lblWelcome.Location = new Point(32, 122);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(462, 30);
            lblWelcome.TabIndex = 22;
            lblWelcome.Text = "Раді бачити вас в електронному журналі.";
            // 
            // StudentHomePage
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(lblWelcome);
            Controls.Add(lblDate);
            Controls.Add(lblTitle);
            MinimumSize = new Size(800, 500);
            Name = "StudentHomePage";
            Size = new Size(938, 624);
            Load += StudentHomePage_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblDate;
        private Label lblWelcome;
    }
}
