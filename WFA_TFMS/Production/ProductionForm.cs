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
    public partial class ProductionForm : Form
    {
        int materialID;
        int stock;
        int quantity;
        public ProductionForm()
        {
            InitializeComponent();
            LoadWorkers();
            loadstatus();
            LoadRawMaterials();
            loadDgv();

        }

        private void loadDgv()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT ProductionID, WorkerID, RawMaterialID, ProductName, Quantity, StartDate, EndDate, StatusID, Price, Stock FROM Production";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading production data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void loadstatus()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT StatusID, StatusName FROM StatusTable";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbstatus.DataSource = dt;
                    cmbstatus.DisplayMember = "StatusName";
                    cmbstatus.ValueMember = "StatusID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading raw materials: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRawMaterials()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT RawMaterialID, MaterialName, Stock FROM RawMaterials";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbRawMaterial.DataSource = dt;
                    cmbRawMaterial.DisplayMember = "MaterialName";
                    cmbRawMaterial.ValueMember = "RawMaterialID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading raw materials: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadWorkers()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT WorkerID, WorkerName FROM Worker";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbWorker.DataSource = dt;
                    cmbWorker.DisplayMember = "WorkerName";
                    cmbWorker.ValueMember = "WorkerID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading workers: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ProductionForm_Load(object sender, EventArgs e)
        {
            cmbRawMaterial.SelectedIndex = -1;
            cmbWorker.SelectedIndex = -1;
        }

        private void cmbRawMaterial_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbRawMaterial.SelectedValue != null && int.TryParse(cmbRawMaterial.SelectedValue.ToString(), out  materialID))
                {
                    using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                    {
                        conn.Open();
                        string query = "SELECT Stock FROM RawMaterials WHERE RawMaterialID = @RawMaterialID";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@RawMaterialID", materialID);
                        object stockResult = cmd.ExecuteScalar();
                        txtStock.Text = stockResult != DBNull.Value ? stockResult.ToString() : "0";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving stock: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCheckStock_Click(object sender, EventArgs e)
        {
            try
            {
                if (int.TryParse(txtStock.Text, out  stock) && int.TryParse(txtQuantity.Text, out  quantity))
                {
                    if (quantity > stock)
                    {
                        MessageBox.Show("Stock is low. Please order more raw materials.", "Low Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("Stock is sufficient for production.", "Stock Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error checking stock: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            try
            {
                if (cmbWorker.SelectedValue == null || cmbRawMaterial.SelectedValue == null || string.IsNullOrEmpty(txtProductName.Text) || string.IsNullOrEmpty(txtQuantity.Text))
                {
                    MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int workerID = Convert.ToInt32(cmbWorker.SelectedValue);
                int materialID = Convert.ToInt32(cmbRawMaterial.SelectedValue);
                int status = Convert.ToInt32(cmbstatus.SelectedValue);

                string productName = txtProductName.Text;
                int quantity = Convert.ToInt32(txtQuantity.Text);
                DateTime startTime = dtpStartTime.Value;
                DateTime endTime = dtpEndTime.Value;
                int stockk = Convert.ToInt32(tbnewstock.Text);

                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();

                    SqlCommand stockCmd = new SqlCommand("SELECT Stock FROM RawMaterials WHERE RawMaterialID = @RawMaterialID", conn);
                    stockCmd.Parameters.AddWithValue("@RawMaterialID", materialID);

                    object stockResult = stockCmd.ExecuteScalar();
                    int stock = stockResult != DBNull.Value ? Convert.ToInt32(stockResult) : 0;

                    if (quantity > stock)
                    {
                        MessageBox.Show("Not enough stock available. Please order more raw materials.", "Stock Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string insertQuery = "INSERT INTO Production (WorkerID, RawMaterialID, ProductName, Quantity, StartDate, EndDate,StatusID,price,Stock) VALUES (@WorkerID, @RawMaterialID, @ProductName, @Quantity, @StartTime, @EndTime,@StatusID,@price, @Stock); SELECT SCOPE_IDENTITY();";
                    SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@WorkerID", workerID);
                    insertCmd.Parameters.AddWithValue("@RawMaterialID", materialID);
                    insertCmd.Parameters.AddWithValue("@ProductName", productName);
                    insertCmd.Parameters.AddWithValue("@price", Convert.ToDecimal(tbprice.Text));

                    insertCmd.Parameters.AddWithValue("@Quantity", quantity);
                    insertCmd.Parameters.AddWithValue("@StartTime", startTime);
                    insertCmd.Parameters.AddWithValue("@EndTime", endTime);
                    insertCmd.Parameters.AddWithValue("@StatusID", status);

                    insertCmd.Parameters.AddWithValue("@Stock", stockk);
                    int productionID = Convert.ToInt32(insertCmd.ExecuteScalar());

                    string updateStockQuery = "UPDATE RawMaterials SET Stock = Stock - @Quantity WHERE RawMaterialID = @RawMaterialID";
                    SqlCommand updateStockCmd = new SqlCommand(updateStockQuery, conn);
                    updateStockCmd.Parameters.AddWithValue("@Quantity", quantity);
                    updateStockCmd.Parameters.AddWithValue("@RawMaterialID", materialID);
                    updateStockCmd.ExecuteNonQuery();

                    MessageBox.Show("Production successfully recorded and stock updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving production record: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    
    

        private void btnOrderMateril_Click(object sender, EventArgs e)
        {
            PlaceRawMaterialOrderForm p = new PlaceRawMaterialOrderForm();
            p.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                cmbWorker.SelectedValue = row.Cells["WorkerID"].Value;
                cmbRawMaterial.SelectedValue = row.Cells["RawMaterialID"].Value;
                txtProductName.Text = row.Cells["ProductName"].Value.ToString();
                txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
                dtpStartTime.Value = Convert.ToDateTime(row.Cells["StartDate"].Value);
                dtpEndTime.Value = Convert.ToDateTime(row.Cells["EndDate"].Value);
                cmbstatus.SelectedValue = row.Cells["StatusID"].Value;
                tbprice.Text = row.Cells["Price"].Value.ToString();
                tbnewstock.Text = row.Cells["Stock"].Value.ToString();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Production WHERE ProductionID=@ProductionID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ProductionID", dataGridView1.SelectedRows[0].Cells["ProductionID"].Value);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record deleted successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadDgv();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting record: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();
                    string query = "UPDATE Production SET WorkerID=@WorkerID, RawMaterialID=@RawMaterialID, ProductName=@ProductName, Quantity=@Quantity, StartDate=@StartDate, EndDate=@EndDate, StatusID=@StatusID, Price=@Price, Stock=@Stock WHERE ProductionID=@ProductionID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ProductionID", dataGridView1.SelectedRows[0].Cells["ProductionID"].Value);
                    cmd.Parameters.AddWithValue("@WorkerID", cmbWorker.SelectedValue);
                    cmd.Parameters.AddWithValue("@RawMaterialID", cmbRawMaterial.SelectedValue);
                    cmd.Parameters.AddWithValue("@ProductName", txtProductName.Text);
                    cmd.Parameters.AddWithValue("@Quantity", int.Parse(txtQuantity.Text));
                    cmd.Parameters.AddWithValue("@StartDate", dtpStartTime.Value);
                    cmd.Parameters.AddWithValue("@EndDate", dtpEndTime.Value);
                    cmd.Parameters.AddWithValue("@StatusID", cmbstatus.SelectedValue);
                    cmd.Parameters.AddWithValue("@Price", decimal.Parse(tbprice.Text));
                    cmd.Parameters.AddWithValue("@Stock", int.Parse(tbnewstock.Text));
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record updated successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadDgv();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating record: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            loadDgv();
            cmbWorker.SelectedIndex = -1;
            cmbRawMaterial.SelectedIndex = -1;
            cmbstatus.SelectedIndex = -1;
            txtProductName.Clear();
            txtQuantity.Clear();
            tbprice.Clear();
            tbnewstock.Clear();
            dtpStartTime.Value = DateTime.Now;
            dtpEndTime.Value = DateTime.Now;
            MessageBox.Show("Data refreshed successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
    }
