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
    public partial class VehicleDetails : Form
    {
        public VehicleDetails()
        {
            InitializeComponent();
            Loaddatagridview();
        }

        private void Loaddatagridview()
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = "Select * From VehicleDetails";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridView1.DataSource = dataTable;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
   
        private void txtMobileNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void VehicleDetails_Load(object sender, EventArgs e)
        {
  
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "INSERT INTO VehicleDetails (VehicleName, RegistrationNo, InsurranceNo, Capacity, Status, Lincense, OwnerName, MobileNo) VALUES (@VehicleName, @RegistrationNo, @InsurranceNo, @Capacity, @Status, @Lincense, @OwnerName, @MobileNo)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@VehicleName", txtVehicleName.Text);
                    cmd.Parameters.AddWithValue("@RegistrationNo", txtRegistrationNo.Text);
                    cmd.Parameters.AddWithValue("@InsurranceNo", txtInsurranceNo.Text);
                    cmd.Parameters.AddWithValue("@Capacity", txtCapacity.Text);
                    cmd.Parameters.AddWithValue("@Status", txtStatus.Text);
                    cmd.Parameters.AddWithValue("@Lincense", txtlicenseno.Text);
                    cmd.Parameters.AddWithValue("@OwnerName", txtOwnerName.Text);
                    cmd.Parameters.AddWithValue("@MobileNo", txtMobileNo.Text);

                    conn.Open();
                    MessageBox.Show("Vehicle Details saved Successfully");
                    cmd.ExecuteNonQuery();
                    conn.Close();
                    LoadData();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"error{ex}");
            }
        }

        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT * FROM VehicleDetails";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "DELETE FROM VehicleDetails WHERE VehicleName=@VehicleName";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@VehicleName", txtVehicleName.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
