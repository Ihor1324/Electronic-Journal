namespace Electronic_Journal.Forms.Pages
{
    partial class TeacherSubjectPage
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
            colName = new DataGridViewTextBoxColumn();
            colGroup = new DataGridViewTextBoxColumn();
            colJournal = new DataGridViewButtonColumn();
            colActions = new DataGridViewButtonColumn();
            cmbGroupFilter = new ComboBox();
            txtSearch = new TextBox();
            lblTitle = new Label();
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
            btnArchivedSubject.TabIndex = 20;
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
            btnActiveSubject.TabIndex = 19;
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
            dgvSubjects.Columns.AddRange(new DataGridViewColumn[] { colName, colGroup, colJournal, colActions });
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
            dgvSubjects.TabIndex = 18;
            // 
            // colName
            // 
            colName.FillWeight = 227.2727F;
            colName.HeaderText = "Назва";
            colName.MinimumWidth = 40;
            colName.Name = "colName";
            colName.ReadOnly = true;
            colName.Width = 380;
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
            // colJournal
            // 
            colJournal.HeaderText = "Журнал";
            colJournal.MinimumWidth = 8;
            colJournal.Name = "colJournal";
            colJournal.ReadOnly = true;
            colJournal.Text = "Журнал";
            colJournal.UseColumnTextForButtonValue = true;
            colJournal.Width = 160;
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
            // cmbGroupFilter
            // 
            cmbGroupFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGroupFilter.Font = new Font("Segoe UI", 10F);
            cmbGroupFilter.FormattingEnabled = true;
            cmbGroupFilter.Location = new Point(483, 91);
            cmbGroupFilter.Name = "cmbGroupFilter";
            cmbGroupFilter.Size = new Size(220, 36);
            cmbGroupFilter.TabIndex = 17;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(25, 93);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(452, 34);
            txtSearch.TabIndex = 16;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(25, 28);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(222, 54);
            lblTitle.TabIndex = 14;
            lblTitle.Text = "Предмети";
            // 
            // TeacherSubjectPage
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(btnArchivedSubject);
            Controls.Add(btnActiveSubject);
            Controls.Add(dgvSubjects);
            Controls.Add(cmbGroupFilter);
            Controls.Add(txtSearch);
            Controls.Add(lblTitle);
            MinimumSize = new Size(800, 500);
            Name = "TeacherSubjectPage";
            Size = new Size(938, 624);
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
        private Label lblTitle;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colGroup;
        private DataGridViewButtonColumn colJournal;
        private DataGridViewButtonColumn colActions;
    }
}
