using Electronic_Journal.Data;
using Electronic_Journal.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Electronic_Journal.Forms
{
    public partial class ManageSubjectsForm : Form
    {
        private readonly int _disciplineId;

        public ManageSubjectsForm(int disciplineId)
        {
            InitializeComponent();

            _disciplineId = disciplineId;

            LoadTeachers();
            LoadGroups();
            LoadDisciplineData();

            btnCreate.Click += btnCreate_Click;
            btnCancel.Click += btnCancel_Click;
            btnDeactivate.Click += btnDeactivate_Click;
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

        private void LoadDisciplineData()
        {
            Discipline? discipline =
                DisciplineService.GetDisciplineById(_disciplineId);

            if (discipline == null)
            {
                MessageBox.Show(
                    "Предмет не знайдено.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                Close();
                return;
            }

            txtName.Text = discipline.DisciplineName;
            comboBox1.SelectedValue = discipline.TeacherId;
            cmbGroup.SelectedValue = discipline.GroupId;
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

            if (comboBox1.SelectedValue == null || cmbGroup.SelectedValue == null)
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
                DisciplineService.UpdateDiscipline(
                    _disciplineId,
                    disciplineName,
                    teacherId,
                    groupId);

                MessageBox.Show(
                    "Дані предмета успішно оновлено.",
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
                    "Помилка збереження",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Ви впевнені, що хочете перемістити цей предмет до архіву?",
                "Архівування предмета",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                DisciplineService.DeactivateDiscipline(_disciplineId);

                MessageBox.Show(
                    "Предмет успішно переміщено до архіву.",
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
                    "Помилка архівування",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ManageSubjectsForm_Load(object sender, EventArgs e)
        {
        }
    }
}
