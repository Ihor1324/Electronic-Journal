
using Electronic_Journal.Data;
using Electronic_Journal.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Electronic_Journal.Forms
{
    public partial class AddSubjectsForm : Form
    {
        public AddSubjectsForm()
        {
            InitializeComponent();

            LoadTeachers();
            LoadGroups();

            btnCreate.Click += btnCreate_Click;
            btnCancel.Click += btnCancel_Click;
        }

        private void LoadTeachers()
        {
            List<Teacher> teachers = TeacherService.GetAllTeachers();

            comboBox1.DataSource = teachers;
            comboBox1.DisplayMember = "LastName";
            comboBox1.ValueMember = "TeacherId";

            comboBox1.Format += (sender, e) =>
            {
                if (e.ListItem is Teacher teacher)
                {
                    e.Value = $"{teacher.FirstName} {teacher.LastName}";
                }
            };
        }

        private void LoadGroups()
        {
            List<Group> groups = GroupService.GetAllGroups();

            cmbGroup.DataSource = groups;
            cmbGroup.DisplayMember = "GroupNumber";
            cmbGroup.ValueMember = "GroupId";
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string disciplineName = txtName.Text.Trim();

            if (string.IsNullOrWhiteSpace(disciplineName))
            {
                MessageBox.Show(
                    "Введіть назву предмета.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (comboBox1.SelectedValue == null ||
                cmbGroup.SelectedValue == null)
            {
                MessageBox.Show(
                    "Оберіть викладача та навчальну групу.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int teacherId = Convert.ToInt32(comboBox1.SelectedValue);
            int groupId = Convert.ToInt32(cmbGroup.SelectedValue);

            try
            {
                DisciplineService.CreateDiscipline(
                    disciplineName,
                    teacherId,
                    groupId);

                MessageBox.Show(
                    "Предмет успішно додано!",
                    "Успіх",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Помилка створення предмета",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void AddSubjectsForm_Load(object sender, EventArgs e)
        {
        }
    }
}
