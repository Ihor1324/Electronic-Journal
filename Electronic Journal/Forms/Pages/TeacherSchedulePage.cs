using Electronic_Journal.Models;
using System;
using System.Windows.Forms;
using Electronic_Journal.Data;
using System.Drawing;

namespace Electronic_Journal.Forms.Pages
{
    public partial class TeacherSchedulePage : UserControl
    {
        private readonly AuthenticatedUser _currentUser;

        public TeacherSchedulePage(AuthenticatedUser user)
        {
            InitializeComponent();

            _currentUser = user;
            _currentWeekStart = DateTime.Today.AddDays( - (((int)DateTime.Today.DayOfWeek + 6) % 7));
            UpdateWeekLabel();

            LoadSchedule();

            btnPreviousWeek.Click += btnPreviousWeek_Click;
            btnNextWeek.Click += btnNextWeek_Click;
        }
        private DateTime _currentWeekStart;

        private void UpdateWeekLabel()
        {
            DateTime weekEnd = _currentWeekStart.AddDays(4);

            lblWeekRange.Text =
                $"{_currentWeekStart:dd}–{weekEnd:dd} " +
                $"{_currentWeekStart.ToString("MMMM", new System.Globalization.CultureInfo("uk-UA"))} " +
                $"{_currentWeekStart:yyyy}";
        }

        private void btnPreviousWeek_Click(object sender, EventArgs e)
        {
            _currentWeekStart = _currentWeekStart.AddDays(-7);
            UpdateWeekLabel();
            LoadSchedule();
        }

        private void btnNextWeek_Click(object sender, EventArgs e)
        {
            _currentWeekStart = _currentWeekStart.AddDays(7);
            UpdateWeekLabel();
            LoadSchedule();
        }

        private void LoadSchedule()
        {
            var lessons = ScheduleService.GetLessonsForWeek(
                _currentUser.TeacherId!.Value,
                _currentWeekStart
            );

            // Видаляємо попередні картки занять
            for (int i = tlpSchedule.Controls.Count - 1; i >= 0; i--)
            {
                Control control = tlpSchedule.Controls[i];

                if (tlpSchedule.GetColumn(control) > 0 &&
                    tlpSchedule.GetRow(control) > 0)
                {
                    tlpSchedule.Controls.Remove(control);
                    control.Dispose();
                }
            }

            foreach (var lesson in lessons)
            {
                int dayIndex = (lesson.LessonDate.Date - _currentWeekStart.Date).Days;

                int column = dayIndex + 1;
                int row = lesson.LessonNumber;

                if (column < 1 || column > 5 || row < 1 || row > 6)
                    continue;

                Panel card = new Panel
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(4),
                    BackColor = Color.FromArgb(219, 234, 254),
                    Padding = new Padding(7)
                };

                Label lblDiscipline = new Label
                {
                    Text = lesson.DisciplineName,
                    Dock = DockStyle.Top,
                    Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(30, 41, 59),
                    AutoSize = false,
                    Height = 38
                };

                Label lblGroup = new Label
                {
                    Text = $"Група {lesson.GroupNumber}",
                    Dock = DockStyle.Top,
                    Font = new Font("Segoe UI", 7F),
                    ForeColor = Color.FromArgb(71, 85, 105),
                    AutoSize = false,
                    Height = 23
                };

                Label lblType = new Label
                {
                    Text = lesson.LessonType,
                    Dock = DockStyle.Bottom,
                    Font = new Font("Segoe UI", 7F, FontStyle.Italic),
                    ForeColor = Color.FromArgb(71, 85, 105),
                    AutoSize = false,
                    Height = 22
                };

                card.Controls.Add(lblDiscipline);
                card.Controls.Add(lblGroup);
                card.Controls.Add(lblType);

                // Додаємо картку у відповідну клітинку розкладу
                tlpSchedule.Controls.Add(card, column, row);
            }
        }
    }
}