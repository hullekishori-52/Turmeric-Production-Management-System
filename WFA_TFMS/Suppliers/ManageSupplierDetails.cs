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
    public partial class ManageSupplierDetails : Form
    {
        public int SupplierID { get; private set; }

        public ManageSupplierDetails()
        {
            InitializeComponent();
        }

        private void ManageSupplierDetails_Load(object sender, EventArgs e)
        {
            loaddataintodatagridview();

        }

        private void loaddataintodatagridview()
        {

            //view in grid view
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "SELECT SupplierID, FirstName,LastName,PhoneNo,Email,Address,AccountNo,IsActive,RegDate,RegTime FROM Supplier";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(sdr);
                        dgvSuppliermanage.DataSource = dt;
                    }
                }
            }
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
                        if (this.SupplierID == 0)
                        {

                            query = "INSERT INTO Supplier (FirstName,LastName, PhoneNo, Email, Address, AccountNo,IsActive, RegDate, RegTime) " +
                                    "VALUES (@FirstName,@LastName, @PhoneNo, @Email, @Address, @AccountNo, @IsActive, @RegDate, @RegTime)";

                        }
                        else
                        {
                            query = "UPDATE Supplier SET FirstName=@FirstName,LastName=@LastName, PhoneNo=@PhoneNo, Email=@Email, " +
                                    "Address=@Address, AccountNo=@AccountNo, IsActive=@IsActive, RegDate=@RegDate ,RegTime=@RegTime WHERE SupplierID=@SupplierID";
                        }

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {



                            cmd.Parameters.AddWithValue("@SupplierID", SupplierID);
                            cmd.Parameters.AddWithValue("@FirstName", tbsuppliername.Text.Trim());
                            cmd.Parameters.AddWithValue("@LastName", tblastname.Text.Trim());

                            cmd.Parameters.AddWithValue("@PhoneNo", tbmobile.Text.Trim());
                            cmd.Parameters.AddWithValue("@Email", tbemail.Text.Trim());
                            cmd.Parameters.AddWithValue("@IsActive", Customerstatus);
                            cmd.Parameters.AddWithValue("@Address", tbaddress.Text.Trim());
                            cmd.Parameters.AddWithValue("@AccountNo", tbaccountno.Text.Trim());

                            cmd.Parameters.AddWithValue("@RegDate", dtpregdate.Value.Date);
                            cmd.Parameters.AddWithValue("@RegTime", tbretime.Text.Trim());


                            conn.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Supplier saved/updated successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (string.IsNullOrWhiteSpace(tbsuppliername.Text))
            {
                MessageBox.Show("Supplier Name is required", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbsuppliername.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(tbmobile.Text))
            {
                MessageBox.Show("Supplier mobile number is required", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbmobile.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(tbaddress.Text))
            {
                MessageBox.Show("Supplier Address is required", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbaddress.Focus();
                return false;
            }

            //using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            //{
            //    string query = "SELECT COUNT(*) FROM Supplier WHERE FirstName=@FirstName AND SupplierID<>@SupplierID";
            //    using (SqlCommand cmd = new SqlCommand(query, conn))
            //    {
            //        cmd.Parameters.AddWithValue("@FirstName", tbsuppliername.Text.Trim());
            //        cmd.Parameters.AddWithValue("@SupplierID", SupplierID);
            //        conn.Open();
            //        int count = (int)cmd.ExecuteScalar();
            //        if (count > 0)
            //        {
            //            MessageBox.Show("This Supplier already exists, please enter a different name", "Duplicate Record", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //            return false;
            //        }
            //    }
            //}
            return true;
        }


        private void ResetFormControl()
        {
            tbsuppliername.Clear();
            tbsuppliername.Focus();
            tbemail.Clear();
            tbmobile.Clear();
            tbaddress.Clear();
            cbisactive.Checked = false;
            this.SupplierID = 0;
            tblastname.Clear();
            btnsaveSupplier.Text = "Save Customer";
            btndeletecustomer.Enabled = false;
            loaddataintodatagridview();

        }

        private void btnclosescreen_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void btndeletecustomer_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.SupplierID > 0)
                {
                    using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                    {
                        string query = "Delete from Supplier Where  SupplierID='" + this.SupplierID + "'";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            if (conn.State != ConnectionState.Open)
                            {
                                conn.Open();

                                cmd.ExecuteNonQuery();
                                MessageBox.Show("Supplier is deleted system", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                ResetFormControl();


                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvSuppliermanage_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //chooce values on raw to textbox and load
            if (dgvSuppliermanage.SelectedRows.Count > 0)
            {
                try
                {
                    DataGridViewRow row = dgvSuppliermanage.SelectedRows[0];
                    SupplierID = Convert.ToInt32(row.Cells["SupplierID"].Value);
                    tbsuppliername.Text = row.Cells["FirstName"].Value?.ToString() ?? "";
                    tblastname.Text = row.Cells["LastName"].Value?.ToString() ?? "";

                    tbmobile.Text = row.Cells["PhoneNo"].Value?.ToString() ?? "";
                    tbemail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                    cbisactive.Checked = Convert.ToBoolean(row.Cells["IsActive"].Value ?? false);
                    tbaccountno.Text = row.Cells["AccountNo"].Value?.ToString() ?? "";

                    tbaddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
                    tbretime.Text = row.Cells["RegTime"].Value?.ToString() ?? "";
                    dtpregdate.Value = row.Cells["RegDate"].Value != null ? Convert.ToDateTime(row.Cells["RegDate"].Value) : DateTime.Now;

                    btndeletecustomer.Enabled = true;
                    btnsaveSupplier.Text = "Update Customer";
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
                    string query = "Select * From Supplier Where FirstName LIKE '%" + tbsearch.Text.Trim() + "%' OR PhoneNo LIKE '%" + tbsearch.Text.Trim() + "%'";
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
                                dgvSuppliermanage.DataSource = dt;
                            }
                            else
                            {
                                MessageBox.Show("No Rrcords Found......!", "Not Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                dgvSuppliermanage.DataSource = null;

                            }
                        }
                        else
                        {
                            MessageBox.Show("Please Enter Customer Name or Mobile No ", "Customer Name? or Mobile No?", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            tbsearch.Focus();
                        }

                    }
                    }
                }
            }

        private void btnreferash_Click(object sender, EventArgs e)
        {
            tbsearch.Clear();
            tbsuppliername.Focus();
            
            loaddataintodatagridview();
        }
    }
}
