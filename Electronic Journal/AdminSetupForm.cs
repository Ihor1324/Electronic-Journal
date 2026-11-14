using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Electronic_Journal.Data;

namespace Electronic_Journal
{
    public partial class AdminSetupForm : Form
    {
        public AdminSetupForm()
        {
            InitializeComponent();
        }

        private void AdminSetupForm_Load(object sender, EventArgs e)
        {

        }

        private void lblUsername_Click(object sender, EventArgs e)
        {

        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            bool hidePassword = !chkShowPassword.Checked;

            txtPassword.UseSystemPasswordChar = hidePassword;
            txtConfirmPassword.UseSystemPasswordChar = hidePassword;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblDescription_Click(object sender, EventArgs e)
        {

        }

        private void pnlSetup_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Введіть логін адміністратора.");
                txtUsername.Focus();
                return;
            }

            if (username.Length > 50)
            {
                MessageBox.Show("Логін не може перевищувати 50 символів.");
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введіть пароль.");
                txtPassword.Focus();
                return;
            }

            if (password.Length < 8)
            {
                MessageBox.Show("Пароль повинен містити щонайменше 8 символів.");
                txtPassword.Focus();
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Паролі не збігаються.");
                txtConfirmPassword.Clear();
                txtConfirmPassword.Focus();
                return;
            }

            try
            {
                bool created = AuthenticationService.CreateAdmin(username, password);

                if (created)
                {
                    MessageBox.Show(
                        "Обліковий запис адміністратора успішно створено!",
                        "Успіх",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        "Адміністратор уже існує або не вдалося створити обліковий запис.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не вдалося створити адміністратора.\n" + ex.Message,
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

    }
}

