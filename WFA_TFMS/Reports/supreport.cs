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
    public partial class supreport : Form
    {
        public supreport()
        {
            InitializeComponent();
        }

        private void supreport_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'DataSet1.Supplier' table. You can move, or remove it, as needed.
            this.SupplierTableAdapter.Fill(this.DataSet1.Supplier);

            this.reportViewer1.RefreshReport();
        }
    }
}
