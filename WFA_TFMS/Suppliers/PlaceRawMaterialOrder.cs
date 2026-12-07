using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WFA_TFMS
{
    public partial class PlaceRawMaterialOrderForm : Form
    {
        public PlaceRawMaterialOrderForm()
        {
            InitializeComponent();
            LoadLowStockRawMaterials();
            LoadOrders();
            loadSupplier();

        }

        private void loadSupplier()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT SupplierID, FirstName + ' ' + LastName AS SupplierName FROM Supplier";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    cmbSuppliers.DataSource = dt;
                    cmbSuppliers.DisplayMember = "SupplierName";
                    cmbSuppliers.ValueMember = "SupplierID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading suppliers: " + ex.Message);
            }
        }

        private void LoadOrders()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT po.PurchaseOrderID, po.SupplierID, s.FirstName + ' ' + s.LastName AS SupplierName, po.OrderDate, pod.RawMaterialID, rm.MaterialName, pod.Quantity, pod.UnitPrice, (pod.Quantity * pod.UnitPrice) AS TotalAmount FROM PurchaseOrders po JOIN Supplier s ON po.SupplierID = s.SupplierID JOIN PurchaseOrderDetails pod ON po.PurchaseOrderID = pod.PurchaseOrderID JOIN RawMaterials rm ON pod.RawMaterialID = rm.RawMaterialID";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvplaceorder.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading orders: " + ex.Message);
            }
        }

        private void LoadLowStockRawMaterials()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT RawMaterialID, MaterialName FROM RawMaterials ";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    cmbRawMaterials.DataSource = dt;
                    cmbRawMaterials.DisplayMember = "MaterialName";
                    cmbRawMaterials.ValueMember = "RawMaterialID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading raw materials: " + ex.Message);
            }
        }

        private void PlaceRawMaterialOrderForm_Load(object sender, EventArgs e)
        {
            cmbSuppliers.SelectedIndex = -1;
            cmbRawMaterials.SelectedIndex = -1;
        }
        

        private void buttonPlaceOrder_Click(object sender, EventArgs e)
        {
           
        }

       
        private void btnplaceorder_Click(object sender, EventArgs e)
        {

        }

        private void btnupdateorder_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvplaceorder.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select an order to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();
                    string updateQuery = "UPDATE PurchaseOrderDetails SET Quantity = @Quantity, UnitPrice = @UnitPrice WHERE PurchaseOrderID = @PurchaseOrderID AND RawMaterialID = @RawMaterialID";
                    SqlCommand cmd = new SqlCommand(updateQuery, conn);
                    cmd.Parameters.AddWithValue("@Quantity", Convert.ToDecimal(tbQuantity.Text));
                    cmd.Parameters.AddWithValue("@UnitPrice", Convert.ToDecimal(tbpriceperunit.Text));
                    cmd.Parameters.AddWithValue("@PurchaseOrderID", Convert.ToInt32(orderIdTextBox.Text));
                    cmd.Parameters.AddWithValue("@RawMaterialID", cmbRawMaterials.SelectedValue);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Order updated successfully.");
                    LoadOrders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating order: " + ex.Message);
            }
        }

        private void btndeleteorder_Click(object sender, EventArgs e)
        {
           try
            {
                if (dgvplaceorder.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select an order to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();
                    string deleteQuery = "DELETE FROM PurchaseOrderDetails WHERE PurchaseOrderID = @PurchaseOrderID ";
                    SqlCommand cmd = new SqlCommand(deleteQuery, conn);
                    cmd.Parameters.AddWithValue("@PurchaseOrderID", Convert.ToInt32(orderIdTextBox.Text));
                  //  cmd.Parameters.AddWithValue("@RawMaterialID", cmbRawMaterials.SelectedValue);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Order deleted successfully.");
                    LoadOrders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting order: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            cmbRawMaterials.SelectedIndex = -1;
            cmbSuppliers.SelectedIndex = -1;
            //textBoxQuantity.Text = "0";
            tbpriceperunit.Clear();
            orderIdTextBox.Clear();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void buttonPlaceOrder_Click_1(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    string insertOrderQuery = "INSERT INTO PurchaseOrders (SupplierID, OrderDate, TotalAmount) OUTPUT INSERTED.PurchaseOrderID VALUES (@SupplierID, GETDATE(), @TotalAmount)";
                    SqlCommand cmd = new SqlCommand(insertOrderQuery, conn, transaction);
                    cmd.Parameters.AddWithValue("@SupplierID", cmbSuppliers.SelectedValue);
                    cmd.Parameters.AddWithValue("@TotalAmount", Convert.ToDecimal(tbTotalAmount.Text));

                    int purchaseOrderId = (int)cmd.ExecuteScalar();

                    string insertDetailsQuery = "INSERT INTO PurchaseOrderDetails (PurchaseOrderID,SupplierID, RawMaterialID, Quantity, UnitPrice) VALUES (@PurchaseOrderID,@SupplierID, @RawMaterialID, @Quantity, @UnitPrice)";
                    cmd = new SqlCommand(insertDetailsQuery, conn, transaction);
                    cmd.Parameters.AddWithValue("@PurchaseOrderID", purchaseOrderId);
                    cmd.Parameters.AddWithValue("@SupplierID", cmbSuppliers.SelectedValue);
                    cmd.Parameters.AddWithValue("@RawMaterialID", cmbRawMaterials.SelectedValue);

                    cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32(tbQuantity.Text));
                    cmd.Parameters.AddWithValue("@UnitPrice", Convert.ToDecimal(tbpriceperunit.Text));
                    cmd.ExecuteNonQuery();

                    string updateStockQuery = "UPDATE RawMaterials SET Stock = Stock + @Quantity WHERE RawMaterialID = @RawMaterialID";
                    cmd = new SqlCommand(updateStockQuery, conn, transaction);
                    cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32(tbQuantity.Text));
                    cmd.Parameters.AddWithValue("@RawMaterialID", cmbRawMaterials.SelectedValue);
                    cmd.ExecuteNonQuery();

                    transaction.Commit();
                    MessageBox.Show("Order placed successfully and stock updated.");
                    LoadLowStockRawMaterials();
                    LoadOrders();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error placing order: " + ex.Message);
                }
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            double a, b, c;
            double.TryParse(tbQuantity.Text, out a);
            double.TryParse(tbpriceperunit.Text, out b);
            c = a + b;
            if(c>0)
            {
                tbTotalAmount.Text = c.ToString("c").Remove(0, 1);
            }

        }
    }
    }

