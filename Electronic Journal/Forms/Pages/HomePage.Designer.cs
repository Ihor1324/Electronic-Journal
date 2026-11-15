namespace Electronic_Journal.Forms.Pages
{
    partial class HomePage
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
            pnlActiveUsersCard.SuspendLayout();
            pnlAccountsCard.SuspendLayout();
            pnlSubjectsCard.SuspendLayout();
            pnlGroupsCard.SuspendLayout();
            pnlTeachersCard.SuspendLayout();
            SuspendLayout();
            // 
            // lblActiveUsersTitle
            // 
            lblActiveUsersTitle.AutoSize = true;
            lblActiveUsersTitle.BackColor = Color.White;
            lblActiveUsersTitle.Font = new Font("Segoe UI", 10F);
            lblActiveUsersTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblActiveUsersTitle.Location = new Point(479, 175);
            lblActiveUsersTitle.Name = "lblActiveUsersTitle";
            lblActiveUsersTitle.Size = new Size(225, 28);
            lblActiveUsersTitle.TabIndex = 20;
            lblActiveUsersTitle.Text = "Активних користувачів";
            // 
            // pnlActiveUsersCard
            // 
            pnlActiveUsersCard.BackColor = Color.White;
            pnlActiveUsersCard.Controls.Add(lblActiveUsersCount);
            pnlActiveUsersCard.Location = new Point(470, 174);
            pnlActiveUsersCard.Name = "pnlActiveUsersCard";
            pnlActiveUsersCard.Size = new Size(447, 142);
            pnlActiveUsersCard.TabIndex = 19;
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
            // 
            // lblAccountsTitle
            // 
            lblAccountsTitle.AutoSize = true;
            lblAccountsTitle.BackColor = Color.White;
            lblAccountsTitle.Font = new Font("Segoe UI", 10F);
            lblAccountsTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblAccountsTitle.Location = new Point(25, 175);
            lblAccountsTitle.Name = "lblAccountsTitle";
            lblAccountsTitle.Size = new Size(352, 28);
            lblAccountsTitle.TabIndex = 18;
            lblAccountsTitle.Text = "Усього облікових записів в програмі";
            // 
            // pnlAccountsCard
            // 
            pnlAccountsCard.BackColor = Color.White;
            pnlAccountsCard.Controls.Add(lblAccountsCount);
            pnlAccountsCard.Location = new Point(16, 174);
            pnlAccountsCard.Name = "pnlAccountsCard";
            pnlAccountsCard.Size = new Size(447, 142);
            pnlAccountsCard.TabIndex = 17;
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
            pnlSubjectsCard.Location = new Point(697, 14);
            pnlSubjectsCard.Name = "pnlSubjectsCard";
            pnlSubjectsCard.Size = new Size(220, 130);
            pnlSubjectsCard.TabIndex = 16;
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
            // 
            // pnlGroupsCard
            // 
            pnlGroupsCard.BackColor = Color.White;
            pnlGroupsCard.Controls.Add(lblGroupsCount);
            pnlGroupsCard.Controls.Add(lblGroupsTitle);
            pnlGroupsCard.Location = new Point(470, 14);
            pnlGroupsCard.Name = "pnlGroupsCard";
            pnlGroupsCard.Size = new Size(220, 130);
            pnlGroupsCard.TabIndex = 15;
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
            // 
            // pnlTeachersCard
            // 
            pnlTeachersCard.BackColor = Color.White;
            pnlTeachersCard.Controls.Add(lblTeachersCount);
            pnlTeachersCard.Controls.Add(lblTeachersTitle);
            pnlTeachersCard.Location = new Point(243, 14);
            pnlTeachersCard.Name = "pnlTeachersCard";
            pnlTeachersCard.Size = new Size(220, 130);
            pnlTeachersCard.TabIndex = 14;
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
            lblStudentsCount.Location = new Point(21, 44);
            lblStudentsCount.Name = "lblStudentsCount";
            lblStudentsCount.Size = new Size(56, 65);
            lblStudentsCount.TabIndex = 13;
            lblStudentsCount.Text = "0";
            // 
            // lblStudentsTitle
            // 
            lblStudentsTitle.AutoSize = true;
            lblStudentsTitle.BackColor = Color.White;
            lblStudentsTitle.Font = new Font("Segoe UI", 10F);
            lblStudentsTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblStudentsTitle.Location = new Point(25, 19);
            lblStudentsTitle.Name = "lblStudentsTitle";
            lblStudentsTitle.Size = new Size(163, 28);
            lblStudentsTitle.TabIndex = 12;
            lblStudentsTitle.Text = "Усього студентів";
            // 
            // pnlStudentsCard
            // 
            pnlStudentsCard.BackColor = Color.White;
            pnlStudentsCard.Location = new Point(16, 14);
            pnlStudentsCard.Name = "pnlStudentsCard";
            pnlStudentsCard.Size = new Size(220, 130);
            pnlStudentsCard.TabIndex = 11;
            // 
            // HomePage
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(lblActiveUsersTitle);
            Controls.Add(pnlActiveUsersCard);
            Controls.Add(lblAccountsTitle);
            Controls.Add(pnlAccountsCard);
            Controls.Add(pnlSubjectsCard);
            Controls.Add(pnlGroupsCard);
            Controls.Add(pnlTeachersCard);
            Controls.Add(lblStudentsCount);
            Controls.Add(lblStudentsTitle);
            Controls.Add(pnlStudentsCard);
            MinimumSize = new Size(800, 500);
            Name = "HomePage";
            Size = new Size(938, 624);
            Load += HomePage_Load;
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
            PerformLayout();
        }

        #endregion

        private Label lblActiveUsersTitle;
        private Panel pnlActiveUsersCard;
        private Label lblActiveUsersCount;
        private Label lblAccountsTitle;
        private Panel pnlAccountsCard;
        private Label lblAccountsCount;
        private Panel pnlSubjectsCard;
        private Label lblSubjectsCount;
        private Label lblSubjectsTitle;
        private Panel pnlGroupsCard;
        private Label lblGroupsCount;
        private Label lblGroupsTitle;
        private Panel pnlTeachersCard;
        private Label lblTeachersCount;
        private Label lblTeachersTitle;
        private Label lblStudentsCount;
        private Label lblStudentsTitle;
        private Panel pnlStudentsCard;
    }
}
