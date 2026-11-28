namespace Electronic_Journal.Forms.Pages
{
    partial class StudentsSettingPage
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
            pnlSetup = new Panel();
            btnCreate = new Button();
            chkShowPassword = new CheckBox();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtConfirmPassword = new TextBox();
            txtUsername = new TextBox();
            label1 = new Label();
            lblUsername = new Label();
            lblDescription = new Label();
            lblTitle = new Label();
            pnlSetup.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSetup
            // 
            pnlSetup.BackColor = Color.White;
            pnlSetup.BorderStyle = BorderStyle.FixedSingle;
            pnlSetup.Controls.Add(btnCreate);
            pnlSetup.Controls.Add(chkShowPassword);
            pnlSetup.Controls.Add(txtPassword);
            pnlSetup.Controls.Add(lblPassword);
            pnlSetup.Controls.Add(txtConfirmPassword);
            pnlSetup.Controls.Add(txtUsername);
            pnlSetup.Controls.Add(label1);
            pnlSetup.Controls.Add(lblUsername);
            pnlSetup.Controls.Add(lblDescription);
            pnlSetup.Controls.Add(lblTitle);
            pnlSetup.Location = new Point(239, 92);
            pnlSetup.Name = "pnlSetup";
            pnlSetup.Size = new Size(460, 440);
            pnlSetup.TabIndex = 3;
            // 
            // btnCreate
            // 
            btnCreate.BackColor = Color.FromArgb(37, 99, 235);
            btnCreate.Cursor = Cursors.Hand;
            btnCreate.FlatAppearance.BorderSize = 0;
            btnCreate.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            btnCreate.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 64, 175);
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCreate.ForeColor = Color.White;
            btnCreate.ImeMode = ImeMode.NoControl;
            btnCreate.Location = new Point(75, 383);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(320, 42);
            btnCreate.TabIndex = 9;
            btnCreate.Text = "Зберегти";
            btnCreate.UseVisualStyleBackColor = false;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 9F);
            chkShowPassword.ImeMode = ImeMode.NoControl;
            chkShowPassword.Location = new Point(50, 343);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(178, 29);
            chkShowPassword.TabIndex = 8;
            chkShowPassword.Text = "Показати пароль";
            chkShowPassword.UseVisualStyleBackColor = true;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(50, 229);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(360, 37);
            txtPassword.TabIndex = 6;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.Location = new Point(50, 201);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(81, 28);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Пароль";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmPassword.Font = new Font("Segoe UI", 11F);
            txtConfirmPassword.Location = new Point(50, 300);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(360, 37);
            txtConfirmPassword.TabIndex = 10;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.Location = new Point(50, 159);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(360, 37);
            txtUsername.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(50, 269);
            label1.Name = "label1";
            label1.Size = new Size(225, 28);
            label1.TabIndex = 9;
            label1.Text = "Підтвердження пароля";
            // 
            // lblUsername
            // 
            lblUsername.Font = new Font("Segoe UI", 10F);
            lblUsername.Location = new Point(50, 131);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(360, 25);
            lblUsername.TabIndex = 3;
            lblUsername.Text = "Логін студента";
            // 
            // lblDescription
            // 
            lblDescription.Font = new Font("Segoe UI", 9F);
            lblDescription.ForeColor = Color.Gray;
            lblDescription.Location = new Point(28, 77);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(400, 50);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "Налаштування облікового запису.\r\nЗмініть логін або пароль студента\r\n";
            lblDescription.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.Location = new Point(50, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(360, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Electronic Journal";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // StudentsSettingPage
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(pnlSetup);
            MinimumSize = new Size(800, 500);
            Name = "StudentsSettingPage";
            Size = new Size(938, 624);
            Load += StudentsSettingPage_Load;
            pnlSetup.ResumeLayout(false);
            pnlSetup.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSetup;
        private Button btnCreate;
        private CheckBox chkShowPassword;
        private TextBox txtPassword;
        private Label lblPassword;
        private TextBox txtConfirmPassword;
        private TextBox txtUsername;
        private Label label1;
        private Label lblUsername;
        private Label lblDescription;
        private Label lblTitle;
    }
}
