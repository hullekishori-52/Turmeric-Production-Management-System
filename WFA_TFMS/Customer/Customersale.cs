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
    public partial class Customersale : Form
    {
        public Customersale()
        {
            InitializeComponent();
        }

        private void Customersale_Load(object sender, EventArgs e)
        {
            LoadCustomers();
            LoadProducts();
            LoadGridView();
            calculation();

        }

     

        private void calculation()
        {
            //showing in lables
            try
            {
                //view in grid view
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT SUM(Debit) as 'Debit' , SUM(Credit) as 'Credit' , (SUM(Debit) - SUM(Credit)) as 'Balance' FROM CustomerLedgers ";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (conn.State != ConnectionState.Open)
                            conn.Open();

                        SqlDataReader sdr = cmd.ExecuteReader();

                        if (sdr.HasRows)
                        {
                            DataTable dt = new DataTable();
                            dt.Load(sdr);
                            DataRow row = dt.Rows[0];

                            lbltotaldebitamount.Text = "$." + row["Debit".ToString()];
                            lbltotalcreditamount.Text = "$." + row["Credit".ToString()];
                            lblbalance.Text = "$." + row["Balance".ToString()];


                        }
                        else
                        {
                            lbltotaldebitamount.Text = "$.0.00";
                            lbltotalcreditamount.Text = "$.0.00";
                            lblbalance.Text = "$.0.00";
                        }


                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadGridView()
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT cl.LeadgeId, c.CustomerName, p.ProductName, cl.Debit ,cl.credit, cl.CreatedDate FROM CustomerLedgers cl " +
                               "JOIN Customer c ON cl.CustomerID = c.CustomerID " +
                               "JOIN Production p ON cl.ProductionID = p.ProductionID";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable customerOrders = new DataTable();
                adapter.Fill(customerOrders);
                dgvCustomermanage.DataSource = customerOrders;
            }
        }

        private void LoadProducts()
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT ProductionID, ProductName, CAST(Stock AS DECIMAL(18,2)) AS Stock FROM Production";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable products = new DataTable();
                adapter.Fill(products);
                cmbordermaterial.DataSource = products;
                cmbordermaterial.DisplayMember = "ProductName";
                cmbordermaterial.ValueMember = "ProductionID";
            }
        }

        private void LoadCustomers()
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT CustomerID, CustomerName FROM Customer";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable customers = new DataTable();
                adapter.Fill(customers);
                cmbselectcustomer.DataSource = customers;
                cmbselectcustomer.DisplayMember = "CustomerName";
                cmbselectcustomer.ValueMember = "CustomerID";
            }
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            if (cmbselectcustomer.SelectedValue == null || cmbordermaterial.SelectedValue == null)
            {
                MessageBox.Show("Please select a customer and a product.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int customerId = Convert.ToInt32(cmbselectcustomer.SelectedValue);
            int productionId = Convert.ToInt32(cmbordermaterial.SelectedValue);
            decimal quantity = Convert.ToDecimal(tbQuntity.Text);

            string message;
            if (ProcessCustomerOrder(customerId, productionId, quantity, out message))
            {
                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadGridView();
                cmbordermaterial_SelectedIndexChanged(null, null);
            }
            else
            {
                MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
       

        private bool ProcessCustomerOrder(int customerId, int productionId, decimal quantity, out string message)
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    string productQuery = "SELECT ProductName, CAST(Stock AS DECIMAL(18,2)) FROM Production WHERE ProductionID = @ProductionID";
                    SqlCommand productCmd = new SqlCommand(productQuery, conn, transaction);
                    productCmd.Parameters.AddWithValue("@ProductionID", productionId);
                    SqlDataReader reader = productCmd.ExecuteReader();
                    string productName = "Unknown";
                    decimal availableStock = 0;

                    if (reader.Read())
                    {
                        productName = reader["ProductName"].ToString();
                        availableStock = Convert.ToDecimal(reader[1]);
                    }
                    reader.Close();

                    if (availableStock < quantity)
                    {
                        message = "Insufficient stock available.";
                        transaction.Rollback();
                        return false;
                    }

                    string updateStockQuery = "UPDATE Production SET Stock = CAST(Stock AS DECIMAL(18,2)) - @Quantity WHERE ProductionID = @ProductionID";
                    SqlCommand updateStockCmd = new SqlCommand(updateStockQuery, conn, transaction);
                    updateStockCmd.Parameters.AddWithValue("@Quantity", quantity);
                    updateStockCmd.Parameters.AddWithValue("@ProductionID", productionId);
                 


                    updateStockCmd.ExecuteNonQuery();

                    string insertLedgerQuery = @"INSERT INTO CustomerLedgers (Date, Time, CustomerID, Title, Debit, Credit, Notes, CreatedDate, ProductionID)
                                              VALUES (@Date, @Time, @CustomerID, @Title, @Debit, @Credit, @Notes, @CreatedDate, @ProductionID)";
                    SqlCommand ledgerCmd = new SqlCommand(insertLedgerQuery, conn, transaction);
                    ledgerCmd.Parameters.AddWithValue("@Date", DateTime.Now);
                    ledgerCmd.Parameters.AddWithValue("@Time", DateTime.Now.ToString("HH:mm:ss"));
                    ledgerCmd.Parameters.AddWithValue("@CustomerID", customerId);
                    ledgerCmd.Parameters.AddWithValue("@Title", "Product Purchase - " + productName);
                    ledgerCmd.Parameters.AddWithValue("@Debit", Convert.ToDecimal(tbdebitamount.Text));
                    ledgerCmd.Parameters.AddWithValue("@Credit", Convert.ToDecimal(tbcreaditedAmount.Text));
                    ledgerCmd.Parameters.AddWithValue("@Notes", "Product purchased by customer");
                    ledgerCmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
                    ledgerCmd.Parameters.AddWithValue("@ProductionID", productionId);
                    ledgerCmd.ExecuteNonQuery();

                    transaction.Commit();
                    message = "Order processed successfully: " + quantity + " units of " + productName;
                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    message = "Error: " + ex.Message;
                    return false;
                }
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cmbordermaterial_SelectedIndexChanged(object sender, EventArgs e)
        {
            int productionId;
            if (cmbordermaterial.SelectedValue != null && int.TryParse(cmbordermaterial.SelectedValue.ToString(), out  productionId))
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT CAST(Stock AS DECIMAL(18,2)) FROM Production WHERE ProductionID = @ProductionID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ProductionID", productionId);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    txtStock.Text = result != null ? result.ToString() : "0";
                }
            }
        }

        private void numericUpDownQuantity_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
                   }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double a, b, c;
            double.TryParse(tbQuntity.Text,out a);
            double.TryParse(tbRate.Text, out b);
            c = a + b;
            if(c>0)
            {
                tbdebitamount.Text = c.ToString("c").Remove(0, 1);
            }
        }
    }
}