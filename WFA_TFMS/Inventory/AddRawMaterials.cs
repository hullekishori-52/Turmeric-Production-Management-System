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
//using static WFA_TFMS.AddOrderForm;

namespace WFA_TFMS
{
    public partial class AddRawMaterials : Form
    {
        public AddRawMaterials()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnview_Click(object sender, EventArgs e)
        {
            LoadRawMaterials();

        }

        private void AddRawMaterials_Load(object sender, EventArgs e)
        {
            LoadRawMaterials();
            loadcategory();
            loadsupplier();
            cmbSupplierID.SelectedIndex = -1;
            cmbstatus.SelectedIndex = -1;
            cmbcategory.SelectedIndex = -1;


        }

        private void loadsupplier()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT SupplierID, FirstName FROM Supplier";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        cmbSupplierID.DataSource = dt;
                        cmbSupplierID.DisplayMember = "FirstName";
                        cmbSupplierID.ValueMember = "SupplierID";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void loadcategory()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT CategoryID, CategoryName FROM Category";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        cmbcategory.DataSource = dt;
                        cmbcategory.DisplayMember = "CategoryName";
                        cmbcategory.ValueMember = "CategoryID";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadRawMaterials()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT * FROM RawMaterials";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable rawMaterials = new DataTable();
                        adapter.Fill(rawMaterials);
                        dataGridView1.DataSource = rawMaterials;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            
                int stockThreshold = 10; // Define the stock limit
                int quantity = Convert.ToInt32(txtquntity.Text);
                string status = cmbstatus.Text;
                DateTime? finishedDate = null;

                if (quantity <= stockThreshold)
                {
                    MessageBox.Show("Stock is running low! Consider ordering more.", "Low Stock Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    finishedDate = DateTime.Now; // Assign finished date if stock is low
                    status = "Out of Stock"; // Change status to "Out of Stock"
                }

            ExecuteQuery("INSERT INTO RawMaterials (MaterialName, CategoryID, SupplierID, Unit, UnitPrice, Quantity, Description, EnteredDate, FinishedDate, Status, Stock) VALUES (@MaterialName, @CategoryID, @SupplierID, @Unit, @UnitPrice, @Quantity, @Description, @EnteredDate, @FinishedDate, @Status, @Stock)");

            MessageBox.Show("✔ Inserted Successfully", "Sucess", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            ExecuteQuery("UPDATE RawMaterials SET MaterialName=@MaterialName, CategoryID=@CategoryID, SupplierID=@SupplierID, Unit=@Unit, UnitPrice=@UnitPrice, Quantity=@Quantity, Description=@Description, EnteredDate=@EnteredDate, FinishedDate=@FinishedDate, Status=@Status, Stock=@Stock WHERE RawMaterialID=@ID");
            MessageBox.Show("✔ Updated Successfully", "Sucess", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
        private void button2_Click(object sender, EventArgs e)
        {
            ExecuteQuery("DELETE FROM RawMaterials WHERE RawMaterialID=@ID");
            MessageBox.Show("✔ Deleted Successfully", "Sucess", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void ExecuteQuery(string query)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaterialName", txtMaterialName.Text);
                    cmd.Parameters.AddWithValue("@CategoryID", cmbcategory.SelectedValue);
                    cmd.Parameters.AddWithValue("@SupplierID", cmbSupplierID.SelectedValue);
                    cmd.Parameters.AddWithValue("@Unit", cmbunit.Text);
                    cmd.Parameters.AddWithValue("@UnitPrice", Convert.ToDecimal(txtUnitPrice.Text));
                    cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32(txtquntity.Text));
                    cmd.Parameters.AddWithValue("@Description", tbdescription.Text);
                    cmd.Parameters.AddWithValue("@EnteredDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@FinishedDate", dtpfinisheddate.Checked ? (object)dtpfinisheddate.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Status", cmbstatus.Text);
                    cmd.Parameters.AddWithValue("@Stock", tbstock.Text);
                    if (query.Contains("WHERE RawMaterialID"))
                        cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(txtMaterialID.Text));

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Operation successful.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRawMaterials();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error executing query: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
         

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtMaterialName.Clear();
            cmbcategory.SelectedIndex = -1;
            cmbSupplierID.SelectedIndex = -1;
            cmbunit.SelectedIndex = -1;
            txtUnitPrice.Clear();
            txtquntity.Clear();
            tbdescription.Clear();
            dtpentereddate.Value = DateTime.Now;
            dtpfinisheddate.Value = DateTime.Now;
            dtpfinisheddate.Checked = false;
            cmbstatus.SelectedIndex = -1;
            tbstock.Clear();
        }

        
    }

        }
    
