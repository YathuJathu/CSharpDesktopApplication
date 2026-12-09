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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnFillDetails_Click(object sender, EventArgs e)
        {
            // txtFName2.Text = txtFName1.Text;
            string fname = txtFName1.Text;
            txtFName2.Text = fname;

            //txtLName2.Text = txtLName1.Text;
            string lname = txtLName1.Text;
            txtLName2.Text = lname;

            //dtDOB2.Value = dtDOB1.Value;
            DateTime dob = dtDOB1.Value;
            dtDOB2.Value = dob;

            // txtAdd2.Text = txtAdd1.Text;
            String address=txtAdd1.Text;
            txtAdd2.Text = address;

            
            //txtTele2.Text = txtTele1.Text;
            string telenumber=txtTele1.Text;
            txtTele2.Text = telenumber;

            //rdMale2.Checked = rdMale1.Checked;
            //rdFemale2.Checked = rdFemale1.Checked;

            //if (rdMale1.Checked)
           // {
             //   rdMale2.Checked = true;
           // }
            //else 
            //{
            //    rdFemale2.Checked = true;
            //}

            rdMale2.Checked = rdMale1.Checked ? true : false;
            rdFemale2.Checked = rdMale1.Checked ? false : true;


            // txtNIC2.Text = txtNIC1.Text;
            string nic = txtNIC1.Text;
            txtNIC2.Text = nic;


        }
    }
}
