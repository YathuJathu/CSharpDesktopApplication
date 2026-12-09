using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace StudentsRegistractionForm
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void btnFullName_Click(object sender, EventArgs e)
        {
            string fname = txtFName.Text.Trim();

            if (string.IsNullOrEmpty(fname))
            {
                MessageBox.Show("Please enter your First Name",
                                "First Name Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                txtFName.Focus();
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(fname, @"^[a-zA-Z]{4,}$"))
            {
                MessageBox.Show("First Name must contain at least 4 letters.\nNumbers and symbols are not allowed.",
                                "Validation Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                txtFName.Focus();
                return;
            }
            //last name
            string lname = txtLName.Text.Trim();

            if (string.IsNullOrWhiteSpace(lname))
            {
                MessageBox.Show("Please enter your Last Name",
                                "Last  Name Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                txtLName.Focus();
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(lname, @"^[a-zA-Z]{4,}$"))
            {
                MessageBox.Show("Last Name must contain at least 4 letters.\nNumbers and symbols are not allowed.",
                                "Validation Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                txtLName.Focus();
                return;
            }

            txtFullName.Text = fname + " " + lname;
            string name = fname + " " + lname;
            MessageBox.Show(
                            $"Full Name: {name}",
                            "Full Name",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

        }
    }
}
