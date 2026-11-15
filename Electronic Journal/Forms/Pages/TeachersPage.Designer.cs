namespace Electronic_Journal.Forms.Pages
{
    partial class TeachersPage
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
            btnArchivedTeachers = new Button();
            btnActiveTeachers = new Button();
            dgvTeachers = new DataGridView();
            colTeacherId = new DataGridViewTextBoxColumn();
            colFirstName = new DataGridViewTextBoxColumn();
            colLastName = new DataGridViewTextBoxColumn();
            colActions = new DataGridViewButtonColumn();
            cmbSubjectFilter = new ComboBox();
            txtSearch = new TextBox();
            btnAddTeacher = new Button();
            lblTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvTeachers).BeginInit();
            SuspendLayout();
            // 
            // btnArchivedTeachers
            // 
            btnArchivedTeachers.BackColor = Color.FromArgb(220, 226, 235);
            btnArchivedTeachers.Cursor = Cursors.Hand;
            btnArchivedTeachers.FlatAppearance.BorderSize = 0;
            btnArchivedTeachers.FlatStyle = FlatStyle.Flat;
            btnArchivedTeachers.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnArchivedTeachers.ForeColor = Color.FromArgb(30, 41, 59);
            btnArchivedTeachers.Location = new Point(372, 44);
            btnArchivedTeachers.Name = "btnArchivedTeachers";
            btnArchivedTeachers.Size = new Size(110, 36);
            btnArchivedTeachers.TabIndex = 13;
            btnArchivedTeachers.Text = "Архів";
            btnArchivedTeachers.UseVisualStyleBackColor = false;
            // 
            // btnActiveTeachers
            // 
            btnActiveTeachers.BackColor = Color.FromArgb(37, 99, 235);
            btnActiveTeachers.Cursor = Cursors.Hand;
            btnActiveTeachers.FlatAppearance.BorderSize = 0;
            btnActiveTeachers.FlatStyle = FlatStyle.Flat;
            btnActiveTeachers.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnActiveTeachers.ForeColor = Color.White;
            btnActiveTeachers.Location = new Point(256, 44);
            btnActiveTeachers.Name = "btnActiveTeachers";
            btnActiveTeachers.Size = new Size(110, 36);
            btnActiveTeachers.TabIndex = 12;
            btnActiveTeachers.Text = "Активні";
            btnActiveTeachers.UseVisualStyleBackColor = false;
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
            dgvTeachers.Columns.AddRange(new DataGridViewColumn[] { colTeacherId, colFirstName, colLastName, colActions });
            dgvTeachers.EnableHeadersVisualStyles = false;
            dgvTeachers.GridColor = Color.FromArgb(230, 235, 242);
            dgvTeachers.Location = new Point(22, 144);
            dgvTeachers.MultiSelect = false;
            dgvTeachers.Name = "dgvTeachers";
            dgvTeachers.ReadOnly = true;
            dgvTeachers.RowHeadersVisible = false;
            dgvTeachers.RowHeadersWidth = 62;
            dgvTeachers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTeachers.Size = new Size(885, 454);
            dgvTeachers.TabIndex = 11;
            dgvTeachers.CellContentClick += dgvTeachers_CellContentClick;
            // 
            // colTeacherId
            // 
            colTeacherId.FillWeight = 4.05821371F;
            colTeacherId.HeaderText = "ID";
            colTeacherId.MinimumWidth = 8;
            colTeacherId.Name = "colTeacherId";
            colTeacherId.ReadOnly = true;
            colTeacherId.Width = 60;
            // 
            // colFirstName
            // 
            colFirstName.FillWeight = 227.2727F;
            colFirstName.HeaderText = "Ім'я";
            colFirstName.MinimumWidth = 40;
            colFirstName.Name = "colFirstName";
            colFirstName.ReadOnly = true;
            colFirstName.Width = 300;
            // 
            // colLastName
            // 
            colLastName.FillWeight = 201.661728F;
            colLastName.HeaderText = "Прізвище";
            colLastName.MinimumWidth = 60;
            colLastName.Name = "colLastName";
            colLastName.ReadOnly = true;
            colLastName.Width = 350;
            // 
            // colActions
            // 
            colActions.HeaderText = "Дії";
            colActions.MinimumWidth = 8;
            colActions.Name = "colActions";
            colActions.ReadOnly = true;
            colActions.Text = "Редагувати";
            colActions.UseColumnTextForButtonValue = true;
            colActions.Width = 175;
            // 
            // cmbSubjectFilter
            // 
            cmbSubjectFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSubjectFilter.Font = new Font("Segoe UI", 10F);
            cmbSubjectFilter.FormattingEnabled = true;
            cmbSubjectFilter.Location = new Point(492, 91);
            cmbSubjectFilter.Name = "cmbSubjectFilter";
            cmbSubjectFilter.Size = new Size(220, 36);
            cmbSubjectFilter.TabIndex = 10;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(25, 93);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(457, 34);
            txtSearch.TabIndex = 9;
            // 
            // btnAddTeacher
            // 
            btnAddTeacher.BackColor = Color.FromArgb(37, 99, 235);
            btnAddTeacher.Cursor = Cursors.Hand;
            btnAddTeacher.FlatAppearance.BorderSize = 0;
            btnAddTeacher.FlatStyle = FlatStyle.Flat;
            btnAddTeacher.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnAddTeacher.ForeColor = Color.White;
            btnAddTeacher.Location = new Point(717, 40);
            btnAddTeacher.Name = "btnAddTeacher";
            btnAddTeacher.Size = new Size(190, 42);
            btnAddTeacher.TabIndex = 8;
            btnAddTeacher.Text = "+ Додати студента";
            btnAddTeacher.UseVisualStyleBackColor = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(25, 28);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(225, 54);
            lblTitle.TabIndex = 7;
            lblTitle.Text = "Викладачі";
            // 
            // TeachersPage
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(btnArchivedTeachers);
            Controls.Add(btnActiveTeachers);
            Controls.Add(dgvTeachers);
            Controls.Add(cmbSubjectFilter);
            Controls.Add(txtSearch);
            Controls.Add(btnAddTeacher);
            Controls.Add(lblTitle);
            MinimumSize = new Size(800, 500);
            Name = "TeachersPage";
            Size = new Size(938, 624);
            Load += TeachersPage_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTeachers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnArchivedTeachers;
        private Button btnActiveTeachers;
        private DataGridView dgvTeachers;
        private DataGridViewTextBoxColumn colTeacherId;
        private DataGridViewTextBoxColumn colFirstName;
        private DataGridViewTextBoxColumn colLastName;
        private DataGridViewButtonColumn colActions;
        private ComboBox cmbSubjectFilter;
        private TextBox txtSearch;
        private Button btnAddTeacher;
        private Label lblTitle;
    }
}
