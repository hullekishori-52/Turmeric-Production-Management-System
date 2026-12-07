namespace WFA_TFMS
{
    partial class PlaceRawMaterialOrderForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelSupplier;
        private System.Windows.Forms.ComboBox cmbSuppliers;
        private System.Windows.Forms.Label labelRawMaterial;
        private System.Windows.Forms.ComboBox cmbRawMaterials;
        private System.Windows.Forms.Label labelQuantity;
        private System.Windows.Forms.TextBox tbQuantity;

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
            this.labelSupplier = new System.Windows.Forms.Label();
            this.cmbSuppliers = new System.Windows.Forms.ComboBox();
            this.labelRawMaterial = new System.Windows.Forms.Label();
            this.cmbRawMaterials = new System.Windows.Forms.ComboBox();
            this.labelQuantity = new System.Windows.Forms.Label();
            this.tbQuantity = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tbTotalAmount = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.orderIdTextBox = new System.Windows.Forms.TextBox();
            this.Tbstock = new System.Windows.Forms.TextBox();
            this.tbpriceperunit = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.buttonPlaceOrder = new System.Windows.Forms.Button();
            this.btndeleteorder = new System.Windows.Forms.Button();
            this.gbplaceorder = new System.Windows.Forms.GroupBox();
            this.dgvplaceorder = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.gbplaceorder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvplaceorder)).BeginInit();
            this.SuspendLayout();
            // 
            // labelSupplier
            // 
            this.labelSupplier.AutoSize = true;
            this.labelSupplier.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSupplier.Location = new System.Drawing.Point(28, 40);
            this.labelSupplier.Name = "labelSupplier";
            this.labelSupplier.Size = new System.Drawing.Size(93, 22);
            this.labelSupplier.TabIndex = 0;
            this.labelSupplier.Text = "Supplier:";
            // 
            // cmbSuppliers
            // 
            this.cmbSuppliers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSuppliers.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSuppliers.FormattingEnabled = true;
            this.cmbSuppliers.Location = new System.Drawing.Point(227, 32);
            this.cmbSuppliers.Name = "cmbSuppliers";
            this.cmbSuppliers.Size = new System.Drawing.Size(200, 30);
            this.cmbSuppliers.TabIndex = 1;
            // 
            // labelRawMaterial
            // 
            this.labelRawMaterial.AutoSize = true;
            this.labelRawMaterial.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRawMaterial.Location = new System.Drawing.Point(27, 91);
            this.labelRawMaterial.Name = "labelRawMaterial";
            this.labelRawMaterial.Size = new System.Drawing.Size(138, 22);
            this.labelRawMaterial.TabIndex = 2;
            this.labelRawMaterial.Text = "Raw Material:";
            // 
            // cmbRawMaterials
            // 
            this.cmbRawMaterials.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRawMaterials.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbRawMaterials.FormattingEnabled = true;
            this.cmbRawMaterials.Location = new System.Drawing.Point(227, 83);
            this.cmbRawMaterials.Name = "cmbRawMaterials";
            this.cmbRawMaterials.Size = new System.Drawing.Size(200, 30);
            this.cmbRawMaterials.TabIndex = 3;
            // 
            // labelQuantity
            // 
            this.labelQuantity.AutoSize = true;
            this.labelQuantity.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelQuantity.Location = new System.Drawing.Point(27, 188);
            this.labelQuantity.Name = "labelQuantity";
            this.labelQuantity.Size = new System.Drawing.Size(94, 22);
            this.labelQuantity.TabIndex = 4;
            this.labelQuantity.Text = "Quantity:";
            // 
            // tbQuantity
            // 
            this.tbQuantity.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbQuantity.Location = new System.Drawing.Point(227, 188);
            this.tbQuantity.Name = "tbQuantity";
            this.tbQuantity.Size = new System.Drawing.Size(200, 29);
            this.tbQuantity.TabIndex = 5;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(27, 23);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(561, 76);
            this.panel1.TabIndex = 54;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Modern No. 20", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(32, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(445, 40);
            this.label1.TabIndex = 48;
            this.label1.Text = "Place Raw Material Order";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.button1);
            this.panel2.Controls.Add(this.tbTotalAmount);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.orderIdTextBox);
            this.panel2.Controls.Add(this.Tbstock);
            this.panel2.Controls.Add(this.tbpriceperunit);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.labelSupplier);
            this.panel2.Controls.Add(this.cmbSuppliers);
            this.panel2.Controls.Add(this.labelRawMaterial);
            this.panel2.Controls.Add(this.cmbRawMaterials);
            this.panel2.Controls.Add(this.labelQuantity);
            this.panel2.Controls.Add(this.tbQuantity);
            this.panel2.Location = new System.Drawing.Point(27, 115);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(561, 506);
            this.panel2.TabIndex = 56;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // tbTotalAmount
            // 
            this.tbTotalAmount.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbTotalAmount.Location = new System.Drawing.Point(227, 341);
            this.tbTotalAmount.Name = "tbTotalAmount";
            this.tbTotalAmount.Size = new System.Drawing.Size(200, 29);
            this.tbTotalAmount.TabIndex = 78;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(27, 344);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(146, 22);
            this.label2.TabIndex = 77;
            this.label2.Text = "Total Amount :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(35, 400);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(324, 22);
            this.label3.TabIndex = 76;
            this.label3.Text = "Selecte purchase order Details ID :";
            // 
            // orderIdTextBox
            // 
            this.orderIdTextBox.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.orderIdTextBox.Location = new System.Drawing.Point(218, 425);
            this.orderIdTextBox.Name = "orderIdTextBox";
            this.orderIdTextBox.Size = new System.Drawing.Size(200, 29);
            this.orderIdTextBox.TabIndex = 75;
            // 
            // Tbstock
            // 
            this.Tbstock.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Tbstock.Location = new System.Drawing.Point(227, 140);
            this.Tbstock.Name = "Tbstock";
            this.Tbstock.Size = new System.Drawing.Size(200, 29);
            this.Tbstock.TabIndex = 72;
            // 
            // tbpriceperunit
            // 
            this.tbpriceperunit.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbpriceperunit.Location = new System.Drawing.Point(227, 243);
            this.tbpriceperunit.Name = "tbpriceperunit";
            this.tbpriceperunit.Size = new System.Drawing.Size(200, 29);
            this.tbpriceperunit.TabIndex = 71;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(27, 246);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(145, 22);
            this.label7.TabIndex = 70;
            this.label7.Text = "price per unit :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(27, 147);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 22);
            this.label4.TabIndex = 61;
            this.label4.Text = "Stock:";
            // 
            // buttonPlaceOrder
            // 
            this.buttonPlaceOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.buttonPlaceOrder.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonPlaceOrder.Location = new System.Drawing.Point(651, 115);
            this.buttonPlaceOrder.Name = "buttonPlaceOrder";
            this.buttonPlaceOrder.Size = new System.Drawing.Size(133, 49);
            this.buttonPlaceOrder.TabIndex = 58;
            this.buttonPlaceOrder.Text = "Place Order";
            this.buttonPlaceOrder.UseVisualStyleBackColor = false;
            this.buttonPlaceOrder.Click += new System.EventHandler(this.buttonPlaceOrder_Click_1);
            // 
            // btndeleteorder
            // 
            this.btndeleteorder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btndeleteorder.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndeleteorder.Location = new System.Drawing.Point(811, 115);
            this.btndeleteorder.Name = "btndeleteorder";
            this.btndeleteorder.Size = new System.Drawing.Size(147, 49);
            this.btndeleteorder.TabIndex = 74;
            this.btndeleteorder.Text = "Delete Order";
            this.btndeleteorder.UseVisualStyleBackColor = false;
            this.btndeleteorder.Click += new System.EventHandler(this.btndeleteorder_Click);
            // 
            // gbplaceorder
            // 
            this.gbplaceorder.Controls.Add(this.dgvplaceorder);
            this.gbplaceorder.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbplaceorder.Location = new System.Drawing.Point(610, 199);
            this.gbplaceorder.Name = "gbplaceorder";
            this.gbplaceorder.Size = new System.Drawing.Size(642, 378);
            this.gbplaceorder.TabIndex = 57;
            this.gbplaceorder.TabStop = false;
            this.gbplaceorder.Text = "Plased Raw Material Orders View";
            // 
            // dgvplaceorder
            // 
            this.dgvplaceorder.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvplaceorder.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvplaceorder.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvplaceorder.Location = new System.Drawing.Point(14, 21);
            this.dgvplaceorder.Name = "dgvplaceorder";
            this.dgvplaceorder.RowTemplate.Height = 24;
            this.dgvplaceorder.Size = new System.Drawing.Size(622, 336);
            this.dgvplaceorder.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.button1.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(227, 294);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(200, 33);
            this.button1.TabIndex = 79;
            this.button1.Text = "Total Amount";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // PlaceRawMaterialOrderForm
            // 
            this.BackColor = System.Drawing.Color.Gold;
            this.ClientSize = new System.Drawing.Size(1264, 647);
            this.Controls.Add(this.btndeleteorder);
            this.Controls.Add(this.gbplaceorder);
            this.Controls.Add(this.buttonPlaceOrder);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "PlaceRawMaterialOrderForm";
            this.Text = "Place Raw Material Order";
            this.Load += new System.EventHandler(this.PlaceRawMaterialOrderForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.gbplaceorder.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvplaceorder)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox gbplaceorder;
        private System.Windows.Forms.DataGridView dgvplaceorder;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox Tbstock;
        private System.Windows.Forms.TextBox tbpriceperunit;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btndeleteorder;
        private System.Windows.Forms.TextBox orderIdTextBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button buttonPlaceOrder;
        private System.Windows.Forms.TextBox tbTotalAmount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button1;
    }
}
