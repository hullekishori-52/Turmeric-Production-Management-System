using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WFA_TFMS.Reports
{
    public partial class SaleReportViewer : Form
    {
        public SaleReportViewer()
        {
            InitializeComponent();
        }
        public string reportname { get; set; }
        public DataTable reportdata { get; set; }
        private void SaleReportViewer_Load(object sender, EventArgs e)
        {
            ReportDataSource rds = new ReportDataSource("AllSale", reportdata);
            reportViewer1.LocalReport.ReportPath = reportname;
            reportViewer1.LocalReport.DataSources.Add(rds);
            reportViewer1.RefreshReport();
        }
    }
}
