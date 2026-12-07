using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WFA_TFMS
{
    public partial class PlanProductScheduleForm : Form
    {
        public PlanProductScheduleForm()
        {
            InitializeComponent();
            LoadWorkeIDs();
            loadStatus();

            
        }

        private void loadStatus()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT WorkerID, StartDate, EndDate FROM WorkerRoleAssignments";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbWorkerID.DisplayMember = "WorkerID";
                    cmbWorkerID.ValueMember = "WorkerID";
                    cmbWorkerID.DataSource = dt;
                }
                SetDefaultDates();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading worker IDs: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadWorkeIDs()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT WorkerID, StartDate, EndDate FROM WorkerRoleAssignments";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbWorkerID.DisplayMember = "WorkerID";
                    cmbWorkerID.ValueMember = "WorkerID";
                    cmbWorkerID.DataSource = dt;
                }
                SetDefaultDates();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading worker IDs: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetDefaultDates()
        {
            try
            {
                if (cmbWorkerID.SelectedValue != null)
                {
                    using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                    {
                        string query = "SELECT StartDate, EndDate FROM WorkerRoleAssignments WHERE WorkerID = @WorkerID";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@WorkerID", cmbWorkerID.SelectedValue);
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            dtpAssignmentDate.Value = Convert.ToDateTime(reader["StartDate"]);
                            dtpCompletionDate.Value = Convert.ToDateTime(reader["EndDate"]);
                        }
                        conn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error setting default dates: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PlanProductScheduleForm_Load_1(object sender, EventArgs e)
        {
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int workerID = Convert.ToInt32(cmbWorkerID.SelectedValue);
                string taskDescription = txtTaskDescription.Text;
                DateTime assignmentDate = dtpAssignmentDate.Value;
                DateTime completionDate = dtpCompletionDate.Value;

                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "INSERT INTO ProductionAssignment ( WorkerID, TaskDescription, AssignmentDate, CompletionDate) " +
                                   "VALUES ( @WorkerID, @TaskDescription, @AssignmentDate, @CompletionDate)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@WorkerID", workerID);
                    cmd.Parameters.AddWithValue("@TaskDescription", taskDescription);
                    cmd.Parameters.AddWithValue("@AssignmentDate", assignmentDate);
                    cmd.Parameters.AddWithValue("@CompletionDate", completionDate);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
                MessageBox.Show("Assignment Saved Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving assignment: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbProductionID_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void showCustomerOrderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddWorkerDetails aw = new AddWorkerDetails();
        }

        private void showProductionScheduleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            productScheduleshow p = new productScheduleshow();
            p.Show();
        }

        private void cmbWorkerID_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetDefaultDates();
        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
       
 }