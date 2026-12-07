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
    public partial class RolesResposibilities : Form
    {
        public RolesResposibilities()
        {
            InitializeComponent();
            LoadRoles();
            LoadCustomers();
            loadworkerDetails();
            LoadWorkers();

            LoadRolesAssignments();
        }

      

        private void loadworkerDetails()
        {
            using (SqlConnection con = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT * FROM Worker";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvWorker.DataSource = dt;
            }
        }

        private void LoadCustomers()
        {
            using (SqlConnection con = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT CustomerID, CustomerName FROM Customer";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbCustomerName.DataSource = dt;
                cmbCustomerName.DisplayMember = "CustomerName";
                cmbCustomerName.ValueMember = "CustomerID";
            }
        }

        private void LoadRoles()
        {
            using (SqlConnection con = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT RoleID, Role FROM Roles";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbRole.DataSource = dt;
                cmbRole.DisplayMember = "Role";
                cmbRole.ValueMember = "RoleID";
            }
        }

        private void LoadRolesAssignments()
        {
            using (SqlConnection con = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT * FROM WorkerRoleAssignments";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvassignrolesandresposibilities.DataSource = dt;
            }
        }

        private void LoadWorkers()
        {
            using (SqlConnection con = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT WorkerID, WorkerName FROM Worker";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbEmployee.DataSource = dt;
                cmbEmployee.DisplayMember = "WorkerName";
                cmbEmployee.ValueMember = "WorkerID";
            }
        }

        private void RolesResposibilities_Load(object sender, EventArgs e)
        {

            cmbCustomerName.SelectedIndex = -1;
            cmbEmployee.SelectedIndex = -1;
            cmbRole.SelectedIndex = -1;
            
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    con.Open();
                    SqlTransaction transaction = con.BeginTransaction(); // Start transaction

                    try
                    {
                        // Insert into WorkerRoleAssignments table
                        string insertQuery = "INSERT INTO WorkerRoleAssignments (WorkerID, RoleID, Responsibilities, CustomerID, StartDate, EndDate) " +
                                             "VALUES (@WorkerID, @RoleID, @Responsibilities, @CustomerID, @StartDate, @EndDate)";
                        using (SqlCommand cmd = new SqlCommand(insertQuery, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@WorkerID", cmbEmployee.SelectedValue);
                            cmd.Parameters.AddWithValue("@RoleID", cmbRole.SelectedValue);
                            cmd.Parameters.AddWithValue("@Responsibilities", tbresponsivilities.Text);
                            cmd.Parameters.AddWithValue("@CustomerID", cmbCustomerName.SelectedValue);
                            cmd.Parameters.AddWithValue("@StartDate", dtpstartdate.Value);
                            cmd.Parameters.AddWithValue("@EndDate", dtpenddate.Value);
                            cmd.ExecuteNonQuery();
                        }

                        // Update the Worker table with the assigned role
                        string updateWorkerQuery = "UPDATE Worker SET Role = (SELECT Role FROM Roles WHERE RoleID = @RoleID) WHERE WorkerID = @WorkerID";
                        using (SqlCommand cmd = new SqlCommand(updateWorkerQuery, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@WorkerID", cmbEmployee.SelectedValue);
                            cmd.Parameters.AddWithValue("@RoleID", cmbRole.SelectedValue);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit(); // Commit transaction if both queries succeed
                        MessageBox.Show("Role Assigned Successfully and Updated in Worker Table");

                        LoadRolesAssignments();
                        loadworkerDetails();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback(); // Rollback transaction in case of failure
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {

        }

        private void btnclosescreen_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void btnrefresh_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
