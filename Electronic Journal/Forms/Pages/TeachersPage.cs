using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Electronic_Journal.Data;
using Electronic_Journal.Models;
using Electronic_Journal.Forms;

namespace Electronic_Journal.Forms.Pages
{
    public partial class TeachersPage : UserControl
    {
        private bool _showArchived = false;
        public TeachersPage()
        {
            InitializeComponent();
            LoadTeachers();
            btnActiveTeachers.Click += btnActiveTeachers_Click;
            btnArchivedTeachers.Click += btnArchivedTeachers_Click;

            UpdateTabAppearance();

            txtSearch.PlaceholderText = "Пошук за ім'ям або прізвищем...";
            txtSearch.TextChanged += txtSearch_TextChanged;
            btnAddTeacher.Click += btnAddTeacher_Click;
        }
        private void btnAddTeacher_Click(object sender, EventArgs e)
        {
            using (AddTeacherForm form = new AddTeacherForm())
            {
                if (form.ShowDialog(this.FindForm()) == DialogResult.OK)
                {
                    _showArchived = false;

                    UpdateTabAppearance();
                    LoadTeachers();
                    FilterTeachers();
                }
            }
        }
        private void btnActiveTeachers_Click(object sender, EventArgs e)
        {
            _showArchived = false;

            UpdateTabAppearance();
            LoadTeachers();
            FilterTeachers();
        }

        private void btnArchivedTeachers_Click(object sender, EventArgs e)
        {
            _showArchived = true;

            UpdateTabAppearance();
            LoadTeachers();
            FilterTeachers();
        }
        private void UpdateTabAppearance()
        {
            btnActiveTeachers.BackColor = _showArchived
                ? Color.FromArgb(220, 226, 235)
                : Color.FromArgb(37, 99, 235);

            btnActiveTeachers.ForeColor = _showArchived
                ? Color.FromArgb(30, 41, 59)
                : Color.White;

            btnArchivedTeachers.BackColor = _showArchived
                ? Color.FromArgb(37, 99, 235)
                : Color.FromArgb(220, 226, 235);

            btnArchivedTeachers.ForeColor = _showArchived
                ? Color.White
                : Color.FromArgb(30, 41, 59);
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FilterTeachers();
        }

        private void FilterTeachers()
        {
            string searchText = txtSearch.Text.Trim().ToLower();

            foreach (DataGridViewRow row in dgvTeachers.Rows)
            {
                string firstName = row.Cells["colFirstName"].Value?.ToString()?.ToLower() ?? "";
                string lastName = row.Cells["colLastName"].Value?.ToString()?.ToLower() ?? "";

                bool matchesSearch =
                    firstName.Contains(searchText) ||
                    lastName.Contains(searchText);

                row.Visible = matchesSearch;
            }
        }
        private void LoadTeachers()
        {
            List<Teacher> teachers = _showArchived
                ? TeacherService.GetArchivedTeachers()
                : TeacherService.GetAllTeachers();

            dgvTeachers.Rows.Clear();

            foreach (Teacher teacher in teachers)
            {
                dgvTeachers.Rows.Add(
                    teacher.TeacherId,
                    teacher.FirstName,
                    teacher.LastName,
                    ""
                );
            }

            colActions.Text = _showArchived ? "Відновити" : "Редагувати";
        }


        private void dgvTeachers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 ||
                e.ColumnIndex != dgvTeachers.Columns["colActions"].Index)
                return;

            int teacherId = Convert.ToInt32(
                dgvTeachers.Rows[e.RowIndex].Cells["colTeacherId"].Value
            );

            if (_showArchived)
            {
                DialogResult result = MessageBox.Show(
                    "Відновити цього викладача та його обліковий запис?",
                    "Відновлення викладача",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                try
                {
                    TeacherService.RestoreTeacher(teacherId);

                    MessageBox.Show(
                        "Викладача успішно відновлено.",
                        "Успіх",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadTeachers();
                    FilterTeachers();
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

            using (ManageTeacherForm form = new ManageTeacherForm(teacherId))
            {
                if (form.ShowDialog(this.FindForm()) == DialogResult.OK)
                {
                    LoadTeachers();
                    FilterTeachers();
                }
            }
        }

        private void TeachersPage_Load(object sender, EventArgs e)
        {

        }
    }
}
