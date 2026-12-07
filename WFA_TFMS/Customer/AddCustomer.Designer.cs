namespace WFA_TFMS
{
    partial class AddCustomer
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.btnreferash = new System.Windows.Forms.Button();
            this.btnsearch = new System.Windows.Forms.Button();
            this.tbsearch = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgvCustomermanage = new System.Windows.Forms.DataGridView();
            this.tbmobile = new System.Windows.Forms.TextBox();
            this.lblmobile = new System.Windows.Forms.Label();
            this.tbcustomername = new System.Windows.Forms.TextBox();
            this.lblusernamemu = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dtpregdate = new System.Windows.Forms.DateTimePicker();
            this.tbtime = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lbl = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tbaddress = new System.Windows.Forms.TextBox();
            this.cbisactive = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbemail = new System.Windows.Forms.TextBox();
            this.btnsaveCustomer = new System.Windows.Forms.Button();
            this.btnclosescreen = new System.Windows.Forms.Button();
            this.btnresetform = new System.Windows.Forms.Button();
            this.btndeletecustomer = new System.Windows.Forms.Button();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomermanage)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.pictureBox4);
            this.panel2.Controls.Add(this.btnreferash);
            this.panel2.Controls.Add(this.btnsearch);
            this.panel2.Controls.Add(this.tbsearch);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Location = new System.Drawing.Point(598, 20);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(695, 135);
            this.panel2.TabIndex = 45;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = global::WFA_TFMS.Properties.Resources.Search;
            this.pictureBox4.Location = new System.Drawing.Point(3, 19);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(48, 48);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox4.TabIndex = 25;
            this.pictureBox4.TabStop = false;
            // 
            // btnreferash
            // 
            this.btnreferash.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnreferash.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnreferash.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnreferash.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnreferash.Location = new System.Drawing.Point(585, 31);
            this.btnreferash.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnreferash.Name = "btnreferash";
            this.btnreferash.Size = new System.Drawing.Size(96, 44);
            this.btnreferash.TabIndex = 21;
            this.btnreferash.Text = "Refresh";
            this.btnreferash.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnreferash.UseVisualStyleBackColor = false;
            this.btnreferash.Click += new System.EventHandler(this.btnreferash_Click);
            // 
            // btnsearch
            // 
            this.btnsearch.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnsearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnsearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearch.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnsearch.Location = new System.Drawing.Point(474, 31);
            this.btnsearch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(105, 44);
            this.btnsearch.TabIndex = 20;
            this.btnsearch.Text = "Search";
            this.btnsearch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnsearch.UseVisualStyleBackColor = false;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // tbsearch
            // 
            this.tbsearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbsearch.Location = new System.Drawing.Point(146, 33);
            this.tbsearch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbsearch.Multiline = true;
            this.tbsearch.Name = "tbsearch";
            this.tbsearch.Size = new System.Drawing.Size(322, 31);
            this.tbsearch.TabIndex = 18;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(57, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 25);
            this.label2.TabIndex = 17;
            this.label2.Text = "Search :";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgvCustomermanage);
            this.groupBox1.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(598, 180);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(695, 513);
            this.groupBox1.TabIndex = 44;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Customer Records";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // dgvCustomermanage
            // 
            this.dgvCustomermanage.AllowUserToAddRows = false;
            this.dgvCustomermanage.AllowUserToDeleteRows = false;
            this.dgvCustomermanage.AllowUserToResizeColumns = false;
            this.dgvCustomermanage.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvCustomermanage.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvCustomermanage.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dgvCustomermanage.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCustomermanage.Location = new System.Drawing.Point(3, 25);
            this.dgvCustomermanage.Name = "dgvCustomermanage";
            this.dgvCustomermanage.ReadOnly = true;
            this.dgvCustomermanage.RowTemplate.Height = 24;
            this.dgvCustomermanage.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomermanage.Size = new System.Drawing.Size(689, 485);
            this.dgvCustomermanage.TabIndex = 0;
            this.dgvCustomermanage.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCustomermanage_CellDoubleClick);
            // 
            // tbmobile
            // 
            this.tbmobile.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbmobile.Location = new System.Drawing.Point(209, 95);
            this.tbmobile.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbmobile.Multiline = true;
            this.tbmobile.Name = "tbmobile";
            this.tbmobile.PasswordChar = '*';
            this.tbmobile.Size = new System.Drawing.Size(311, 37);
            this.tbmobile.TabIndex = 42;
            this.tbmobile.UseSystemPasswordChar = true;
            // 
            // lblmobile
            // 
            this.lblmobile.AutoSize = true;
            this.lblmobile.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmobile.Location = new System.Drawing.Point(15, 95);
            this.lblmobile.Name = "lblmobile";
            this.lblmobile.Size = new System.Drawing.Size(170, 25);
            this.lblmobile.TabIndex = 37;
            this.lblmobile.Text = "Mobile Number :";
            this.lblmobile.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tbcustomername
            // 
            this.tbcustomername.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbcustomername.Location = new System.Drawing.Point(219, 34);
            this.tbcustomername.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbcustomername.Multiline = true;
            this.tbcustomername.Name = "tbcustomername";
            this.tbcustomername.Size = new System.Drawing.Size(301, 37);
            this.tbcustomername.TabIndex = 36;
            // 
            // lblusernamemu
            // 
            this.lblusernamemu.AutoSize = true;
            this.lblusernamemu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblusernamemu.Location = new System.Drawing.Point(15, 33);
            this.lblusernamemu.Name = "lblusernamemu";
            this.lblusernamemu.Size = new System.Drawing.Size(180, 25);
            this.lblusernamemu.TabIndex = 35;
            this.lblusernamemu.Text = "Customer Name :";
            this.lblusernamemu.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Modern No. 20", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(32, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(304, 40);
            this.label1.TabIndex = 48;
            this.label1.Text = "Manage Customer";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(17, 20);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(561, 76);
            this.panel1.TabIndex = 49;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.dtpregdate);
            this.panel3.Controls.Add(this.tbtime);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.lbl);
            this.panel3.Controls.Add(this.label5);
            this.panel3.Controls.Add(this.tbaddress);
            this.panel3.Controls.Add(this.cbisactive);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.tbemail);
            this.panel3.Controls.Add(this.lblusernamemu);
            this.panel3.Controls.Add(this.btnsaveCustomer);
            this.panel3.Controls.Add(this.btnclosescreen);
            this.panel3.Controls.Add(this.btnresetform);
            this.panel3.Controls.Add(this.btndeletecustomer);
            this.panel3.Controls.Add(this.tbcustomername);
            this.panel3.Controls.Add(this.lblmobile);
            this.panel3.Controls.Add(this.tbmobile);
            this.panel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel3.Location = new System.Drawing.Point(26, 126);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(552, 564);
            this.panel3.TabIndex = 50;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // dtpregdate
            // 
            this.dtpregdate.Location = new System.Drawing.Point(30, 264);
            this.dtpregdate.Name = "dtpregdate";
            this.dtpregdate.Size = new System.Drawing.Size(239, 24);
            this.dtpregdate.TabIndex = 63;
            // 
            // tbtime
            // 
            this.tbtime.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbtime.Location = new System.Drawing.Point(332, 251);
            this.tbtime.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbtime.Multiline = true;
            this.tbtime.Name = "tbtime";
            this.tbtime.PasswordChar = '*';
            this.tbtime.Size = new System.Drawing.Size(161, 37);
            this.tbtime.TabIndex = 62;
            this.tbtime.UseSystemPasswordChar = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(327, 224);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(123, 25);
            this.label8.TabIndex = 61;
            this.label8.Text = "Reg. Time :";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(25, 224);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(114, 25);
            this.label7.TabIndex = 60;
            this.label7.Text = "Reg. Date:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label9.Location = new System.Drawing.Point(509, 292);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(21, 25);
            this.label9.TabIndex = 59;
            this.label9.Text = "*";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label6.Location = new System.Drawing.Point(526, 105);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(21, 25);
            this.label6.TabIndex = 54;
            this.label6.Text = "*";
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lbl.Location = new System.Drawing.Point(526, 32);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(21, 25);
            this.lbl.TabIndex = 53;
            this.lbl.Text = "*";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(25, 304);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(105, 25);
            this.label5.TabIndex = 51;
            this.label5.Text = "Address :";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tbaddress
            // 
            this.tbaddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbaddress.Location = new System.Drawing.Point(219, 293);
            this.tbaddress.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbaddress.Multiline = true;
            this.tbaddress.Name = "tbaddress";
            this.tbaddress.PasswordChar = '*';
            this.tbaddress.Size = new System.Drawing.Size(284, 152);
            this.tbaddress.TabIndex = 52;
            this.tbaddress.UseSystemPasswordChar = true;
            // 
            // cbisactive
            // 
            this.cbisactive.AutoSize = true;
            this.cbisactive.BackColor = System.Drawing.Color.Red;
            this.cbisactive.ForeColor = System.Drawing.Color.White;
            this.cbisactive.Location = new System.Drawing.Point(226, 137);
            this.cbisactive.Name = "cbisactive";
            this.cbisactive.Size = new System.Drawing.Size(102, 22);
            this.cbisactive.TabIndex = 50;
            this.cbisactive.Text = "Is Active?";
            this.cbisactive.UseVisualStyleBackColor = false;
            this.cbisactive.CheckedChanged += new System.EventHandler(this.cbisactive_CheckedChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(25, 171);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 25);
            this.label4.TabIndex = 48;
            this.label4.Text = "Email :";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tbemail
            // 
            this.tbemail.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbemail.Location = new System.Drawing.Point(209, 172);
            this.tbemail.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbemail.Multiline = true;
            this.tbemail.Name = "tbemail";
            this.tbemail.PasswordChar = '*';
            this.tbemail.Size = new System.Drawing.Size(311, 37);
            this.tbemail.TabIndex = 49;
            this.tbemail.UseSystemPasswordChar = true;
            // 
            // btnsaveCustomer
            // 
            this.btnsaveCustomer.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnsaveCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnsaveCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsaveCustomer.Image = global::WFA_TFMS.Properties.Resources.Save;
            this.btnsaveCustomer.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnsaveCustomer.Location = new System.Drawing.Point(20, 460);
            this.btnsaveCustomer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnsaveCustomer.Name = "btnsaveCustomer";
            this.btnsaveCustomer.Size = new System.Drawing.Size(110, 88);
            this.btnsaveCustomer.TabIndex = 38;
            this.btnsaveCustomer.Text = "Save Customer";
            this.btnsaveCustomer.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnsaveCustomer.UseVisualStyleBackColor = false;
            this.btnsaveCustomer.Click += new System.EventHandler(this.btnsaveCustomer_Click);
            // 
            // btnclosescreen
            // 
            this.btnclosescreen.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnclosescreen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnclosescreen.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclosescreen.Image = global::WFA_TFMS.Properties.Resources.Closecreen;
            this.btnclosescreen.Location = new System.Drawing.Point(275, 461);
            this.btnclosescreen.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnclosescreen.Name = "btnclosescreen";
            this.btnclosescreen.Size = new System.Drawing.Size(110, 88);
            this.btnclosescreen.TabIndex = 46;
            this.btnclosescreen.Text = "Close Screen";
            this.btnclosescreen.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnclosescreen.UseVisualStyleBackColor = false;
            this.btnclosescreen.Click += new System.EventHandler(this.btnclosescreen_Click);
            // 
            // btnresetform
            // 
            this.btnresetform.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnresetform.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnresetform.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnresetform.Image = global::WFA_TFMS.Properties.Resources.Reset;
            this.btnresetform.Location = new System.Drawing.Point(400, 461);
            this.btnresetform.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnresetform.Name = "btnresetform";
            this.btnresetform.Size = new System.Drawing.Size(110, 88);
            this.btnresetform.TabIndex = 47;
            this.btnresetform.Text = "Reset Form";
            this.btnresetform.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnresetform.UseVisualStyleBackColor = false;
            // 
            // btndeletecustomer
            // 
            this.btndeletecustomer.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btndeletecustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btndeletecustomer.Enabled = false;
            this.btndeletecustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndeletecustomer.Image = global::WFA_TFMS.Properties.Resources.Delete1;
            this.btndeletecustomer.Location = new System.Drawing.Point(159, 461);
            this.btndeletecustomer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btndeletecustomer.Name = "btndeletecustomer";
            this.btndeletecustomer.Size = new System.Drawing.Size(110, 88);
            this.btndeletecustomer.TabIndex = 43;
            this.btndeletecustomer.Text = "Delete Customer";
            this.btndeletecustomer.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btndeletecustomer.UseVisualStyleBackColor = false;
            this.btndeletecustomer.Click += new System.EventHandler(this.btndeletecustomer_Click);
            // 
            // AddCustomer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gold;
            this.ClientSize = new System.Drawing.Size(1300, 705);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.groupBox1);
            this.Name = "AddCustomer";
            this.Text = "Manage Customer";
            this.Load += new System.EventHandler(this.AddCustomer_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomermanage)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.Button btnreferash;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.TextBox tbsearch;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgvCustomermanage;
        private System.Windows.Forms.Button btndeletecustomer;
        private System.Windows.Forms.TextBox tbmobile;
        private System.Windows.Forms.Button btnsaveCustomer;
        private System.Windows.Forms.Label lblmobile;
        private System.Windows.Forms.TextBox tbcustomername;
        private System.Windows.Forms.Label lblusernamemu;
        private System.Windows.Forms.Button btnresetform;
        private System.Windows.Forms.Button btnclosescreen;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbaddress;
        private System.Windows.Forms.CheckBox cbisactive;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbemail;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DateTimePicker dtpregdate;
        private System.Windows.Forms.TextBox tbtime;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
    }
}