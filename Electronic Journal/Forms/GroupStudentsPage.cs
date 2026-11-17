using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using Electronic_Journal.Data;
using Electronic_Journal.Models;
using System.Windows.Forms;

namespace Electronic_Journal.Forms
{
    public partial class GroupStudentsPage : Form
    {
        private int _groupId;

        public GroupStudentsPage(int groupId)
        {
            InitializeComponent();

            _groupId = groupId;

            LoadStudents();
            UpdateTabAppearance();

            txtSearch.PlaceholderText = "Пошук за ім'ям або прізвищем...";
            txtSearch.TextChanged += txtSearch_TextChanged;

            btnActiveStudents.Click += btnActiveStudents_Click;
            btnArchivedStudents.Click += btnArchivedStudents_Click;
        }
        private bool _showArchived = false;

        private void LoadStudents()
        {
            List<Student> students = GroupService.GetStudentsByGroupId(
                _groupId,
                _showArchived
            );

            dgvStudents.Rows.Clear();

            foreach (Student student in students)
            {
                dgvStudents.Rows.Add(
                    student.StudentId,
                    student.FirstName,
                    student.LastName
                );
            }
        }
        private void btnActiveStudents_Click(object sender, EventArgs e)
        {
            _showArchived = false;

            UpdateTabAppearance();
            LoadStudents();
            txtSearch_TextChanged(null, EventArgs.Empty);
        }

        private void btnArchivedStudents_Click(object sender, EventArgs e)
        {
            _showArchived = true;

            UpdateTabAppearance();
            LoadStudents();
            txtSearch_TextChanged(null, EventArgs.Empty);
        }
        private void UpdateTabAppearance()
        {
            btnActiveStudents.BackColor = _showArchived
                ? Color.LightGray
                : Color.RoyalBlue;

            btnActiveStudents.ForeColor = _showArchived
                ? Color.Black
                : Color.White;

            btnArchivedStudents.BackColor = _showArchived
                ? Color.RoyalBlue
                : Color.LightGray;

            btnArchivedStudents.ForeColor = _showArchived
                ? Color.White
                : Color.Black;
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim().ToLower();

            foreach (DataGridViewRow row in dgvStudents.Rows)
            {
                string firstName = row.Cells["colFirstName"].Value?.ToString().ToLower() ?? "";
                string lastName = row.Cells["colLastName"].Value?.ToString().ToLower() ?? "";

                row.Visible = firstName.Contains(searchText) ||
                              lastName.Contains(searchText);
            }
        }
        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            using (AddStudentForm form = new AddStudentForm(_groupId))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _showArchived = false;

                    UpdateTabAppearance();
                    LoadStudents();
                    txtSearch_TextChanged(null, EventArgs.Empty);
                }
            }
        }
        private void dgvStudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void GroupStudentsPage_Load(object sender, EventArgs e)
        {

        }
    }
}
