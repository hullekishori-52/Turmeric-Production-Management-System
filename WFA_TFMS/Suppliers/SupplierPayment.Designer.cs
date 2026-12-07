namespace WFA_TFMS
{
    partial class SupplierPayment
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cmbSuppliers = new System.Windows.Forms.ComboBox();
            this.labelSupplier = new System.Windows.Forms.Label();
            this.dataGridViewTransactions = new System.Windows.Forms.DataGridView();
            this.buttonGenerateBill = new System.Windows.Forms.Button();
            this.txtTotalAmount = new System.Windows.Forms.TextBox();
            this.textBoxGST = new System.Windows.Forms.TextBox();
            this.textBoxFinalAmount = new System.Windows.Forms.TextBox();
            this.buttonSaveBill = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbselectorderdetails = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lblPaymentDate = new System.Windows.Forms.Label();
            this.dtpPaymentDate = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.tbpay = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTransactions)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbSuppliers
            // 
            this.cmbSuppliers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSuppliers.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSuppliers.Location = new System.Drawing.Point(240, 110);
            this.cmbSuppliers.Name = "cmbSuppliers";
            this.cmbSuppliers.Size = new System.Drawing.Size(198, 33);
            this.cmbSuppliers.TabIndex = 0;
            this.cmbSuppliers.SelectedIndexChanged += new System.EventHandler(this.cmbSuppliers_SelectedIndexChanged);
            // 
            // labelSupplier
            // 
            this.labelSupplier.Font = new System.Drawing.Font("Modern No. 20", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSupplier.Location = new System.Drawing.Point(12, 118);
            this.labelSupplier.Name = "labelSupplier";
            this.labelSupplier.Size = new System.Drawing.Size(203, 23);
            this.labelSupplier.TabIndex = 1;
            this.labelSupplier.Text = "Select Supplier :";
            // 
            // dataGridViewTransactions
            // 
            this.dataGridViewTransactions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewTransactions.Location = new System.Drawing.Point(27, 412);
            this.dataGridViewTransactions.Name = "dataGridViewTransactions";
            this.dataGridViewTransactions.Size = new System.Drawing.Size(924, 173);
            this.dataGridViewTransactions.TabIndex = 5;
            // 
            // buttonGenerateBill
            // 
            this.buttonGenerateBill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.buttonGenerateBill.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonGenerateBill.Location = new System.Drawing.Point(849, 217);
            this.buttonGenerateBill.Name = "buttonGenerateBill";
            this.buttonGenerateBill.Size = new System.Drawing.Size(106, 42);
            this.buttonGenerateBill.TabIndex = 6;
            this.buttonGenerateBill.Text = "Generate ";
            this.buttonGenerateBill.UseVisualStyleBackColor = false;
            this.buttonGenerateBill.Click += new System.EventHandler(this.buttonGenerateBill_Click);
            // 
            // txtTotalAmount
            // 
            this.txtTotalAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalAmount.Location = new System.Drawing.Point(633, 170);
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.Size = new System.Drawing.Size(203, 30);
            this.txtTotalAmount.TabIndex = 7;
            // 
            // textBoxGST
            // 
            this.textBoxGST.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxGST.Location = new System.Drawing.Point(633, 121);
            this.textBoxGST.Name = "textBoxGST";
            this.textBoxGST.Size = new System.Drawing.Size(203, 30);
            this.textBoxGST.TabIndex = 8;
            // 
            // textBoxFinalAmount
            // 
            this.textBoxFinalAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxFinalAmount.Location = new System.Drawing.Point(633, 229);
            this.textBoxFinalAmount.Name = "textBoxFinalAmount";
            this.textBoxFinalAmount.Size = new System.Drawing.Size(207, 30);
            this.textBoxFinalAmount.TabIndex = 9;
            // 
            // buttonSaveBill
            // 
            this.buttonSaveBill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.buttonSaveBill.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSaveBill.Location = new System.Drawing.Point(27, 352);
            this.buttonSaveBill.Name = "buttonSaveBill";
            this.buttonSaveBill.Size = new System.Drawing.Size(109, 45);
            this.buttonSaveBill.TabIndex = 10;
            this.buttonSaveBill.Text = "Save ";
            this.buttonSaveBill.UseVisualStyleBackColor = false;
            this.buttonSaveBill.Click += new System.EventHandler(this.buttonSaveBill_Click_1);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(499, 226);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 23);
            this.label1.TabIndex = 12;
            this.label1.Text = "Final Amount :";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(499, 120);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 23);
            this.label3.TabIndex = 14;
            this.label3.Text = "GST :";
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(499, 171);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(81, 23);
            this.label5.TabIndex = 16;
            this.label5.Text = "Total Amount:";
            // 
            // cmbselectorderdetails
            // 
            this.cmbselectorderdetails.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbselectorderdetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbselectorderdetails.Location = new System.Drawing.Point(240, 161);
            this.cmbselectorderdetails.Name = "cmbselectorderdetails";
            this.cmbselectorderdetails.Size = new System.Drawing.Size(207, 33);
            this.cmbselectorderdetails.TabIndex = 18;
            this.cmbselectorderdetails.SelectedIndexChanged += new System.EventHandler(this.cmbselectorderdetails_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Modern No. 20", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 169);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(220, 23);
            this.label4.TabIndex = 19;
            this.label4.Text = "Invoice ID  :";
            // 
            // lblPaymentDate
            // 
            this.lblPaymentDate.AutoSize = true;
            this.lblPaymentDate.Font = new System.Drawing.Font("Modern No. 20", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentDate.Location = new System.Drawing.Point(12, 237);
            this.lblPaymentDate.Name = "lblPaymentDate";
            this.lblPaymentDate.Size = new System.Drawing.Size(168, 25);
            this.lblPaymentDate.TabIndex = 20;
            this.lblPaymentDate.Text = "Payment Date:";
            // 
            // dtpPaymentDate
            // 
            this.dtpPaymentDate.Enabled = false;
            this.dtpPaymentDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpPaymentDate.Location = new System.Drawing.Point(246, 232);
            this.dtpPaymentDate.Name = "dtpPaymentDate";
            this.dtpPaymentDate.Size = new System.Drawing.Size(200, 30);
            this.dtpPaymentDate.TabIndex = 21;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Modern No. 20", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(22, 306);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.TabIndex = 23;
            this.label2.Text = "Payment : ";
            // 
            // tbpay
            // 
            this.tbpay.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbpay.Location = new System.Drawing.Point(246, 300);
            this.tbpay.Name = "tbpay";
            this.tbpay.Size = new System.Drawing.Size(198, 30);
            this.tbpay.TabIndex = 22;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Red;
            this.label6.Location = new System.Drawing.Point(453, 310);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(141, 25);
            this.label6.TabIndex = 29;
            this.label6.Text = "Paid/Pending";
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Modern No. 20", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(12, 23);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(619, 58);
            this.label7.TabIndex = 30;
            this.label7.Text = "Supplier Payment";
            // 
            // SupplierPayment
            // 
            this.BackColor = System.Drawing.Color.Gold;
            this.ClientSize = new System.Drawing.Size(963, 597);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbpay);
            this.Controls.Add(this.lblPaymentDate);
            this.Controls.Add(this.dtpPaymentDate);
            this.Controls.Add(this.cmbselectorderdetails);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbSuppliers);
            this.Controls.Add(this.labelSupplier);
            this.Controls.Add(this.dataGridViewTransactions);
            this.Controls.Add(this.buttonGenerateBill);
            this.Controls.Add(this.txtTotalAmount);
            this.Controls.Add(this.textBoxGST);
            this.Controls.Add(this.textBoxFinalAmount);
            this.Controls.Add(this.buttonSaveBill);
            this.Name = "SupplierPayment";
            this.Load += new System.EventHandler(this.SupplierPayment_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTransactions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.ComboBox cmbSuppliers;
        private System.Windows.Forms.Label labelSupplier;
        private System.Windows.Forms.DataGridView dataGridViewTransactions;
        private System.Windows.Forms.Button buttonGenerateBill;
        private System.Windows.Forms.TextBox txtTotalAmount;
        private System.Windows.Forms.TextBox textBoxGST;
        private System.Windows.Forms.TextBox textBoxFinalAmount;
        private System.Windows.Forms.Button buttonSaveBill;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbselectorderdetails;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblPaymentDate;
        private System.Windows.Forms.DateTimePicker dtpPaymentDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbpay;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
    }

    }
