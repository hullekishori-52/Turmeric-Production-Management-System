using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WFA_TFMS
{
    public partial class ContactSupportForm : Form
    {
        public ContactSupportForm()
        {
            InitializeComponent();
           // btnSubmit.Click += BtnSubmit_Click;
           // btnCancel.Click += BtnCancel_Click_1;
        }

        private void ContactSupportForm_Load(object sender, EventArgs e)
        {

        }

       

        private void ClearForm()
        {
           
        }

        private void SendSupportEmail(string name, string email, string message)
        {
             }

       

       
        

        private void btnCancel_Click(object sender, EventArgs e)
        {


            this.Close(); // Closes the form

        }

        private void btnSubmit_Click_1(object sender, EventArgs e)
        {
            
        }
    }
}
