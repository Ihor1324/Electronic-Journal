namespace Electronic_Journal.Forms.Pages
{
    partial class TeacherJournalPage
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
            btnAttendance = new Button();
            btnGrades = new Button();
            lblTitle = new Label();
            btnBack = new Button();
            dgvJournal = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvJournal).BeginInit();
            SuspendLayout();
            // 
            // btnAttendance
            // 
            btnAttendance.BackColor = Color.FromArgb(220, 226, 235);
            btnAttendance.Cursor = Cursors.Hand;
            btnAttendance.FlatAppearance.BorderSize = 0;
            btnAttendance.FlatStyle = FlatStyle.Flat;
            btnAttendance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAttendance.ForeColor = Color.FromArgb(30, 41, 59);
            btnAttendance.Location = new Point(318, 46);
            btnAttendance.Name = "btnAttendance";
            btnAttendance.Size = new Size(156, 36);
            btnAttendance.TabIndex = 26;
            btnAttendance.Text = "Відвідуваність";
            btnAttendance.UseVisualStyleBackColor = false;
            // 
            // btnGrades
            // 
            btnGrades.BackColor = Color.FromArgb(37, 99, 235);
            btnGrades.Cursor = Cursors.Hand;
            btnGrades.FlatAppearance.BorderSize = 0;
            btnGrades.FlatStyle = FlatStyle.Flat;
            btnGrades.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGrades.ForeColor = Color.White;
            btnGrades.Location = new Point(202, 46);
            btnGrades.Name = "btnGrades";
            btnGrades.Size = new Size(110, 36);
            btnGrades.TabIndex = 25;
            btnGrades.Text = "Оцінки";
            btnGrades.UseVisualStyleBackColor = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(25, 28);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(179, 54);
            lblTitle.TabIndex = 21;
            lblTitle.Text = "Журнал";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(220, 226, 235);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(30, 41, 59);
            btnBack.Location = new Point(793, 46);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(99, 36);
            btnBack.TabIndex = 28;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // dgvJournal
            // 
            dgvJournal.AllowUserToAddRows = false;
            dgvJournal.AllowUserToDeleteRows = false;
            dgvJournal.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvJournal.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvJournal.Location = new Point(25, 105);
            dgvJournal.MultiSelect = false;
            dgvJournal.Name = "dgvJournal";
            dgvJournal.RowHeadersVisible = false;
            dgvJournal.RowHeadersWidth = 62;
            dgvJournal.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvJournal.Size = new Size(867, 469);
            dgvJournal.TabIndex = 29;
            // 
            // TeacherJournalPage
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(dgvJournal);
            Controls.Add(btnBack);
            Controls.Add(btnAttendance);
            Controls.Add(btnGrades);
            Controls.Add(lblTitle);
            MinimumSize = new Size(800, 500);
            Name = "TeacherJournalPage";
            Size = new Size(938, 624);
            Load += TeacherJournalPage_Load;
            ((System.ComponentModel.ISupportInitialize)dgvJournal).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAttendance;
        private Button btnGrades;
        private Label lblTitle;
        private Button btnBack;
        private DataGridView dgvJournal;
    }
}
