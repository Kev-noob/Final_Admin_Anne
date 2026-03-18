using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Super_Admin_Rolly
{
    public partial class Main_Dashboard : Form
    {
        public Main_Dashboard()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void home_Click(object sender, EventArgs e)
        {
            Home_.BringToFront();
        }

        private void dashboard_Click(object sender, EventArgs e)
        {
            Dashboard_.BringToFront();
        }

        private void enrollment_Click(object sender, EventArgs e)
        {
            Enrollment_.BringToFront();
        }

        private void logout_Click(object sender, EventArgs e)
        {
            Form1 Admin = new Form1();
            this.Hide();
            Admin.Show();
        }

        private void Courses_Click(object sender, EventArgs e)
        {
            courses_.BringToFront();
        }

        private void Subjects_Click(object sender, EventArgs e)
        {
            subjects_.BringToFront();
        }
    }
}
