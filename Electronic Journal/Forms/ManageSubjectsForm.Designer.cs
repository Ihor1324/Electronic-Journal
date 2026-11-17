namespace Electronic_Journal.Forms
{
    partial class ManageSubjectsForm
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
            lblTitle = new Label();
            comboBox1 = new ComboBox();
            cmbGroup = new ComboBox();
            lblGroup = new Label();
            lblTeacher = new Label();
            txtName = new TextBox();
            lblName = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnDeactivate
            // 
            btnDeactivate.BackColor = Color.FromArgb(220, 38, 38);
            btnDeactivate.FlatStyle = FlatStyle.Flat;
            btnDeactivate.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnDeactivate.ForeColor = Color.White;
            btnDeactivate.Location = new Point(8, 335);
            btnDeactivate.Name = "btnDeactivate";
            btnDeactivate.Size = new Size(450, 45);
            btnDeactivate.TabIndex = 55;
            btnDeactivate.Text = "Деактивувати предмет";
            btnDeactivate.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(226, 232, 240);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCancel.ForeColor = Color.FromArgb(30, 41, 59);
            btnCancel.Location = new Point(251, 384);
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
            btnCreate.Location = new Point(8, 384);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(237, 45);
            btnCreate.TabIndex = 53;
            btnCreate.Text = "Зберегти зміни";
            btnCreate.UseVisualStyleBackColor = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(12, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(466, 54);
            lblTitle.TabIndex = 37;
            lblTitle.Text = "Керування предметом";
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Font = new Font("Segoe UI", 11F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(15, 208);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(447, 38);
            comboBox1.TabIndex = 62;
            // 
            // cmbGroup
            // 
            cmbGroup.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGroup.Font = new Font("Segoe UI", 11F);
            cmbGroup.FormattingEnabled = true;
            cmbGroup.Location = new Point(12, 278);
            cmbGroup.Name = "cmbGroup";
            cmbGroup.Size = new Size(250, 38);
            cmbGroup.TabIndex = 61;
            // 
            // lblGroup
            // 
            lblGroup.AutoSize = true;
            lblGroup.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblGroup.Location = new Point(12, 247);
            lblGroup.Name = "lblGroup";
            lblGroup.Size = new Size(179, 28);
            lblGroup.TabIndex = 60;
            lblGroup.Text = "Навчальна група";
            // 
            // lblTeacher
            // 
            lblTeacher.AutoSize = true;
            lblTeacher.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTeacher.Location = new Point(12, 177);
            lblTeacher.Name = "lblTeacher";
            lblTeacher.Size = new Size(107, 28);
            lblTeacher.TabIndex = 59;
            lblTeacher.Text = "Викладач";
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 11F);
            txtName.Location = new Point(12, 137);
            txtName.Name = "txtName";
            txtName.Size = new Size(450, 37);
            txtName.TabIndex = 58;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblName.Location = new Point(12, 107);
            lblName.Name = "lblName";
            lblName.Size = new Size(71, 28);
            lblName.TabIndex = 57;
            lblName.Text = "Назва";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.FromArgb(100, 116, 139);
            label1.Location = new Point(12, 67);
            label1.Name = "label1";
            label1.Size = new Size(157, 25);
            label1.TabIndex = 56;
            label1.Text = "ОСОБИСТІ ДАНІ";
            // 
            // ManageSubjectsForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(489, 456);
            Controls.Add(comboBox1);
            Controls.Add(cmbGroup);
            Controls.Add(lblGroup);
            Controls.Add(lblTeacher);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(label1);
            Controls.Add(btnDeactivate);
            Controls.Add(btnCancel);
            Controls.Add(btnCreate);
            Controls.Add(lblTitle);
            Name = "ManageSubjectsForm";
            Text = "ManageSubjectsForm";
            Load += ManageSubjectsForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDeactivate;
        private Button btnCancel;
        private Button btnCreate;
        private Label lblTitle;
        private ComboBox comboBox1;
        private ComboBox cmbGroup;
        private Label lblGroup;
        private Label lblTeacher;
        private TextBox txtName;
        private Label lblName;
        private Label label1;
    }
}