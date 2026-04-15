using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Final_Project
{
    public partial class Form3 : Form
    {
        public Form3(string regNo, string firstName, string lastName, string dateOfBirth, string gender)
        {
            InitializeComponent();

            txtRegistrationNo.Text = regNo;
            txtName.Text = firstName + " " + lastName;
            txtDateOfBirth.Text = dateOfBirth;
            txtGender.Text = gender;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure, Do you really want to Exit...?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
                Application.Exit();
        }       
    }
}