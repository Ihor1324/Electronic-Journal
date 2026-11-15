namespace Electronic_Journal.Forms
{
    partial class ManageTeacherForm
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
            btnDeactivate = new Button();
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
            txtLastName = new TextBox();
            lblLastName = new Label();
            txtFirstName = new TextBox();
            lblFirstName = new Label();
            lblPersonalInfo = new Label();
            lblTitle = new Label();
            SuspendLayout();
            // 
            // btnDeactivate
            // 
            btnDeactivate.BackColor = Color.FromArgb(220, 38, 38);
            btnDeactivate.FlatStyle = FlatStyle.Flat;
            btnDeactivate.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnDeactivate.ForeColor = Color.White;
            btnDeactivate.Location = new Point(39, 643);
            btnDeactivate.Name = "btnDeactivate";
            btnDeactivate.Size = new Size(450, 45);
            btnDeactivate.TabIndex = 55;
            btnDeactivate.Text = "Деактивувати викладача";
            btnDeactivate.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(226, 232, 240);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCancel.ForeColor = Color.FromArgb(30, 41, 59);
            btnCancel.Location = new Point(282, 692);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(207, 45);
            btnCancel.TabIndex = 54;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnCreate
            // 
            btnCreate.BackColor = Color.FromArgb(37, 99, 235);
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCreate.ForeColor = Color.White;
            btnCreate.Location = new Point(39, 692);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(237, 45);
            btnCreate.TabIndex = 53;
            btnCreate.Text = "Зберегти зміни";
            btnCreate.UseVisualStyleBackColor = false;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 9F);
            chkShowPassword.Location = new Point(42, 608);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(178, 29);
            chkShowPassword.TabIndex = 52;
            chkShowPassword.Text = "Показати пароль";
            chkShowPassword.UseVisualStyleBackColor = true;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Font = new Font("Segoe UI", 11F);
            txtConfirmPassword.Location = new Point(39, 558);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(450, 37);
            txtConfirmPassword.TabIndex = 51;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblConfirmPassword.Location = new Point(39, 528);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(240, 28);
            lblConfirmPassword.TabIndex = 50;
            lblConfirmPassword.Text = "Підтвердження пароля";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(39, 487);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(450, 37);
            txtPassword.TabIndex = 49;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblPassword.Location = new Point(39, 457);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(318, 28);
            lblPassword.TabIndex = 48;
            lblPassword.Text = "Новий пароль (необов'язково)";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.Location = new Point(39, 417);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(450, 37);
            txtUsername.TabIndex = 47;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblUsername.Location = new Point(39, 387);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(65, 28);
            lblUsername.TabIndex = 46;
            lblUsername.Text = "Логін";
            // 
            // lblAccountInfo
            // 
            lblAccountInfo.AutoSize = true;
            lblAccountInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAccountInfo.ForeColor = Color.FromArgb(100, 116, 139);
            lblAccountInfo.Location = new Point(39, 357);
            lblAccountInfo.Name = "lblAccountInfo";
            lblAccountInfo.Size = new Size(152, 25);
            lblAccountInfo.TabIndex = 45;
            lblAccountInfo.Text = "ОБЛІКОВІ ДАНІ";
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 11F);
            txtLastName.Location = new Point(39, 223);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(450, 37);
            txtLastName.TabIndex = 42;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblLastName.Location = new Point(39, 193);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(109, 28);
            lblLastName.TabIndex = 41;
            lblLastName.Text = "Прізвище";
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 11F);
            txtFirstName.Location = new Point(39, 153);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(450, 37);
            txtFirstName.TabIndex = 40;
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblFirstName.Location = new Point(39, 123);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(51, 28);
            lblFirstName.TabIndex = 39;
            lblFirstName.Text = "Ім'я";
            // 
            // lblPersonalInfo
            // 
            lblPersonalInfo.AutoSize = true;
            lblPersonalInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblPersonalInfo.ForeColor = Color.FromArgb(100, 116, 139);
            lblPersonalInfo.Location = new Point(39, 83);
            lblPersonalInfo.Name = "lblPersonalInfo";
            lblPersonalInfo.Size = new Size(157, 25);
            lblPersonalInfo.TabIndex = 38;
            lblPersonalInfo.Text = "ОСОБИСТІ ДАНІ";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(32, 17);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(486, 54);
            lblTitle.TabIndex = 37;
            lblTitle.Text = "Керування викладечем";
            lblTitle.Click += lblTitle_Click;
            // 
            // ManageTeacherForm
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
            Controls.Add(txtLastName);
            Controls.Add(lblLastName);
            Controls.Add(txtFirstName);
            Controls.Add(lblFirstName);
            Controls.Add(lblPersonalInfo);
            Controls.Add(lblTitle);
            Name = "ManageTeacherForm";
            Text = "ManageTeacherForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDeactivate;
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
        private TextBox txtLastName;
        private Label lblLastName;
        private TextBox txtFirstName;
        private Label lblFirstName;
        private Label lblPersonalInfo;
        private Label lblTitle;
    }
}