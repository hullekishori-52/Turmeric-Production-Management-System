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

namespace WFA_TFMS
{
    public partial class Login2 : Form
    {
        public static string loggedIn { get;  set; }

        public Login2()
        {
            InitializeComponent();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {

            try
            {
                string validUserName = tbusername.Text;
                string validUserPass = tbPass.Text;

                using (SqlConnection connection = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    connection.Open();
                    string query = "SELECT COUNT(1) FROM LOGIN WHERE UserName = @UserName AND Password = @Password ";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserName", validUserName);
                        command.Parameters.AddWithValue("@Password", validUserPass);

                        int count = Convert.ToInt32(command.ExecuteScalar());

                        if (count == 1)
                        {
                            DashBoard d = new DashBoard();
                            d.Username = tbusername.Text.Trim();
                            d.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Enter Valid Crendentials!!!", "Error");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something Went Wrong:" + ex.Message);
            }


        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void btnexitapplication_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Login2_Load(object sender, EventArgs e)
        {

        }

        private void cbshowpassword_CheckedChanged(object sender, EventArgs e)
        {
            if (cbshowpassword.Checked)
            {
                tbPass.PasswordChar = '\0';  // Show password
            }
            else
            {
                tbPass.PasswordChar = '*';   // Hide password
            }
        }
    }
}
