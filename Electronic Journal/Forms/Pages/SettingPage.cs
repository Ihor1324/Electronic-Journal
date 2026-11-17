using Electronic_Journal.Data;
using Electronic_Journal.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace Electronic_Journal.Forms.Pages
{
    public partial class Settingpage : UserControl
    {
        private readonly AuthenticatedUser _currentUser;

        public Settingpage(AuthenticatedUser user)
        {
            InitializeComponent();

            _currentUser = user;

            txtUsername.Text = _currentUser.Username;

            txtPassword.Clear();
            txtConfirmPassword.Clear();

            btnCreate.Text = "Зберегти зміни";

            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

            btnCreate.Click += btnCreate_Click;
        }
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            txtConfirmPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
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

            if (username.Length > 50)
            {
                MessageBox.Show("Логін не повинен перевищувати 50 символів.");
                return;
            }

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
            else if (!string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("Введіть новий пароль.");
                return;
            }

            try
            {
                AuthenticationService.UpdateAdminAccount(
                    _currentUser.UserId,
                    username,
                    string.IsNullOrEmpty(password) ? null : password);

                MessageBox.Show(
                    "Обліковий запис успішно оновлено.",
                    "Успіх",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtPassword.Clear();
                txtConfirmPassword.Clear();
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
        private void Settingpage_Load(object sender, EventArgs e)
        {
        }
        public static void UpdateAdminAccount(
    int userId,
    string username,
    string? newPassword)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string checkQuery = @"
                    SELECT COUNT(*)
                    FROM dbo.UserAccount
                    WHERE username = @username
                      AND user_id <> @userId;";

                        using (SqlCommand checkCommand =
                            new SqlCommand(checkQuery, connection, transaction))
                        {
                            checkCommand.Parameters.Add("@username",
                                System.Data.SqlDbType.NVarChar, 50).Value = username;

                            checkCommand.Parameters.Add("@userId",
                                System.Data.SqlDbType.Int).Value = userId;

                            if ((int)checkCommand.ExecuteScalar() > 0)
                                throw new Exception("Такий логін уже використовується.");
                        }

                        string query = string.IsNullOrEmpty(newPassword)
                            ? @"
                        UPDATE dbo.UserAccount
                        SET username = @username
                        WHERE user_id = @userId AND user_role = 'Admin';"
                            : @"
                        UPDATE dbo.UserAccount
                        SET username = @username,
                            password_hash = @passwordHash
                        WHERE user_id = @userId AND user_role = 'Admin';";

                        using (SqlCommand command =
                            new SqlCommand(query, connection, transaction))
                        {
                            command.Parameters.Add("@username",
                                System.Data.SqlDbType.NVarChar, 50).Value = username;

                            command.Parameters.Add("@userId",
                                System.Data.SqlDbType.Int).Value = userId;

                            if (!string.IsNullOrEmpty(newPassword))
                            {
                                string passwordHash = PasswordHasher.HashPassword(newPassword);

                                command.Parameters.Add("@passwordHash",
                                    System.Data.SqlDbType.NVarChar, 512).Value = passwordHash;
                            }

                            if (command.ExecuteNonQuery() != 1)
                                throw new Exception("Обліковий запис адміністратора не знайдено.");
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
