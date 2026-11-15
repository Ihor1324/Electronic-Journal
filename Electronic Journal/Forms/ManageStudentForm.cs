using Electronic_Journal.Data;
using Electronic_Journal.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Electronic_Journal.Forms
{
    public partial class ManageStudentForm : Form
    {
        private readonly int _studentId;

        public ManageStudentForm(int studentId)
        {
            InitializeComponent();

            _studentId = studentId;

            LoadGroups();
            LoadStudentData();

            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            btnCreate.Click += btnCreate_Click;
            btnCancel.Click += btnCancel_Click;
            btnDeactivate.Click += btnDeactivate_Click;
        }
        private void LoadGroups()
        {
            cmbGroup.Items.Clear();

            var groups = StudentService.GetAllGroups();

            foreach (string group in groups)
            {
                cmbGroup.Items.Add(group);
            }
        }
        private void LoadStudentData()
        {
            Student? student = StudentService.GetStudentById(_studentId);

            if (student == null)
            {
                MessageBox.Show(
                    "Студента не знайдено.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                Close();
                return;
            }

            txtFirstName.Text = student.FirstName;
            txtLastName.Text = student.LastName;

            cmbGroup.SelectedItem = student.GroupName;

            txtUsername.Text = StudentService.GetStudentUsername(_studentId) ?? "";
        }
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            txtConfirmPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Ви впевнені, що хочете архівувати цього студента? Його обліковий запис буде деактивовано.",
                "Архівування студента",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                StudentService.DeactivateStudent(_studentId);

                MessageBox.Show(
                    "Студента успішно переміщено до архіву.",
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
        private void btnCreate_Click(object sender, EventArgs e)
        {
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // Перевірка обов'язкових полів
            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(username) ||
                cmbGroup.SelectedItem == null)
            {
                MessageBox.Show(
                    "Заповніть усі обов'язкові поля.",
                    "Перевірка даних",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Перевірка нового пароля
            if (!string.IsNullOrEmpty(password))
            {
                if (password.Length < 8)
                {
                    MessageBox.Show("Пароль повинен містити щонайменше 8 символів.");
                    return;
                }

                if (password != confirmPassword)
                {
                    MessageBox.Show("Паролі не збігаються.");
                    return;
                }
            }

            try
            {
                int groupId = StudentService.GetGroupIdByName(
                    cmbGroup.SelectedItem.ToString()!);

                StudentService.UpdateStudent(
                    _studentId,
                    firstName,
                    lastName,
                    groupId,
                    username,
                    string.IsNullOrEmpty(password) ? null : password);

                MessageBox.Show(
                    "Дані студента успішно оновлено.",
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

        private void ManageStudentForm_Load(object sender, EventArgs e)
        {

        }

        private void ManageStudentForm_Load_1(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
