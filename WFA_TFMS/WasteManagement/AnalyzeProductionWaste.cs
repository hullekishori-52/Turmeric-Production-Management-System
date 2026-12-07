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
    public partial class AnalyzeProductionWaste : Form
    {
        public AnalyzeProductionWaste()
        {
            InitializeComponent();
        }

        private void AnalyzeProductionWaste_Load(object sender, EventArgs e)
        {
            LoadProductionIDs();
            LoadWasteRecords();
            LoadWasteAnalysis();
        }

        private void LoadWasteAnalysis()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT WasteType, SUM(WasteQuantity) AS TotalWaste FROM ProductionWaste GROUP BY WasteType";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            chartWasteAnalysis.Series.Clear();
                            Series series = new Series("Waste Analysis")
                            {
                                ChartType = SeriesChartType.Pie
                            };

                            while (reader.Read())
                            {
                                series.Points.AddXY(reader["WasteType"].ToString(), reader["TotalWaste"]);
                            }

                            chartWasteAnalysis.Series.Add(series);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading waste analysis: " + ex.Message);
            }
        }

        private void LoadWasteRecords()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM ProductionWaste";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvWasteRecords.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading waste records: " + ex.Message);
            }
        }

        private void LoadProductionIDs()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT DISTINCT ProductionID FROM Production";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                cmbProductionID.Items.Add(reader["ProductionID"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Production IDs: " + ex.Message);
            }
        }

        private void dgvProductionWaste_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAddWaste_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO ProductionWaste (ProductionID, WasteType, WasteQuantity, WasteDate, Notes) VALUES (@ProductionID, @WasteType, @WasteQuantity, @WasteDate, @Notes)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductionID", cmbProductionID.SelectedItem);
                        cmd.Parameters.AddWithValue("@WasteType", txtWasteType.Text);
                        cmd.Parameters.AddWithValue("@WasteQuantity", numWasteQuantity.Value);
                        cmd.Parameters.AddWithValue("@WasteDate", dtpWasteDate.Value);
                        cmd.Parameters.AddWithValue("@Notes", rtbNotes.Text);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Waste record added successfully.");
                LoadWasteRecords();
                LoadWasteAnalysis();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding waste record: " + ex.Message);
            }
        }

        private void btnDeleteWaste_Click(object sender, EventArgs e)
        {
            if (dgvWasteRecords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to delete.");
                return;
            }

            int wasteID = Convert.ToInt32(dgvWasteRecords.SelectedRows[0].Cells["WasteID"].Value);
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM ProductionWaste WHERE WasteID = @WasteID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@WasteID", wasteID);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Waste record deleted successfully.");
                LoadWasteRecords();
                LoadWasteAnalysis();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting waste record: " + ex.Message);
            }
        }

        private void btnUpdateWaste_Click(object sender, EventArgs e)
        {
            if (dgvWasteRecords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to update.");
                return;
            }

            int wasteID = Convert.ToInt32(dgvWasteRecords.SelectedRows[0].Cells["WasteID"].Value);
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();
                    string query = "UPDATE ProductionWaste SET ProductionID=@ProductionID, WasteType=@WasteType, WasteQuantity=@WasteQuantity, WasteDate=@WasteDate, Notes=@Notes WHERE WasteID=@WasteID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@WasteID", wasteID);
                        cmd.Parameters.AddWithValue("@ProductionID", cmbProductionID.SelectedItem);
                        cmd.Parameters.AddWithValue("@WasteType", txtWasteType.Text);
                        cmd.Parameters.AddWithValue("@WasteQuantity", numWasteQuantity.Value);
                        cmd.Parameters.AddWithValue("@WasteDate", dtpWasteDate.Value);
                        cmd.Parameters.AddWithValue("@Notes", rtbNotes.Text);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Waste record updated successfully.");
                LoadWasteRecords();
                LoadWasteAnalysis();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating waste record: " + ex.Message);
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
