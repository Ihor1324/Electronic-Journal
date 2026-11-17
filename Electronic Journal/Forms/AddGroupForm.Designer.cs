namespace Electronic_Journal.Forms
{
    partial class AddGroupForm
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
            txtName = new TextBox();
            lblName = new Label();
            txtNumber = new TextBox();
            lblNumber = new Label();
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
            btnCancel.Location = new Point(255, 273);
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
            btnCreate.Location = new Point(12, 273);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(237, 45);
            btnCreate.TabIndex = 34;
            btnCreate.Text = "Додати групу";
            btnCreate.UseVisualStyleBackColor = false;
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 11F);
            txtName.Location = new Point(12, 218);
            txtName.Name = "txtName";
            txtName.Size = new Size(450, 37);
            txtName.TabIndex = 23;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblName.Location = new Point(12, 188);
            lblName.Name = "lblName";
            lblName.Size = new Size(71, 28);
            lblName.TabIndex = 22;
            lblName.Text = "Назва";
            // 
            // txtNumber
            // 
            txtNumber.Font = new Font("Segoe UI", 11F);
            txtNumber.Location = new Point(12, 148);
            txtNumber.Name = "txtNumber";
            txtNumber.Size = new Size(450, 37);
            txtNumber.TabIndex = 21;
            // 
            // lblNumber
            // 
            lblNumber.AutoSize = true;
            lblNumber.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblNumber.Location = new Point(12, 118);
            lblNumber.Name = "lblNumber";
            lblNumber.Size = new Size(78, 28);
            lblNumber.TabIndex = 20;
            lblNumber.Text = "Номер";
            // 
            // lblPersonalInfo
            // 
            lblPersonalInfo.AutoSize = true;
            lblPersonalInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblPersonalInfo.ForeColor = Color.FromArgb(100, 116, 139);
            lblPersonalInfo.Location = new Point(12, 78);
            lblPersonalInfo.Name = "lblPersonalInfo";
            lblPersonalInfo.Size = new Size(123, 25);
            lblPersonalInfo.TabIndex = 19;
            lblPersonalInfo.Text = "ДАНІ ГРУПИ";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(12, 13);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(243, 54);
            lblTitle.TabIndex = 18;
            lblTitle.Text = "Нова група";
            // 
            // AddGroupForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(502, 361);
            Controls.Add(btnCancel);
            Controls.Add(btnCreate);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(txtNumber);
            Controls.Add(lblNumber);
            Controls.Add(lblPersonalInfo);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "AddGroupForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "AddGroupForm";
            Load += AddGroupForm_Load;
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
        private TextBox txtName;
        private Label lblName;
        private TextBox txtNumber;
        private Label lblNumber;
        private Label lblPersonalInfo;
        private Label lblTitle;
    }
}