using System;
using System.Windows.Forms;

namespace signin
{
    public partial class EmployeeDashboard : Form
    {
        public EmployeeDashboard()
        {
            InitializeComponent();
        }

        private void EmployeeDashboard_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, Employee!";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Go back to login form
            Form1 login = new Form1();
            login.Show();
            this.Close();
        }
    }
}
