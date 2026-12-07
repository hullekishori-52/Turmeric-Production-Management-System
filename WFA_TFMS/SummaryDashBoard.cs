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
    public partial class SummaryDashBoard : Form
    {
        public SummaryDashBoard()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            About a = new About();
            a.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
