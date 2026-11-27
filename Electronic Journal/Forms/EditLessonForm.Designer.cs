namespace Electronic_Journal.Forms
{
    partial class EditLessonForm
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
            txtSearch = new TextBox();
            btnAddLesson = new Button();
            lblTitle = new Label();
            dgvLesson = new DataGridView();
            colType = new DataGridViewTextBoxColumn();
            colExposition = new DataGridViewTextBoxColumn();
            colActions = new DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)dgvLesson).BeginInit();
            SuspendLayout();
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(12, 81);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(439, 34);
            txtSearch.TabIndex = 16;
            // 
            // btnAddLesson
            // 
            btnAddLesson.BackColor = Color.FromArgb(37, 99, 235);
            btnAddLesson.Cursor = Cursors.Hand;
            btnAddLesson.FlatAppearance.BorderSize = 0;
            btnAddLesson.FlatStyle = FlatStyle.Flat;
            btnAddLesson.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnAddLesson.ForeColor = Color.White;
            btnAddLesson.Location = new Point(707, 28);
            btnAddLesson.Name = "btnAddLesson";
            btnAddLesson.Size = new Size(190, 42);
            btnAddLesson.TabIndex = 15;
            btnAddLesson.Text = "+ Додати студента";
            btnAddLesson.UseVisualStyleBackColor = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(12, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(173, 54);
            lblTitle.TabIndex = 14;
            lblTitle.Text = "Заняття";
            // 
            // dgvLesson
            // 
            dgvLesson.AllowUserToAddRows = false;
            dgvLesson.AllowUserToDeleteRows = false;
            dgvLesson.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvLesson.BackgroundColor = Color.White;
            dgvLesson.BorderStyle = BorderStyle.None;
            dgvLesson.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLesson.ColumnHeadersHeight = 45;
            dgvLesson.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLesson.Columns.AddRange(new DataGridViewColumn[] { colType, colExposition, colActions });
            dgvLesson.EnableHeadersVisualStyles = false;
            dgvLesson.GridColor = Color.FromArgb(230, 235, 242);
            dgvLesson.Location = new Point(12, 136);
            dgvLesson.MultiSelect = false;
            dgvLesson.Name = "dgvLesson";
            dgvLesson.ReadOnly = true;
            dgvLesson.RowHeadersVisible = false;
            dgvLesson.RowHeadersWidth = 62;
            dgvLesson.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLesson.Size = new Size(888, 406);
            dgvLesson.TabIndex = 17;
            dgvLesson.CellContentClick += dgvLesson_CellContentClick;
            // 
            // colType
            // 
            colType.FillWeight = 227.2727F;
            colType.HeaderText = "Тип";
            colType.MinimumWidth = 40;
            colType.Name = "colType";
            colType.ReadOnly = true;
            colType.Width = 150;
            // 
            // colExposition
            // 
            colExposition.FillWeight = 201.661728F;
            colExposition.HeaderText = "Опис";
            colExposition.MinimumWidth = 60;
            colExposition.Name = "colExposition";
            colExposition.ReadOnly = true;
            colExposition.Width = 580;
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
            // EditLessonForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(916, 568);
            Controls.Add(dgvLesson);
            Controls.Add(txtSearch);
            Controls.Add(btnAddLesson);
            Controls.Add(lblTitle);
            MinimumSize = new Size(800, 500);
            Name = "EditLessonForm";
            Text = "EditLessonForm";
            Load += EditLessonForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvLesson).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtSearch;
        private Button btnAddLesson;
        private Label lblTitle;
        private DataGridView dgvLesson;
        private DataGridViewTextBoxColumn colType;
        private DataGridViewTextBoxColumn colExposition;
        private DataGridViewButtonColumn colActions;
    }
}