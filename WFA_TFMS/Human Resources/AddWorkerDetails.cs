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
    public partial class AddWorkerDetails : Form
    {
        public AddWorkerDetails()
        {
            InitializeComponent();
        }

        private void AddWorkerDetails_Load(object sender, EventArgs e)
        {
            LoadWorkerDetails();
        }

        private void LoadWorkerDetails()
        {
            
                try
                {
                    using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                    {
                        string query = "SELECT WorkerID, WorkerName, PhoneNo, Email,  Position, Department, Qualification,address, HireDate, Salary,Status FROM Worker";
                        SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error loading worker details: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
           
        

        private void btnSaveWorkerDetails_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtWorkerContact.Text.Length > 10)
                {
                    MessageBox.Show("Contact number cannot be greater than 10 digits.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string checkQuery = "SELECT COUNT(*) FROM Worker WHERE PhoneNo = @Phone";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@Phone", txtWorkerContact.Text);
                    conn.Open();
                    int count = (int)checkCmd.ExecuteScalar();
                    conn.Close();

                    if (count > 0)
                    {
                        MessageBox.Show("A worker with this contact number already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string query = "INSERT INTO Worker (WorkerName, PhoneNo, Email,  Position, Department, Qualification,address, HireDate, Salary,Status) VALUES (@Name, @Phone, @Email, @Position, @Department, @Qualification,@address, @HireDate, @Salary,@Status)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Name", txtWorkerName.Text);
                    cmd.Parameters.AddWithValue("@Phone", txtWorkerContact.Text);
                    cmd.Parameters.AddWithValue("@Email", tbemail.Text);
                    cmd.Parameters.AddWithValue("@Position", txtWorkerPosition.Text);
                    cmd.Parameters.AddWithValue("@Department", txtWorkerDepartment.Text);
                    cmd.Parameters.AddWithValue("@Qualification", tbqualification.Text);
                    cmd.Parameters.AddWithValue("@address", tbaddress.Text);

                    cmd.Parameters.AddWithValue("@HireDate", dtpdate.Value);
                    cmd.Parameters.AddWithValue("@Salary", Convert.ToDecimal(tbsalary.Text));
                    cmd.Parameters.AddWithValue("@Status", tbstatus.Text);

                    conn.Open();
                  
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Worker Saved Successfully","successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadWorkerDetails();
                    
                }
                
            }
            catch(Exception ex)
            {
                MessageBox.Show("Select Feilds",ex.Message);
            }
           
        }

        private void btnUpdateWorkerDetails_Click(object sender, EventArgs e)
        {

            if (dataGridView1.SelectedRows.Count > 0)
            {
                try
                {
                    if (txtWorkerContact.Text.Length > 10)
                    {
                        MessageBox.Show("Contact number cannot be greater than 10 digits.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                    {
                        string query = "UPDATE Worker SET  WorkerName=@Name, PhoneNo=@Phone,Email=@Email, Position=@Position, Department=@Department, Qualification=@Qualification,address=@address, HireDate=@HireDate, Salary=@Salary,Status=@Status  WHERE WorkerID=@WorkerID";
                        SqlCommand cmd = new SqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("@WorkerID", dataGridView1.SelectedRows[0].Cells["WorkerID"].Value);
                        cmd.Parameters.AddWithValue("@Name", txtWorkerName.Text);
                        cmd.Parameters.AddWithValue("@Phone", txtWorkerContact.Text);
                        cmd.Parameters.AddWithValue("@Email", tbemail.Text);

                        cmd.Parameters.AddWithValue("@Position", txtWorkerPosition.Text);
                        cmd.Parameters.AddWithValue("@Department", txtWorkerDepartment.Text);
                        cmd.Parameters.AddWithValue("@Qualification", tbqualification.Text);
                        cmd.Parameters.AddWithValue("@address", tbaddress.Text);

                        cmd.Parameters.AddWithValue("@HireDate", dtpdate.Value);
                        cmd.Parameters.AddWithValue("@Salary", Convert.ToDecimal(tbsalary.Text));
                        cmd.Parameters.AddWithValue("@Status", tbstatus.Text);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Worker Updated Successfully", "successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadWorkerDetails();
                    }
                   
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Select for updation");
                    MessageBox.Show("Error updating worker details: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnDeleteWorkerDetails_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                    {
                        string query = "DELETE FROM Worker WHERE WorkerID=@WorkerID";
                        SqlCommand cmd = new SqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("@WorkerID", dataGridView1.SelectedRows[0].Cells["WorkerID"].Value);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Worker Deleted Successfully", "successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadWorkerDetails();
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error deleting worker details: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefreshWorkerDetails_Click(object sender, EventArgs e)
        {
            LoadWorkerDetails();
            txtWorkerName.Clear();
            txtWorkerPosition.Clear();
            txtWorkerContact.Clear();
            tbqualification.Clear();
            txtWorkerDepartment.Clear();
            tbsalary.Clear();
            tbaddress.Clear();
            tbemail.Clear();
            tbstatus.Clear();
            MessageBox.Show("Refresh Sucessfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtWorkerName.Text = row.Cells["WorkerName"].Value.ToString();
                txtWorkerContact.Text = row.Cells["PhoneNo"].Value.ToString();
                tbemail.Text = row.Cells["Email"].Value.ToString();

                txtWorkerPosition.Text = row.Cells["Position"].Value.ToString();
                txtWorkerDepartment.Text = row.Cells["Department"].Value.ToString();
                tbqualification.Text = row.Cells["Qualification"].Value.ToString();
                tbaddress.Text = row.Cells["address"].Value.ToString();

                dtpdate.Value = Convert.ToDateTime(row.Cells["HireDate"].Value);
                tbsalary.Text = row.Cells["Salary"].Value.ToString();
                tbstatus.Text = row.Cells["Status"].Value.ToString();

            }
        }
    }
}
