using Electronic_Journal.Data;
using Electronic_Journal.Forms.Pages;
using Electronic_Journal.Models;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Electronic_Journal
{
    public partial class AdminDashboard : Form
    {
        private Button? activeButton;

        private readonly AuthenticatedUser _currentUser;

        public AdminDashboard(AuthenticatedUser user)
        {
            InitializeComponent();

            _currentUser = user;

            InitializeNavigation();
        }



        // Налаштування навігації
        private void InitializeNavigation()
        {
            Button[] buttons =
            {
                btnHome,
                btnStudents,
                btnTeachers,
                btnGroups,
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

        // Перемикання активного пункту меню
        private void NavigationButton_Click(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                activeButton = button;
                UpdateActiveButton();

                switch (button.Name)
                {
                    case "btnHome":
                        LoadPage(new HomePage());

                        // LoadStatistics();
                        break;

                    case "btnStudents":
                        LoadPage(new StudentsPage());
                        break;

                    case "btnTeachers":
                        LoadPage(new TeachersPage());
                        break;

                    case "btnGroups":
                        LoadPage(new GroupsPage());
                        break;

                    case "btnSubjects":
                        LoadPage(new SubjectsPage());
                        break;

                    case "btnSettings":
                        LoadPage(new Settingpage(_currentUser));
                        break;
                }
            }
        }

        // Оновлення кольорів кнопок
        private void UpdateActiveButton()
        {
            Button[] buttons =
            {
                btnHome,
                btnStudents,
                btnTeachers,
                btnGroups,
                btnSubjects,
                btnSettings
            };

            foreach (Button button in buttons)
            {
                button.BackColor = button == activeButton
                    ? Color.FromArgb(45, 60, 82)
                    : Color.FromArgb(30, 41, 59);
            }
        }
        private void btnAccounts_Click(object sender, EventArgs e)
        {
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void btnSubjects_Click(object sender, EventArgs e)
        {
        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
        }

        private void lblPageTitle_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void lblSubjectsTitle_Click(object sender, EventArgs e)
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
