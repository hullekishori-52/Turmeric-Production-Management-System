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
    public partial class Invoiceform2 : Form
    {
        public object productionId { get; private set; }

        public Invoiceform2()
        {
            InitializeComponent();
            LoadInvoiceData();
            LoadCustomers();
            LoadProducts();

        }

        private void LoadInvoiceData()
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT InvoiceID, CustomerName, ProductName, TotalAmount, GST, Discount, GrandTotal, PaymentStatus " +
                               "FROM Invoice INNER JOIN Customer ON Invoice.CustomerID = Customer.CustomerID " +
                               "INNER JOIN Production ON Invoice.ProductionID = Production.ProductionID";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridViewInvoice.DataSource = dt;
            }
        }

        private void LoadProducts()
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
               
                    string query = "SELECT ProductionID, ProductName, price FROM Production";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    cmbProduct.DataSource = dt;
                    cmbProduct.DisplayMember = "ProductName";
                    cmbProduct.ValueMember = "ProductionID";
                }
            }

        private decimal GetProductPrice()
        {
            int productionId;
            if (cmbProduct.SelectedValue == null || !int.TryParse(cmbProduct.SelectedValue.ToString(), out productionId))
                return 0;

            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT price FROM Production WHERE ProductionID = @ProductionID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProductionID", productionId);
                conn.Open();
                object result = cmd.ExecuteScalar();
                conn.Close();
                return result != null ? Convert.ToDecimal(result) : 0;
            }
        }


        private void LoadCustomers()
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT CustomerID, CustomerName FROM Customer";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                cmbCustomer.DataSource = dt;
                cmbCustomer.DisplayMember = "CustomerName";
                cmbCustomer.ValueMember = "CustomerID";
            }
        }

        private void Invoiceform2_Load(object sender, EventArgs e)
        {
            LoadInvoiceData();

        }

        private void btnGenerateInvoice_Click(object sender, EventArgs e)
        {
            try
            {
                int customerId = Convert.ToInt32(cmbCustomer.SelectedValue);
                int productionId = Convert.ToInt32(cmbProduct.SelectedValue);
                decimal productPrice = GetProductPrice();
                int quantity = Convert.ToInt32(numQuantity.Value);
                decimal totalAmount = productPrice * quantity;
                decimal gst = numGST.Value;
                decimal discount = numDiscount.Value;
                string paymentStatus = txtPaymentStatus.Text;

                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "INSERT INTO Invoice (CustomerID, ProductionID, TotalAmount, GST, Discount, PaymentStatus) " +
                                   "VALUES (@CustomerID, @ProductionID, @TotalAmount, @GST, @Discount, @PaymentStatus)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);
                    cmd.Parameters.AddWithValue("@ProductionID", productionId);
                    cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                    cmd.Parameters.AddWithValue("@GST", gst);
                    cmd.Parameters.AddWithValue("@Discount", discount);
                    cmd.Parameters.AddWithValue("@PaymentStatus", paymentStatus);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Invoice generated successfully!");
                    LoadInvoiceData();

                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            }
        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex != -1)
            {
                txtPrice.Text = GetProductPrice().ToString("F2");
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
