namespace Electronic_Journal.Forms
{
    partial class ManageStudentForm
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
            btnCreate = new Button();
            chkShowPassword = new CheckBox();
            txtConfirmPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            lblAccountInfo = new Label();
            cmbGroup = new ComboBox();
            lblGroup = new Label();
            txtLastName = new TextBox();
            lblLastName = new Label();
            txtFirstName = new TextBox();
            lblFirstName = new Label();
            lblPersonalInfo = new Label();
            lblTitle = new Label();
            btnDeactivate = new Button();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(226, 232, 240);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCancel.ForeColor = Color.FromArgb(30, 41, 59);
            btnCancel.Location = new Point(275, 698);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(207, 45);
            btnCancel.TabIndex = 35;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnCreate
            // 
            btnCreate.BackColor = Color.FromArgb(37, 99, 235);
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCreate.ForeColor = Color.White;
            btnCreate.Location = new Point(32, 698);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(237, 45);
            btnCreate.TabIndex = 34;
            btnCreate.Text = "Зберегти зміни";
            btnCreate.UseVisualStyleBackColor = false;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 9F);
            chkShowPassword.Location = new Point(35, 614);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(178, 29);
            chkShowPassword.TabIndex = 33;
            chkShowPassword.Text = "Показати пароль";
            chkShowPassword.UseVisualStyleBackColor = true;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Font = new Font("Segoe UI", 11F);
            txtConfirmPassword.Location = new Point(32, 564);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(450, 37);
            txtConfirmPassword.TabIndex = 32;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblConfirmPassword.Location = new Point(32, 534);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(240, 28);
            lblConfirmPassword.TabIndex = 31;
            lblConfirmPassword.Text = "Підтвердження пароля";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(32, 493);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(450, 37);
            txtPassword.TabIndex = 30;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblPassword.Location = new Point(32, 463);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(318, 28);
            lblPassword.TabIndex = 29;
            lblPassword.Text = "Новий пароль (необов'язково)";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.Location = new Point(32, 423);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(450, 37);
            txtUsername.TabIndex = 28;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblUsername.Location = new Point(32, 393);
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
            lblAccountInfo.Location = new Point(32, 363);
            lblAccountInfo.Name = "lblAccountInfo";
            lblAccountInfo.Size = new Size(152, 25);
            lblAccountInfo.TabIndex = 26;
            lblAccountInfo.Text = "ОБЛІКОВІ ДАНІ";
            // 
            // cmbGroup
            // 
            cmbGroup.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGroup.Font = new Font("Segoe UI", 11F);
            cmbGroup.FormattingEnabled = true;
            cmbGroup.Location = new Point(32, 300);
            cmbGroup.Name = "cmbGroup";
            cmbGroup.Size = new Size(450, 38);
            cmbGroup.TabIndex = 25;
            // 
            // lblGroup
            // 
            lblGroup.AutoSize = true;
            lblGroup.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblGroup.Location = new Point(32, 269);
            lblGroup.Name = "lblGroup";
            lblGroup.Size = new Size(179, 28);
            lblGroup.TabIndex = 24;
            lblGroup.Text = "Навчальна група";
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 11F);
            txtLastName.Location = new Point(32, 229);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(450, 37);
            txtLastName.TabIndex = 23;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblLastName.Location = new Point(32, 199);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(109, 28);
            lblLastName.TabIndex = 22;
            lblLastName.Text = "Прізвище";
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 11F);
            txtFirstName.Location = new Point(32, 159);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(450, 37);
            txtFirstName.TabIndex = 21;
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblFirstName.Location = new Point(32, 129);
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
            lblPersonalInfo.Location = new Point(32, 89);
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
            lblTitle.Location = new Point(32, 23);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(446, 54);
            lblTitle.TabIndex = 18;
            lblTitle.Text = "Керування студентом";
            lblTitle.Click += lblTitle_Click;
            // 
            // btnDeactivate
            // 
            btnDeactivate.BackColor = Color.FromArgb(220, 38, 38);
            btnDeactivate.FlatStyle = FlatStyle.Flat;
            btnDeactivate.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnDeactivate.ForeColor = Color.White;
            btnDeactivate.Location = new Point(32, 649);
            btnDeactivate.Name = "btnDeactivate";
            btnDeactivate.Size = new Size(450, 45);
            btnDeactivate.TabIndex = 36;
            btnDeactivate.Text = "Деактивувати студента";
            btnDeactivate.UseVisualStyleBackColor = false;
            // 
            // ManageStudentForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(528, 755);
            Controls.Add(btnDeactivate);
            Controls.Add(btnCancel);
            Controls.Add(btnCreate);
            Controls.Add(chkShowPassword);
            Controls.Add(txtConfirmPassword);
            Controls.Add(lblConfirmPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(lblAccountInfo);
            Controls.Add(cmbGroup);
            Controls.Add(lblGroup);
            Controls.Add(txtLastName);
            Controls.Add(lblLastName);
            Controls.Add(txtFirstName);
            Controls.Add(lblFirstName);
            Controls.Add(lblPersonalInfo);
            Controls.Add(lblTitle);
            Name = "ManageStudentForm";
            Text = "Керування студентом";
            Load += ManageStudentForm_Load_1;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCancel;
        private Button btnCreate;
        private CheckBox chkShowPassword;
        private TextBox txtConfirmPassword;
        private Label lblConfirmPassword;
        private TextBox txtPassword;
        private Label lblPassword;
        private TextBox txtUsername;
        private Label lblUsername;
        private Label lblAccountInfo;
        private ComboBox cmbGroup;
        private Label lblGroup;
        private TextBox txtLastName;
        private Label lblLastName;
        private TextBox txtFirstName;
        private Label lblFirstName;
        private Label lblPersonalInfo;
        private Label lblTitle;
        private Button btnDeactivate;
    }
}