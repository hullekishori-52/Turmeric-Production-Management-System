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
    public partial class SupplierInvoice : Form
    {
        public SupplierInvoice()
        {
            InitializeComponent();
            LoadSuppliers();
            GenerateInvoiceNumber();
            loaddgv();
        }

        private void loaddgv()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT InvoiceID, InvoiceNumber, SupplierID, PurchaseOrderDetailID, InvoiceDate, TotalAmount, PaidAmount, PaymentStatus FROM SupplierInvoice";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridViewInvoices.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading invoices: " + ex.Message);
            }
        }

        private void GenerateInvoiceNumber()
        {
            try
            {
                txtInvoiceNumber.Text = "INV-" + DateTime.Now.Ticks.ToString().Substring(8);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating invoice number: " + ex.Message);
            }
        }



        private void LoadPurchaseOrders(int supplierId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT PurchaseOrderDetailID FROM PurchaseOrderDetails WHERE SupplierID = @SupplierID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@SupplierID", supplierId);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbPurchaseOrder.DataSource = dt.Rows.Count > 0 ? dt : null;
                    cmbPurchaseOrder.DisplayMember = "PurchaseOrderDetailID";
                    cmbPurchaseOrder.ValueMember = "PurchaseOrderDetailID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading purchase orders: " + ex.Message);
            }
        }

        private void LoadSuppliers()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT SupplierID, firstName FROM Supplier";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    cmbSupplier.DataSource = dt;
                    cmbSupplier.DisplayMember = "firstName";
                    cmbSupplier.ValueMember = "SupplierID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading suppliers: " + ex.Message);
            }
        }

        private void SupplierInvoice_Load(object sender, EventArgs e)
        {


        }

        private void btnGenerateInvoice_Click(object sender, EventArgs e)
        {
            decimal totalAmount;
            decimal paidAmount;
            try
            {
                if (cmbSupplier.SelectedValue == null || cmbPurchaseOrder.SelectedValue == null ||
                    string.IsNullOrWhiteSpace(txtTotalAmount.Text) || string.IsNullOrWhiteSpace(txtPaidAmount.Text) ||
                    cmbPaymentStatus.SelectedItem == null)
                {
                    MessageBox.Show("Please fill in all required fields.");
                    return;
                }

                int supplierId = Convert.ToInt32(cmbSupplier.SelectedValue);
                int purchaseOrderId = Convert.ToInt32(cmbPurchaseOrder.SelectedValue);

                if (!decimal.TryParse(txtTotalAmount.Text, out totalAmount) || !decimal.TryParse(txtPaidAmount.Text, out paidAmount))
                {
                    MessageBox.Show("Invalid amount entered.");
                    return;
                }

                string invoiceNumber = txtInvoiceNumber.Text;
                string paymentStatus = cmbPaymentStatus.SelectedItem.ToString();
                DateTime invoiceDate = dtpInvoiceDate.Value;

                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "INSERT INTO SupplierInvoice (InvoiceNumber, SupplierID, PurchaseOrderDetailID, InvoiceDate, TotalAmount, PaidAmount, PaymentStatus) " +
                                   "VALUES (@InvoiceNumber, @SupplierID, @PurchaseOrderDetailID, @InvoiceDate, @TotalAmount, @PaidAmount, @PaymentStatus)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@InvoiceNumber", invoiceNumber);
                    cmd.Parameters.AddWithValue("@SupplierID", supplierId);
                    cmd.Parameters.AddWithValue("@PurchaseOrderDetailID", purchaseOrderId);
                    cmd.Parameters.AddWithValue("@InvoiceDate", invoiceDate);
                    cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                    cmd.Parameters.AddWithValue("@PaidAmount", paidAmount);
                    cmd.Parameters.AddWithValue("@PaymentStatus", paymentStatus);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Supplier Invoice Generated Successfully!");
                    loaddgv();
                    GenerateInvoiceNumber();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating invoice: " + ex.Message);
            }
        }

        private void cmbSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSupplier.SelectedItem != null)
            {
                try
                {
                    // Ensure we get the correct SupplierID
                    DataRowView drv = cmbSupplier.SelectedItem as DataRowView;
                    if (drv != null)
                    {
                        int supplierId = Convert.ToInt32(drv["SupplierID"]);
                        LoadPurchaseOrders(supplierId);
                    }
                    else
                    {
                        MessageBox.Show("Error: Could not retrieve a valid Supplier ID.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error retrieving supplier ID: " + ex.Message);
                }
            }
        }

    }

}