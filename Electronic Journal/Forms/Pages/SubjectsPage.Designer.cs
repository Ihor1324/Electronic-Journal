namespace Electronic_Journal.Forms.Pages
{
    partial class SubjectsPage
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
            btnArchivedSubject = new Button();
            btnActiveSubject = new Button();
            dgvSubjects = new DataGridView();
            cmbGroupFilter = new ComboBox();
            txtSearch = new TextBox();
            btnAddSubject = new Button();
            lblTitle = new Label();
            colDisciplineId = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colTeacher = new DataGridViewTextBoxColumn();
            colGroup = new DataGridViewTextBoxColumn();
            colActions = new DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)dgvSubjects).BeginInit();
            SuspendLayout();
            // 
            // btnArchivedSubject
            // 
            btnArchivedSubject.BackColor = Color.FromArgb(220, 226, 235);
            btnArchivedSubject.Cursor = Cursors.Hand;
            btnArchivedSubject.FlatAppearance.BorderSize = 0;
            btnArchivedSubject.FlatStyle = FlatStyle.Flat;
            btnArchivedSubject.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnArchivedSubject.ForeColor = Color.FromArgb(30, 41, 59);
            btnArchivedSubject.Location = new Point(369, 46);
            btnArchivedSubject.Name = "btnArchivedSubject";
            btnArchivedSubject.Size = new Size(110, 36);
            btnArchivedSubject.TabIndex = 13;
            btnArchivedSubject.Text = "Архів";
            btnArchivedSubject.UseVisualStyleBackColor = false;
            // 
            // btnActiveSubject
            // 
            btnActiveSubject.BackColor = Color.FromArgb(37, 99, 235);
            btnActiveSubject.Cursor = Cursors.Hand;
            btnActiveSubject.FlatAppearance.BorderSize = 0;
            btnActiveSubject.FlatStyle = FlatStyle.Flat;
            btnActiveSubject.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnActiveSubject.ForeColor = Color.White;
            btnActiveSubject.Location = new Point(253, 46);
            btnActiveSubject.Name = "btnActiveSubject";
            btnActiveSubject.Size = new Size(110, 36);
            btnActiveSubject.TabIndex = 12;
            btnActiveSubject.Text = "Активні";
            btnActiveSubject.UseVisualStyleBackColor = false;
            // 
            // dgvSubjects
            // 
            dgvSubjects.AllowUserToAddRows = false;
            dgvSubjects.AllowUserToDeleteRows = false;
            dgvSubjects.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSubjects.BackgroundColor = Color.White;
            dgvSubjects.BorderStyle = BorderStyle.None;
            dgvSubjects.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSubjects.ColumnHeadersHeight = 45;
            dgvSubjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSubjects.Columns.AddRange(new DataGridViewColumn[] { colDisciplineId, colName, colTeacher, colGroup, colActions });
            dgvSubjects.EnableHeadersVisualStyles = false;
            dgvSubjects.GridColor = Color.FromArgb(230, 235, 242);
            dgvSubjects.Location = new Point(25, 143);
            dgvSubjects.MultiSelect = false;
            dgvSubjects.Name = "dgvSubjects";
            dgvSubjects.ReadOnly = true;
            dgvSubjects.RowHeadersVisible = false;
            dgvSubjects.RowHeadersWidth = 62;
            dgvSubjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSubjects.Size = new Size(888, 454);
            dgvSubjects.TabIndex = 11;
            // 
            // cmbGroupFilter
            // 
            cmbGroupFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGroupFilter.Font = new Font("Segoe UI", 10F);
            cmbGroupFilter.FormattingEnabled = true;
            cmbGroupFilter.Location = new Point(483, 91);
            cmbGroupFilter.Name = "cmbGroupFilter";
            cmbGroupFilter.Size = new Size(220, 36);
            cmbGroupFilter.TabIndex = 10;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(25, 93);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(452, 34);
            txtSearch.TabIndex = 9;
            // 
            // btnAddSubject
            // 
            btnAddSubject.BackColor = Color.FromArgb(37, 99, 235);
            btnAddSubject.Cursor = Cursors.Hand;
            btnAddSubject.FlatAppearance.BorderSize = 0;
            btnAddSubject.FlatStyle = FlatStyle.Flat;
            btnAddSubject.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnAddSubject.ForeColor = Color.White;
            btnAddSubject.Location = new Point(720, 40);
            btnAddSubject.Name = "btnAddSubject";
            btnAddSubject.Size = new Size(190, 42);
            btnAddSubject.TabIndex = 8;
            btnAddSubject.Text = "+ Додати";
            btnAddSubject.UseVisualStyleBackColor = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(25, 28);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(222, 54);
            lblTitle.TabIndex = 7;
            lblTitle.Text = "Предмети";
            // 
            // colDisciplineId
            // 
            colDisciplineId.FillWeight = 4.05821371F;
            colDisciplineId.HeaderText = "ID";
            colDisciplineId.MinimumWidth = 8;
            colDisciplineId.Name = "colDisciplineId";
            colDisciplineId.ReadOnly = true;
            colDisciplineId.Width = 60;
            // 
            // colName
            // 
            colName.FillWeight = 227.2727F;
            colName.HeaderText = "Назва";
            colName.MinimumWidth = 40;
            colName.Name = "colName";
            colName.ReadOnly = true;
            colName.Width = 180;
            // 
            // colTeacher
            // 
            colTeacher.FillWeight = 201.661728F;
            colTeacher.HeaderText = "Викладач";
            colTeacher.MinimumWidth = 60;
            colTeacher.Name = "colTeacher";
            colTeacher.ReadOnly = true;
            colTeacher.Width = 300;
            // 
            // colGroup
            // 
            colGroup.FillWeight = 35.4173431F;
            colGroup.HeaderText = "Навчальна група";
            colGroup.MinimumWidth = 8;
            colGroup.Name = "colGroup";
            colGroup.ReadOnly = true;
            colGroup.Width = 190;
            // 
            // colActions
            // 
            colActions.HeaderText = "Дії";
            colActions.MinimumWidth = 8;
            colActions.Name = "colActions";
            colActions.ReadOnly = true;
            colActions.Text = "Редагувати";
            colActions.UseColumnTextForButtonValue = true;
            colActions.Width = 150;
            // 
            // SubjectsPage
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(btnArchivedSubject);
            Controls.Add(btnActiveSubject);
            Controls.Add(dgvSubjects);
            Controls.Add(cmbGroupFilter);
            Controls.Add(txtSearch);
            Controls.Add(btnAddSubject);
            Controls.Add(lblTitle);
            MinimumSize = new Size(800, 500);
            Name = "SubjectsPage";
            Size = new Size(938, 624);
            Load += SubjectsPage_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSubjects).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnArchivedSubject;
        private Button btnActiveSubject;
        private DataGridView dgvSubjects;
        private ComboBox cmbGroupFilter;
        private TextBox txtSearch;
        private Button btnAddSubject;
        private Label lblTitle;
        private DataGridViewTextBoxColumn colDisciplineId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colTeacher;
        private DataGridViewTextBoxColumn colGroup;
        private DataGridViewButtonColumn colActions;
    }
}
