namespace Electronic_Journal.Forms
{
    partial class AddSubjectsForm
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
            cmbGroup = new ComboBox();
            lblGroup = new Label();
            lblTeacher = new Label();
            txtName = new TextBox();
            lblName = new Label();
            lblPersonalInfo = new Label();
            lblTitle = new Label();
            comboBox1 = new ComboBox();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(226, 232, 240);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCancel.ForeColor = Color.FromArgb(30, 41, 59);
            btnCancel.Location = new Point(265, 343);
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
            btnCreate.Location = new Point(22, 343);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(237, 45);
            btnCreate.TabIndex = 34;
            btnCreate.Text = "Додати предмет";
            btnCreate.UseVisualStyleBackColor = false;
            // 
            // cmbGroup
            // 
            cmbGroup.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGroup.Font = new Font("Segoe UI", 11F);
            cmbGroup.FormattingEnabled = true;
            cmbGroup.Location = new Point(22, 285);
            cmbGroup.Name = "cmbGroup";
            cmbGroup.Size = new Size(250, 38);
            cmbGroup.TabIndex = 25;
            // 
            // lblGroup
            // 
            lblGroup.AutoSize = true;
            lblGroup.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblGroup.Location = new Point(22, 254);
            lblGroup.Name = "lblGroup";
            lblGroup.Size = new Size(179, 28);
            lblGroup.TabIndex = 24;
            lblGroup.Text = "Навчальна група";
            // 
            // lblTeacher
            // 
            lblTeacher.AutoSize = true;
            lblTeacher.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTeacher.Location = new Point(22, 184);
            lblTeacher.Name = "lblTeacher";
            lblTeacher.Size = new Size(107, 28);
            lblTeacher.TabIndex = 22;
            lblTeacher.Text = "Викладач";
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 11F);
            txtName.Location = new Point(22, 144);
            txtName.Name = "txtName";
            txtName.Size = new Size(450, 37);
            txtName.TabIndex = 21;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblName.Location = new Point(22, 114);
            lblName.Name = "lblName";
            lblName.Size = new Size(71, 28);
            lblName.TabIndex = 20;
            lblName.Text = "Назва";
            // 
            // lblPersonalInfo
            // 
            lblPersonalInfo.AutoSize = true;
            lblPersonalInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblPersonalInfo.ForeColor = Color.FromArgb(100, 116, 139);
            lblPersonalInfo.Location = new Point(22, 74);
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
            lblTitle.Location = new Point(22, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(329, 54);
            lblTitle.TabIndex = 18;
            lblTitle.Text = "Новий предмет";
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Font = new Font("Segoe UI", 11F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(25, 215);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(447, 38);
            comboBox1.TabIndex = 36;
            // 
            // AddSubjectsForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(499, 404);
            Controls.Add(comboBox1);
            Controls.Add(btnCancel);
            Controls.Add(btnCreate);
            Controls.Add(cmbGroup);
            Controls.Add(lblGroup);
            Controls.Add(lblTeacher);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(lblPersonalInfo);
            Controls.Add(lblTitle);
            Name = "AddSubjectsForm";
            Text = "AddSubjectsForm";
            Load += AddSubjectsForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCancel;
        private Button btnCreate;
        private ComboBox cmbGroup;
        private Label lblGroup;
        private Label lblTeacher;
        private TextBox txtName;
        private Label lblName;
        private Label lblPersonalInfo;
        private Label lblTitle;
        private ComboBox comboBox1;
    }
}