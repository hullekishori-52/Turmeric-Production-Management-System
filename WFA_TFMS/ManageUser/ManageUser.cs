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
    public partial class ManageUser : Form
    {
        public ManageUser()
        {
            InitializeComponent();
        }
        //creating property usinng prop
        public string Username { get; set; }
        private void ManageUser_Load(object sender, EventArgs e)
        {
            dataintodatagridview();
        }
        private void dataintodatagridview()
        {
            //view in grid view
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                string query = "Select * From LOGIN";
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
                            dgvmanageuser.DataSource = dt;
                        }
                        else
                        {
                            dgvmanageuser.DataSource = null;
                        }

                    }
                }
            }
        }
            
        private void btnsaveuser_Click(object sender, EventArgs e)
        {
            try { 
            //DataEntery validation
            if(isFormValid())
            {
                //update save and delete

               // MessageBox.Show("Form is valid");
                    //Connection with data dasebase
                    using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                    {
                        string query;
                        if (this.Username == string.Empty || this.Username ==null) 
                        {
                            query = "Insert into LOGIN(UserName,Password) Values('" + tbusernamemu.Text + "','" + tbPassmu.Text.Trim() + "')";

                        }
                        else
                        {
                            query = "Update LOGIN SET UserName='" + tbusernamemu.Text.Trim() + "',Password='" + tbPassmu.Text + "'Where UserName='" + this.Username + "'";
                        }


                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            if (conn.State != ConnectionState.Open)
                            {
                                conn.Open();
                                cmd.ExecuteNonQuery();

                                MessageBox.Show("User is Saved/Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                ResetFormControl();
                            }
                        }
                    }
                }

            }
            catch(Exception ex)
            {
                MessageBox.Show($"error{ex}");
            }
        }

        private void ResetFormControl()
        {
            btnsaveuser.Text = "Save User";
            btndeleteuser.Enabled = false;
            this.Username = string.Empty;
            tbusernamemu.Clear();
            tbPassmu.Clear();
            tbusernamemu.Focus();
            dataintodatagridview();

        }

        private bool isFormValid()
        {
            if(tbusernamemu.Text.Trim() == String.Empty)
            {
                MessageBox.Show("User Name is requrired ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbusernamemu.Focus();
                return false;
            }
            if (tbPassmu.Text.Trim() == String.Empty)
            {
                MessageBox.Show("Password is requrired ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbPassmu.Focus();
                return false;
            }
            //Dupplication Deletion
            if(this.Username ==string.Empty || this.Username == null)
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "Select * From LOGIN Where UserName='" + tbusernamemu.Text.Trim() + "'";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if(conn.State != ConnectionState.Open)
                        {
                            conn.Open();
                            SqlDataReader dr=cmd.ExecuteReader();

                            if(dr.HasRows)
                            {
                                MessageBox.Show("This User Already Exists, Please Enter different User Name", "Dupplication Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return false;
                            }
                            else
                            {
                                return true;
                            }
                        }
                    }
                }
            }
            return true;
        }

        private void btnresetform_Click(object sender, EventArgs e)
        {
            ResetFormControl();

        }

        private void dgvmanageuser_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //chooce values on raw to textbox and load

            if(dgvmanageuser.Rows.Count > 0)
            {
                this.Username = dgvmanageuser.CurrentRow.Cells[0].Value.ToString();
                tbusernamemu.Text = dgvmanageuser.CurrentRow.Cells[0].Value.ToString();
                tbPassmu.Text = dgvmanageuser.CurrentRow.Cells[1].Value.ToString();

                btndeleteuser.Enabled = true;
                btnsaveuser.Text = "Update User";
            }
        }

        private void btndeleteuser_Click(object sender, EventArgs e)
        {
            if(this.Username !=string.Empty)
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "Delete from LOGIN Where  UserName='" + this.Username + "'";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if(conn.State != ConnectionState.Open)
                        {
                            conn.Open();

                            cmd.ExecuteNonQuery();
                            MessageBox.Show("User is deleted system", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ResetFormControl();

                        }
                    }
                }
            }
        }

        private void btnclosescreen_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnreferash_Click(object sender, EventArgs e)
        {
            tbsearch.Clear();
            tbusernamemu.Focus();
            dataintodatagridview();


        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            if(tbsearch.Text.Trim() != string.Empty)
            {
                //view in grid view
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "Select * From LOGIN Where UserName LIKE '%"+tbsearch.Text.Trim()+"%'";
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
                                dgvmanageuser.DataSource = dt;
                            }
                            else
                            {
                                MessageBox.Show("No Rrcords Found......!","Not Available",MessageBoxButtons.OK,MessageBoxIcon.Information);
                                dgvmanageuser.DataSource = null;

                            }

                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Please Enter User Name ", "Usear Name?", MessageBoxButtons.OK, MessageBoxIcon.Information);
                tbsearch.Focus();
            }
        }
    }
    }

