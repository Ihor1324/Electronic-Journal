namespace Electronic_Journal
{
    partial class AdminDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminDashboard));
            pnlSidebar = new Panel();
            btnSettings = new Button();
            btnAccounts = new Button();
            btnHome = new Button();
            btnGrades = new Button();
            lblAppSubtitle = new Label();
            btnGroups = new Button();
            lblAppName = new Label();
            btnSubjects = new Button();
            btnStudents = new Button();
            btnTeachers = new Button();
            pnlTopBar = new Panel();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            pnlContent = new Panel();
            lblActiveUsersTitle = new Label();
            pnlActiveUsersCard = new Panel();
            lblActiveUsersCount = new Label();
            lblAccountsTitle = new Label();
            pnlAccountsCard = new Panel();
            lblAccountsCount = new Label();
            pnlSubjectsCard = new Panel();
            lblSubjectsCount = new Label();
            lblSubjectsTitle = new Label();
            pnlGroupsCard = new Panel();
            lblGroupsCount = new Label();
            lblGroupsTitle = new Label();
            pnlTeachersCard = new Panel();
            lblTeachersCount = new Label();
            lblTeachersTitle = new Label();
            lblStudentsCount = new Label();
            lblStudentsTitle = new Label();
            pnlStudentsCard = new Panel();
            pnlSidebar.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlActiveUsersCard.SuspendLayout();
            pnlAccountsCard.SuspendLayout();
            pnlSubjectsCard.SuspendLayout();
            pnlGroupsCard.SuspendLayout();
            pnlTeachersCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(30, 41, 59);
            pnlSidebar.Controls.Add(btnSettings);
            pnlSidebar.Controls.Add(btnAccounts);
            pnlSidebar.Controls.Add(btnHome);
            pnlSidebar.Controls.Add(btnGrades);
            pnlSidebar.Controls.Add(lblAppSubtitle);
            pnlSidebar.Controls.Add(btnGroups);
            pnlSidebar.Controls.Add(lblAppName);
            pnlSidebar.Controls.Add(btnSubjects);
            pnlSidebar.Controls.Add(btnStudents);
            pnlSidebar.Controls.Add(btnTeachers);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(240, 694);
            pnlSidebar.TabIndex = 0;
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
            btnSettings.Location = new Point(15, 470);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(210, 42);
            btnSettings.TabIndex = 10;
            btnSettings.Text = "      Налаштування";
            btnSettings.TextAlign = ContentAlignment.MiddleLeft;
            btnSettings.UseVisualStyleBackColor = false;
            // 
            // btnAccounts
            // 
            btnAccounts.BackColor = Color.FromArgb(30, 41, 59);
            btnAccounts.Cursor = Cursors.Hand;
            btnAccounts.FlatAppearance.BorderSize = 0;
            btnAccounts.FlatStyle = FlatStyle.Flat;
            btnAccounts.Font = new Font("Segoe UI", 10F);
            btnAccounts.ForeColor = Color.White;
            btnAccounts.Image = (Image)resources.GetObject("btnAccounts.Image");
            btnAccounts.ImageAlign = ContentAlignment.MiddleLeft;
            btnAccounts.Location = new Point(15, 420);
            btnAccounts.Name = "btnAccounts";
            btnAccounts.Size = new Size(210, 42);
            btnAccounts.TabIndex = 6;
            btnAccounts.Text = "      Облікові записи";
            btnAccounts.TextAlign = ContentAlignment.MiddleLeft;
            btnAccounts.UseVisualStyleBackColor = false;
            btnAccounts.Click += btnAccounts_Click;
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
            btnHome.Click += btnHome_Click;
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
            btnGrades.Location = new Point(15, 370);
            btnGrades.Name = "btnGrades";
            btnGrades.Size = new Size(210, 42);
            btnGrades.TabIndex = 7;
            btnGrades.Text = "      Журнал оцінок";
            btnGrades.TextAlign = ContentAlignment.MiddleLeft;
            btnGrades.UseVisualStyleBackColor = false;
            // 
            // lblAppSubtitle
            // 
            lblAppSubtitle.Font = new Font("Segoe UI", 8F);
            lblAppSubtitle.ForeColor = Color.FromArgb(173, 184, 201);
            lblAppSubtitle.Location = new Point(20, 65);
            lblAppSubtitle.Name = "lblAppSubtitle";
            lblAppSubtitle.Size = new Size(210, 25);
            lblAppSubtitle.TabIndex = 2;
            lblAppSubtitle.Text = "ПАНЕЛЬ АДМІНІСТРАТОРА";
            lblAppSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnGroups
            // 
            btnGroups.BackColor = Color.FromArgb(30, 41, 59);
            btnGroups.Cursor = Cursors.Hand;
            btnGroups.FlatAppearance.BorderSize = 0;
            btnGroups.FlatStyle = FlatStyle.Flat;
            btnGroups.Font = new Font("Segoe UI", 10F);
            btnGroups.ForeColor = Color.White;
            btnGroups.Image = (Image)resources.GetObject("btnGroups.Image");
            btnGroups.ImageAlign = ContentAlignment.MiddleLeft;
            btnGroups.Location = new Point(15, 270);
            btnGroups.Name = "btnGroups";
            btnGroups.Size = new Size(210, 42);
            btnGroups.TabIndex = 8;
            btnGroups.Text = "      Навчальні групи";
            btnGroups.TextAlign = ContentAlignment.MiddleLeft;
            btnGroups.UseVisualStyleBackColor = false;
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
            lblAppName.Click += label1_Click;
            // 
            // btnSubjects
            // 
            btnSubjects.BackColor = Color.FromArgb(30, 41, 59);
            btnSubjects.Cursor = Cursors.Hand;
            btnSubjects.FlatAppearance.BorderSize = 0;
            btnSubjects.FlatStyle = FlatStyle.Flat;
            btnSubjects.Font = new Font("Segoe UI", 10F);
            btnSubjects.ForeColor = Color.White;
            btnSubjects.Image = (Image)resources.GetObject("btnSubjects.Image");
            btnSubjects.ImageAlign = ContentAlignment.MiddleLeft;
            btnSubjects.Location = new Point(15, 320);
            btnSubjects.Name = "btnSubjects";
            btnSubjects.Size = new Size(210, 42);
            btnSubjects.TabIndex = 9;
            btnSubjects.Text = "      Предмети";
            btnSubjects.TextAlign = ContentAlignment.MiddleLeft;
            btnSubjects.UseVisualStyleBackColor = false;
            btnSubjects.Click += btnSubjects_Click;
            // 
            // btnStudents
            // 
            btnStudents.BackColor = Color.FromArgb(30, 41, 59);
            btnStudents.Cursor = Cursors.Hand;
            btnStudents.FlatAppearance.BorderSize = 0;
            btnStudents.FlatStyle = FlatStyle.Flat;
            btnStudents.Font = new Font("Segoe UI", 10F);
            btnStudents.ForeColor = Color.White;
            btnStudents.Image = (Image)resources.GetObject("btnStudents.Image");
            btnStudents.ImageAlign = ContentAlignment.MiddleLeft;
            btnStudents.Location = new Point(15, 170);
            btnStudents.Name = "btnStudents";
            btnStudents.Size = new Size(210, 42);
            btnStudents.TabIndex = 4;
            btnStudents.Text = "      Студенти";
            btnStudents.TextAlign = ContentAlignment.MiddleLeft;
            btnStudents.UseVisualStyleBackColor = false;
            btnStudents.Click += btnStudents_Click;
            // 
            // btnTeachers
            // 
            btnTeachers.BackColor = Color.FromArgb(30, 41, 59);
            btnTeachers.Cursor = Cursors.Hand;
            btnTeachers.FlatAppearance.BorderSize = 0;
            btnTeachers.FlatStyle = FlatStyle.Flat;
            btnTeachers.Font = new Font("Segoe UI", 10F);
            btnTeachers.ForeColor = Color.White;
            btnTeachers.Image = (Image)resources.GetObject("btnTeachers.Image");
            btnTeachers.ImageAlign = ContentAlignment.MiddleLeft;
            btnTeachers.Location = new Point(15, 220);
            btnTeachers.Name = "btnTeachers";
            btnTeachers.Size = new Size(210, 42);
            btnTeachers.TabIndex = 5;
            btnTeachers.Text = "      Викладачі";
            btnTeachers.TextAlign = ContentAlignment.MiddleLeft;
            btnTeachers.UseVisualStyleBackColor = false;
            btnTeachers.Click += button2_Click;
            // 
            // pnlTopBar
            // 
            pnlTopBar.BackColor = Color.White;
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Location = new Point(240, 0);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Size = new Size(938, 70);
            pnlTopBar.TabIndex = 1;
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // pnlContent
            // 
            pnlContent.Controls.Add(lblActiveUsersTitle);
            pnlContent.Controls.Add(pnlActiveUsersCard);
            pnlContent.Controls.Add(lblAccountsTitle);
            pnlContent.Controls.Add(pnlAccountsCard);
            pnlContent.Controls.Add(pnlSubjectsCard);
            pnlContent.Controls.Add(pnlGroupsCard);
            pnlContent.Controls.Add(pnlTeachersCard);
            pnlContent.Controls.Add(lblStudentsCount);
            pnlContent.Controls.Add(lblStudentsTitle);
            pnlContent.Controls.Add(pnlStudentsCard);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(240, 70);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(938, 624);
            pnlContent.TabIndex = 3;
            pnlContent.Paint += pnlContent_Paint;
            // 
            // lblActiveUsersTitle
            // 
            lblActiveUsersTitle.AutoSize = true;
            lblActiveUsersTitle.BackColor = Color.White;
            lblActiveUsersTitle.Font = new Font("Segoe UI", 10F);
            lblActiveUsersTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblActiveUsersTitle.Location = new Point(488, 186);
            lblActiveUsersTitle.Name = "lblActiveUsersTitle";
            lblActiveUsersTitle.Size = new Size(225, 28);
            lblActiveUsersTitle.TabIndex = 10;
            lblActiveUsersTitle.Text = "Активних користувачів";
            // 
            // pnlActiveUsersCard
            // 
            pnlActiveUsersCard.BackColor = Color.White;
            pnlActiveUsersCard.Controls.Add(lblActiveUsersCount);
            pnlActiveUsersCard.Location = new Point(479, 185);
            pnlActiveUsersCard.Name = "pnlActiveUsersCard";
            pnlActiveUsersCard.Size = new Size(447, 142);
            pnlActiveUsersCard.TabIndex = 9;
            // 
            // lblActiveUsersCount
            // 
            lblActiveUsersCount.AutoSize = true;
            lblActiveUsersCount.BackColor = Color.White;
            lblActiveUsersCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblActiveUsersCount.Location = new Point(10, 46);
            lblActiveUsersCount.Name = "lblActiveUsersCount";
            lblActiveUsersCount.Size = new Size(56, 65);
            lblActiveUsersCount.TabIndex = 11;
            lblActiveUsersCount.Text = "0";
            lblActiveUsersCount.Click += label3_Click;
            // 
            // lblAccountsTitle
            // 
            lblAccountsTitle.AutoSize = true;
            lblAccountsTitle.BackColor = Color.White;
            lblAccountsTitle.Font = new Font("Segoe UI", 10F);
            lblAccountsTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblAccountsTitle.Location = new Point(34, 186);
            lblAccountsTitle.Name = "lblAccountsTitle";
            lblAccountsTitle.Size = new Size(352, 28);
            lblAccountsTitle.TabIndex = 7;
            lblAccountsTitle.Text = "Усього облікових записів в програмі";
            lblAccountsTitle.Click += label2_Click_1;
            // 
            // pnlAccountsCard
            // 
            pnlAccountsCard.BackColor = Color.White;
            pnlAccountsCard.Controls.Add(lblAccountsCount);
            pnlAccountsCard.Location = new Point(25, 185);
            pnlAccountsCard.Name = "pnlAccountsCard";
            pnlAccountsCard.Size = new Size(447, 142);
            pnlAccountsCard.TabIndex = 6;
            // 
            // lblAccountsCount
            // 
            lblAccountsCount.AutoSize = true;
            lblAccountsCount.BackColor = Color.White;
            lblAccountsCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblAccountsCount.Location = new Point(9, 46);
            lblAccountsCount.Name = "lblAccountsCount";
            lblAccountsCount.Size = new Size(56, 65);
            lblAccountsCount.TabIndex = 8;
            lblAccountsCount.Text = "0";
            // 
            // pnlSubjectsCard
            // 
            pnlSubjectsCard.BackColor = Color.White;
            pnlSubjectsCard.Controls.Add(lblSubjectsCount);
            pnlSubjectsCard.Controls.Add(lblSubjectsTitle);
            pnlSubjectsCard.Location = new Point(706, 25);
            pnlSubjectsCard.Name = "pnlSubjectsCard";
            pnlSubjectsCard.Size = new Size(220, 130);
            pnlSubjectsCard.TabIndex = 5;
            // 
            // lblSubjectsCount
            // 
            lblSubjectsCount.AutoSize = true;
            lblSubjectsCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblSubjectsCount.Location = new Point(10, 30);
            lblSubjectsCount.Name = "lblSubjectsCount";
            lblSubjectsCount.Size = new Size(56, 65);
            lblSubjectsCount.TabIndex = 5;
            lblSubjectsCount.Text = "0";
            // 
            // lblSubjectsTitle
            // 
            lblSubjectsTitle.AutoSize = true;
            lblSubjectsTitle.Font = new Font("Segoe UI", 10F);
            lblSubjectsTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubjectsTitle.Location = new Point(5, 5);
            lblSubjectsTitle.Name = "lblSubjectsTitle";
            lblSubjectsTitle.Size = new Size(172, 28);
            lblSubjectsTitle.TabIndex = 4;
            lblSubjectsTitle.Text = "Усього предметів";
            lblSubjectsTitle.Click += lblSubjectsTitle_Click;
            // 
            // pnlGroupsCard
            // 
            pnlGroupsCard.BackColor = Color.White;
            pnlGroupsCard.Controls.Add(lblGroupsCount);
            pnlGroupsCard.Controls.Add(lblGroupsTitle);
            pnlGroupsCard.Location = new Point(479, 25);
            pnlGroupsCard.Name = "pnlGroupsCard";
            pnlGroupsCard.Size = new Size(220, 130);
            pnlGroupsCard.TabIndex = 4;
            // 
            // lblGroupsCount
            // 
            lblGroupsCount.AutoSize = true;
            lblGroupsCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblGroupsCount.Location = new Point(10, 30);
            lblGroupsCount.Name = "lblGroupsCount";
            lblGroupsCount.Size = new Size(56, 65);
            lblGroupsCount.TabIndex = 5;
            lblGroupsCount.Text = "0";
            // 
            // lblGroupsTitle
            // 
            lblGroupsTitle.AutoSize = true;
            lblGroupsTitle.Font = new Font("Segoe UI", 10F);
            lblGroupsTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblGroupsTitle.Location = new Point(5, 5);
            lblGroupsTitle.Name = "lblGroupsTitle";
            lblGroupsTitle.Size = new Size(165, 28);
            lblGroupsTitle.TabIndex = 4;
            lblGroupsTitle.Text = "Навчальні групи";
            lblGroupsTitle.Click += label2_Click;
            // 
            // pnlTeachersCard
            // 
            pnlTeachersCard.BackColor = Color.White;
            pnlTeachersCard.Controls.Add(lblTeachersCount);
            pnlTeachersCard.Controls.Add(lblTeachersTitle);
            pnlTeachersCard.Location = new Point(252, 25);
            pnlTeachersCard.Name = "pnlTeachersCard";
            pnlTeachersCard.Size = new Size(220, 130);
            pnlTeachersCard.TabIndex = 3;
            // 
            // lblTeachersCount
            // 
            lblTeachersCount.AutoSize = true;
            lblTeachersCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTeachersCount.Location = new Point(10, 30);
            lblTeachersCount.Name = "lblTeachersCount";
            lblTeachersCount.Size = new Size(56, 65);
            lblTeachersCount.TabIndex = 5;
            lblTeachersCount.Text = "0";
            lblTeachersCount.Click += label1_Click_1;
            // 
            // lblTeachersTitle
            // 
            lblTeachersTitle.AutoSize = true;
            lblTeachersTitle.Font = new Font("Segoe UI", 10F);
            lblTeachersTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblTeachersTitle.Location = new Point(5, 5);
            lblTeachersTitle.Name = "lblTeachersTitle";
            lblTeachersTitle.Size = new Size(181, 28);
            lblTeachersTitle.TabIndex = 4;
            lblTeachersTitle.Text = "Усього викладачів";
            // 
            // lblStudentsCount
            // 
            lblStudentsCount.AutoSize = true;
            lblStudentsCount.BackColor = Color.White;
            lblStudentsCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblStudentsCount.Location = new Point(30, 55);
            lblStudentsCount.Name = "lblStudentsCount";
            lblStudentsCount.Size = new Size(56, 65);
            lblStudentsCount.TabIndex = 2;
            lblStudentsCount.Text = "0";
            // 
            // lblStudentsTitle
            // 
            lblStudentsTitle.AutoSize = true;
            lblStudentsTitle.BackColor = Color.White;
            lblStudentsTitle.Font = new Font("Segoe UI", 10F);
            lblStudentsTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblStudentsTitle.Location = new Point(34, 30);
            lblStudentsTitle.Name = "lblStudentsTitle";
            lblStudentsTitle.Size = new Size(163, 28);
            lblStudentsTitle.TabIndex = 1;
            lblStudentsTitle.Text = "Усього студентів";
            // 
            // pnlStudentsCard
            // 
            pnlStudentsCard.BackColor = Color.White;
            pnlStudentsCard.Location = new Point(25, 25);
            pnlStudentsCard.Name = "pnlStudentsCard";
            pnlStudentsCard.Size = new Size(220, 130);
            pnlStudentsCard.TabIndex = 0;
            // 
            // AdminDashboard
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1178, 694);
            Controls.Add(pnlContent);
            Controls.Add(pnlTopBar);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(1000, 650);
            Name = "AdminDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Електронний журнал — Адміністратор";
            TopMost = true;
            Load += AdminDashboard_Load;
            pnlSidebar.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            pnlActiveUsersCard.ResumeLayout(false);
            pnlActiveUsersCard.PerformLayout();
            pnlAccountsCard.ResumeLayout(false);
            pnlAccountsCard.PerformLayout();
            pnlSubjectsCard.ResumeLayout(false);
            pnlSubjectsCard.PerformLayout();
            pnlGroupsCard.ResumeLayout(false);
            pnlGroupsCard.PerformLayout();
            pnlTeachersCard.ResumeLayout(false);
            pnlTeachersCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Label lblAppName;
        private Button btnHome;
        private Label lblAppSubtitle;
        private Button btnSubjects;
        private Button btnGroups;
        private Button btnGrades;
        private Button btnAccounts;
        private Button btnTeachers;
        private Button btnStudents;
        private Button btnSettings;
        private Panel pnlTopBar;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private Panel pnlContent;
        private Label lblStudentsCount;
        private Label lblStudentsTitle;
        private Panel pnlStudentsCard;
        private Label lblTeachersCount;
        private Label lblTeachersTitle;
        private Panel pnlTeachersCard;
        private Panel pnlGroupsCard;
        private Label lblGroupsCount;
        private Label lblGroupsTitle;
        private Panel pnlSubjectsCard;
        private Label lblSubjectsCount;
        private Label lblSubjectsTitle;
        private Label lblAccountsCount;
        private Label lblAccountsTitle;
        private Panel pnlAccountsCard;
        private Label lblActiveUsersCount;
        private Label lblActiveUsersTitle;
        private Panel pnlActiveUsersCard;
    }
}