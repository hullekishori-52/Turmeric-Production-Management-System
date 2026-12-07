using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace WFA_TFMS.CrystalReport
{
    public partial class InvoiceCrystelreports : Form
    {
        public InvoiceCrystelreports()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT InvoiceID, CustomerID, ProductionID, InvoiceDate, TotalAmount, GST, Discount, GrandTotal, PaymentStatus FROM Invoice";
                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    DataSet ds = new DataSet();
                    sda.Fill(ds, "Invoice");

                    ReportDocument crp = new ReportDocument();

                    // Hardcoded path for debugging (Update this with your correct path)
                    string reportPath = @"C:\Users\sneha\OneDrive\Documents\Visual Studio 2015\WFA_TFMSDesigned\WFA_TFMS(turmeric)\WFA_TFMS\WFA_TFMS\CrystalReport\InvoiceCrystalReport.rpt";

                    if (!File.Exists(reportPath))
                    {
                        MessageBox.Show("Report file not found: " + reportPath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    crp.Load(reportPath);
                    crp.SetDataSource(ds.Tables[0]);

                    // Fix database connection issue for the report
                    TableLogOnInfo logOnInfo = new TableLogOnInfo();
                    foreach (Table table in crp.Database.Tables)
                    {
                        logOnInfo = table.LogOnInfo;
                        logOnInfo.ConnectionInfo.ServerName = "(localdb)\\MSSQLLocalDB";
                        logOnInfo.ConnectionInfo.DatabaseName = "Database1";
                        logOnInfo.ConnectionInfo.IntegratedSecurity = true;
                        table.ApplyLogOnInfo(logOnInfo);
                    }

                    crystalReportViewer1.ReportSource = crp;
                    crystalReportViewer1.Refresh();

                    // Export to PDF (Saving in the same directory as the report)
                    string exportPath = Path.Combine(Path.GetDirectoryName(reportPath), "Invoice.pdf");
                    crp.ExportToDisk(ExportFormatType.PortableDocFormat, exportPath);

                    MessageBox.Show("Report generated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
