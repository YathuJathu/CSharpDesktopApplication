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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btnFullname_Click(object sender, EventArgs e)
        {
            string fname = txtfname.Text;
            string lname= txtlname.Text;
            string fullname = fname +" "+ lname;
            txtFullname.Text = fullname;
            MessageBox.Show($"Full Name :{fullname}","Full Name",MessageBoxButtons.OK,MessageBoxIcon.Information);
            
        }
    }
}
