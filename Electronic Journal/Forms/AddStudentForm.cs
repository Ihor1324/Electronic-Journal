using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Electronic_Journal.Data;

namespace Electronic_Journal.Forms
{
    public partial class AddStudentForm : Form
    {
        public AddStudentForm()
        {
            InitializeComponent();
            LoadGroups();
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            btnCreate.Click += btnCreate_Click;
        }
        private void LoadGroups()
        {
            cmbGroup.Items.Clear();

            var groups = StudentService.GetAllGroups();

            foreach (string group in groups)
            {
                cmbGroup.Items.Add(group);
            }

            if (cmbGroup.Items.Count > 0)
            {
                cmbGroup.SelectedIndex = 0;
            }
        }
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            txtConfirmPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
        private void btnCreate_Click(object sender, EventArgs e)
        {
            // Перевірка імені
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Введіть ім'я студента.");
                txtFirstName.Focus();
                return;
            }

            // Перевірка прізвища
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Введіть прізвище студента.");
                txtLastName.Focus();
                return;
            }

            // Перевірка групи
            if (cmbGroup.SelectedIndex == -1)
            {
                MessageBox.Show("Оберіть навчальну групу.");
                cmbGroup.Focus();
                return;
            }

            // Перевірка логіна
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Введіть логін.");
                txtUsername.Focus();
                return;
            }

            // Перевірка пароля
            if (txtPassword.Text.Length < 8)
            {
                MessageBox.Show("Пароль повинен містити щонайменше 8 символів.");
                txtPassword.Focus();
                return;
            }

            // Перевірка підтвердження пароля
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Паролі не збігаються.");
                txtConfirmPassword.Clear();
                txtConfirmPassword.Focus();
                return;
            }

            try
            {
                int groupId;

                // Отримуємо ID вибраної групи з бази даних
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (var command = new Microsoft.Data.SqlClient.SqlCommand(
                        "SELECT group_id FROM dbo.[Group] WHERE group_name = @groupName",
                        connection))
                    {
                        command.Parameters.AddWithValue(
                            "@groupName",
                            cmbGroup.SelectedItem.ToString());

                        groupId = (int)command.ExecuteScalar();
                    }
                }

                StudentService.CreateStudentWithAccount(
                    txtFirstName.Text.Trim(),
                    txtLastName.Text.Trim(),
                    groupId,
                    txtUsername.Text.Trim(),
                    txtPassword.Text
                );

                MessageBox.Show(
                    "Студента та обліковий запис успішно створено!",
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
                    "Помилка створення студента",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void AddStudentForm_Load(object sender, EventArgs e)
        {

        }
    }
}
