using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace signin
{
    public partial class GuestForm : Form
    {
        public string GuestName => txtName.Text.Trim();
        public string GuestContact => txtContact.Text.Trim();

        public GuestForm(string title = "Add Guest", string name = "", string contact = "")
        {
            InitializeComponent();
            this.Text = title;
            txtName.Text = name;
            txtContact.Text = contact;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter guest name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
