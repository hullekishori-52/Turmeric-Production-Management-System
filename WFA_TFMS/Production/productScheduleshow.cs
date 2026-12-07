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
    public partial class productScheduleshow : Form
    {
       // private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Database1.sql;Integrated Security=True";
        public productScheduleshow()
        {
            InitializeComponent();
            Load();

        }
        


       

        private void productScheduleshow_Load(object sender, EventArgs e)
        {
          


        }

        private new void Load()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT AssignmentID,WorkerID,TaskDescription,AssignmentDate,CompletionDate FROM ProductionAssignment";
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void productScheduleshow_Load_1(object sender, EventArgs e)
        {

        }

        private void productScheduleshow_Load_2(object sender, EventArgs e)
        {

        }
    }
}
