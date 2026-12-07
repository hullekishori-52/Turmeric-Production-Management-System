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
    public partial class ShowFineshedRawMaterials : Form
    {
        //private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Database1.sql;Integrated Security=True";

        public ShowFineshedRawMaterials()
        {
            InitializeComponent();
          //  LoadAllRawMaterials();


        }

        private void LoadAllRawMaterials()
        {
            // throw new NotImplementedException();
            //using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            //{
            //    try
            //    {
            //        conn.Open();
            //        string query = "SELECT MaterialProductId, MaterialType, Quantity, Unit, CostPerUnit, ProductionDate FROM RawMaterial WHERE Status = 'Finished Products'";
            //        using (SqlCommand cmd = new SqlCommand(query, conn))
            //        {
            //            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            //            DataTable dataTable = new DataTable();
            //            adapter.Fill(dataTable);
            //            dataGridView1.DataSource = dataTable;
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show("Error: " + ex.Message);
            //    }
            //}
        }

        private void btnsearchstatus_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtsearchstatus.Text.Trim() != string.Empty)
                {
                    //view in grid view
                    using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                    {
                        string query = "Select * From RawMaterials Where Status LIKE '%" + txtsearchstatus.Text.Trim() + "%'";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            if (conn.State != ConnectionState.Open)
                            {
                                conn.Open();
                                SqlDataReader sdr = cmd.ExecuteReader();

                                if (sdr.HasRows)
                                {
                                    DataTable dt = new DataTable();

                                    dt.Load(sdr);
                                    dataGridView1.DataSource = dt;
                                }
                                else
                                {
                                    MessageBox.Show("No Rrcords Found......!", "Not Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    dataGridView1.DataSource = null;

                                }

                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please Enter User Name ", "Usear Name?", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtsearchstatus.Focus();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            }

        private void LoadFilteredRawMaterials(string status)
        {
            //throw new NotImplementedException();
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT MaterialProductId, MaterialType, Quantity, Unit, CostPerUnit, ProductionDate FROM RawMaterial WHERE Status = 'Finished' AND Status = @Status";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Status", status);
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridView1.DataSource = dataTable;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadFilteredRawMaterialsview();


        }

        private void LoadFilteredRawMaterialsview()
        {
            // throw new NotImplementedException();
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
                        dataGridView1.DataSource = dataTable;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ShowFineshedRawMaterials_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'materialDataSet.Material' table. You can move, or remove it, as needed.
       //     this.materialTableAdapter.Fill(this.materialDataSet.Material);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
    }

