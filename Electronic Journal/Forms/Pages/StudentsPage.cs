using Electronic_Journal.Data;
using Electronic_Journal.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Electronic_Journal.Forms;

namespace Electronic_Journal.Forms.Pages
{
    public partial class StudentsPage : UserControl
    {
        public StudentsPage()
        {
            InitializeComponent();
            LoadStudents();
            LoadGroups();
            txtSearch.PlaceholderText = "Пошук за ім'ям або прізвищем...";
            txtSearch.TextChanged += txtSearch_TextChanged;
            cmbGroupFilter.SelectedIndexChanged += (sender, e) => FilterStudents();
            btnAddStudent.Click += btnAddStudent_Click;
            btnActiveStudents.Click += btnActiveStudents_Click;
            btnArchivedStudents.Click += btnArchivedStudents_Click;
            UpdateTabAppearance();
        }
        private bool _showArchived = false;
        private void LoadStudents()
        {
            List<Student> students = _showArchived
                ? StudentService.GetArchivedStudents()
                : StudentService.GetAllStudents();

            dgvStudents.Rows.Clear();

            foreach (Student student in students)
            {
                dgvStudents.Rows.Add(
                    student.StudentId,
                    student.FirstName,
                    student.LastName,
                    student.GroupName,
                    ""
                );
            }
            colActions.Text = _showArchived ? "Відновити" : "Редагувати";
        }
        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            using (AddStudentForm form = new AddStudentForm())
            {
                if (form.ShowDialog(this.FindForm()) == DialogResult.OK)
                {
                    LoadStudents();
                    FilterStudents();
                }
            }
        }
        private void btnActiveStudents_Click(object sender, EventArgs e)
        {
            _showArchived = false;
            LoadStudents();
            FilterStudents();
            UpdateTabAppearance();
        }

        private void btnArchivedStudents_Click(object sender, EventArgs e)
        {
            _showArchived = true;
            LoadStudents();
            FilterStudents();
            UpdateTabAppearance();
        }
        private void UpdateTabAppearance()
        {
            btnActiveStudents.BackColor = _showArchived
                ? Color.FromArgb(220, 226, 235)
                : Color.FromArgb(37, 99, 235);

            btnActiveStudents.ForeColor = _showArchived
                ? Color.FromArgb(30, 41, 59)
                : Color.White;

            btnArchivedStudents.BackColor = _showArchived
                ? Color.FromArgb(37, 99, 235)
                : Color.FromArgb(220, 226, 235);

            btnArchivedStudents.ForeColor = _showArchived
                ? Color.White
                : Color.FromArgb(30, 41, 59);
        }
        private void LoadGroups()
        {
            List<string> groups = StudentService.GetAllGroups();

            cmbGroupFilter.Items.Clear();

            cmbGroupFilter.Items.Add("Усі групи");

            foreach (string group in groups)
            {
                cmbGroupFilter.Items.Add(group);
            }

            cmbGroupFilter.SelectedIndex = 0;
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FilterStudents();
        }
        private void FilterStudents()
        {
            string searchText = txtSearch.Text.Trim();
            string selectedGroup = cmbGroupFilter.SelectedItem?.ToString() ?? "Усі групи";

            foreach (DataGridViewRow row in dgvStudents.Rows)
            {
                string firstName = row.Cells["colFirstName"].Value?.ToString() ?? "";
                string lastName = row.Cells["colLastName"].Value?.ToString() ?? "";
                string groupName = row.Cells["colGroup"].Value?.ToString() ?? "";

                bool matchesSearch =
                    firstName.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    lastName.Contains(searchText, StringComparison.OrdinalIgnoreCase);

                bool matchesGroup =
                    selectedGroup == "Усі групи" || groupName == selectedGroup;

                row.Visible = matchesSearch && matchesGroup;
            }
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
            colActions = new DataGridViewButtonColumn();
            btnActiveStudents = new Button();
            this.btnArchivedStudents = new Button();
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
            btnAddStudent.Location = new Point(720, 32);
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
            txtSearch.Size = new Size(432, 34);
            txtSearch.TabIndex = 2;
            // 
            // cmbGroupFilter
            // 
            cmbGroupFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGroupFilter.Font = new Font("Segoe UI", 10F);
            cmbGroupFilter.FormattingEnabled = true;
            cmbGroupFilter.Location = new Point(469, 83);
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
            dgvStudents.Size = new Size(888, 454);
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
            colFirstName.Width = 200;
            // 
            // colLastName
            // 
            colLastName.FillWeight = 201.661728F;
            colLastName.HeaderText = "Прізвище";
            colLastName.MinimumWidth = 60;
            colLastName.Name = "colLastName";
            colLastName.ReadOnly = true;
            colLastName.Width = 250;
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
            colActions.HeaderText = "Дії";
            colActions.MinimumWidth = 8;
            colActions.Name = "colActions";
            colActions.ReadOnly = true;
            colActions.Text = "Редагувати";
            colActions.UseColumnTextForButtonValue = true;
            colActions.Width = 150;
            // 
            // btnActiveStudents
            // 
            btnActiveStudents.BackColor = Color.FromArgb(37, 99, 235);
            btnActiveStudents.Cursor = Cursors.Hand;
            btnActiveStudents.FlatAppearance.BorderSize = 0;
            btnActiveStudents.FlatStyle = FlatStyle.Flat;
            btnActiveStudents.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnActiveStudents.ForeColor = Color.White;
            btnActiveStudents.Location = new Point(231, 38);
            btnActiveStudents.Name = "btnActiveStudents";
            btnActiveStudents.Size = new Size(110, 36);
            btnActiveStudents.TabIndex = 5;
            btnActiveStudents.Text = "Активні";
            btnActiveStudents.UseVisualStyleBackColor = false;
            // 
            // btnArchivedStudents
            // 
            this.btnArchivedStudents.BackColor = Color.FromArgb(220, 226, 235);
            this.btnArchivedStudents.Cursor = Cursors.Hand;
            this.btnArchivedStudents.FlatAppearance.BorderSize = 0;
            this.btnArchivedStudents.FlatStyle = FlatStyle.Flat;
            this.btnArchivedStudents.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnArchivedStudents.ForeColor = Color.FromArgb(30, 41, 59);
            this.btnArchivedStudents.Location = new Point(347, 38);
            this.btnArchivedStudents.Name = "btnArchivedStudents";
            this.btnArchivedStudents.Size = new Size(110, 36);
            this.btnArchivedStudents.TabIndex = 6;
            this.btnArchivedStudents.Text = "Архів";
            this.btnArchivedStudents.UseVisualStyleBackColor = false;
            // 
            // StudentsPage
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(this.btnArchivedStudents);
            Controls.Add(btnActiveStudents);
            Controls.Add(dgvStudents);
            Controls.Add(cmbGroupFilter);
            Controls.Add(txtSearch);
            Controls.Add(btnAddStudent);
            Controls.Add(lblTitle);
            MinimumSize = new Size(800, 500);
            Name = "StudentsPage";
            Size = new Size(938, 624);
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        private void dgvStudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != dgvStudents.Columns["colActions"].Index)
                return;

            int studentId = Convert.ToInt32(
                dgvStudents.Rows[e.RowIndex].Cells["colStudentId"].Value
            );

            if (_showArchived)
            {
                DialogResult result = MessageBox.Show(
                    "Відновити цього студента та його обліковий запис?",
                    "Відновлення студента",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                try
                {
                    StudentService.RestoreStudent(studentId);

                    MessageBox.Show(
                        "Студента успішно відновлено.",
                        "Успіх",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadStudents();
                    FilterStudents();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.Message,
                        "Помилка відновлення",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }

                return;
            }

            using (ManageStudentForm form = new ManageStudentForm(studentId))
            {
                if (form.ShowDialog(this.FindForm()) == DialogResult.OK)
                {
                    LoadStudents();
                    FilterStudents();
                }
            }
        }

    }
}
