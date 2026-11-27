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
    public partial class TeacherSettingPage : UserControl
    {
        private readonly AuthenticatedUser _currentUser;

        public TeacherSettingPage(AuthenticatedUser user)
        {
            InitializeComponent();

            _currentUser = user;

            txtUsername.Text = _currentUser.Username;

            txtPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;

            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

            btnCreate.Click += btnCreate_Click;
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

            if (password != confirmPassword)
            {
                MessageBox.Show("Паролі не збігаються.");
                return;
            }

            if (!string.IsNullOrEmpty(password) && password.Length < 6)
            {
                MessageBox.Show("Пароль повинен містити щонайменше 6 символів.");
                return;
            }

            try
            {
                AuthenticationService.UpdateTeacherAccount(
                    _currentUser.UserId,
                    username,
                    string.IsNullOrEmpty(password) ? null : password);

                MessageBox.Show("Дані облікового запису успішно оновлено!");

                txtPassword.Clear();
                txtConfirmPassword.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            txtConfirmPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
        private void TeacherSettingPage_Load(object sender, EventArgs e)
        {
        }
    }
}
