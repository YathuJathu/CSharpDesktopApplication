using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentsRegistractionForm
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Firstname
            string fname = txtFName.Text.Trim();

            if (string.IsNullOrWhiteSpace(fname))
            {
                MessageBox.Show("Please enter your First Name",
                                "First Name Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                txtFName1.Focus();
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

            txtFName1.Text = fname;

            //last name
            string lname = txtLName.Text.Trim();

            if (string.IsNullOrWhiteSpace(lname))
            {
                MessageBox.Show("Please enter your First Name",
                                "First Name Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                txtFName1.Focus();
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(lname, @"^[a-zA-Z]{4,}$"))
            {
                MessageBox.Show("First Name must contain at least 4 letters.\nNumbers and symbols are not allowed.",
                                "Validation Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                txtLName.Focus();
                return;
            }


            txtLName1.Text = lname;

            //DOB
            DateTime dob = dtDOB.Value.Date;
            dob = dtDOB.Value;
            DateTime today = DateTime.Today;

            if (dob.Date >= today)
            {
                MessageBox.Show("Please enter a valid Date of Birth",
                                "Validation Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                dtDOB.Focus();
                return;
            }
            dtDOB1.Value = dob;

            //Adress
            string add = txtAddress.Text.Trim();

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                add, @"^(?=.*[a-zA-Z])(?=.*[0-9]{3})[a-zA-Z0-9 ]+$"))
            {
                MessageBox.Show("Please enter a valid Address",
                                "Address Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                txtAddress.Focus();
                return;
            }

            add = txtAddress.Text;
            txtAddress2.Text = add;

            //Telephone Number
            string telephone = txtTeleNumber.Text.Trim();

            if (!System.Text.RegularExpressions.Regex.IsMatch(telephone, @"^0[0-9]{9}$"))
            {
                MessageBox.Show("Please enter a valid Telephone Number",
                                "Telephone number Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                txtTeleNumber.Focus();
                return;
            }
            string tele = txtTeleNumber.Text;
            txtTeleNumber2.Text = tele;

            //NIC Number
            string nic = txtNIC.Text.Trim().ToUpper();

          

            int year;
            int day;

            // Check NIC Format
            if (System.Text.RegularExpressions.Regex.IsMatch(nic, @"^[0-9]{9}[VX]$"))
            {
                // Old NIC
                year = 1900 + int.Parse(nic.Substring(0, 2));
                day = int.Parse(nic.Substring(2, 3));
            }
            else if (System.Text.RegularExpressions.Regex.IsMatch(nic, @"^[0-9]{12}$"))
            {
                // New NIC
                year = int.Parse(nic.Substring(0, 4));
                day = int.Parse(nic.Substring(4, 3));
            }
            else
            {
                MessageBox.Show("Invalid NIC Number");
                txtNIC.Focus();
                return;
            }

            // Remove Female Code
            if (day >= 501)
            {
                day = day - 500;
                rdFemale2.Checked = true;
            }
            else { 
             rdMale1.Checked = true;
            }

            // Check Date
            if (day < 1 || day > (DateTime.IsLeapYear(year) ? 366 : 365))
            {
                MessageBox.Show("Invalid NIC Date");
                txtNIC.Focus();
                return;
            }

            // Calculate DOB
            DateTime nicDOB = new DateTime(year, 1, 1);

            nicDOB = nicDOB.AddDays(day - 1);

            // Compare DOB
            if (dob.Date == nicDOB.Date)
            {
                txtNIC1.Text = nic;
                MessageBox.Show("Valid NIC Number",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(" NIC Number Not valid",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                txtNIC.Focus();
                return;
            }
            


            //Gender
       


            
        }

        }
    }
