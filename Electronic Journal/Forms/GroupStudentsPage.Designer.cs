namespace Electronic_Journal.Forms
{
    partial class GroupStudentsPage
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
            btnArchivedStudents = new Button();
            btnActiveStudents = new Button();
            dgvStudents = new DataGridView();
            colStudentId = new DataGridViewTextBoxColumn();
            colFirstName = new DataGridViewTextBoxColumn();
            colLastName = new DataGridViewTextBoxColumn();
            txtSearch = new TextBox();
            lblTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // btnArchivedStudents
            // 
            btnArchivedStudents.BackColor = Color.FromArgb(220, 226, 235);
            btnArchivedStudents.Cursor = Cursors.Hand;
            btnArchivedStudents.FlatAppearance.BorderSize = 0;
            btnArchivedStudents.FlatStyle = FlatStyle.Flat;
            btnArchivedStudents.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnArchivedStudents.ForeColor = Color.FromArgb(30, 41, 59);
            btnArchivedStudents.Location = new Point(334, 28);
            btnArchivedStudents.Name = "btnArchivedStudents";
            btnArchivedStudents.Size = new Size(110, 36);
            btnArchivedStudents.TabIndex = 13;
            btnArchivedStudents.Text = "Архів";
            btnArchivedStudents.UseVisualStyleBackColor = false;
            // 
            // btnActiveStudents
            // 
            btnActiveStudents.BackColor = Color.FromArgb(37, 99, 235);
            btnActiveStudents.Cursor = Cursors.Hand;
            btnActiveStudents.FlatAppearance.BorderSize = 0;
            btnActiveStudents.FlatStyle = FlatStyle.Flat;
            btnActiveStudents.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnActiveStudents.ForeColor = Color.White;
            btnActiveStudents.Location = new Point(218, 28);
            btnActiveStudents.Name = "btnActiveStudents";
            btnActiveStudents.Size = new Size(110, 36);
            btnActiveStudents.TabIndex = 12;
            btnActiveStudents.Text = "Активні";
            btnActiveStudents.UseVisualStyleBackColor = false;
            // 
            // dgvStudents
            // 
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvStudents.BackgroundColor = Color.White;
            dgvStudents.BorderStyle = BorderStyle.None;
            dgvStudents.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvStudents.ColumnHeadersHeight = 45;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvStudents.Columns.AddRange(new DataGridViewColumn[] { colStudentId, colFirstName, colLastName });
            dgvStudents.EnableHeadersVisualStyles = false;
            dgvStudents.GridColor = Color.FromArgb(230, 235, 242);
            dgvStudents.Location = new Point(12, 125);
            dgvStudents.MultiSelect = false;
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersVisible = false;
            dgvStudents.RowHeadersWidth = 62;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(885, 448);
            dgvStudents.TabIndex = 11;
            dgvStudents.CellContentClick += dgvStudents_CellContentClick;
            // 
            // colStudentId
            // 
            colStudentId.FillWeight = 4.05821371F;
            colStudentId.HeaderText = "ID";
            colStudentId.MinimumWidth = 8;
            colStudentId.Name = "colStudentId";
            colStudentId.ReadOnly = true;
            colStudentId.Width = 60;
            // 
            // colFirstName
            // 
            colFirstName.FillWeight = 227.2727F;
            colFirstName.HeaderText = "Ім'я";
            colFirstName.MinimumWidth = 40;
            colFirstName.Name = "colFirstName";
            colFirstName.ReadOnly = true;
            colFirstName.Width = 370;
            // 
            // colLastName
            // 
            colLastName.FillWeight = 201.661728F;
            colLastName.HeaderText = "Прізвище";
            colLastName.MinimumWidth = 60;
            colLastName.Name = "colLastName";
            colLastName.ReadOnly = true;
            colLastName.Width = 450;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(12, 75);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(432, 34);
            txtSearch.TabIndex = 9;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(12, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(200, 54);
            lblTitle.TabIndex = 7;
            lblTitle.Text = "Студенти";
            // 
            // GroupStudentsPage
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(926, 585);
            Controls.Add(btnArchivedStudents);
            Controls.Add(btnActiveStudents);
            Controls.Add(dgvStudents);
            Controls.Add(txtSearch);
            Controls.Add(lblTitle);
            Name = "GroupStudentsPage";
            Text = "GroupStudentsPage";
            Load += GroupStudentsPage_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnArchivedStudents;
        private Button btnActiveStudents;
        private DataGridView dgvStudents;
        private DataGridViewTextBoxColumn colStudentId;
        private DataGridViewTextBoxColumn colFirstName;
        private DataGridViewTextBoxColumn colLastName;
        private TextBox txtSearch;
        private Label lblTitle;
    }
}