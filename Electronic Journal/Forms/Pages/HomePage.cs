using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Electronic_Journal.Data;

namespace Electronic_Journal.Forms.Pages
{
    public partial class HomePage : UserControl
    {
        private void LoadStatistics()
        {
            lblStudentsCount.Text = StatisticsService.GetStudentsCount().ToString();
            lblTeachersCount.Text = StatisticsService.GetTeachersCount().ToString();
            lblGroupsCount.Text = StatisticsService.GetGroupsCount().ToString();
            lblSubjectsCount.Text = StatisticsService.GetSubjectsCount().ToString();
            lblAccountsCount.Text = StatisticsService.GetAccountsCount().ToString();
            lblActiveUsersCount.Text = StatisticsService.GetActiveUsersCount().ToString();
        }
        public HomePage()
        {
            InitializeComponent();
            LoadStatistics();

        }

        private void HomePage_Load(object sender, EventArgs e)
        {

        }
    }
}
