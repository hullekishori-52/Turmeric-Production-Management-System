using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WFA_TFMS
{
    public partial class SupplierPayment : Form
    {
        public SupplierPayment()
        {
            InitializeComponent();
            LoadSuppliers();
            LoadPendingPayments();
            LoadDataGridView();
        }

        private void LoadDataGridView()
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT * FROM SupplierPayment";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewTransactions.DataSource = dt;
            }
        }

        private void LoadPendingPayments()
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT sp.SupplierpayID, s.FirstName, sp.TotalAmount, sp.Date, sp.PaymentStatus " +
                               "FROM SupplierPayment sp JOIN Supplier s ON sp.SupplierID = s.SupplierID " +
                               "WHERE sp.PaymentStatus = 'Pending'";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewTransactions.DataSource = dt;
            }
        }

        private void LoadSuppliers()
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT SupplierID, FirstName FROM Supplier";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbSuppliers.DisplayMember = "FirstName";
                cmbSuppliers.ValueMember = "SupplierID";
                cmbSuppliers.DataSource = dt;
            }
        }

        private void SupplierPayment_Load(object sender, EventArgs e)
        {
            LoadDataGridView();
            cmbselectorderdetails.SelectedIndex = -1;
            cmbSuppliers.SelectedIndex = -1;
        }

        private void buttonGenerateBill_Click(object sender, EventArgs e)
        {
            decimal totalAmount;
            decimal gst;
            if (decimal.TryParse(txtTotalAmount.Text, out totalAmount) &&
                decimal.TryParse(textBoxGST.Text, out gst))
            {
                decimal finalAmount = totalAmount + (totalAmount * gst / 100);
                textBoxFinalAmount.Text = finalAmount.ToString("F2");
            }
            else
            {
                MessageBox.Show("Please enter valid GST amounts.");
            }
        }

        private void buttonSaveBill_Click(object sender, EventArgs e)
        {
          
        }

        private void MarkAsPaid(int supplierPayID)
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                conn.Open();
                string query = "UPDATE SupplierPayment SET PaymentStatus = 'Paid' WHERE SupplierpayID = @SupplierpayID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SupplierpayID", supplierPayID);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Payment marked as Paid.");
                LoadPendingPayments();
            }
        }

        private void cmbSuppliers_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            
                if (cmbSuppliers.SelectedValue != null)
                {
                    try
                    {
                        using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                        {
                            conn.Open();
                            string query = "SELECT InvoiceID, TotalAmount FROM SupplierInvoice WHERE SupplierID = @SupplierID";
                            SqlCommand cmd = new SqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@SupplierID", cmbSuppliers.SelectedValue);
                            
                            SqlDataAdapter da = new SqlDataAdapter(cmd);
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            cmbselectorderdetails.DisplayMember = "InvoiceID";
                            cmbselectorderdetails.ValueMember = "InvoiceID";

                            cmbselectorderdetails.DataSource = dt;
                            cmbselectorderdetails.SelectedIndex = -1;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error retrieving invoices: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            
        }

        private void cmbselectorderdetails_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (cmbselectorderdetails.SelectedValue != null)
            //{
            //    try
            //    {
            //        using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            //        {
            //            conn.Open();
            //            string query = "SELECT  TotalAmount FROM SupplierInvoice WHERE InvoiceID = @InvoiceID";
            //            SqlCommand cmd = new SqlCommand(query, conn);
            //            cmd.Parameters.AddWithValue("@InvoiceID", cmbselectorderdetails.SelectedValue);

            //            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //            DataTable dt = new DataTable();
            //            da.Fill(dt);
            //            // cmbselectorderdetails.DisplayMember = "InvoiceID";
            //            //  cmbselectorderdetails.ValueMember = "InvoiceID";
            //            textBoxTotalAmount.Text = "";
            //            cmbselectorderdetails.DataSource = dt;
            //            cmbselectorderdetails.SelectedIndex = -1;
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show("Error retrieving invoices: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }
            int InvoiceID;
            if (cmbselectorderdetails.SelectedValue != null && int.TryParse(cmbselectorderdetails.SelectedValue.ToString(), out InvoiceID))
            {
                CalculateTotalAmount(InvoiceID);
            }
        }

        private void CalculateTotalAmount(object InvoiceID)
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT PaidAmount FROM SupplierInvoice WHERE InvoiceID = @InvoiceID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@InvoiceID", InvoiceID);
                conn.Open();
                var result = cmd.ExecuteScalar();
                txtTotalAmount.Text = result != DBNull.Value ? result.ToString() : "0.00";
            }
        }

        private void buttonSaveBill_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (cmbSuppliers.SelectedValue == null || string.IsNullOrEmpty(textBoxFinalAmount.Text))
                {
                    MessageBox.Show("Please select a supplier and enter the amount.");
                    return;
                }
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO SupplierPayment (SupplierID, InvoiceID, TotalAmount, Date, PaymentStatus) " +
                                   "VALUES (@SupplierID, @InvoiceID, @TotalAmount, @Date, @PaymentStatus)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@SupplierID", cmbSuppliers.SelectedValue);
                    cmd.Parameters.AddWithValue("@InvoiceID", cmbselectorderdetails.SelectedValue);
                    cmd.Parameters.AddWithValue("@TotalAmount", Convert.ToDecimal(textBoxFinalAmount.Text));
                    cmd.Parameters.AddWithValue("@Date", DateTime.Now);
                    cmd.Parameters.AddWithValue("@PaymentStatus", tbpay.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Payment record saved.");
                    LoadDataGridView();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
    }

