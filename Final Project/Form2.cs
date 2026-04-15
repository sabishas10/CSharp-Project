using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace Final_Project
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Student;Integrated Security=True;");

        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                string email = txtEmail.Text;
                if (!IsValidEmail(email))
                {
                    MessageBox.Show("Please enter a valid email address.",
                                    "Invalid Email",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
            string.IsNullOrWhiteSpace(txtLastName.Text) ||
            string.IsNullOrWhiteSpace(txtAddress.Text) ||
            string.IsNullOrWhiteSpace(txtEmail.Text) ||
            string.IsNullOrWhiteSpace(txtMobilePhone.Text) ||
            string.IsNullOrWhiteSpace(txtHomePhone.Text) ||
            string.IsNullOrWhiteSpace(txtParentName.Text) ||
            string.IsNullOrWhiteSpace(txtNIC.Text) ||
            string.IsNullOrWhiteSpace(txtContactNumber.Text))
                {
                    MessageBox.Show("All fields are mandatory. Please fill in every textbox.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                string firstName = txtFirstName.Text;
                string lastName = txtLastName.Text;
                DateTime dateOfBirth = dtpDateOfBirth.Value;
                string gender;
                if (rbMale.Checked)
                {
                    gender = "Male";
                }
                else
                {
                    gender = "Female";
                }
                string address = txtAddress.Text; 
                int mobilePhone = int.Parse(txtMobilePhone.Text);
                int homePhone = int.Parse(txtHomePhone.Text);
                string parentName = txtParentName.Text;
                string nic = txtNIC.Text;
                int contactNo = int.Parse(txtContactNumber.Text);

                string query_register = "insert into Registration values('"+ firstName +"','"+ lastName +"','"+ dateOfBirth +"','"+ gender +"','"+ address +"','"+ email +"','"+ mobilePhone +"','"+ homePhone +"','"+ parentName +"','"+ nic +"','"+ contactNo +"')";
                SqlCommand cmd = new SqlCommand(query_register,con);
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Record Added Successfully","Register Student",MessageBoxButtons.OK,MessageBoxIcon.Information);

                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                int newRegNo = Convert.ToInt32(cmd.ExecuteScalar());

                Form3 obj = new Form3(
                    newRegNo.ToString(),
                    firstName,
                    lastName,                    
                    dateOfBirth.ToString("yyyy-MM-dd"),
                    gender);
                obj.ShowDialog();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while saving"+ex);
            }
            finally
            { 
                con.Close();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
            string.IsNullOrWhiteSpace(txtLastName.Text) ||
            string.IsNullOrWhiteSpace(txtAddress.Text) ||
            string.IsNullOrWhiteSpace(txtEmail.Text) ||
            string.IsNullOrWhiteSpace(txtMobilePhone.Text) ||
            string.IsNullOrWhiteSpace(txtHomePhone.Text) ||
            string.IsNullOrWhiteSpace(txtParentName.Text) ||
            string.IsNullOrWhiteSpace(txtNIC.Text) ||
            string.IsNullOrWhiteSpace(txtContactNumber.Text))
                {
                    MessageBox.Show("All fields are mandatory. Please fill in every textbox.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string regNo = cmbRegNo.Text;
                string firstName = txtFirstName.Text;
                string lastName = txtLastName.Text;
                DateTime dateOfBirth = dtpDateOfBirth.Value;
                string gender = rbMale.Checked ? "Male" : "Female";
                string address = txtAddress.Text;
                string email = txtEmail.Text;
                int mobilePhone = int.Parse(txtMobilePhone.Text);
                int homePhone = int.Parse(txtHomePhone.Text);
                string parentName = txtParentName.Text;
                string nic = txtNIC.Text;
                int contactNo = int.Parse(txtContactNumber.Text);

                
                if (!IsValidEmail(email))
                {
                    MessageBox.Show("Please enter a valid email address.",
                                    "Invalid Email",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                string query_update = "UPDATE Registration SET " +
                      "firstName='" + firstName + "', " +
                      "lastName='" + lastName + "', " +
                      "dateOfBirth='" + dateOfBirth.ToString("yyyy-MM-dd") + "', " +
                      "gender='" + gender + "', " +
                      "address='" + address + "', " +
                      "email='" + email + "', " +
                      "mobilePhone=" + mobilePhone + ", " +
                      "homePhone=" + homePhone + ", " +
                      "parentName='" + parentName + "', " +
                      "nic='" + nic + "', " +
                      "contactNo=" + contactNo + " " +
                      "WHERE regNo=" + regNo;
                SqlCommand cmd = new SqlCommand(query_update, con);
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Record Updated Successfully", "Register Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Application.Exit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while saving" + ex);
            }
            finally
            {
                con.Close();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtAddress.Clear();
            txtEmail.Clear();
            txtMobilePhone.Clear();
            txtHomePhone.Clear();
            txtParentName.Clear();
            txtNIC.Clear();
            txtContactNumber.Clear();
            rbMale.Checked = false;
            rbFemale.Checked = false;
            cmbRegNo.SelectedIndex = -1;
            dtpDateOfBirth.Value = DateTime.Today;

            txtFirstName.Focus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                string regNo = cmbRegNo.Text;
                DialogResult result = MessageBox.Show("Are you sure, Do you really want to Delete this Record...?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    string query_delete = "DELETE FROM Registration WHERE regNo='" + regNo + "'";
                    SqlCommand cmd = new SqlCommand(query_delete, con);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record Deleted Successfully", "Delete Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while saving" + ex);
            }
            finally
            {
                con.Close();
            }                                    
                            
        }

        private void LoadRegNo()
        {      
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT regNo FROM Registration", con);
            SqlDataReader reader = cmd.ExecuteReader();

            cmbRegNo.Items.Clear();
            while (reader.Read())
            {
                cmbRegNo.Items.Add(reader["regNo"].ToString());
            }
            con.Close();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            LoadRegNo();
        }

        private void lnkExit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure, Do you really want to Exit...?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
                Application.Exit();
        }

        private void lnkLogout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Form1 obj = new Form1();
            obj.Show();
        }

        private void cmbRegNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string regNo = cmbRegNo.Text;

                string query = "SELECT * FROM Registration WHERE regNo=" + regNo;
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtFirstName.Text = reader["firstName"].ToString();
                    txtLastName.Text = reader["lastName"].ToString();
                    dtpDateOfBirth.Value = Convert.ToDateTime(reader["dateOfBirth"]);
                    string gender = reader["gender"].ToString();
                    if (gender == "Male") rbMale.Checked = true;
                    else rbFemale.Checked = true;
                    txtAddress.Text = reader["address"].ToString();
                    txtEmail.Text = reader["email"].ToString();
                    txtMobilePhone.Text = reader["mobilePhone"].ToString();
                    txtHomePhone.Text = reader["homePhone"].ToString();
                    txtParentName.Text = reader["parentName"].ToString();
                    txtNIC.Text = reader["nic"].ToString();
                    txtContactNumber.Text = reader["contactNo"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading data: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {            
            Form4 obj = new Form4();
            obj.ShowDialog();
        }
    }
}
