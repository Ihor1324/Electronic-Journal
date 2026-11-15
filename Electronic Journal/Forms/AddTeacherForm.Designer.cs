namespace Electronic_Journal.Forms
{
    partial class AddTeacherForm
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
            btnCancel = new Button();
            btnCreateTeacher = new Button();
            chkShowPassword = new CheckBox();
            txtConfirmPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            lblAccountInfo = new Label();
            txtLastName = new TextBox();
            lblLastName = new Label();
            txtFirstName = new TextBox();
            lblFirstName = new Label();
            lblPersonalInfo = new Label();
            lblTitle = new Label();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(226, 232, 240);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCancel.ForeColor = Color.FromArgb(30, 41, 59);
            btnCancel.Location = new Point(259, 596);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(190, 42);
            btnCancel.TabIndex = 35;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnCreateTeacher
            // 
            btnCreateTeacher.BackColor = Color.FromArgb(37, 99, 235);
            btnCreateTeacher.FlatStyle = FlatStyle.Flat;
            btnCreateTeacher.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCreateTeacher.ForeColor = Color.White;
            btnCreateTeacher.Location = new Point(37, 596);
            btnCreateTeacher.Name = "btnCreateTeacher";
            btnCreateTeacher.Size = new Size(217, 42);
            btnCreateTeacher.TabIndex = 34;
            btnCreateTeacher.Text = "Додати викладача";
            btnCreateTeacher.UseVisualStyleBackColor = false;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 9F);
            chkShowPassword.Location = new Point(39, 564);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(178, 29);
            chkShowPassword.TabIndex = 33;
            chkShowPassword.Text = "Показати пароль";
            chkShowPassword.UseVisualStyleBackColor = true;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Font = new Font("Segoe UI", 11F);
            txtConfirmPassword.Location = new Point(37, 517);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(413, 37);
            txtConfirmPassword.TabIndex = 32;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblConfirmPassword.Location = new Point(37, 489);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(240, 28);
            lblConfirmPassword.TabIndex = 31;
            lblConfirmPassword.Text = "Підтвердження пароля";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(37, 451);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(413, 37);
            txtPassword.TabIndex = 30;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblPassword.Location = new Point(37, 423);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(85, 28);
            lblPassword.TabIndex = 29;
            lblPassword.Text = "Пароль";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.Location = new Point(37, 385);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(413, 37);
            txtUsername.TabIndex = 28;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblUsername.Location = new Point(37, 357);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(65, 28);
            lblUsername.TabIndex = 27;
            lblUsername.Text = "Логін";
            // 
            // lblAccountInfo
            // 
            lblAccountInfo.AutoSize = true;
            lblAccountInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAccountInfo.ForeColor = Color.FromArgb(100, 116, 139);
            lblAccountInfo.Location = new Point(37, 329);
            lblAccountInfo.Name = "lblAccountInfo";
            lblAccountInfo.Size = new Size(152, 25);
            lblAccountInfo.TabIndex = 26;
            lblAccountInfo.Text = "ОБЛІКОВІ ДАНІ";
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 11F);
            txtLastName.Location = new Point(37, 204);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(413, 37);
            txtLastName.TabIndex = 23;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblLastName.Location = new Point(37, 176);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(109, 28);
            lblLastName.TabIndex = 22;
            lblLastName.Text = "Прізвище";
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 11F);
            txtFirstName.Location = new Point(37, 139);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(413, 37);
            txtFirstName.TabIndex = 21;
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblFirstName.Location = new Point(37, 111);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(51, 28);
            lblFirstName.TabIndex = 20;
            lblFirstName.Text = "Ім'я";
            // 
            // lblPersonalInfo
            // 
            lblPersonalInfo.AutoSize = true;
            lblPersonalInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblPersonalInfo.ForeColor = Color.FromArgb(100, 116, 139);
            lblPersonalInfo.Location = new Point(37, 74);
            lblPersonalInfo.Name = "lblPersonalInfo";
            lblPersonalInfo.Size = new Size(157, 25);
            lblPersonalInfo.TabIndex = 19;
            lblPersonalInfo.Text = "ОСОБИСТІ ДАНІ";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(37, 13);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(350, 54);
            lblTitle.TabIndex = 18;
            lblTitle.Text = "Новий викладач";
            // 
            // AddTeacherForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(530, 652);
            Controls.Add(btnCancel);
            Controls.Add(btnCreateTeacher);
            Controls.Add(chkShowPassword);
            Controls.Add(txtConfirmPassword);
            Controls.Add(lblConfirmPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(lblAccountInfo);
            Controls.Add(txtLastName);
            Controls.Add(lblLastName);
            Controls.Add(txtFirstName);
            Controls.Add(lblFirstName);
            Controls.Add(lblPersonalInfo);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            MinimumSize = new Size(552, 610);
            Name = "AddTeacherForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "AddTeacherForm";
            Load += AddTeacherForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCancel;
        private Button btnCreateTeacher;
        private CheckBox chkShowPassword;
        private TextBox txtConfirmPassword;
        private Label lblConfirmPassword;
        private TextBox txtPassword;
        private Label lblPassword;
        private TextBox txtUsername;
        private Label lblUsername;
        private Label lblAccountInfo;
        private TextBox txtLastName;
        private Label lblLastName;
        private TextBox txtFirstName;
        private Label lblFirstName;
        private Label lblPersonalInfo;
        private Label lblTitle;
    }
}