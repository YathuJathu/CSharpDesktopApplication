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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string nic = txtNIC.Text.Trim().ToUpper();

            DateTime dob = dtDOB.Value.Date;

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
                rdFemale.Checked = true;
            }
            else
            {
                rdMale.Checked = true;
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
            if (dob == nicDOB)
            {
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
        }
    }


}