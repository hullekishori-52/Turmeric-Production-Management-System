namespace WFA_TFMS
{
    partial class WorkerAttendance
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnview = new System.Windows.Forms.Button();
            this.dgvviewattendance = new System.Windows.Forms.DataGridView();
            this.lblAttendanceStatus = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblEmployee = new System.Windows.Forms.Label();
            this.btnSaveAttendance = new System.Windows.Forms.Button();
            this.cmbAttendanceStatus = new System.Windows.Forms.ComboBox();
            this.dtpAttendanceDate = new System.Windows.Forms.DateTimePicker();
            this.cmbEmployee = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.lblOurtimehours = new System.Windows.Forms.Label();
            this.lblintime = new System.Windows.Forms.Label();
            this.lblshift = new System.Windows.Forms.Label();
            this.lblouttime = new System.Windows.Forms.Label();
            this.dtpIntime = new System.Windows.Forms.DateTimePicker();
            this.dtpoutTime = new System.Windows.Forms.DateTimePicker();
            this.cmbshift = new System.Windows.Forms.ComboBox();
            this.tbourtimehours = new System.Windows.Forms.TextBox();
            this.tbNotes = new System.Windows.Forms.TextBox();
            this.btnupdatecheckouttime = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvviewattendance)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(24, 44);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1166, 78);
            this.panel1.TabIndex = 19;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Modern No. 20", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(443, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(330, 38);
            this.label1.TabIndex = 0;
            this.label1.Text = "Worker Attendance";
            // 
            // btnview
            // 
            this.btnview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnview.Font = new System.Drawing.Font("Modern No. 20", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnview.Location = new System.Drawing.Point(187, 599);
            this.btnview.Name = "btnview";
            this.btnview.Size = new System.Drawing.Size(198, 59);
            this.btnview.TabIndex = 18;
            this.btnview.Text = "View Attendance";
            this.btnview.UseVisualStyleBackColor = false;
            this.btnview.Click += new System.EventHandler(this.btnview_Click);
            // 
            // dgvviewattendance
            // 
            this.dgvviewattendance.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvviewattendance.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvviewattendance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvviewattendance.Location = new System.Drawing.Point(541, 179);
            this.dgvviewattendance.Name = "dgvviewattendance";
            this.dgvviewattendance.RowTemplate.Height = 24;
            this.dgvviewattendance.Size = new System.Drawing.Size(649, 401);
            this.dgvviewattendance.TabIndex = 17;
            this.dgvviewattendance.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvviewattendance_CellDoubleClick);
            // 
            // lblAttendanceStatus
            // 
            this.lblAttendanceStatus.AutoSize = true;
            this.lblAttendanceStatus.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAttendanceStatus.Location = new System.Drawing.Point(44, 384);
            this.lblAttendanceStatus.Name = "lblAttendanceStatus";
            this.lblAttendanceStatus.Size = new System.Drawing.Size(178, 22);
            this.lblAttendanceStatus.TabIndex = 16;
            this.lblAttendanceStatus.Text = "Attendance Status:";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.Location = new System.Drawing.Point(44, 221);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(165, 22);
            this.lblDate.TabIndex = 15;
            this.lblDate.Text = "Attendance Date:";
            // 
            // lblEmployee
            // 
            this.lblEmployee.AutoSize = true;
            this.lblEmployee.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmployee.Location = new System.Drawing.Point(51, 153);
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.Size = new System.Drawing.Size(150, 22);
            this.lblEmployee.TabIndex = 14;
            this.lblEmployee.Text = "Select Worker :";
            // 
            // btnSaveAttendance
            // 
            this.btnSaveAttendance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnSaveAttendance.Font = new System.Drawing.Font("Modern No. 20", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveAttendance.Location = new System.Drawing.Point(24, 601);
            this.btnSaveAttendance.Name = "btnSaveAttendance";
            this.btnSaveAttendance.Size = new System.Drawing.Size(121, 57);
            this.btnSaveAttendance.TabIndex = 13;
            this.btnSaveAttendance.Text = "Save Attendance";
            this.btnSaveAttendance.UseVisualStyleBackColor = false;
            this.btnSaveAttendance.Click += new System.EventHandler(this.btnSaveAttendance_Click);
            // 
            // cmbAttendanceStatus
            // 
            this.cmbAttendanceStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAttendanceStatus.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbAttendanceStatus.FormattingEnabled = true;
            this.cmbAttendanceStatus.Items.AddRange(new object[] {
            "Present",
            "Absent",
            "Late",
            "Leave"});
            this.cmbAttendanceStatus.Location = new System.Drawing.Point(286, 381);
            this.cmbAttendanceStatus.Name = "cmbAttendanceStatus";
            this.cmbAttendanceStatus.Size = new System.Drawing.Size(200, 30);
            this.cmbAttendanceStatus.TabIndex = 12;
            // 
            // dtpAttendanceDate
            // 
            this.dtpAttendanceDate.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpAttendanceDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpAttendanceDate.Location = new System.Drawing.Point(286, 221);
            this.dtpAttendanceDate.Name = "dtpAttendanceDate";
            this.dtpAttendanceDate.Size = new System.Drawing.Size(200, 29);
            this.dtpAttendanceDate.TabIndex = 11;
            // 
            // cmbEmployee
            // 
            this.cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmployee.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEmployee.FormattingEnabled = true;
            this.cmbEmployee.Location = new System.Drawing.Point(286, 153);
            this.cmbEmployee.Name = "cmbEmployee";
            this.cmbEmployee.Size = new System.Drawing.Size(200, 30);
            this.cmbEmployee.TabIndex = 10;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.button1.Font = new System.Drawing.Font("Modern No. 20", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(404, 599);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(198, 59);
            this.button1.TabIndex = 20;
            this.button1.Text = "Cancel";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(44, 551);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(155, 22);
            this.label2.TabIndex = 21;
            this.label2.Text = "Notes/Remarks :";
            // 
            // lblOurtimehours
            // 
            this.lblOurtimehours.AutoSize = true;
            this.lblOurtimehours.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOurtimehours.Location = new System.Drawing.Point(44, 503);
            this.lblOurtimehours.Name = "lblOurtimehours";
            this.lblOurtimehours.Size = new System.Drawing.Size(168, 22);
            this.lblOurtimehours.TabIndex = 22;
            this.lblOurtimehours.Text = "Our Time Hours :";
            // 
            // lblintime
            // 
            this.lblintime.AutoSize = true;
            this.lblintime.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblintime.Location = new System.Drawing.Point(59, 279);
            this.lblintime.Name = "lblintime";
            this.lblintime.Size = new System.Drawing.Size(184, 22);
            this.lblintime.TabIndex = 23;
            this.lblintime.Text = "Checked-In-Time  :";
            // 
            // lblshift
            // 
            this.lblshift.AutoSize = true;
            this.lblshift.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblshift.Location = new System.Drawing.Point(44, 449);
            this.lblshift.Name = "lblshift";
            this.lblshift.Size = new System.Drawing.Size(68, 22);
            this.lblshift.TabIndex = 24;
            this.lblshift.Text = "Shift :";
            // 
            // lblouttime
            // 
            this.lblouttime.AutoSize = true;
            this.lblouttime.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblouttime.Location = new System.Drawing.Point(59, 329);
            this.lblouttime.Name = "lblouttime";
            this.lblouttime.Size = new System.Drawing.Size(189, 22);
            this.lblouttime.TabIndex = 25;
            this.lblouttime.Text = "Checked-Out-Time :";
            // 
            // dtpIntime
            // 
            this.dtpIntime.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpIntime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpIntime.Location = new System.Drawing.Point(286, 274);
            this.dtpIntime.Name = "dtpIntime";
            this.dtpIntime.Size = new System.Drawing.Size(200, 29);
            this.dtpIntime.TabIndex = 26;
            // 
            // dtpoutTime
            // 
            this.dtpoutTime.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpoutTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpoutTime.Location = new System.Drawing.Point(286, 324);
            this.dtpoutTime.Name = "dtpoutTime";
            this.dtpoutTime.Size = new System.Drawing.Size(200, 29);
            this.dtpoutTime.TabIndex = 27;
            // 
            // cmbshift
            // 
            this.cmbshift.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbshift.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbshift.FormattingEnabled = true;
            this.cmbshift.Items.AddRange(new object[] {
            "Morning",
            "Evening",
            "Night"});
            this.cmbshift.Location = new System.Drawing.Point(286, 449);
            this.cmbshift.Name = "cmbshift";
            this.cmbshift.Size = new System.Drawing.Size(200, 30);
            this.cmbshift.TabIndex = 28;
            // 
            // tbourtimehours
            // 
            this.tbourtimehours.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbourtimehours.Location = new System.Drawing.Point(286, 500);
            this.tbourtimehours.Name = "tbourtimehours";
            this.tbourtimehours.Size = new System.Drawing.Size(200, 29);
            this.tbourtimehours.TabIndex = 29;
            // 
            // tbNotes
            // 
            this.tbNotes.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNotes.Location = new System.Drawing.Point(286, 551);
            this.tbNotes.Name = "tbNotes";
            this.tbNotes.Size = new System.Drawing.Size(200, 29);
            this.tbNotes.TabIndex = 30;
            // 
            // btnupdatecheckouttime
            // 
            this.btnupdatecheckouttime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnupdatecheckouttime.Font = new System.Drawing.Font("Modern No. 20", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnupdatecheckouttime.Location = new System.Drawing.Point(655, 599);
            this.btnupdatecheckouttime.Name = "btnupdatecheckouttime";
            this.btnupdatecheckouttime.Size = new System.Drawing.Size(312, 59);
            this.btnupdatecheckouttime.TabIndex = 31;
            this.btnupdatecheckouttime.Text = "Update Check out Time";
            this.btnupdatecheckouttime.UseVisualStyleBackColor = false;
            this.btnupdatecheckouttime.Click += new System.EventHandler(this.btnupdatecheckouttime_Click);
            // 
            // WorkerAttendance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gold;
            this.ClientSize = new System.Drawing.Size(1202, 680);
            this.Controls.Add(this.btnupdatecheckouttime);
            this.Controls.Add(this.tbNotes);
            this.Controls.Add(this.tbourtimehours);
            this.Controls.Add(this.cmbshift);
            this.Controls.Add(this.dtpoutTime);
            this.Controls.Add(this.dtpIntime);
            this.Controls.Add(this.lblouttime);
            this.Controls.Add(this.lblshift);
            this.Controls.Add(this.lblintime);
            this.Controls.Add(this.lblOurtimehours);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnview);
            this.Controls.Add(this.dgvviewattendance);
            this.Controls.Add(this.lblAttendanceStatus);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblEmployee);
            this.Controls.Add(this.btnSaveAttendance);
            this.Controls.Add(this.cmbAttendanceStatus);
            this.Controls.Add(this.dtpAttendanceDate);
            this.Controls.Add(this.cmbEmployee);
            this.Name = "WorkerAttendance";
            this.Text = "WorkerAttendance";
            this.Load += new System.EventHandler(this.WorkerAttendance_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvviewattendance)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnview;
        private System.Windows.Forms.DataGridView dgvviewattendance;
        private System.Windows.Forms.Label lblAttendanceStatus;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblEmployee;
        private System.Windows.Forms.Button btnSaveAttendance;
        private System.Windows.Forms.ComboBox cmbAttendanceStatus;
        private System.Windows.Forms.DateTimePicker dtpAttendanceDate;
        private System.Windows.Forms.ComboBox cmbEmployee;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblOurtimehours;
        private System.Windows.Forms.Label lblintime;
        private System.Windows.Forms.Label lblshift;
        private System.Windows.Forms.Label lblouttime;
        private System.Windows.Forms.DateTimePicker dtpIntime;
        private System.Windows.Forms.DateTimePicker dtpoutTime;
        private System.Windows.Forms.ComboBox cmbshift;
        private System.Windows.Forms.TextBox tbourtimehours;
        private System.Windows.Forms.TextBox tbNotes;
        private System.Windows.Forms.Button btnupdatecheckouttime;
    }
}