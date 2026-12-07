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
    public partial class Customerpayment : Form
    {
        public Customerpayment()
        {
            InitializeComponent();
            LoadCustomers();
            LoadCustomerPayments();
            cmbcustomer.SelectedIndexChanged += cmbcustomer_SelectedIndexChanged;
            button1.Click += button1_Click;
        }

        private void LoadCustomerPayments()
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT CP.CustomerPaymentId, C.CustomerName, CP.TotalAmount, CP.Date, CP.PaymentStatus " +
                               "FROM CustomerPayment CP " +
                               "INNER JOIN Customer C ON CP.CustomerID = C.CustomerID";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvWorkerPayments.DataSource = dt;
            }
        }

        private void LoadCustomers()
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT CustomerID, CustomerName FROM Customer WHERE IsActive = 1";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbcustomer.DataSource = dt;
                cmbcustomer.DisplayMember = "CustomerName";
                cmbcustomer.ValueMember = "CustomerID";
                cmbcustomer.SelectedIndex = -1;
            }
        }

        private void Customerpayment_Load(object sender, EventArgs e)
        {
        }
        int customerId;
        private void cmbcustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbcustomer.SelectedValue != null && int.TryParse(cmbcustomer.SelectedValue.ToString(), out  customerId))
            {
                CalculateTotalAmount(customerId);
            }
        }

        private void CalculateTotalAmount(int customerId)
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT Credit FROM CustomerLedgers WHERE CustomerID = @CustomerID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);
                conn.Open();
                var result = cmd.ExecuteScalar();
                txttotalAmount.Text = result != DBNull.Value ? result.ToString() : "0.00";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            decimal totalAmount;
            if (cmbcustomer.SelectedValue == null || !int.TryParse(cmbcustomer.SelectedValue.ToString(), out customerId))
            {
                MessageBox.Show("Please select a valid customer.");
                return;
            }

            if (decimal.TryParse(txttotalAmount.Text, out  totalAmount) && totalAmount > 0)
            {
                // Check if the customer has already paid
                if (IsCustomerAlreadyPaid(customerId))
                {
                    MessageBox.Show("This customer has already paid. No further payments allowed.", "Payment Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "INSERT INTO CustomerPayment (CustomerID, TotalAmount, Date, PaymentStatus) " +
                                   "VALUES (@CustomerID, @TotalAmount, @Date, 'Paid')";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);
                    cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                    cmd.Parameters.AddWithValue("@Date", DateTime.Now);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Payment recorded successfully.");
                    LoadCustomerPayments();
                }
            }
            else
            {
                MessageBox.Show("Invalid payment amount.");
            }
        }
            
        

        private bool IsCustomerAlreadyPaid(int customerId)
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT COUNT(*) FROM CustomerPayment WHERE CustomerID = @CustomerID AND PaymentStatus = 'Paid'";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCustomerPayments();
            LoadCustomers();
            MessageBox.Show("Data refreshed successfully.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvWorkerPayments.SelectedRows.Count > 0)
            {
                int paymentId = Convert.ToInt32(dgvWorkerPayments.SelectedRows[0].Cells["CustomerPaymentId"].Value);
                DialogResult result = MessageBox.Show("Are you sure you want to delete this payment?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                    {
                        string query = "DELETE FROM CustomerPayment WHERE CustomerPaymentId = @PaymentId";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@PaymentId", paymentId);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Payment deleted successfully.");
                        LoadCustomerPayments();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a payment to delete.", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGenerateBill_Click(object sender, EventArgs e)
        {

        }
    }
    }

