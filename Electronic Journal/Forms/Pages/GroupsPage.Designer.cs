namespace Electronic_Journal.Forms.Pages
{
    partial class GroupsPage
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
            btnArchivedGroups = new Button();
            btnActiveGroups = new Button();
            dgvGroups = new DataGridView();
            colGroups = new DataGridViewTextBoxColumn();
            colNumber = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colDeteils = new DataGridViewButtonColumn();
            colActions = new DataGridViewButtonColumn();
            cmbGroupFilter = new ComboBox();
            txtSearch = new TextBox();
            btnAddGroups = new Button();
            lblTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvGroups).BeginInit();
            SuspendLayout();
            // 
            // btnArchivedGroups
            // 
            btnArchivedGroups.BackColor = Color.FromArgb(220, 226, 235);
            btnArchivedGroups.Cursor = Cursors.Hand;
            btnArchivedGroups.FlatAppearance.BorderSize = 0;
            btnArchivedGroups.FlatStyle = FlatStyle.Flat;
            btnArchivedGroups.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnArchivedGroups.ForeColor = Color.FromArgb(30, 41, 59);
            btnArchivedGroups.Location = new Point(347, 46);
            btnArchivedGroups.Name = "btnArchivedGroups";
            btnArchivedGroups.Size = new Size(110, 36);
            btnArchivedGroups.TabIndex = 13;
            btnArchivedGroups.Text = "Архів";
            btnArchivedGroups.UseVisualStyleBackColor = false;
            // 
            // btnActiveGroups
            // 
            btnActiveGroups.BackColor = Color.FromArgb(37, 99, 235);
            btnActiveGroups.Cursor = Cursors.Hand;
            btnActiveGroups.FlatAppearance.BorderSize = 0;
            btnActiveGroups.FlatStyle = FlatStyle.Flat;
            btnActiveGroups.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnActiveGroups.ForeColor = Color.White;
            btnActiveGroups.Location = new Point(231, 46);
            btnActiveGroups.Name = "btnActiveGroups";
            btnActiveGroups.Size = new Size(110, 36);
            btnActiveGroups.TabIndex = 12;
            btnActiveGroups.Text = "Активні";
            btnActiveGroups.UseVisualStyleBackColor = false;
            // 
            // dgvGroups
            // 
            dgvGroups.AllowUserToAddRows = false;
            dgvGroups.AllowUserToDeleteRows = false;
            dgvGroups.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvGroups.BackgroundColor = Color.White;
            dgvGroups.BorderStyle = BorderStyle.None;
            dgvGroups.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvGroups.ColumnHeadersHeight = 45;
            dgvGroups.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvGroups.Columns.AddRange(new DataGridViewColumn[] { colGroups, colNumber, colName, colDeteils, colActions });
            dgvGroups.EnableHeadersVisualStyles = false;
            dgvGroups.GridColor = Color.FromArgb(230, 235, 242);
            dgvGroups.Location = new Point(25, 143);
            dgvGroups.MultiSelect = false;
            dgvGroups.Name = "dgvGroups";
            dgvGroups.ReadOnly = true;
            dgvGroups.RowHeadersVisible = false;
            dgvGroups.RowHeadersWidth = 62;
            dgvGroups.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGroups.Size = new Size(888, 454);
            dgvGroups.TabIndex = 11;
            dgvGroups.CellContentClick += dgvGroups_CellContentClick_1;
            // 
            // colGroups
            // 
            colGroups.FillWeight = 4.05821371F;
            colGroups.HeaderText = "ID";
            colGroups.MinimumWidth = 8;
            colGroups.Name = "colGroups";
            colGroups.ReadOnly = true;
            colGroups.Width = 60;
            // 
            // colNumber
            // 
            colNumber.FillWeight = 227.2727F;
            colNumber.HeaderText = "Номер";
            colNumber.MinimumWidth = 40;
            colNumber.Name = "colNumber";
            colNumber.ReadOnly = true;
            colNumber.Width = 150;
            // 
            // colName
            // 
            colName.FillWeight = 201.661728F;
            colName.HeaderText = "Назва";
            colName.MinimumWidth = 60;
            colName.Name = "colName";
            colName.ReadOnly = true;
            colName.Width = 350;
            // 
            // colDeteils
            // 
            colDeteils.FillWeight = 35.4173431F;
            colDeteils.HeaderText = "Детальніше";
            colDeteils.MinimumWidth = 8;
            colDeteils.Name = "colDeteils";
            colDeteils.ReadOnly = true;
            colDeteils.Resizable = DataGridViewTriState.True;
            colDeteils.SortMode = DataGridViewColumnSortMode.Automatic;
            colDeteils.Width = 170;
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
            cmbGroupFilter.Location = new Point(469, 91);
            cmbGroupFilter.Name = "cmbGroupFilter";
            cmbGroupFilter.Size = new Size(220, 36);
            cmbGroupFilter.TabIndex = 10;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(25, 93);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(432, 34);
            txtSearch.TabIndex = 9;
            // 
            // btnAddGroups
            // 
            btnAddGroups.BackColor = Color.FromArgb(37, 99, 235);
            btnAddGroups.Cursor = Cursors.Hand;
            btnAddGroups.FlatAppearance.BorderSize = 0;
            btnAddGroups.FlatStyle = FlatStyle.Flat;
            btnAddGroups.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnAddGroups.ForeColor = Color.White;
            btnAddGroups.Location = new Point(720, 40);
            btnAddGroups.Name = "btnAddGroups";
            btnAddGroups.Size = new Size(190, 42);
            btnAddGroups.TabIndex = 8;
            btnAddGroups.Text = "+ Додати студента";
            btnAddGroups.UseVisualStyleBackColor = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(25, 28);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(136, 54);
            lblTitle.TabIndex = 7;
            lblTitle.Text = "Групи";
            lblTitle.Click += lblTitle_Click;
            // 
            // GroupsPage
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(btnArchivedGroups);
            Controls.Add(btnActiveGroups);
            Controls.Add(dgvGroups);
            Controls.Add(cmbGroupFilter);
            Controls.Add(txtSearch);
            Controls.Add(btnAddGroups);
            Controls.Add(lblTitle);
            MinimumSize = new Size(800, 500);
            Name = "GroupsPage";
            Size = new Size(938, 624);
            Load += GroupsPage_Load;
            ((System.ComponentModel.ISupportInitialize)dgvGroups).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnArchivedGroups;
        private Button btnActiveGroups;
        private DataGridView dgvGroups;
        private ComboBox cmbGroupFilter;
        private TextBox txtSearch;
        private Button btnAddGroups;
        private Label lblTitle;
        private DataGridViewTextBoxColumn colGroups;
        private DataGridViewTextBoxColumn colNumber;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewButtonColumn colDeteils;
        private DataGridViewButtonColumn colActions;
    }
}
