using System.Drawing;
using Electronic_Journal.Data;
using Electronic_Journal.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Electronic_Journal.Forms.Pages
{
    public partial class SubjectsPage : UserControl
    {
        private bool _showArchived = false;
        public SubjectsPage()
        {
            InitializeComponent();

            LoadSubjects();

            txtSearch.PlaceholderText = "Пошук за назвою предмета...";
            txtSearch.TextChanged += txtSearch_TextChanged;

            btnActiveSubject.Click += btnActiveSubject_Click;
            btnArchivedSubject.Click += btnArchivedSubject_Click;
            btnAddSubject.Click += btnAddSubject_Click;

            dgvSubjects.CellContentClick += dgvSubjects_CellContentClick;

            UpdateTabAppearance();
        }
        private void LoadSubjects()
        {
            List<Discipline> disciplines = _showArchived
                ? DisciplineService.GetArchivedDisciplines()
                : DisciplineService.GetActiveDisciplines();

            dgvSubjects.Rows.Clear();

            foreach (Discipline discipline in disciplines)
            {
                dgvSubjects.Rows.Add(
                    discipline.DisciplineId,
                    discipline.DisciplineName,
                    discipline.TeacherName,
                    discipline.GroupNumber,
                    ""
                );
            }
            FilterSubjects();

            colActions.Text = _showArchived ? "Відновити" : "Редагувувати";
        }
        private void FilterSubjects()
        {
            string searchText = txtSearch.Text.Trim().ToLower();

            foreach (DataGridViewRow row in dgvSubjects.Rows)
            {
                string subjectName = row.Cells["colName"].Value?.ToString().ToLower() ?? "";

                row.Visible = subjectName.Contains(searchText);
            }
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FilterSubjects();
        }
        private void btnActiveSubject_Click(object sender, EventArgs e)
        {
            _showArchived = false;

            UpdateTabAppearance();
            LoadSubjects();
        }
        private void btnArchivedSubject_Click(object sender, EventArgs e)
        {
            _showArchived = true;

            UpdateTabAppearance();
            LoadSubjects();
        }
        private void UpdateTabAppearance()
        {
            btnActiveSubject.BackColor = _showArchived
                ? Color.Gainsboro
                : Color.RoyalBlue;

            btnActiveSubject.ForeColor = _showArchived
                ? Color.Black
                : Color.White;

            btnArchivedSubject.BackColor = _showArchived
                ? Color.RoyalBlue
                : Color.Gainsboro;

            btnArchivedSubject.ForeColor = _showArchived
                ? Color.White
                : Color.Black;
        }
        private void btnAddSubject_Click(object sender, EventArgs e)
        {
            using (AddSubjectsForm form = new AddSubjectsForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _showArchived = false;

                    UpdateTabAppearance();
                    LoadSubjects();
                }
            }
        }
        private void dgvSubjects_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvSubjects.Columns[e.ColumnIndex].Name != "colActions")
                return;

            int disciplineId = Convert.ToInt32(
                dgvSubjects.Rows[e.RowIndex].Cells["colDisciplineId"].Value
            );

            if (_showArchived)
            {
                DialogResult result = MessageBox.Show(
                    "Відновити цей предмет?",
                    "Підтвердження",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    DisciplineService.RestoreDiscipline(disciplineId);
                    LoadSubjects();
                }

                return;
            }

            using (ManageSubjectsForm form = new ManageSubjectsForm(disciplineId))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadSubjects();
                }
            }
        }
        private void SubjectsPage_Load(object sender, EventArgs e)
        {
        }
    }
}
