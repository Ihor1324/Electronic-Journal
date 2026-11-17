using Electronic_Journal.Data;
using Electronic_Journal.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Electronic_Journal.Forms;

namespace Electronic_Journal.Forms.Pages
{
    public partial class GroupsPage : UserControl
    {
        private bool _showArchived = false;

        public GroupsPage()
        {
            InitializeComponent();

            LoadGroups();

            txtSearch.PlaceholderText = "Пошук за номером або назвою...";
            txtSearch.TextChanged += txtSearch_TextChanged;

            btnActiveGroups.Click += btnActiveGroups_Click;
            btnArchivedGroups.Click += btnArchivedGroups_Click;
            btnAddGroups.Click += btnAddGroups_Click;
            dgvGroups.CellContentClick += dgvGroups_CellContentClick;
        }
        private void LoadGroups()
        {
            List<Group> groups = _showArchived
                ? GroupService.GetArchivedGroups()
                : GroupService.GetAllGroups();

            dgvGroups.Rows.Clear();

            foreach (Group group in groups)
            {
                dgvGroups.Rows.Add(
                    group.GroupId,
                    group.GroupNumber,
                    group.GroupName,
                    "Переглянути",
                    _showArchived ? "Відновити" : "Редагувати"
                );
            }

            colActions.Text = _showArchived ? "Відновити" : "Редагувати";
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim().ToLower();

            foreach (DataGridViewRow row in dgvGroups.Rows)
            {
                string number = row.Cells["colNumber"].Value?.ToString().ToLower() ?? "";
                string name = row.Cells["colName"].Value?.ToString().ToLower() ?? "";

                row.Visible = number.Contains(searchText) || name.Contains(searchText);
            }
        }
        private void btnActiveGroups_Click(object sender, EventArgs e)
        {
            _showArchived = false;

            UpdateTabAppearance();
            LoadGroups();
            txtSearch_TextChanged(null, EventArgs.Empty);
        }
        private void btnArchivedGroups_Click(object sender, EventArgs e)
        {
            _showArchived = true;

            UpdateTabAppearance();
            LoadGroups();
            txtSearch_TextChanged(null, EventArgs.Empty);
        }
        private void UpdateTabAppearance()
        {
            btnActiveGroups.BackColor = _showArchived
                ? Color.LightGray
                : Color.RoyalBlue;

            btnActiveGroups.ForeColor = _showArchived
                ? Color.Black
                : Color.White;

            btnArchivedGroups.BackColor = _showArchived
                ? Color.RoyalBlue
                : Color.LightGray;

            btnArchivedGroups.ForeColor = _showArchived
                ? Color.White
                : Color.Black;
        }
        private void btnAddGroups_Click(object sender, EventArgs e)
        {
            using (AddGroupForm form = new AddGroupForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _showArchived = false;

                    UpdateTabAppearance();
                    LoadGroups();
                    txtSearch_TextChanged(null, EventArgs.Empty);
                }
            }
        }
        private void dgvGroups_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            int groupId = Convert.ToInt32(
                dgvGroups.Rows[e.RowIndex].Cells["colGroups"].Value
            );

            string columnName = dgvGroups.Columns[e.ColumnIndex].Name;

            // Перегляд студентів групи
            if (columnName == "colDeteils")
            {
                using (GroupStudentsPage page = new GroupStudentsPage(groupId))
                {
                    page.ShowDialog();
                }
                return;
            }

            // Архівні групи — відновлення
            if (columnName == "colActions" && _showArchived)
            {
                DialogResult result = MessageBox.Show(
                    "Відновити цю групу?",
                    "Підтвердження",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    GroupService.RestoreGroup(groupId);
                    LoadGroups();
                    txtSearch_TextChanged(null, EventArgs.Empty);
                }

                return;
            }

            // Активні групи — редагування
            if (columnName == "colActions" && !_showArchived)
            {
                using (ManageGroupForm form = new ManageGroupForm(groupId))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadGroups();
                        txtSearch_TextChanged(null, EventArgs.Empty);
                    }
                }
            }
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void GroupsPage_Load(object sender, EventArgs e)
        {

        }

        private void dgvGroups_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
