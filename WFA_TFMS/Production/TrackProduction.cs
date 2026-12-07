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
    public partial class TrackProduction : Form
    {

        public TrackProduction()
        {
            InitializeComponent();
            LoadProducts();
            LoadWorkers();


        }

        private void LoadWorkers()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT WorkerID, WorkerName FROM Worker";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbWorker.DataSource = dt;
                    cmbWorker.DisplayMember = "WorkerName";
                    cmbWorker.ValueMember = "WorkerID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading workers: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProducts()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT DISTINCT ProductName FROM Production";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbProduct.DataSource = dt;
                    cmbProduct.DisplayMember = "ProductName";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TrackProductionProgressForm_Load(object sender, EventArgs e)
        {
           
        }

        

        private void cmbProductionSchedules_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void btnUpdateProgress_Click(object sender, EventArgs e)
        {
             }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void TrackProduction_Load(object sender, EventArgs e)
        {

        }

      
        private void LoadScheduleDetails(int assignmentID)
        {
           
        }

        private void btnUpdateProgress_Click_1(object sender, EventArgs e)
        {
           
        }

        private void UpdateProgressInDatabase(int assignmentID, int progressValue)
        {
           
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT WorkerID, StartDate, EndDate, StatusID FROM Production WHERE ProductName = @ProductName";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ProductName", cmbProduct.Text);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        int workerID = Convert.ToInt32(reader["WorkerID"]);
                        dtpStartDate.Value = Convert.ToDateTime(reader["StartDate"]);
                        dtpEndDate.Value = reader["EndDate"] != DBNull.Value ? Convert.ToDateTime(reader["EndDate"]) : DateTime.Now;
                        int statusID = Convert.ToInt32(reader["StatusID"]);
                        cmbWorker.SelectedValue = workerID;
                        
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving production details: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

     

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT ProductName, WorkerID, StartDate, EndDate, StatusID FROM Production WHERE ProductName = @ProductName";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ProductName", cmbProduct.Text);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvProductionProgress.DataSource = dt;
                    MessageBox.Show("Product Tracked Sucessfully", "SuccessFully Filterd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading production data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        

        

        private void TrackProduction_Load_1(object sender, EventArgs e)
        {
            lodadatagridview();
            cmbProduct.SelectedIndex = -1;
            cmbWorker.SelectedIndex = -1;
        }

        private void lodadatagridview()
        {

            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT ProductName, WorkerID, StartDate, EndDate, StatusID FROM Production";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvProductionProgress.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading production data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
