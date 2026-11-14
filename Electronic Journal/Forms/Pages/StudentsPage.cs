using System;
using System.Collections.Generic;
using System.Text;

namespace Electronic_Journal.Forms.Pages
{
    public partial class StudentsPage : UserControl
    {
        public StudentsPage()
        {
            InitializeComponent();
        }
        private void InitializeComponent()
        {
            lblTitle = new Label();
            btnAddStudent = new Button();
            txtSearch = new TextBox();
            cmbGroupFilter = new ComboBox();
            dgvStudents = new DataGridView();
            colStudentId = new DataGridViewTextBoxColumn();
            colFirstName = new DataGridViewTextBoxColumn();
            colLastName = new DataGridViewTextBoxColumn();
            colGroup = new DataGridViewTextBoxColumn();
            colActions = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(25, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(200, 54);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Студенти";
            // 
            // btnAddStudent
            // 
            btnAddStudent.BackColor = Color.FromArgb(37, 99, 235);
            btnAddStudent.Cursor = Cursors.Hand;
            btnAddStudent.FlatAppearance.BorderSize = 0;
            btnAddStudent.FlatStyle = FlatStyle.Flat;
            btnAddStudent.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnAddStudent.ForeColor = Color.White;
            btnAddStudent.Location = new Point(780, 20);
            btnAddStudent.Name = "btnAddStudent";
            btnAddStudent.Size = new Size(190, 42);
            btnAddStudent.TabIndex = 1;
            btnAddStudent.Text = "+ Додати студента";
            btnAddStudent.UseVisualStyleBackColor = false;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(25, 85);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(400, 34);
            txtSearch.TabIndex = 2;
            txtSearch.Text = "Пошук за ім'ям або прізвищем...";
            // 
            // cmbGroupFilter
            // 
            cmbGroupFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGroupFilter.Font = new Font("Segoe UI", 10F);
            cmbGroupFilter.FormattingEnabled = true;
            cmbGroupFilter.Location = new Point(445, 85);
            cmbGroupFilter.Name = "cmbGroupFilter";
            cmbGroupFilter.Size = new Size(220, 36);
            cmbGroupFilter.TabIndex = 3;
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
            dgvStudents.Columns.AddRange(new DataGridViewColumn[] { colStudentId, colFirstName, colLastName, colGroup, colActions });
            dgvStudents.EnableHeadersVisualStyles = false;
            dgvStudents.GridColor = Color.FromArgb(230, 235, 242);
            dgvStudents.Location = new Point(25, 135);
            dgvStudents.MultiSelect = false;
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersVisible = false;
            dgvStudents.RowHeadersWidth = 62;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(950, 430);
            dgvStudents.TabIndex = 4;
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
            colFirstName.Width = 170;
            // 
            // colLastName
            // 
            colLastName.FillWeight = 201.661728F;
            colLastName.HeaderText = "Прізвище";
            colLastName.MinimumWidth = 60;
            colLastName.Name = "colLastName";
            colLastName.ReadOnly = true;
            colLastName.Width = 200;
            // 
            // colGroup
            // 
            colGroup.FillWeight = 35.4173431F;
            colGroup.HeaderText = "Навчальна група";
            colGroup.MinimumWidth = 8;
            colGroup.Name = "colGroup";
            colGroup.ReadOnly = true;
            colGroup.Width = 200;
            // 
            // colActions
            // 
            colActions.FillWeight = 31.5899582F;
            colActions.HeaderText = "Дії";
            colActions.MinimumWidth = 20;
            colActions.Name = "colActions";
            colActions.ReadOnly = true;
            colActions.Width = 150;
            // 
            // StudentsPage
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(dgvStudents);
            Controls.Add(cmbGroupFilter);
            Controls.Add(txtSearch);
            Controls.Add(btnAddStudent);
            Controls.Add(lblTitle);
            MinimumSize = new Size(800, 500);
            Name = "StudentsPage";
            Size = new Size(1000, 600);
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        private void dgvStudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
