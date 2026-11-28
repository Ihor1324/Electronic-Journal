using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Electronic_Journal.Data;
using Electronic_Journal.Models;

namespace Electronic_Journal.Forms.Pages
{
    public partial class StudentsGradesPage : UserControl
    {
        private readonly AuthenticatedUser _currentUser;

        public StudentsGradesPage(AuthenticatedUser user)
        {
            InitializeComponent();

            _currentUser = user;

            LoadGrades();
        }

        private void LoadGrades()
        {
            var grades = JournalService.GetStudentGradeTotals(
                _currentUser.StudentId!.Value
            );

            dgvTeachers.Rows.Clear();

            foreach (DataRow grade in grades.Rows)
            {
                dgvTeachers.Rows.Add(
                    grade["Subject"],
                    grade["Total"]
                );
            }

            dgvTeachers.ClearSelection();
        }
    }
}
