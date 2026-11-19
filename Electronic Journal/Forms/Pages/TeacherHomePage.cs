using Electronic_Journal.Models;
using System;
using System.Windows.Forms;
using Electronic_Journal.Data;
using System.Drawing;

namespace Electronic_Journal.Forms.Pages
{
    public partial class TeacherHomePage : UserControl
    {
        private readonly AuthenticatedUser _currentUser;

        public TeacherHomePage(AuthenticatedUser user)
        {
            InitializeComponent();

            _currentUser = user;

            LoadUpcomingLessons();
        }
        private void LoadUpcomingLessons()
        {
            var lessons = ScheduleService.GetUpcomingLessons(_currentUser.TeacherId!.Value);

            dgvUpcomingLessons.Rows.Clear();

            DateTime? currentDate = null;

            foreach (var lesson in lessons)
            {
                if (currentDate != lesson.LessonDate.Date)
                {
                    currentDate = lesson.LessonDate.Date;

                    int headerIndex = dgvUpcomingLessons.Rows.Add(
                        GetDateHeader(currentDate.Value),
                        "",
                        "",
                        ""
                    );

                    DataGridViewRow headerRow = dgvUpcomingLessons.Rows[headerIndex];

                    headerRow.DefaultCellStyle.BackColor = Color.FromArgb(230, 234, 240);
                    headerRow.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
                    headerRow.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 234, 240);
                    headerRow.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);
                    headerRow.DefaultCellStyle.Font = new Font(
                        dgvUpcomingLessons.Font,
                        FontStyle.Bold
                    );
                }

                dgvUpcomingLessons.Rows.Add(
                    lesson.Time,
                    lesson.DisciplineName,
                    lesson.GroupNumber,
                    lesson.LessonType
                );
            }

            dgvUpcomingLessons.ClearSelection();
            dgvUpcomingLessons.CurrentCell = null;
        }
        private string GetDateHeader(DateTime date)
        {
            string dayName = date.ToString("dddd",
                new System.Globalization.CultureInfo("uk-UA"));

            return $"{char.ToUpper(dayName[0])}{dayName.Substring(1)}, {date:dd.MM.yyyy}";
        }
        private void dgvUpcomingLessons_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}