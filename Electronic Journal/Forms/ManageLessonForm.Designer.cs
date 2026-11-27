namespace Electronic_Journal.Forms
{
    partial class ManageLessonForm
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
            btnDelete = new Button();
            btnCancel = new Button();
            btnCreate = new Button();
            txtExposition = new TextBox();
            lblExposition = new Label();
            lblPersonalInfo = new Label();
            lblTitle = new Label();
            txtNumber = new TextBox();
            lblNumber = new Label();
            cmbLessonType = new ComboBox();
            lblType = new Label();
            SuspendLayout();
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(220, 38, 38);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(12, 269);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(450, 45);
            btnDelete.TabIndex = 64;
            btnDelete.Text = "Видалити";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(226, 232, 240);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCancel.ForeColor = Color.FromArgb(30, 41, 59);
            btnCancel.Location = new Point(255, 318);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(207, 45);
            btnCancel.TabIndex = 63;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnCreate
            // 
            btnCreate.BackColor = Color.FromArgb(37, 99, 235);
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCreate.ForeColor = Color.White;
            btnCreate.Location = new Point(12, 318);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(237, 45);
            btnCreate.TabIndex = 62;
            btnCreate.Text = "Зберегти зміни";
            btnCreate.UseVisualStyleBackColor = false;
            // 
            // txtExposition
            // 
            txtExposition.Font = new Font("Segoe UI", 11F);
            txtExposition.Location = new Point(12, 145);
            txtExposition.Name = "txtExposition";
            txtExposition.Size = new Size(450, 37);
            txtExposition.TabIndex = 59;
            // 
            // lblExposition
            // 
            lblExposition.AutoSize = true;
            lblExposition.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblExposition.Location = new Point(12, 115);
            lblExposition.Name = "lblExposition";
            lblExposition.Size = new Size(62, 28);
            lblExposition.TabIndex = 58;
            lblExposition.Text = "Опис";
            // 
            // lblPersonalInfo
            // 
            lblPersonalInfo.AutoSize = true;
            lblPersonalInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblPersonalInfo.ForeColor = Color.FromArgb(100, 116, 139);
            lblPersonalInfo.Location = new Point(12, 75);
            lblPersonalInfo.Name = "lblPersonalInfo";
            lblPersonalInfo.Size = new Size(147, 25);
            lblPersonalInfo.TabIndex = 57;
            lblPersonalInfo.Text = "ДАНІ ЗАНЯТТЯ";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(12, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(400, 54);
            lblTitle.TabIndex = 56;
            lblTitle.Text = "Редагувати заняття";
            // 
            // txtNumber
            // 
            txtNumber.Font = new Font("Segoe UI", 11F);
            txtNumber.Location = new Point(249, 225);
            txtNumber.Name = "txtNumber";
            txtNumber.Size = new Size(210, 37);
            txtNumber.TabIndex = 84;
            // 
            // lblNumber
            // 
            lblNumber.AutoSize = true;
            lblNumber.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblNumber.Location = new Point(249, 194);
            lblNumber.Name = "lblNumber";
            lblNumber.Size = new Size(78, 28);
            lblNumber.TabIndex = 83;
            lblNumber.Text = "Номер";
            // 
            // cmbLessonType
            // 
            cmbLessonType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLessonType.Font = new Font("Segoe UI", 11F);
            cmbLessonType.FormattingEnabled = true;
            cmbLessonType.Location = new Point(12, 225);
            cmbLessonType.Name = "cmbLessonType";
            cmbLessonType.Size = new Size(234, 38);
            cmbLessonType.TabIndex = 82;
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblType.Location = new Point(9, 194);
            lblType.Name = "lblType";
            lblType.Size = new Size(48, 28);
            lblType.TabIndex = 81;
            lblType.Text = "Тип";
            // 
            // ManageLessonForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(478, 379);
            Controls.Add(txtNumber);
            Controls.Add(lblNumber);
            Controls.Add(cmbLessonType);
            Controls.Add(lblType);
            Controls.Add(btnDelete);
            Controls.Add(btnCancel);
            Controls.Add(btnCreate);
            Controls.Add(txtExposition);
            Controls.Add(lblExposition);
            Controls.Add(lblPersonalInfo);
            Controls.Add(lblTitle);
            Name = "ManageLessonForm";
            Text = "ManageLessonForm";
            Load += ManageLessonForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDelete;
        private Button btnCancel;
        private Button btnCreate;
        private TextBox txtExposition;
        private Label lblExposition;
        private Label lblPersonalInfo;
        private Label lblTitle;
        private TextBox txtNumber;
        private Label lblNumber;
        private ComboBox cmbLessonType;
        private Label lblType;
    }
}