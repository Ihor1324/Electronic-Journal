using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Electronic_Journal.Models;
using Electronic_Journal.Data;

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
            LoadLessons();
            LoadStudents();
            LoadGrades();   
            dgvJournal.CellDoubleClick += dgvJournal_CellDoubleClick;
            dgvJournal.CellEndEdit += dgvJournal_CellEndEdit;


        }

        private void btnGrades_Click(object sender, EventArgs e)
        {
            _attendanceMode = false;

            ClearLessonCells();

            dgvJournal.Columns["colTotal"].Visible = true;

            LoadGrades();
        }

        private void btnAttendance_Click(object sender, EventArgs e)
        {
            _attendanceMode = true;

            ClearLessonCells();

            dgvJournal.Columns["colTotal"].Visible = false;

            LoadAttendance();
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
                        if (column.Name.StartsWith("lesson_") &&
                            column.Tag is DateTime lessonDate &&
                            lessonDate.Date == grade.GradeDate.Date)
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

                        int scheduleId = int.Parse(
                            column.Name.Replace("lesson_", "")
                        );

                        if (scheduleId == attendance.ScheduleId)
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

            DateTime lessonDate = column.Tag is DateTime date
                ? date
                : DateTime.MinValue;

            string value = Convert.ToString(
                row.Cells[e.ColumnIndex].Value
            )?.Trim() ?? "";

            // Режим відвідуваності
            if (_attendanceMode)
            {
                int scheduleId = int.Parse(
                    column.Name.Replace("lesson_", "")
                );

                try
                {
                    if (value == "")
                    {
                        JournalService.DeleteAttendance(
                            (int)row.Tag,
                            scheduleId
                        );
                    }
                    else if (value == "+")
                    {
                        JournalService.SaveAttendance(
                            (int)row.Tag,
                            scheduleId,
                            "Присутній"
                        );
                    }
                    else if (value == "=")
                    {
                        JournalService.SaveAttendance(
                            (int)row.Tag,
                            scheduleId,
                            "Присутній"
                        );
                    }
                    else if (value == "-")
                    {
                        JournalService.SaveAttendance(
                            (int)row.Tag,
                            scheduleId,
                            "Відсутній"
                        );
                    }
                    else if (value == "_")
                    {
                        JournalService.SaveAttendance(
                            (int)row.Tag,
                            scheduleId,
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

            if (!_attendanceMode && lessonDate == DateTime.MinValue)
                return;
            // Якщо клітинка порожня — видаляємо оцінку
            if (value == "")
            {
                try
                {
                    JournalService.DeleteGrade(
                        (int)row.Tag,
                        _disciplineId,
                        _currentUser.TeacherId!.Value,
                        lessonDate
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
                    _disciplineId,
                    _currentUser.TeacherId!.Value,
                    grade,
                    lessonDate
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

        private void AddLessonColumn(int scheduleId, DateTime date, string topic, string lessonType)
        {
            var column = new DataGridViewTextBoxColumn
            {
                Name = $"lesson_{scheduleId}",
                HeaderText = $"{date:dd.MM}\n{topic}\n{lessonType}",
                Width = 140,
                ReadOnly = false,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                Tag = date.Date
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
                AddLessonColumn(
                    lesson.ScheduleId,
                    lesson.LessonDate,
                    lesson.LessonTopic,
                    lesson.LessonType
                );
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

        }
    }
}
