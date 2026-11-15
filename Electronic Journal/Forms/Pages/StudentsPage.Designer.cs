using System;
using System.Collections.Generic;
using System.Text;

namespace Electronic_Journal.Forms.Pages
{
    partial class StudentsPage
    {
        private Label lblTitle;
        private Button btnAddStudent;
        private TextBox txtSearch;
        private ComboBox cmbGroupFilter;
        private DataGridView dgvStudents;
        private DataGridViewTextBoxColumn colStudentId;
        private DataGridViewTextBoxColumn colFirstName;
        private DataGridViewTextBoxColumn colLastName;
        private DataGridViewTextBoxColumn colGroup;
        private DataGridViewButtonColumn colActions;
        private Button btnActiveStudents;
        private Button btnArchivedStudents;
    }
}
