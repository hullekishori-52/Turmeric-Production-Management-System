using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
//using static WFA_TFMS.AddOrderForm;

namespace WFA_TFMS
{
    public partial class ViewStockForm : Form
    {
        public ViewStockForm()
        {
            InitializeComponent();
        }

        private void ViewStockForm_Load(object sender, EventArgs e)
        {
            // Load data into the DataGridView (example static data here)
            LoadMaterialNames();

            LoadRawMaterials();
        }

        private void LoadMaterialNames()
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT DISTINCT MaterialName FROM RawMaterials";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbCategory.DataSource = dt;
                cmbCategory.DisplayMember = "MaterialName";
                cmbCategory.ValueMember = "MaterialName";
            }
        }

        private void LoadRawMaterials(string materialName = "")
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT RawMaterialID, MaterialName, CategoryID, SupplierID, Unit, UnitPrice, Quantity, Description, EnteredDate, FinishedDate, Status, Stock FROM RawMaterials";
                if (!string.IsNullOrEmpty(materialName))
                {
                    query += " WHERE MaterialName LIKE @MaterialName";
                }

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                if (!string.IsNullOrEmpty(materialName))
                {
                    da.SelectCommand.Parameters.AddWithValue("@MaterialName", "%" + materialName + "%");
                }

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvInventory.DataSource = dt;
            }
        }
        //private void btnFilter_Click(object sender, EventArgs e)
        //{
        //    if (cmbCategory.SelectedValue != null)
        //    {
        //        LoadRawMaterials(cmbCategory.SelectedValue.ToString());
        //    }
        //}
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCategory.SelectedValue != null)
            {
                LoadRawMaterials(cmbCategory.SelectedValue.ToString());
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM RawMaterials";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dgvInventory.DataSource = dataTable;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
