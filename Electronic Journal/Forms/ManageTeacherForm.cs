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
    public partial class ManageTeacherForm : Form
    {
        private int _teacherId;
        public ManageTeacherForm(int teacherId)
        {
            InitializeComponent();

            _teacherId = teacherId;

            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            btnCreate.Click += btnCreate_Click;
            btnCancel.Click += btnCancel_Click;
            btnDeactivate.Click += btnDeactivate_Click;

            LoadTeacherData();
        }
        private void LoadTeacherData()
        {
            try
            {
                Teacher teacher = TeacherService.GetTeacherById(_teacherId);

                txtFirstName.Text = teacher.FirstName;
                txtLastName.Text = teacher.LastName;

                txtUsername.Text = TeacherService.GetTeacherUsername(_teacherId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Помилка завантаження даних",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                Close();
            }
        }
        private void btnCreate_Click(object sender, EventArgs e)
        {
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string newPassword = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // Перевірка обов'язкових полів
            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show(
                    "Заповніть усі обов'язкові поля.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Перевірка нового пароля
            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                if (newPassword.Length < 8)
                {
                    MessageBox.Show(
                        "Новий пароль повинен містити щонайменше 8 символів.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (newPassword != confirmPassword)
                {
                    MessageBox.Show(
                        "Паролі не збігаються.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }
            }
            else if (!string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show(
                    "Введіть новий пароль або очистіть поле підтвердження.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                TeacherService.UpdateTeacher(
                    _teacherId,
                    firstName,
                    lastName,
                    username,
                    newPassword);

                MessageBox.Show(
                    "Дані викладача успішно оновлено!",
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
        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Ви дійсно хочете архівувати цього викладача?",
                "Архівування викладача",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                TeacherService.DeactivateTeacher(_teacherId);

                MessageBox.Show(
                    "Викладача успішно переміщено до архіву.",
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

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
