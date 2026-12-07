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
    public partial class AddCustomer : Form
    {
        public int CustomerID = 0;
        public AddCustomer()
        {
            InitializeComponent();
        }

        private void AddCustomer_Load(object sender, EventArgs e)
        {
            loaddataintodatagridview();
        }

        private void loaddataintodatagridview()
        {
            //view in grid view
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT * FROM Customer";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(sdr);
                        dgvCustomermanage.DataSource = dt;
                    }
                }
            }
        }
        

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cbisactive_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnreferash_Click(object sender, EventArgs e)
        {
            tbsearch.Clear();
            tbcustomername.Focus();
            dataintodatagridview();
            loaddataintodatagridview();
        }

        private void dataintodatagridview()
        {


        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnsaveCustomer_Click(object sender, EventArgs e)
        {

            try
            {
                //DataEntery validation
                if (isFormValid())
                {
                    //update save and delete
                    //Connection with data dasebase
                    using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                    {
                        string query;
                        bool Customerstatus = cbisactive.Checked;
                        if (this.CustomerID == 0)
                        {

                            query = "INSERT INTO Customer (CustomerName, PhoneNo, Email, IsActive, Address, RegDate, RegTime) " +
                                    "VALUES (@CustomerName, @PhoneNo, @Email, @IsActive, @Address, @RegDate, @RegTime)";

                        }
                        else
                        {
                            query = "UPDATE Customer SET CustomerName=@CustomerName, PhoneNo=@PhoneNo, Email=@Email, " +
                                    "IsActive=@IsActive, Address=@Address, RegDate=@RegDate, RegTime=@RegTime WHERE CustomerID=@CustomerID";
                        }

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                           


                          cmd.Parameters.AddWithValue("@CustomerID", CustomerID);
                            cmd.Parameters.AddWithValue("@CustomerName", tbcustomername.Text.Trim());
                            cmd.Parameters.AddWithValue("@PhoneNo", tbmobile.Text.Trim());
                            cmd.Parameters.AddWithValue("@Email", tbemail.Text.Trim());
                            cmd.Parameters.AddWithValue("@IsActive", Customerstatus);
                            cmd.Parameters.AddWithValue("@Address", tbaddress.Text.Trim());
                            cmd.Parameters.AddWithValue("@RegDate", dtpregdate.Value.Date);
                            cmd.Parameters.AddWithValue("@RegTime", tbtime.Text.Trim());

                            conn.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Customer saved/updated successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ResetFormControl();
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool isFormValid()
        {
            if (string.IsNullOrWhiteSpace(tbcustomername.Text))
            {
                MessageBox.Show("Customer Name is required", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbcustomername.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(tbmobile.Text))
            {
                MessageBox.Show("Customer mobile number is required", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbmobile.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(tbaddress.Text))
            {
                MessageBox.Show("Customer Address is required", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbaddress.Focus();
                return false;
            }

            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT COUNT(*) FROM Customer WHERE CustomerName=@CustomerName AND CustomerID<>@CustomerID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerName", tbcustomername.Text.Trim());
                    cmd.Parameters.AddWithValue("@CustomerID", CustomerID);
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("This Customer already exists, please enter a different name", "Duplicate Record", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
            }
            return true;
        }


        private void ResetFormControl()
        {
            tbcustomername.Clear();
            tbcustomername.Focus();
            tbemail.Clear();
            tbmobile.Clear();
            tbaddress.Clear();
            cbisactive.Checked = false;
            this.CustomerID = 0;
            btnsaveCustomer.Text = "Save Customer";
            btndeletecustomer.Enabled = false;
            dataintodatagridview();
            loaddataintodatagridview();

        }


        private void btndeletecustomer_Click(object sender, EventArgs e)
        {
            try { 
            if (this.CustomerID > 0)
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "Delete from Customer Where  CustomerID='" + this.CustomerID + "'";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            if (conn.State != ConnectionState.Open)
                            {
                                conn.Open();

                                cmd.ExecuteNonQuery();
                                MessageBox.Show("Customer is deleted system", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                ResetFormControl();


                            }
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnclosescreen_Click(object sender, EventArgs e)
        {
            this.Close();

        }



        private void btnresetform_Click(object sender, EventArgs e)
         {
         }

        private void dgvCustomermanage_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //chooce values on raw to textbox and load
            if (dgvCustomermanage.SelectedRows.Count > 0)
            {
                try
                {
                    DataGridViewRow row = dgvCustomermanage.SelectedRows[0];
                    CustomerID = Convert.ToInt32(row.Cells["CustomerID"].Value);
                    tbcustomername.Text = row.Cells["CustomerName"].Value?.ToString() ?? "";
                    tbmobile.Text = row.Cells["PhoneNo"].Value?.ToString() ?? "";
                    tbemail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                    cbisactive.Checked = Convert.ToBoolean(row.Cells["IsActive"].Value ?? false);
                    tbaddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
                    tbtime.Text = row.Cells["RegTime"].Value?.ToString() ?? "";
                    dtpregdate.Value = row.Cells["RegDate"].Value != null ? Convert.ToDateTime(row.Cells["RegDate"].Value) : DateTime.Now;

                    btndeletecustomer.Enabled = true;
                    btnsaveCustomer.Text = "Update Customer";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading customer details: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {

            if (tbsearch.Text.Trim() != string.Empty)
            {
                //view in grid view
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "Select * From Customer Where CustomerName LIKE '%" + tbsearch.Text.Trim() + "%' OR PhoneNo LIKE '%" + tbsearch.Text.Trim() + "%'";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (conn.State != ConnectionState.Open)
                        {
                            conn.Open();
                            SqlDataReader sdr = cmd.ExecuteReader();

                            if (sdr.HasRows)
                            {
                                DataTable dt = new DataTable();

                                dt.Load(sdr);
                                dgvCustomermanage.DataSource = dt;
                            }
                            else
                            {
                                MessageBox.Show("No Rrcords Found......!", "Not Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                dgvCustomermanage.DataSource = null;

                            }

                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Please Enter Customer Name or Mobile No ", "Customer Name? or Mobile No?", MessageBoxButtons.OK, MessageBoxIcon.Information);
                tbsearch.Focus();
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}