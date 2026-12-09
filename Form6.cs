using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentsRegistractionForm
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void btnFullName_Click(object sender, EventArgs e)
        {
            string fname = txtFName.Text.Trim();

            if (string.IsNullOrEmpty(fname))
            {
                lbError.ForeColor = Color.Red;
                timer1.Stop();
                timer1.Start();
                lbError.Text = "Please enter your First Name";
                txtFName.Focus();
                return;

                txtFName.Focus();
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(fname, @"^[a-zA-Z]{4,}$"))
            {
                lbError.ForeColor = Color.Red;
                timer1.Stop();
                timer1.Start();

                lbError.Text = "First Name must contain at least 4 letters.\nNumbers and symbols are not allowed.";
                txtFName.Focus();
                return;

                txtFName.Focus();
                return;
            }
            //last name
            string lname = txtLName.Text.Trim();

            if (string.IsNullOrWhiteSpace(lname))
            {

                lbError.ForeColor = Color.Red;
                timer1.Stop();
                timer1.Start();
                lbError.Text = "Please enter your Last  Name";
                

                txtLName.Focus();
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(lname, @"^[a-zA-Z]{4,}$"))
            {
                lbError.ForeColor = Color.Red;
                timer1.Stop();
                timer1.Start();
                lbError.Text = "Last Name must contain at least 4 letters.\n Numbers and symbols are not allowed.";
                

                txtLName.Focus();
                return;
            }

            txtFullName.Text = fname + " " + lname;
            string name = fname + " " + lname;
            lbError.ForeColor = Color.Green;
            //lbError.Font = new Font(lbError.Font, FontStyle.Bold | FontStyle.Italic);
            lbError.Font = new Font("Arial", 14, FontStyle.Bold );
            lbError.TextAlign = ContentAlignment.BottomCenter;
            lbError.Text=name; 
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbError.Text = "";

            timer1.Stop();
        }
    }
}
