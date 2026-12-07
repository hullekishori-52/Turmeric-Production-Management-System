using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Windows.Forms.DataVisualization.Charting;

namespace WFA_TFMS
{
    public partial class anaysis : Form
    {

        public anaysis()
        {
            InitializeComponent();
        }

        private void anaysis_Load(object sender, EventArgs e)
        {
           

        }
        

        private void btnload_Click(object sender, EventArgs e)
        {
            LoadChartData();
            LoadMaterialData();


        }
        private void LoadMaterialData()
        {
            // throw new NotImplementedException();
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT RawMaterialID, MaterialName, SupplierID,Unit, UnitPrice, Quantity, Status, Stock FROM RawMaterials";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void LoadChartData()
        {
            try
            {
                chart1.Series[0].Points.Clear();
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT MaterialName, SUM(CAST(Stock AS INT)) AS TotalStock FROM RawMaterials GROUP BY MaterialName";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        chart1.Series[0].Points.AddXY(reader["MaterialName"].ToString(),reader["TotalStock"]);
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"error{ex}");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        { 

            LoadCharrpia();
            LoadOrderdata();

    }

        private void LoadOrderdata()
        {
            //throw new NotImplementedException();
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT ProductionID, ProductName, StartDate, EndDate, StatusID,Stock  FROM [Production]";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void LoadCharrpia()
        {
            chart2.Series.Clear();
            Series series = new Series("Order Status");
            series.ChartType = SeriesChartType.Pie;
            chart2.Series.Add(series);

            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT StatusTable.StatusName, [Production].ProductName, COUNT([Production].ProductionID) AS OrderCount FROM [Production] INNER JOIN StatusTable ON [Production].StatusID = StatusTable.StatusID GROUP BY [StatusTable].StatusName, [Production].ProductName";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    series.Points.AddXY(reader["ProductName"].ToString() + " - " + reader["StatusName"].ToString(), Convert.ToInt32(reader["OrderCount"]));
                }
            }
        }

        private void chart2_Click(object sender, EventArgs e)
        {

        }
    }
    }

