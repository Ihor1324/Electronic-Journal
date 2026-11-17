using Electronic_Journal.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Electronic_Journal.Models;

namespace Electronic_Journal.Forms
{
    public partial class ManageGroupForm : Form
    {
        public ManageGroupForm(int groupId)
        {
            InitializeComponent();

            _groupId = groupId;

            LoadGroupData();

            btnCreate.Click += btnCreate_Click;
            btnCancel.Click += btnCancel_Click;
            btnDeactivate.Click += btnDeactivate_Click;
        }
        private int _groupId;
        private void LoadGroupData()
        {
            List<Group> groups = GroupService.GetAllGroups();

            Group group = groups.Find(g => g.GroupId == _groupId);

            if (group == null)
            {
                MessageBox.Show("Групу не знайдено.");
                Close();
                return;
            }

            txtNumber.Text = group.GroupNumber;
            txtName.Text = group.GroupName;
        }
        private void btnCreate_Click(object sender, EventArgs e)
        {
            string groupNumber = txtNumber.Text.Trim();
            string groupName = txtName.Text.Trim();

            if (string.IsNullOrWhiteSpace(groupNumber) ||
                string.IsNullOrWhiteSpace(groupName))
            {
                MessageBox.Show("Заповніть усі поля.");
                return;
            }

            try
            {
                GroupService.UpdateGroup(_groupId, groupNumber, groupName);

                MessageBox.Show("Дані групи успішно оновлено.");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Помилка оновлення групи: " + ex.Message,
                    "Помилка",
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
        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Ви дійсно хочете перемістити цю групу до архіву?",
                "Підтвердження",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                GroupService.DeactivateGroup(_groupId);

                MessageBox.Show("Групу успішно переміщено до архіву.");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Помилка деактивації групи: " + ex.Message,
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void ManageGroupForm_Load(object sender, EventArgs e)
        {

        }
    }
}
