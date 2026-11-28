using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Electronic_Journal.Models;
using Electronic_Journal.Data;

namespace Electronic_Journal.Forms.Pages
{
    public partial class StudentsSettingPage : UserControl
    {
        private readonly AuthenticatedUser _currentUser;

        public StudentsSettingPage(AuthenticatedUser user)
        {
            InitializeComponent();

            _currentUser = user;

            txtUsername.Text = _currentUser.Username;

            btnCreate.Click += btnCreate_Click;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
        }
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            bool showPassword = chkShowPassword.Checked;

            txtPassword.UseSystemPasswordChar = !showPassword;
            txtConfirmPassword.UseSystemPasswordChar = !showPassword;
        }
        private void btnCreate_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Введіть логін.");
                return;
            }

            if (!string.IsNullOrWhiteSpace(password))
            {
                if (password != confirmPassword)
                {
                    MessageBox.Show("Паролі не збігаються.");
                    return;
                }

                if (password.Length < 6)
                {
                    MessageBox.Show("Пароль повинен містити щонайменше 6 символів.");
                    return;
                }
            }

            try
            {
                AuthenticationService.UpdateStudentAccount(
                    _currentUser.UserId,
                    username,
                    string.IsNullOrWhiteSpace(password) ? null : password
                );

                MessageBox.Show(
                    "Налаштування успішно збережено.",
                    "Успіх",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                txtPassword.Clear();
                txtConfirmPassword.Clear();
                txtUsername.Text = username;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void StudentsSettingPage_Load(object sender, EventArgs e)
        {

        }
    }
}
