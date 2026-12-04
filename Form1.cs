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
            txtFName2.Text = txtFName1.Text;
            txtLName2.Text = txtLName1.Text;

            dtDOB2.Value = dtDOB1.Value;

            txtAdd2.Text = txtAdd1.Text;
            txtTele2.Text = txtTele1.Text;

            rdMale2.Checked = rdMale1.Checked;
            rdFemale2.Checked = rdFemale1.Checked;
           

            txtNIC2.Text = txtNIC1.Text;


        }
    }
}
