
using Electronic_Journal.Forms.Pages;
using Electronic_Journal.Models;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Electronic_Journal
{
    public partial class TeacherDashboard : Form
    {
        private Button? activeButton;
        private readonly AuthenticatedUser _currentUser;

        public TeacherDashboard(AuthenticatedUser user)
        {
            InitializeComponent();

            _currentUser = user;

            InitializeNavigation();
            LoadPage(new TeacherHomePage(_currentUser));
        }

        // Налаштування навігації
        private void InitializeNavigation()
        {
            Button[] buttons =
            {
                btnHome,
                btnSchedule,
                btnSubjects,
                btnSettings
            };

            foreach (Button button in buttons)
            {
                StyleNavigationButton(button);
                button.Click += NavigationButton_Click;
            }

            activeButton = btnHome;
            UpdateActiveButton();
        }

        // Завантаження сторінки
        private void LoadPage(UserControl page)
        {
            pnlContent.Controls.Clear();

            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
        }

        // Стилізація кнопок
        private void StyleNavigationButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.UseVisualStyleBackColor = false;

            button.BackColor = Color.FromArgb(30, 41, 59);
            button.ForeColor = Color.White;

            button.Cursor = Cursors.Hand;
            button.TabStop = false;

            button.MouseEnter += (sender, e) =>
            {
                if (button != activeButton)
                    button.BackColor = Color.FromArgb(45, 60, 82);
            };

            button.MouseLeave += (sender, e) =>
            {
                if (button != activeButton)
                    button.BackColor = Color.FromArgb(30, 41, 59);
            };

            button.Resize += (sender, e) =>
            {
                ApplyRoundedCorners(button);
            };

            ApplyRoundedCorners(button);
        }

        // Заокруглення кутів
        private void ApplyRoundedCorners(Button button)
        {
            int radius = 10;

            if (button.Width <= radius || button.Height <= radius)
                return;

            using (GraphicsPath path = new GraphicsPath())
            {
                path.StartFigure();

                path.AddArc(0, 0, radius, radius, 180, 90);
                path.AddArc(
                    button.Width - radius, 0,
                    radius, radius, 270, 90);

                path.AddArc(
                    button.Width - radius,
                    button.Height - radius,
                    radius, radius, 0, 90);

                path.AddArc(
                    0, button.Height - radius,
                    radius, radius, 90, 90);

                path.CloseFigure();

                button.Region?.Dispose();
                button.Region = new Region(path);
            }
        }

        // Перемикання сторінок
        private void NavigationButton_Click(object sender, EventArgs e)
        {
            if (sender is not Button button)
                return;

            activeButton = button;
            UpdateActiveButton();

            switch (button.Name)
            {
                case "btnHome":
                    LoadPage(new TeacherHomePage(_currentUser));
                    break;

                case "btnSchedule":
                    LoadPage(new TeacherSchedulePage(_currentUser));
                    break;

                case "btnSubjects":
                    LoadPage(new TeacherSubjectPage(_currentUser, LoadPage));
                    break;

                case "btnSettings":
                    LoadPage(new TeacherSettingPage(_currentUser));
                    break;
            }
        }

        // Оновлення активної кнопки
        private void UpdateActiveButton()
        {
            Button[] buttons =
            {
                btnHome,
                btnSchedule,
                btnSubjects
            };

            foreach (Button button in buttons)
            {
                button.BackColor = button == activeButton
                    ? Color.FromArgb(45, 60, 82)
                    : Color.FromArgb(30, 41, 59);
            }
        }
        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {
        }

        private void pnlTopBar_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
