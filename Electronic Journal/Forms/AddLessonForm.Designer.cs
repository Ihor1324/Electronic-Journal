namespace Electronic_Journal.Forms
{
    partial class AddLessonForm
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
            cmbLessonType = new ComboBox();
            lblType = new Label();
            txtLessonDescription = new TextBox();
            lblExposition = new Label();
            lblPersonalInfo = new Label();
            lblTitle = new Label();
            btnCancel = new Button();
            btnAddLesson = new Button();
            lblNumber = new Label();
            txtLessonNumber = new TextBox();
            SuspendLayout();
            // 
            // cmbLessonType
            // 
            cmbLessonType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLessonType.Font = new Font("Segoe UI", 11F);
            cmbLessonType.FormattingEnabled = true;
            cmbLessonType.Location = new Point(12, 225);
            cmbLessonType.Name = "cmbLessonType";
            cmbLessonType.Size = new Size(234, 38);
            cmbLessonType.TabIndex = 76;
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblType.Location = new Point(9, 194);
            lblType.Name = "lblType";
            lblType.Size = new Size(48, 28);
            lblType.TabIndex = 75;
            lblType.Text = "Тип";
            // 
            // txtLessonDescription
            // 
            txtLessonDescription.Font = new Font("Segoe UI", 11F);
            txtLessonDescription.Location = new Point(12, 145);
            txtLessonDescription.Name = "txtLessonDescription";
            txtLessonDescription.Size = new Size(451, 37);
            txtLessonDescription.TabIndex = 71;
            // 
            // lblExposition
            // 
            lblExposition.AutoSize = true;
            lblExposition.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblExposition.Location = new Point(12, 115);
            lblExposition.Name = "lblExposition";
            lblExposition.Size = new Size(62, 28);
            lblExposition.TabIndex = 70;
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
            lblPersonalInfo.TabIndex = 69;
            lblPersonalInfo.Text = "ДАНІ ЗАНЯТТЯ";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(12, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(326, 54);
            lblTitle.TabIndex = 68;
            lblTitle.Text = "Додати заняття";
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(226, 232, 240);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCancel.ForeColor = Color.FromArgb(30, 41, 59);
            btnCancel.Location = new Point(252, 269);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(207, 45);
            btnCancel.TabIndex = 78;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnAddLesson
            // 
            btnAddLesson.BackColor = Color.FromArgb(37, 99, 235);
            btnAddLesson.FlatStyle = FlatStyle.Flat;
            btnAddLesson.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnAddLesson.ForeColor = Color.White;
            btnAddLesson.Location = new Point(9, 269);
            btnAddLesson.Name = "btnAddLesson";
            btnAddLesson.Size = new Size(237, 45);
            btnAddLesson.TabIndex = 77;
            btnAddLesson.Text = "Додати заняття";
            btnAddLesson.UseVisualStyleBackColor = false;
            // 
            // lblNumber
            // 
            lblNumber.AutoSize = true;
            lblNumber.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblNumber.Location = new Point(249, 194);
            lblNumber.Name = "lblNumber";
            lblNumber.Size = new Size(78, 28);
            lblNumber.TabIndex = 79;
            lblNumber.Text = "Номер";
            // 
            // txtLessonNumber
            // 
            txtLessonNumber.Font = new Font("Segoe UI", 11F);
            txtLessonNumber.Location = new Point(249, 225);
            txtLessonNumber.Name = "txtLessonNumber";
            txtLessonNumber.Size = new Size(210, 37);
            txtLessonNumber.TabIndex = 80;
            // 
            // AddLessonForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(475, 329);
            Controls.Add(txtLessonNumber);
            Controls.Add(lblNumber);
            Controls.Add(btnCancel);
            Controls.Add(btnAddLesson);
            Controls.Add(cmbLessonType);
            Controls.Add(lblType);
            Controls.Add(txtLessonDescription);
            Controls.Add(lblExposition);
            Controls.Add(lblPersonalInfo);
            Controls.Add(lblTitle);
            Name = "AddLessonForm";
            Text = "AddLessonForm";
            Load += AddLessonForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbLessonType;
        private Label lblType;
        private TextBox txtLessonDescription;
        private Label lblExposition;
        private Label lblPersonalInfo;
        private Label lblTitle;
        private Button btnCancel;
        private Button btnAddLesson;
        private Label lblNumber;
        private TextBox txtLessonNumber;
    }
}