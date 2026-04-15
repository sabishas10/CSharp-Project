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

namespace Final_Project
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Student;Integrated Security=True;");


        private void btnSearch_Click(object sender, EventArgs e)
        {
            string emailInput = txtEmailForgot.Text;

            try
            {
                if (string.IsNullOrWhiteSpace(txtEmailForgot.Text))
                {
                    MessageBox.Show("Please enter an email address.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string query = "SELECT regNo, firstName, lastName, dateOfBirth, gender FROM Registration WHERE email= '" + emailInput + "'";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {                   
                    Form3 obj = new Form3(
                        reader["regNo"].ToString(),
                        reader["firstName"].ToString(),
                        reader["lastName"].ToString(),
                        Convert.ToDateTime(reader["dateOfBirth"]).ToString("yyyy-MM-dd"),
                        reader["gender"].ToString()
                    );
                    obj.ShowDialog();
                    Application.Exit();
                }
                else
                {
                    MessageBox.Show("No record found for this email.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtEmailForgot.Clear();
            txtEmailForgot.Focus();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
            Form2 obj = new Form2();
            obj.Show();
        }
    }
}
