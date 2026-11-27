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
    public partial class TeacherJournalPage : UserControl
    {
        public TeacherJournalPage(
        AuthenticatedUser user,
        int disciplineId,
        int groupId,
        Action<UserControl> loadPage)
        {
            InitializeComponent();

            _currentUser = user;
            _disciplineId = disciplineId;
            _groupId = groupId;
            _loadPage = loadPage;

            btnBack.Click += btnBack_Click;

            btnGrades.Click += btnGrades_Click;
            btnAttendance.Click += btnAttendance_Click;

            dgvJournal.BackgroundColor = Color.White;
            dgvJournal.BorderStyle = BorderStyle.None;
            dgvJournal.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvJournal.GridColor = Color.FromArgb(220, 225, 232);

            dgvJournal.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(230, 235, 243);

            dgvJournal.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(30, 41, 59);

            dgvJournal.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgvJournal.EnableHeadersVisualStyles = false;
            dgvJournal.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            dgvJournal.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            dgvJournal.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(30, 41, 59);

            dgvJournal.RowTemplate.Height = 35;
            dgvJournal.ColumnHeadersHeight = 45;
            dgvJournal.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            ConfigureJournalColumns();
            UpdateTabStyles();
            LoadLessons();
            LoadStudents();
            LoadGrades();   
            dgvJournal.CellDoubleClick += dgvJournal_CellDoubleClick;
            dgvJournal.CellEndEdit += dgvJournal_CellEndEdit;


        }

        private void btnGrades_Click(object sender, EventArgs e)
        {
            _attendanceMode = false;

            UpdateTabStyles();

            ClearLessonCells();

            dgvJournal.Columns["colTotal"].Visible = true;

            LoadGrades();
        }

        private void btnAttendance_Click(object sender, EventArgs e)
        {
            _attendanceMode = true;

            UpdateTabStyles();

            ClearLessonCells();

            dgvJournal.Columns["colTotal"].Visible = false;

            LoadAttendance();
        }

        private void UpdateTabStyles()
        {
            btnGrades.BackColor = !_attendanceMode
                ? Color.FromArgb(37, 99, 235)
                : Color.FromArgb(226, 232, 240);

            btnGrades.ForeColor = !_attendanceMode
                ? Color.White
                : Color.FromArgb(30, 41, 59);

            btnAttendance.BackColor = _attendanceMode
                ? Color.FromArgb(37, 99, 235)
                : Color.FromArgb(226, 232, 240);

            btnAttendance.ForeColor = _attendanceMode
                ? Color.White
                : Color.FromArgb(30, 41, 59);
        }


        private void ClearLessonCells()
        {
            foreach (DataGridViewRow row in dgvJournal.Rows)
            {
                foreach (DataGridViewColumn column in dgvJournal.Columns)
                {
                    if (column.Name.StartsWith("lesson_"))
                    {
                        row.Cells[column.Index].Value = null;
                    }
                }
            }
        }
        private void LoadStudents()
        {
            var students = GroupService.GetStudentsByGroupId(_groupId);

            dgvJournal.Rows.Clear();

            foreach (var student in students)
            {
                int rowIndex = dgvJournal.Rows.Add();

                DataGridViewRow row = dgvJournal.Rows[rowIndex];

                row.Cells["colStudent"].Value =
                    $"{student.LastName} {student.FirstName}";

                row.Cells["colTotal"].Value = 0;

                row.Tag = student.StudentId;
            }

            dgvJournal.ClearSelection();
        }

        private void LoadGrades()
        {
            var grades = JournalService.GetGrades(
                _disciplineId,
                _groupId,
                _currentUser.TeacherId!.Value
            );

            foreach (var grade in grades)
            {
                foreach (DataGridViewRow row in dgvJournal.Rows)
                {
                    if ((int)row.Tag != grade.StudentId)
                        continue;

                    foreach (DataGridViewColumn column in dgvJournal.Columns)
                    {
                        if (column.Tag is JournalLesson lesson &&
                            lesson.LessonId == grade.LessonId)
                        {
                            row.Cells[column.Index].Value = grade.GradeValue;
                            break;
                        }
                    }

                    break;
                }
            }

            UpdateTotalScores();
        }


        private void LoadAttendance()
        {
            var attendanceList = JournalService.GetAttendance(
                _disciplineId,
                _groupId
            );

            foreach (var attendance in attendanceList)
            {
                foreach (DataGridViewRow row in dgvJournal.Rows)
                {
                    if ((int)row.Tag != attendance.StudentId)
                        continue;

                    foreach (DataGridViewColumn column in dgvJournal.Columns)
                    {
                        if (!column.Name.StartsWith("lesson_"))
                            continue;

                        if (column.Tag is JournalLesson lesson &&
                            lesson.LessonId == attendance.LessonId)
                        {
                            row.Cells[column.Index].Value =
                                attendance.AttendanceStatus == "Присутній" ? "+" : "-";

                            break;
                        }
                    }

                    break;
                }
            }
        }
        private void UpdateTotalScores()
        {
            foreach (DataGridViewRow row in dgvJournal.Rows)
            {
                decimal total = 0;

                foreach (DataGridViewColumn column in dgvJournal.Columns)
                {
                    if (!column.Name.StartsWith("lesson_"))
                        continue;

                    if (decimal.TryParse(
                        Convert.ToString(row.Cells[column.Index].Value),
                        out decimal grade))
                    {
                        total += grade;
                    }
                }

                row.Cells["colTotal"].Value = total;
            }
        }

        private void dgvJournal_CellDoubleClick(
        object sender,
        DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            var column = dgvJournal.Columns[e.ColumnIndex];

            if (!column.Name.StartsWith("lesson_"))
                return;

            dgvJournal.BeginEdit(true);
        }

        private void dgvJournal_CellEndEdit(
    object sender,
    DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            var column = dgvJournal.Columns[e.ColumnIndex];

            if (!column.Name.StartsWith("lesson_"))
                return;

            var row = dgvJournal.Rows[e.RowIndex];

            if (row.Tag == null)
                return;

            string value = Convert.ToString(
                row.Cells[e.ColumnIndex].Value
            )?.Trim() ?? "";

            // Режим відвідуваності
            if (_attendanceMode)
            {
                int lessonId = int.Parse(
                    column.Name.Replace("lesson_", "")
                );

                try
                {
                    if (value == "")
                    {
                        JournalService.DeleteAttendance(
                            (int)row.Tag,
                            lessonId    
                        );
                    }
                    else if (value == "+")
                    {
                        JournalService.SaveAttendance(
                            (int)row.Tag,
                            lessonId,
                            "Присутній"
                        );
                    }
                    else if (value == "=")
                    {
                        JournalService.SaveAttendance(
                            (int)row.Tag,
                            lessonId,
                            "Присутній"
                        );
                    }
                    else if (value == "-")
                    {
                        JournalService.SaveAttendance(
                            (int)row.Tag,
                            lessonId,
                            "Відсутній"
                        );
                    }
                    else if (value == "_")
                    {
                        JournalService.SaveAttendance(
                            (int)row.Tag,
                            lessonId,
                            "Відсутній"
                        );
                    }
                    else
                    {
                        MessageBox.Show("Введіть тільки + або -.");
                        LoadAttendance();
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Не вдалося зберегти відвідуваність:\n{ex.Message}",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    LoadAttendance();
                }

                return;
            }

            // Якщо клітинка порожня — видаляємо оцінку
            if (value == "")
            {
                try
                {
                    JournalService.DeleteGrade(
                        (int)row.Tag,
                        ((JournalLesson)column.Tag).LessonId
                    );

                    UpdateTotalScores();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Не вдалося видалити оцінку:\n{ex.Message}",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    LoadGrades();
                }

                return;
            }

            if (!decimal.TryParse(value, out decimal grade))
            {
                MessageBox.Show("Введіть числову оцінку.");
                return;
            }

            if (grade < 0)
            {
                MessageBox.Show("Оцінка не може бути від'ємною.");

                LoadGrades();
                return;
            }

            try
            {
                JournalService.SaveGrade(
                    (int)row.Tag,
                    ((JournalLesson)column.Tag).LessonId,
                    grade
                );

                UpdateTotalScores();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не вдалося зберегти оцінку:\n{ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void AddLessonColumn(JournalLesson lesson)
        {
            var column = new DataGridViewTextBoxColumn
            {
                Name = $"lesson_{lesson.LessonId}",
                HeaderText = $"{lesson.LessonType} №{lesson.LessonNumber}",
                Width = 140,
                ReadOnly = false,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                Tag = lesson
            };

            dgvJournal.Columns.Insert(
                dgvJournal.Columns.Count - 1,
                column
            );
        }



        private void LoadLessons()
        {
            var lessons = JournalService.GetLessons(
                _disciplineId,
                _groupId
            );

            foreach (var lesson in lessons)
            {
                AddLessonColumn(lesson);
            }
        }



        private void btnBack_Click(object sender, EventArgs e)
        {
            _loadPage(new TeacherSubjectPage(_currentUser, _loadPage));
        }
        private void ConfigureJournalColumns()
        {
            dgvJournal.Columns.Clear();

            // ПІБ студента
            var studentColumn = new DataGridViewTextBoxColumn
            {
                Name = "colStudent",
                HeaderText = "Студент",
                Width = 220,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };

            dgvJournal.Columns.Add(studentColumn);

            // Сума балів
            var totalColumn = new DataGridViewTextBoxColumn
            {
                Name = "colTotal",
                HeaderText = "Сума",
                Width = 90,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };

            dgvJournal.Columns.Add(totalColumn);


        }
        private readonly AuthenticatedUser _currentUser;
        private void TeacherJournalPage_Load(object sender, EventArgs e)
        {

        }
        private readonly Action<UserControl> _loadPage;

        private readonly int _disciplineId;
        private readonly int _groupId;

        private bool _attendanceMode = false;

        private void button1_Click(object sender, EventArgs e)
        {
            using (EditLessonForm form = new EditLessonForm(
                _disciplineId,
                _groupId))
            {
                form.ShowDialog();
            }
        }
    }
}
