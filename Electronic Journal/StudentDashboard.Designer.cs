namespace Electronic_Journal
{
    partial class StudentDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentDashboard));
            pnlContent = new Panel();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            pnlTopBar = new Panel();
            pnlSidebar = new Panel();
            btnSettings = new Button();
            btnHome = new Button();
            lblAppSubtitle = new Label();
            btnSchedule = new Button();
            lblAppName = new Label();
            btnGrades = new Button();
            pnlContent.SuspendLayout();
            pnlSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlContent
            // 
            pnlContent.Controls.Add(label3);
            pnlContent.Controls.Add(label2);
            pnlContent.Controls.Add(label1);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(240, 70);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(938, 624);
            pnlContent.TabIndex = 7;
            pnlContent.Paint += pnlContent_Paint;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(6, 131);
            label3.Name = "label3";
            label3.Size = new Size(841, 62);
            label3.TabIndex = 5;
            label3.Text = "Переглядай розклад та оцінки одному місці.";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(6, 67);
            label2.Name = "label2";
            label2.Size = new Size(633, 64);
            label2.TabIndex = 4;
            label2.Text = "Панель студента";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(6, 13);
            label1.Name = "label1";
            label1.Size = new Size(756, 64);
            label1.TabIndex = 3;
            label1.Text = "Вітаємо в електронному журналі!\r\n\r\n";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTopBar
            // 
            pnlTopBar.BackColor = Color.White;
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Location = new Point(240, 0);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Size = new Size(938, 70);
            pnlTopBar.TabIndex = 6;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(30, 41, 59);
            pnlSidebar.Controls.Add(btnSettings);
            pnlSidebar.Controls.Add(btnHome);
            pnlSidebar.Controls.Add(lblAppSubtitle);
            pnlSidebar.Controls.Add(btnSchedule);
            pnlSidebar.Controls.Add(lblAppName);
            pnlSidebar.Controls.Add(btnGrades);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(240, 694);
            pnlSidebar.TabIndex = 5;
            pnlSidebar.Paint += this.pnlSidebar_Paint;
            // 
            // btnSettings
            // 
            btnSettings.BackColor = Color.FromArgb(30, 41, 59);
            btnSettings.Cursor = Cursors.Hand;
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.Font = new Font("Segoe UI", 10F);
            btnSettings.ForeColor = Color.White;
            btnSettings.Image = (Image)resources.GetObject("btnSettings.Image");
            btnSettings.ImageAlign = ContentAlignment.MiddleLeft;
            btnSettings.Location = new Point(15, 628);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(210, 42);
            btnSettings.TabIndex = 10;
            btnSettings.Text = "      Налаштування";
            btnSettings.TextAlign = ContentAlignment.MiddleLeft;
            btnSettings.UseVisualStyleBackColor = false;
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.FromArgb(30, 41, 59);
            btnHome.Cursor = Cursors.Hand;
            btnHome.FlatAppearance.BorderSize = 0;
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.Font = new Font("Segoe UI", 10F);
            btnHome.ForeColor = Color.White;
            btnHome.Image = (Image)resources.GetObject("btnHome.Image");
            btnHome.ImageAlign = ContentAlignment.MiddleLeft;
            btnHome.Location = new Point(15, 120);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(210, 42);
            btnHome.TabIndex = 3;
            btnHome.TabStop = false;
            btnHome.Text = "  Головна";
            btnHome.TextAlign = ContentAlignment.MiddleLeft;
            btnHome.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHome.UseVisualStyleBackColor = false;
            // 
            // lblAppSubtitle
            // 
            lblAppSubtitle.Font = new Font("Segoe UI", 8F);
            lblAppSubtitle.ForeColor = Color.FromArgb(173, 184, 201);
            lblAppSubtitle.Location = new Point(20, 65);
            lblAppSubtitle.Name = "lblAppSubtitle";
            lblAppSubtitle.Size = new Size(210, 25);
            lblAppSubtitle.TabIndex = 2;
            lblAppSubtitle.Text = "ПАНЕЛЬ СТУДЕНТА";
            lblAppSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnSchedule
            // 
            btnSchedule.BackColor = Color.FromArgb(30, 41, 59);
            btnSchedule.Cursor = Cursors.Hand;
            btnSchedule.FlatAppearance.BorderSize = 0;
            btnSchedule.FlatStyle = FlatStyle.Flat;
            btnSchedule.Font = new Font("Segoe UI", 10F);
            btnSchedule.ForeColor = Color.White;
            btnSchedule.Image = (Image)resources.GetObject("btnSchedule.Image");
            btnSchedule.ImageAlign = ContentAlignment.MiddleLeft;
            btnSchedule.Location = new Point(15, 172);
            btnSchedule.Name = "btnSchedule";
            btnSchedule.Size = new Size(210, 42);
            btnSchedule.TabIndex = 8;
            btnSchedule.Text = "      Розклад";
            btnSchedule.TextAlign = ContentAlignment.MiddleLeft;
            btnSchedule.UseVisualStyleBackColor = false;
            // 
            // lblAppName
            // 
            lblAppName.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblAppName.ForeColor = Color.White;
            lblAppName.Location = new Point(20, 25);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(200, 35);
            lblAppName.TabIndex = 1;
            lblAppName.Text = "E-Journal";
            lblAppName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnGrades
            // 
            btnGrades.BackColor = Color.FromArgb(30, 41, 59);
            btnGrades.Cursor = Cursors.Hand;
            btnGrades.FlatAppearance.BorderSize = 0;
            btnGrades.FlatStyle = FlatStyle.Flat;
            btnGrades.Font = new Font("Segoe UI", 10F);
            btnGrades.ForeColor = Color.White;
            btnGrades.Image = (Image)resources.GetObject("btnGrades.Image");
            btnGrades.ImageAlign = ContentAlignment.MiddleLeft;
            btnGrades.Location = new Point(15, 221);
            btnGrades.Name = "btnGrades";
            btnGrades.Size = new Size(210, 42);
            btnGrades.TabIndex = 9;
            btnGrades.Text = "      Мої оцінки";
            btnGrades.TextAlign = ContentAlignment.MiddleLeft;
            btnGrades.UseVisualStyleBackColor = false;
            // 
            // StudentDashboard
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1178, 694);
            Controls.Add(pnlContent);
            Controls.Add(pnlTopBar);
            Controls.Add(pnlSidebar);
            Name = "StudentDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student";
            pnlContent.ResumeLayout(false);
            pnlSidebar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlContent;
        private Label label3;
        private Label label2;
        private Label label1;
        private Panel pnlTopBar;
        private Panel pnlSidebar;
        private Button btnSettings;
        private Button btnHome;
        private Label lblAppSubtitle;
        private Button btnSchedule;
        private Label lblAppName;
        private Button btnGrades;
    }
}