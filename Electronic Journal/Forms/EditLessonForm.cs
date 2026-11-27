using Electronic_Journal.Data;
using Electronic_Journal.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Electronic_Journal.Forms
{
    public partial class EditLessonForm : Form
    {
        private readonly int _disciplineId;
        private readonly int _groupId;

        public EditLessonForm(int disciplineId, int groupId)
        {
            InitializeComponent();
            btnAddLesson.Click += btnAddLesson_Click;
            _disciplineId = disciplineId;
            _groupId = groupId;
            LoadLessons();
            dgvLesson.CellContentClick += dgvLesson_CellContentClick;
        }
        private void btnAddLesson_Click(object sender, EventArgs e)
        {
            using (AddLessonForm form = new AddLessonForm(
                _disciplineId,
                _groupId))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadLessons();
                }
            }
        }
        private void LoadLessons()
        {
            var lessons = JournalService.GetLessons(
                _disciplineId,
                _groupId
            );

            dgvLesson.Rows.Clear();

            foreach (var lesson in lessons)
            {
                int rowIndex = dgvLesson.Rows.Add(
                    $"{lesson.LessonType} №{lesson.LessonNumber}",
                    lesson.LessonTopic,
                    "Редагувати"
                );

                dgvLesson.Rows[rowIndex].Tag = lesson;
            }
        }
        private void dgvLesson_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvLesson.Columns[e.ColumnIndex].Name == "colActions")
            {
                JournalLesson lesson =
                    (JournalLesson)dgvLesson.Rows[e.RowIndex].Tag;

                using (ManageLessonForm form = new ManageLessonForm(lesson))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadLessons();
                    }
                }
            }
        }

        private void EditLessonForm_Load(object sender, EventArgs e)
        {

        }
    }
}
