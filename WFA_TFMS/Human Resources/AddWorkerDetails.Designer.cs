namespace WFA_TFMS
{
    partial class AddWorkerDetails
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnRefreshWorkerDetails = new System.Windows.Forms.Button();
            this.btnDeleteWorkerDetails = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnUpdateWorkerDetails = new System.Windows.Forms.Button();
            this.tbsalary = new System.Windows.Forms.TextBox();
            this.Salary = new System.Windows.Forms.Label();
            this.dtpdate = new System.Windows.Forms.DateTimePicker();
            this.tbaddress = new System.Windows.Forms.TextBox();
            this.tbqualification = new System.Windows.Forms.TextBox();
            this.lblhiredate = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblWorkerContact = new System.Windows.Forms.Label();
            this.lblWorkerDepartment = new System.Windows.Forms.Label();
            this.lblWorkerPosition = new System.Windows.Forms.Label();
            this.lblworkerName = new System.Windows.Forms.Label();
            this.btnSaveWorkerDetails = new System.Windows.Forms.Button();
            this.txtWorkerContact = new System.Windows.Forms.TextBox();
            this.txtWorkerDepartment = new System.Windows.Forms.TextBox();
            this.txtWorkerPosition = new System.Windows.Forms.TextBox();
            this.txtWorkerName = new System.Windows.Forms.TextBox();
            this.tbstatus = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.tbemail = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRefreshWorkerDetails
            // 
            this.btnRefreshWorkerDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnRefreshWorkerDetails.Font = new System.Drawing.Font("Modern No. 20", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshWorkerDetails.Location = new System.Drawing.Point(523, 689);
            this.btnRefreshWorkerDetails.Name = "btnRefreshWorkerDetails";
            this.btnRefreshWorkerDetails.Size = new System.Drawing.Size(116, 88);
            this.btnRefreshWorkerDetails.TabIndex = 45;
            this.btnRefreshWorkerDetails.Text = "Refresh Details";
            this.btnRefreshWorkerDetails.UseVisualStyleBackColor = false;
            this.btnRefreshWorkerDetails.Click += new System.EventHandler(this.btnRefreshWorkerDetails_Click);
            // 
            // btnDeleteWorkerDetails
            // 
            this.btnDeleteWorkerDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnDeleteWorkerDetails.Font = new System.Drawing.Font("Modern No. 20", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteWorkerDetails.Location = new System.Drawing.Point(361, 689);
            this.btnDeleteWorkerDetails.Name = "btnDeleteWorkerDetails";
            this.btnDeleteWorkerDetails.Size = new System.Drawing.Size(116, 88);
            this.btnDeleteWorkerDetails.TabIndex = 43;
            this.btnDeleteWorkerDetails.Text = "Delete Details";
            this.btnDeleteWorkerDetails.UseVisualStyleBackColor = false;
            this.btnDeleteWorkerDetails.Click += new System.EventHandler(this.btnDeleteWorkerDetails_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.panel1.Controls.Add(this.label5);
            this.panel1.Location = new System.Drawing.Point(40, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1439, 101);
            this.panel1.TabIndex = 42;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Modern No. 20", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(453, 29);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(438, 41);
            this.label5.TabIndex = 49;
            this.label5.Text = "Manage Worker Details ";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dataGridView1);
            this.groupBox1.Font = new System.Drawing.Font("Modern No. 20", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(648, 150);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(831, 466);
            this.groupBox1.TabIndex = 41;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Worker Details";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(3, 28);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(825, 435);
            this.dataGridView1.TabIndex = 18;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // btnUpdateWorkerDetails
            // 
            this.btnUpdateWorkerDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnUpdateWorkerDetails.Font = new System.Drawing.Font("Modern No. 20", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateWorkerDetails.Location = new System.Drawing.Point(200, 689);
            this.btnUpdateWorkerDetails.Name = "btnUpdateWorkerDetails";
            this.btnUpdateWorkerDetails.Size = new System.Drawing.Size(116, 88);
            this.btnUpdateWorkerDetails.TabIndex = 44;
            this.btnUpdateWorkerDetails.Text = "Update Details";
            this.btnUpdateWorkerDetails.UseVisualStyleBackColor = false;
            this.btnUpdateWorkerDetails.Click += new System.EventHandler(this.btnUpdateWorkerDetails_Click);
            // 
            // tbsalary
            // 
            this.tbsalary.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbsalary.Location = new System.Drawing.Point(304, 571);
            this.tbsalary.Name = "tbsalary";
            this.tbsalary.Size = new System.Drawing.Size(316, 29);
            this.tbsalary.TabIndex = 40;
            // 
            // Salary
            // 
            this.Salary.AutoSize = true;
            this.Salary.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Salary.Location = new System.Drawing.Point(47, 578);
            this.Salary.Name = "Salary";
            this.Salary.Size = new System.Drawing.Size(80, 22);
            this.Salary.TabIndex = 39;
            this.Salary.Text = "Salary :";
            // 
            // dtpdate
            // 
            this.dtpdate.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpdate.Location = new System.Drawing.Point(304, 515);
            this.dtpdate.Name = "dtpdate";
            this.dtpdate.Size = new System.Drawing.Size(316, 29);
            this.dtpdate.TabIndex = 38;
            // 
            // tbaddress
            // 
            this.tbaddress.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbaddress.Location = new System.Drawing.Point(304, 451);
            this.tbaddress.Multiline = true;
            this.tbaddress.Name = "tbaddress";
            this.tbaddress.Size = new System.Drawing.Size(316, 39);
            this.tbaddress.TabIndex = 37;
            // 
            // tbqualification
            // 
            this.tbqualification.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbqualification.Location = new System.Drawing.Point(304, 400);
            this.tbqualification.Name = "tbqualification";
            this.tbqualification.Size = new System.Drawing.Size(316, 29);
            this.tbqualification.TabIndex = 36;
            // 
            // lblhiredate
            // 
            this.lblhiredate.AutoSize = true;
            this.lblhiredate.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblhiredate.Location = new System.Drawing.Point(47, 515);
            this.lblhiredate.Name = "lblhiredate";
            this.lblhiredate.Size = new System.Drawing.Size(106, 22);
            this.lblhiredate.TabIndex = 35;
            this.lblhiredate.Text = "Hire Date:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(47, 403);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(141, 22);
            this.label2.TabIndex = 34;
            this.label2.Text = "Qualification :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(47, 451);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 22);
            this.label1.TabIndex = 33;
            this.label1.Text = "Address :";
            // 
            // lblWorkerContact
            // 
            this.lblWorkerContact.AutoSize = true;
            this.lblWorkerContact.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWorkerContact.Location = new System.Drawing.Point(40, 194);
            this.lblWorkerContact.Name = "lblWorkerContact";
            this.lblWorkerContact.Size = new System.Drawing.Size(234, 22);
            this.lblWorkerContact.TabIndex = 32;
            this.lblWorkerContact.Text = "Worker Contact Number:";
            // 
            // lblWorkerDepartment
            // 
            this.lblWorkerDepartment.AutoSize = true;
            this.lblWorkerDepartment.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWorkerDepartment.Location = new System.Drawing.Point(40, 341);
            this.lblWorkerDepartment.Name = "lblWorkerDepartment";
            this.lblWorkerDepartment.Size = new System.Drawing.Size(197, 22);
            this.lblWorkerDepartment.TabIndex = 31;
            this.lblWorkerDepartment.Text = "Worker Department:";
            // 
            // lblWorkerPosition
            // 
            this.lblWorkerPosition.AutoSize = true;
            this.lblWorkerPosition.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWorkerPosition.Location = new System.Drawing.Point(36, 291);
            this.lblWorkerPosition.Name = "lblWorkerPosition";
            this.lblWorkerPosition.Size = new System.Drawing.Size(166, 22);
            this.lblWorkerPosition.TabIndex = 30;
            this.lblWorkerPosition.Text = "Worker Position:";
            // 
            // lblworkerName
            // 
            this.lblworkerName.AutoSize = true;
            this.lblworkerName.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblworkerName.Location = new System.Drawing.Point(40, 136);
            this.lblworkerName.Name = "lblworkerName";
            this.lblworkerName.Size = new System.Drawing.Size(141, 22);
            this.lblworkerName.TabIndex = 29;
            this.lblworkerName.Text = "Worker Name:";
            // 
            // btnSaveWorkerDetails
            // 
            this.btnSaveWorkerDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnSaveWorkerDetails.Font = new System.Drawing.Font("Modern No. 20", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveWorkerDetails.Location = new System.Drawing.Point(56, 689);
            this.btnSaveWorkerDetails.Name = "btnSaveWorkerDetails";
            this.btnSaveWorkerDetails.Size = new System.Drawing.Size(116, 88);
            this.btnSaveWorkerDetails.TabIndex = 28;
            this.btnSaveWorkerDetails.Text = "Save Details";
            this.btnSaveWorkerDetails.UseVisualStyleBackColor = false;
            this.btnSaveWorkerDetails.Click += new System.EventHandler(this.btnSaveWorkerDetails_Click);
            // 
            // txtWorkerContact
            // 
            this.txtWorkerContact.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWorkerContact.Location = new System.Drawing.Point(304, 187);
            this.txtWorkerContact.Name = "txtWorkerContact";
            this.txtWorkerContact.Size = new System.Drawing.Size(316, 29);
            this.txtWorkerContact.TabIndex = 27;
            // 
            // txtWorkerDepartment
            // 
            this.txtWorkerDepartment.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWorkerDepartment.Location = new System.Drawing.Point(304, 327);
            this.txtWorkerDepartment.Name = "txtWorkerDepartment";
            this.txtWorkerDepartment.Size = new System.Drawing.Size(316, 29);
            this.txtWorkerDepartment.TabIndex = 26;
            // 
            // txtWorkerPosition
            // 
            this.txtWorkerPosition.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWorkerPosition.Location = new System.Drawing.Point(304, 284);
            this.txtWorkerPosition.Name = "txtWorkerPosition";
            this.txtWorkerPosition.Size = new System.Drawing.Size(316, 29);
            this.txtWorkerPosition.TabIndex = 25;
            // 
            // txtWorkerName
            // 
            this.txtWorkerName.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWorkerName.Location = new System.Drawing.Point(304, 129);
            this.txtWorkerName.Name = "txtWorkerName";
            this.txtWorkerName.Size = new System.Drawing.Size(316, 29);
            this.txtWorkerName.TabIndex = 24;
            // 
            // tbstatus
            // 
            this.tbstatus.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbstatus.Location = new System.Drawing.Point(304, 632);
            this.tbstatus.Name = "tbstatus";
            this.tbstatus.Size = new System.Drawing.Size(316, 29);
            this.tbstatus.TabIndex = 47;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(40, 632);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(146, 22);
            this.label3.TabIndex = 46;
            this.label3.Text = "Worker Status:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Modern No. 20", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(643, 632);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(213, 30);
            this.label4.TabIndex = 48;
            this.label4.Text = "Active / Inactive";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(40, 242);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(152, 22);
            this.label7.TabIndex = 52;
            this.label7.Text = "Worker Email :";
            // 
            // tbemail
            // 
            this.tbemail.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbemail.Location = new System.Drawing.Point(304, 235);
            this.tbemail.Name = "tbemail";
            this.tbemail.Size = new System.Drawing.Size(316, 29);
            this.tbemail.TabIndex = 51;
            // 
            // AddWorkerDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gold;
            this.ClientSize = new System.Drawing.Size(1491, 789);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.tbemail);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tbstatus);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnRefreshWorkerDetails);
            this.Controls.Add(this.btnDeleteWorkerDetails);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnUpdateWorkerDetails);
            this.Controls.Add(this.tbsalary);
            this.Controls.Add(this.Salary);
            this.Controls.Add(this.dtpdate);
            this.Controls.Add(this.tbaddress);
            this.Controls.Add(this.tbqualification);
            this.Controls.Add(this.lblhiredate);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblWorkerContact);
            this.Controls.Add(this.lblWorkerDepartment);
            this.Controls.Add(this.lblWorkerPosition);
            this.Controls.Add(this.lblworkerName);
            this.Controls.Add(this.btnSaveWorkerDetails);
            this.Controls.Add(this.txtWorkerContact);
            this.Controls.Add(this.txtWorkerDepartment);
            this.Controls.Add(this.txtWorkerPosition);
            this.Controls.Add(this.txtWorkerName);
            this.Name = "AddWorkerDetails";
            this.Text = "AddWorkerDetails";
            this.Load += new System.EventHandler(this.AddWorkerDetails_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnRefreshWorkerDetails;
        private System.Windows.Forms.Button btnDeleteWorkerDetails;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnUpdateWorkerDetails;
        private System.Windows.Forms.TextBox tbsalary;
        private System.Windows.Forms.Label Salary;
        private System.Windows.Forms.DateTimePicker dtpdate;
        private System.Windows.Forms.TextBox tbaddress;
        private System.Windows.Forms.TextBox tbqualification;
        private System.Windows.Forms.Label lblhiredate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblWorkerContact;
        private System.Windows.Forms.Label lblWorkerDepartment;
        private System.Windows.Forms.Label lblWorkerPosition;
        private System.Windows.Forms.Label lblworkerName;
        private System.Windows.Forms.Button btnSaveWorkerDetails;
        private System.Windows.Forms.TextBox txtWorkerContact;
        private System.Windows.Forms.TextBox txtWorkerDepartment;
        private System.Windows.Forms.TextBox txtWorkerPosition;
        private System.Windows.Forms.TextBox txtWorkerName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbstatus;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tbemail;
    }
}