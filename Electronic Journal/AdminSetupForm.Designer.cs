namespace Electronic_Journal
{
    partial class AdminSetupForm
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
            pnlSetup.Location = new Point(208, 70);
            pnlSetup.Name = "pnlSetup";
            pnlSetup.Size = new Size(460, 440);
            pnlSetup.TabIndex = 0;
            pnlSetup.Paint += pnlSetup_Paint;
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
            btnCreate.Text = "Створити";
            btnCreate.UseVisualStyleBackColor = false;
            btnCreate.Click += btnCreate_Click;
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
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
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
            label1.Click += label1_Click;
            // 
            // lblUsername
            // 
            lblUsername.Font = new Font("Segoe UI", 10F);
            lblUsername.Location = new Point(50, 131);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(360, 25);
            lblUsername.TabIndex = 3;
            lblUsername.Text = "Логін адміністратора";
            lblUsername.Click += lblUsername_Click;
            // 
            // lblDescription
            // 
            lblDescription.Font = new Font("Segoe UI", 9F);
            lblDescription.ForeColor = Color.Gray;
            lblDescription.Location = new Point(28, 77);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(400, 50);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "Створіть обліковий запис головного адміністратора системи.";
            lblDescription.TextAlign = ContentAlignment.MiddleCenter;
            lblDescription.Click += lblDescription_Click;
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
            // AdminSetupForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(878, 544);
            Controls.Add(pnlSetup);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AdminSetupForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Electronic Journal — Налаштування";
            Load += AdminSetupForm_Load;
            pnlSetup.ResumeLayout(false);
            pnlSetup.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSetup;
        private Label lblTitle;
        private Label lblDescription;
        private Label lblUsername;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label lblPassword;
        private CheckBox chkShowPassword;
        private Button btnCreate;
        private TextBox txtConfirmPassword;
        private Label label1;
    }
}