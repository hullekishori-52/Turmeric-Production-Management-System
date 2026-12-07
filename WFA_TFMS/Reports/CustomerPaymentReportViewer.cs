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
    public partial class CustomerPaymentReportViewer : Form
    {
        public CustomerPaymentReportViewer()
        {
            InitializeComponent();
        }
        public string reportname { get; set; }
        public DataTable reportdata { get; set; }
        private void CustomerPaymentReportViewer_Load(object sender, EventArgs e)
        {


            ReportDataSource rds = new ReportDataSource("AllCustomerPay", reportdata);
            reportViewer1.LocalReport.ReportPath = reportname;
            reportViewer1.LocalReport.DataSources.Add(rds);
            reportViewer1.RefreshReport();
        }
    }
}
