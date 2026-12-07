using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WFA_TFMS
{
    public partial class NewProduct : Form
    {
        public NewProduct()
        {
            InitializeComponent();
        }

        private void NewProduct_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dBTurmericFacotryManagementSystemDataSet.Production' table. You can move, or remove it, as needed.
            this.productionTableAdapter.Fill(this.dBTurmericFacotryManagementSystemDataSet.Production);

        }
    }
}
