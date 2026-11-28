using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Globalization;

namespace Electronic_Journal.Forms.Pages
{
    public partial class StudentHomePage : UserControl
    {
        public StudentHomePage()
        {
            InitializeComponent();

            lblDate.Text = $"Сьогодні, {DateTime.Today.ToString("d MMMM yyyy", new CultureInfo("uk-UA"))} року";
        }

        private void lblDate_Click(object sender, EventArgs e)
        {

        }

        private void StudentHomePage_Load(object sender, EventArgs e)
        {

        }
    }
}
