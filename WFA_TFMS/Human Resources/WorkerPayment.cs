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
    public partial class WorkerPayment : Form
    {
        public WorkerPayment()
        {
            InitializeComponent();
           
            LoadWorkerPayments();
            LoadWorkers();
        }

        private void LoadWorkers()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT WorkerID, WorkerName, Salary FROM Worker";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        cmbWorker.Items.Clear();
                        while (reader.Read())
                        {
                            cmbWorker.Items.Add(new ComboBoxItem(
                                reader["WorkerName"].ToString(),
                                Convert.ToInt32(reader["WorkerID"]),
                                Convert.ToDecimal(reader["Salary"])
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading workers: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsSalaryPaidForCurrentMonth(int workerID)
        {
            bool isPaid = false;
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM WorkerPayment WHERE WorkerID = @WorkerID AND PaymentStatus = 'Paid' AND MONTH(PaymentDate) = @Month AND YEAR(PaymentDate) = @Year";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@WorkerID", workerID);
                        cmd.Parameters.AddWithValue("@Month", DateTime.Now.Month);
                        cmd.Parameters.AddWithValue("@Year", DateTime.Now.Year);
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        isPaid = count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking payment status: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return isPaid;
        }

        private void LoadWorkerPayments()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            wp.PaymentID, 
                            w.WorkerName, 
                            wp.SalaryAmount, 
                            wp.PaymentDate, 
                            wp.PaymentStatus 
                        FROM WorkerPayment wp
                        INNER JOIN Worker w ON wp.WorkerID = w.WorkerID";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvWorkerPayments.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading payments: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WorkerPayment_Load(object sender, EventArgs e)
        {

        }

        private void btnGenerateBill_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbWorker.SelectedItem == null)
                {
                    MessageBox.Show("Please select a worker.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                ComboBoxItem selectedWorker = cmbWorker.SelectedItem as ComboBoxItem;
                if (selectedWorker == null)
                {
                    MessageBox.Show("Invalid worker selection.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int workerID = selectedWorker.Value;

                // Check if worker has already been paid for current month.
                if (IsSalaryPaidForCurrentMonth(workerID))
                {
                    MessageBox.Show("Worker has already been paid this month!", "Duplicate Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal salaryAmount = Convert.ToDecimal(txtSalaryAmount.Text);
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO WorkerPayment (WorkerID, SalaryAmount, PaymentDate, PaymentStatus) 
                        VALUES (@WorkerID, @SalaryAmount, @PaymentDate, 'Pending')";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@WorkerID", workerID);
                        cmd.Parameters.AddWithValue("@SalaryAmount", salaryAmount);
                        cmd.Parameters.AddWithValue("@PaymentDate", dtpPaymentDate.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Salary bill generated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadWorkerPayments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating bill: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvWorkerPayments.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a payment record to update.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int paymentID = Convert.ToInt32(dgvWorkerPayments.SelectedRows[0].Cells["PaymentID"].Value);
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();
                    string query = "UPDATE WorkerPayment SET PaymentStatus = 'Paid', PaymentDate = @PaymentDate WHERE PaymentID = @PaymentID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@PaymentID", paymentID);
                        cmd.Parameters.AddWithValue("@PaymentDate", DateTime.Now);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Salary marked as Paid!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadWorkerPayments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating salary status: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void cmbWorker_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ComboBoxItem selectedWorker = cmbWorker.SelectedItem as ComboBoxItem;
                if (selectedWorker != null)
                {
                    txtSalaryAmount.Text = selectedWorker.Salary.ToString("F2");
                }
                else
                {
                    txtSalaryAmount.Text = "0.00";
                }
                dtpPaymentDate.Value = DateTime.Now;
                txtStatus.Text = "Pending";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in worker selection: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void dgvWorkerPayments_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dgvWorkerPayments.Rows[e.RowIndex];
                    // Use PaymentID since that is the primary key in WorkerPayment table.
                    string workerName = row.Cells["WorkerName"].Value?.ToString();
                    cmbWorker.SelectedIndex = cmbWorker.FindStringExact(workerName);
                    txtSalaryAmount.Text = row.Cells["SalaryAmount"].Value?.ToString();
                    if (row.Cells["PaymentDate"].Value != DBNull.Value)
                        dtpPaymentDate.Value = Convert.ToDateTime(row.Cells["PaymentDate"].Value);
                    else
                        dtpPaymentDate.Value = DateTime.Now;
                    txtStatus.Text = row.Cells["PaymentStatus"].Value?.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {

        }
    }
}

// Helper class for ComboBox items
public class ComboBoxItem
{
    private string v1;
    private int v2;

    public string Text { get; set; }
    public int Value { get; set; }
    public decimal Salary { get; set; }

    public ComboBoxItem(string text, int value, decimal salary)
    {
        Text = text;
        Value = value;
        Salary = salary;
    }

    public ComboBoxItem(string v1, int v2)
    {
        this.v1 = v1;
        this.v2 = v2;
    }

    public override string ToString() => Text;
}


