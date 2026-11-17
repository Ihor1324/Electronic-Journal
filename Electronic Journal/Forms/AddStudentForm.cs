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
        private int? _selectedGroupId;

        public AddStudentForm(int? groupId = null)
        {
            InitializeComponent();

            _selectedGroupId = groupId;

            LoadGroups();

            if (_selectedGroupId.HasValue)
            {
                cmbGroup.Enabled = false;
            }

            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            btnCreate.Click += btnCreate_Click;
        }
        private void LoadGroups()
        {
            cmbGroup.Items.Clear();

            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT group_id, group_number, group_name
            FROM dbo.[Group]
            WHERE is_active = 1
            ORDER BY group_number;";

                using (var command = new Microsoft.Data.SqlClient.SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int groupId = reader.GetInt32(0);
                        string groupNumber = reader.GetString(1);
                        string groupName = reader.GetString(2);

                        cmbGroup.Items.Add(new KeyValuePair<int, string>(
                            groupId,
                            $"{groupNumber} — {groupName}"
                        ));
                    }
                }
            }

            cmbGroup.DisplayMember = "Value";
            cmbGroup.ValueMember = "Key";

            if (_selectedGroupId.HasValue)
            {
                for (int i = 0; i < cmbGroup.Items.Count; i++)
                {
                    var item = (KeyValuePair<int, string>)cmbGroup.Items[i];

                    if (item.Key == _selectedGroupId.Value)
                    {
                        cmbGroup.SelectedIndex = i;
                        break;
                    }
                }
            }
            else if (cmbGroup.Items.Count > 0)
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

                if (_selectedGroupId.HasValue)
                {
                    groupId = _selectedGroupId.Value;
                }
                else
                {
                    groupId = ((KeyValuePair<int, string>)cmbGroup.SelectedItem).Key;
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
