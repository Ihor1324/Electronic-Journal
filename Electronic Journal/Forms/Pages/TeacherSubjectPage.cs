using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Electronic_Journal.Models;
using Electronic_Journal.Data;
using Electronic_Journal.Forms;

namespace Electronic_Journal.Forms.Pages
{
    public partial class TeacherSubjectPage : UserControl
    {
        public TeacherSubjectPage(AuthenticatedUser user, Action<UserControl> loadPage)
        {
            InitializeComponent();

            _currentUser = user;
            _loadPage = loadPage;

            btnActiveSubject.Click += btnActiveSubject_Click;
            btnArchivedSubject.Click += btnArchivedSubject_Click;

            UpdateTabStyles();
            LoadSubjects();

            dgvSubjects.CellContentClick += dgvSubjects_CellContentClick;
        }
        private void dgvSubjects_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            int disciplineId = (int)dgvSubjects.Rows[e.RowIndex].Tag;

            var subject = DisciplineService.GetDisciplineById(disciplineId);

            if (subject == null)
                return;

            string columnName = dgvSubjects.Columns[e.ColumnIndex].Name;

            // Відкриття журналу
            if (columnName == "colJournal")
            {
                var journalPage = new TeacherJournalPage(
                    _currentUser,
                    subject.DisciplineId,
                    subject.GroupId,
                    _loadPage
                );

                _loadPage(journalPage);
            }

            // Керування заняттями
            else if (columnName == "colActions")
            {
                using (EditLessonForm form = new EditLessonForm(
                    subject.DisciplineId,
                    subject.GroupId))
                {
                    form.ShowDialog();
                }
            }
        }

        private void btnActiveSubject_Click(object sender, EventArgs e)
        {
            _showArchived = false;
            UpdateTabStyles();
            LoadSubjects();
        }

        private void btnArchivedSubject_Click(object sender, EventArgs e)
        {
            _showArchived = true;
            UpdateTabStyles();
            LoadSubjects();
        }

        private bool _showArchived = false;

        private void LoadSubjects()
        {
            var subjects = _showArchived
                ? DisciplineService.GetArchivedDisciplinesByTeacher(
                    _currentUser.TeacherId!.Value)
                : DisciplineService.GetDisciplinesByTeacher(
                    _currentUser.TeacherId!.Value);

            dgvSubjects.Rows.Clear();

            foreach (var subject in subjects)
            {
                int rowIndex = dgvSubjects.Rows.Add(
                    subject.DisciplineName,
                    subject.GroupNumber,
                    "Відкрити",
                    "Дії"
                );

                dgvSubjects.Rows[rowIndex].Tag = subject.DisciplineId;
            }

            dgvSubjects.ClearSelection();
        }
        private void UpdateTabStyles()
        {
            btnActiveSubject.BackColor = _showArchived
                ? Color.FromArgb(220, 227, 237)
                : Color.FromArgb(45, 101, 245);

            btnActiveSubject.ForeColor = _showArchived
                ? Color.FromArgb(30, 41, 59)
                : Color.White;

            btnArchivedSubject.BackColor = _showArchived
                ? Color.FromArgb(45, 101, 245)
                : Color.FromArgb(220, 227, 237);

            btnArchivedSubject.ForeColor = _showArchived
                ? Color.White
                : Color.FromArgb(30, 41, 59);
        }
        private readonly AuthenticatedUser _currentUser;

        private readonly Action<UserControl> _loadPage;
    }
}
