namespace Electronic_Journal.Forms.Pages
{
    partial class TeacherHomePage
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
            lblTitle = new Label();
            dgvUpcomingLessons = new DataGridView();
            colTime = new DataGridViewTextBoxColumn();
            colSubject = new DataGridViewTextBoxColumn();
            colGroup = new DataGridViewTextBoxColumn();
            colLessonType = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvUpcomingLessons).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(30, 27);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(401, 54);
            lblTitle.TabIndex = 14;
            lblTitle.Text = "Найближчі заняття";
            // 
            // dgvUpcomingLessons
            // 
            dgvUpcomingLessons.AllowUserToAddRows = false;
            dgvUpcomingLessons.AllowUserToDeleteRows = false;
            dgvUpcomingLessons.AllowUserToResizeRows = false;
            dgvUpcomingLessons.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUpcomingLessons.BackgroundColor = Color.White;
            dgvUpcomingLessons.BorderStyle = BorderStyle.None;
            dgvUpcomingLessons.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvUpcomingLessons.ColumnHeadersHeight = 45;
            dgvUpcomingLessons.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvUpcomingLessons.Columns.AddRange(new DataGridViewColumn[] { colTime, colSubject, colGroup, colLessonType });
            dgvUpcomingLessons.EnableHeadersVisualStyles = false;
            dgvUpcomingLessons.GridColor = Color.FromArgb(230, 235, 242);
            dgvUpcomingLessons.Location = new Point(27, 85);
            dgvUpcomingLessons.MultiSelect = false;
            dgvUpcomingLessons.Name = "dgvUpcomingLessons";
            dgvUpcomingLessons.ReadOnly = true;
            dgvUpcomingLessons.RowHeadersVisible = false;
            dgvUpcomingLessons.RowHeadersWidth = 62;
            dgvUpcomingLessons.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUpcomingLessons.Size = new Size(884, 518);
            dgvUpcomingLessons.TabIndex = 15;
            dgvUpcomingLessons.CellContentClick += dgvUpcomingLessons_CellContentClick;
            // 
            // colTime
            // 
            colTime.FillWeight = 90.43993F;
            colTime.HeaderText = "Час";
            colTime.MinimumWidth = 8;
            colTime.Name = "colTime";
            colTime.ReadOnly = true;
            colTime.Width = 250;
            // 
            // colSubject
            // 
            colSubject.FillWeight = 192.422028F;
            colSubject.HeaderText = "Предмет";
            colSubject.MinimumWidth = 40;
            colSubject.Name = "colSubject";
            colSubject.ReadOnly = true;
            colSubject.Width = 319;
            // 
            // colGroup
            // 
            colGroup.FillWeight = 91.59533F;
            colGroup.HeaderText = "Група";
            colGroup.MinimumWidth = 60;
            colGroup.Name = "colGroup";
            colGroup.ReadOnly = true;
            colGroup.Width = 152;
            // 
            // colLessonType
            // 
            colLessonType.HeaderText = "Тип заняття";
            colLessonType.MinimumWidth = 8;
            colLessonType.Name = "colLessonType";
            colLessonType.ReadOnly = true;
            colLessonType.Width = 150;
            // 
            // TeacherHomePage
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(dgvUpcomingLessons);
            Controls.Add(lblTitle);
            MinimumSize = new Size(800, 500);
            Name = "TeacherHomePage";
            Size = new Size(938, 624);
            ((System.ComponentModel.ISupportInitialize)dgvUpcomingLessons).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblTitle;
        private DataGridView dgvUpcomingLessons;
        private DataGridViewTextBoxColumn colTime;
        private DataGridViewTextBoxColumn colSubject;
        private DataGridViewTextBoxColumn colGroup;
        private DataGridViewTextBoxColumn colLessonType;
    }
}
