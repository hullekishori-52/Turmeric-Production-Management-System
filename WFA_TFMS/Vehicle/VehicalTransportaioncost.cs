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
    public partial class VehicalTransportaioncost : Form
    {

      //  public string transportID { get; private set; }


        public VehicalTransportaioncost()
        {
            InitializeComponent();
           
        }

      
        private void VehicalTransportaioncost_Load(object sender, EventArgs e)
        {
            loadSupplier();
            LoadVehicleCombo();
            LoadProductCombo();
            LoadCustomerCombo();
            cmbCustomer.SelectedIndex = -1;
            cmbProduct.SelectedIndex = -1;
            cmbSupplier.SelectedIndex = -1;
            cmbVehicle.SelectedIndex = -1;
            LoadDataGrid();
        }

        private void loadSupplier()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT SupplierID, FirstName FROM Supplier";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    cmbSupplier.DataSource = dt;
                    cmbSupplier.DisplayMember = "FirstName";  // Adjust as per your database column
                    cmbSupplier.ValueMember = "SupplierID";        // Adjust as per your database column
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Supplierr: " + ex.Message);
            }
        }

        private void LoadDataGrid()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT * FROM VehicalCost";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvtravehiclecost.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void LoadCustomerCombo()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT CustomerID, CustomerName FROM Customer";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    cmbCustomer.DataSource = dt;
                    cmbCustomer.DisplayMember = "CustomerName";  // Adjust as per your database column
                    cmbCustomer.ValueMember = "CustomerID";        // Adjust as per your database column
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers: " + ex.Message);
            }
        }

        private void LoadProductCombo()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    // Adjust the query and column names according to your schema.
                    string query = "SELECT ProductionID, ProductName FROM Production";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    cmbProduct.DataSource = dt;
                    cmbProduct.DisplayMember = "ProductName";    // Adjust as per your database column
                    cmbProduct.ValueMember = "ProductionID";       // Adjust as per your database column
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        private void LoadVehicleCombo()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT VehicleID, VehicleName FROM VehicleDetails";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    cmbVehicle.DataSource = dt;
                    cmbVehicle.DisplayMember = "VehicleName";  // Adjust as per your database column
                    cmbVehicle.ValueMember = "VehicleID";        // Adjust as per your database column
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading vehicles: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Close();
        }

        
      
        private void btnSaveTransaction_Click(object sender, EventArgs e)
        {
            try
            {
                int vehicleID = Convert.ToInt32(cmbVehicle.SelectedValue);
                int productID = Convert.ToInt32(cmbProduct.SelectedValue);
                int customerID = Convert.ToInt32(cmbCustomer.SelectedValue);
                int supplierID = Convert.ToInt32(cmbSupplier.SelectedValue);
                string City = tbcity.Text;

                decimal distance = Convert.ToDecimal(txtDistance.Text);
                decimal costPerKm = Convert.ToDecimal(txtCostPerKm.Text);

                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "INSERT INTO VehicalCost (VehicleID, ProductionID, CustomerID, SupplierID,City, Distance, CostPerKm) " +
                                   "VALUES (@VehicleID, @ProductID, @CustomerID, @SupplierID,@City, @Distance, @CostPerKm)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@VehicleID", vehicleID);
                    cmd.Parameters.AddWithValue("@ProductID", productID);
                    cmd.Parameters.AddWithValue("@CustomerID", customerID);
                    cmd.Parameters.AddWithValue("@SupplierID", supplierID);
                    cmd.Parameters.AddWithValue("@City", City);

                    cmd.Parameters.AddWithValue("@Distance", distance);
                    cmd.Parameters.AddWithValue("@CostPerKm", costPerKm);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Record saved successfully.");
                        LoadDataGrid();
                    }
                    else
                    {
                        MessageBox.Show("Failed to save record.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving record: " + ex.Message);
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                // Ensure that a valid TransportID is provided
                int transportID = Convert.ToInt32(txtTransportID.Text);

                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    // Delete record using parameterized query
                    string query = "DELETE FROM VehicalCost WHERE TransportID = @TransportID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TransportID", transportID);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Record deleted successfully.");
                        txtTransportID.Clear();
                        LoadDataGrid(); // Refresh grid view after deletion
                    }
                    else
                    {
                        MessageBox.Show("Record not found or already deleted.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting record: " + ex.Message);
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {

        }
    }
}
