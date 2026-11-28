namespace Electronic_Journal.Forms.Pages
{
    partial class StudentsGradesPage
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
            dgvTeachers = new DataGridView();
            txtSearch = new TextBox();
            lblTitle = new Label();
            colSubject = new DataGridViewTextBoxColumn();
            colRating = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvTeachers).BeginInit();
            SuspendLayout();
            // 
            // dgvTeachers
            // 
            dgvTeachers.AllowUserToAddRows = false;
            dgvTeachers.AllowUserToDeleteRows = false;
            dgvTeachers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTeachers.BackgroundColor = Color.White;
            dgvTeachers.BorderStyle = BorderStyle.None;
            dgvTeachers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTeachers.ColumnHeadersHeight = 45;
            dgvTeachers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTeachers.Columns.AddRange(new DataGridViewColumn[] { colSubject, colRating });
            dgvTeachers.EnableHeadersVisualStyles = false;
            dgvTeachers.GridColor = Color.FromArgb(230, 235, 242);
            dgvTeachers.Location = new Point(27, 143);
            dgvTeachers.MultiSelect = false;
            dgvTeachers.Name = "dgvTeachers";
            dgvTeachers.ReadOnly = true;
            dgvTeachers.RowHeadersVisible = false;
            dgvTeachers.RowHeadersWidth = 62;
            dgvTeachers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTeachers.Size = new Size(885, 454);
            dgvTeachers.TabIndex = 18;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(30, 92);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(457, 34);
            txtSearch.TabIndex = 16;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(30, 27);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(161, 54);
            lblTitle.TabIndex = 14;
            lblTitle.Text = "Оцінки";
            // 
            // colSubject
            // 
            colSubject.FillWeight = 4.05821371F;
            colSubject.HeaderText = "Предмет";
            colSubject.MinimumWidth = 8;
            colSubject.Name = "colSubject";
            colSubject.ReadOnly = true;
            colSubject.Width = 780;
            // 
            // colRating
            // 
            colRating.FillWeight = 201.661728F;
            colRating.HeaderText = "Оцінка";
            colRating.MinimumWidth = 60;
            colRating.Name = "colRating";
            colRating.ReadOnly = true;
            // 
            // StudentsGradesPage
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(dgvTeachers);
            Controls.Add(txtSearch);
            Controls.Add(lblTitle);
            MinimumSize = new Size(800, 500);
            Name = "StudentsGradesPage";
            Size = new Size(938, 624);
            ((System.ComponentModel.ISupportInitialize)dgvTeachers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvTeachers;
        private DataGridViewTextBoxColumn colSubject;
        private DataGridViewTextBoxColumn colRating;
        private TextBox txtSearch;
        private Label lblTitle;
    }
}
