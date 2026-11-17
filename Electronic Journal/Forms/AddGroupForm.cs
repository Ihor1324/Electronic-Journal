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
    public partial class AddGroupForm : Form
    {
        public AddGroupForm()
        {
            InitializeComponent();

            btnCreate.Click += btnCreate_Click;
            btnCancel.Click += btnCancel_Click;
        }
        private void btnCreate_Click(object sender, EventArgs e)
        {
            string groupNumber = txtNumber.Text.Trim();
            string groupName = txtName.Text.Trim();

            if (string.IsNullOrWhiteSpace(groupNumber))
            {
                MessageBox.Show("Введіть номер групи.");
                txtNumber.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(groupName))
            {
                MessageBox.Show("Введіть назву групи.");
                txtName.Focus();
                return;
            }

            try
            {
                GroupService.CreateGroup(groupNumber, groupName);

                MessageBox.Show(
                    "Групу успішно створено!",
                    "Успіх",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Помилка створення групи",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
        private void AddGroupForm_Load(object sender, EventArgs e)
        {

        }
    }
}
