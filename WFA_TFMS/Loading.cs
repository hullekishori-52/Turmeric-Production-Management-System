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
    public partial class Loading : Form
    {
        public Loading()
        {
            InitializeComponent();
            timer1.Start();
        }

        private void Loading_Load(object sender, EventArgs e)
        {
            progressBar1.Maximum = 50;
            progressBar1.Minimum = 0;
            progressBar1.Value = 0;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            progressBar1.Increment(2);
            progressBar1.ForeColor = Color.OrangeRed;

            if(progressBar1.Value == 50)
            {
                timer1.Stop();
                this.Hide();
                //this.Close();
                Login2 form2 = new Login2();
                form2.Show();
                
            }
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }
    }
}
