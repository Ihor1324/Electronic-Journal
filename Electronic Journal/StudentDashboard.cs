using Electronic_Journal.Forms.Pages;
using Electronic_Journal.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Electronic_Journal
{
    public partial class StudentDashboard : Form
    {
        private readonly AuthenticatedUser _currentUser;

        public StudentDashboard(AuthenticatedUser user)
        {
            InitializeComponent();

            _currentUser = user;
            btnHome.Click += btnHome_Click;
            btnSchedule.Click += btnSchedule_Click;
            btnGrades.Click += btnGrades_Click;
            btnSettings.Click += btnSettings_Click;

            LoadPage(new StudentHomePage());
        }
        private void btnHome_Click(object sender, EventArgs e)
        {
            LoadPage(new StudentHomePage());
        }
        private void btnSettings_Click(object sender, EventArgs e)
        {
            LoadPage(new StudentsSettingPage(_currentUser));
        }
        private void btnGrades_Click(object sender, EventArgs e)
        {
            LoadPage(new StudentsGradesPage(_currentUser));
        }
        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {
        }
        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {
        }
        private void btnSchedule_Click(object sender, EventArgs e)
        {
            LoadPage(new StudentsSchedulePage(_currentUser));
        }

        private void LoadPage(UserControl page)
        {
            pnlContent.Controls.Clear();

            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
        }
    }
}
