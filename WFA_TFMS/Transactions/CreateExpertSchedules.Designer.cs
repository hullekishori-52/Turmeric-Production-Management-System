namespace TurmericShopManagement
{
    partial class CreateExportSchedulesForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelExportItem;
        private System.Windows.Forms.ComboBox comboBoxExportItems;
        private System.Windows.Forms.Label labelDestination;
        private System.Windows.Forms.TextBox textBoxDestination;
        private System.Windows.Forms.Label labelQuantity;
        private System.Windows.Forms.TextBox textBoxQuantity;
        private System.Windows.Forms.Label labelExportDate;
        private System.Windows.Forms.DateTimePicker dateTimePickerExportDate;
        private System.Windows.Forms.Button buttonSaveSchedule;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.DataGridView dataGridViewSchedules;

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
            this.labelExportItem = new System.Windows.Forms.Label();
            this.comboBoxExportItems = new System.Windows.Forms.ComboBox();
            this.labelDestination = new System.Windows.Forms.Label();
            this.textBoxDestination = new System.Windows.Forms.TextBox();
            this.labelQuantity = new System.Windows.Forms.Label();
            this.textBoxQuantity = new System.Windows.Forms.TextBox();
            this.labelExportDate = new System.Windows.Forms.Label();
            this.dateTimePickerExportDate = new System.Windows.Forms.DateTimePicker();
            this.buttonSaveSchedule = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            this.dataGridViewSchedules = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSchedules)).BeginInit();
            this.SuspendLayout();
            // 
            // labelExportItem
            // 
            this.labelExportItem.AutoSize = true;
            this.labelExportItem.Location = new System.Drawing.Point(20, 20);
            this.labelExportItem.Name = "labelExportItem";
            this.labelExportItem.Size = new System.Drawing.Size(65, 13);
            this.labelExportItem.TabIndex = 0;
            this.labelExportItem.Text = "Export Item:";
            // 
            // comboBoxExportItems
            // 
            this.comboBoxExportItems.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxExportItems.FormattingEnabled = true;
            this.comboBoxExportItems.Location = new System.Drawing.Point(120, 17);
            this.comboBoxExportItems.Name = "comboBoxExportItems";
            this.comboBoxExportItems.Size = new System.Drawing.Size(200, 21);
            this.comboBoxExportItems.TabIndex = 1;
            // 
            // labelDestination
            // 
            this.labelDestination.AutoSize = true;
            this.labelDestination.Location = new System.Drawing.Point(20, 60);
            this.labelDestination.Name = "labelDestination";
            this.labelDestination.Size = new System.Drawing.Size(63, 13);
            this.labelDestination.TabIndex = 2;
            this.labelDestination.Text = "Destination:";
            // 
            // textBoxDestination
            // 
            this.textBoxDestination.Location = new System.Drawing.Point(120, 57);
            this.textBoxDestination.Name = "textBoxDestination";
            this.textBoxDestination.Size = new System.Drawing.Size(200, 20);
            this.textBoxDestination.TabIndex = 3;
            // 
            // labelQuantity
            // 
            this.labelQuantity.AutoSize = true;
            this.labelQuantity.Location = new System.Drawing.Point(20, 100);
            this.labelQuantity.Name = "labelQuantity";
            this.labelQuantity.Size = new System.Drawing.Size(49, 13);
            this.labelQuantity.TabIndex = 4;
            this.labelQuantity.Text = "Quantity:";
            // 
            // textBoxQuantity
            // 
            this.textBoxQuantity.Location = new System.Drawing.Point(120, 97);
            this.textBoxQuantity.Name = "textBoxQuantity";
            this.textBoxQuantity.Size = new System.Drawing.Size(200, 20);
            this.textBoxQuantity.TabIndex = 5;
            // 
            // labelExportDate
            // 
            this.labelExportDate.AutoSize = true;
            this.labelExportDate.Location = new System.Drawing.Point(20, 140);
            this.labelExportDate.Name = "labelExportDate";
            this.labelExportDate.Size = new System.Drawing.Size(69, 13);
            this.labelExportDate.TabIndex = 6;
            this.labelExportDate.Text = "Export Date:";
            // 
            // dateTimePickerExportDate
            // 
            this.dateTimePickerExportDate.Location = new System.Drawing.Point(120, 137);
            this.dateTimePickerExportDate.Name = "dateTimePickerExportDate";
            this.dateTimePickerExportDate.Size = new System.Drawing.Size(200, 20);
            this.dateTimePickerExportDate.TabIndex = 7;
            // 
            // buttonSaveSchedule
            // 
            this.buttonSaveSchedule.Location = new System.Drawing.Point(120, 180);
            this.buttonSaveSchedule.Name = "buttonSaveSchedule";
            this.buttonSaveSchedule.Size = new System.Drawing.Size(95, 23);
            this.buttonSaveSchedule.TabIndex = 8;
            this.buttonSaveSchedule.Text = "Save Schedule";
            this.buttonSaveSchedule.UseVisualStyleBackColor = true;
            this.buttonSaveSchedule.Click += new System.EventHandler(this.buttonSaveSchedule_Click);
            // 
            // buttonClose
            // 
            this.buttonClose.Location = new System.Drawing.Point(225, 180);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(95, 23);
            this.buttonClose.TabIndex = 9;
            this.buttonClose.Text = "Close";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // dataGridViewSchedules
            // 
            this.dataGridViewSchedules.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSchedules.Location = new System.Drawing.Point(20, 220);
            this.dataGridViewSchedules.Name = "dataGridViewSchedules";
            this.dataGridViewSchedules.Size = new System.Drawing.Size(400, 150);
            this.dataGridViewSchedules.TabIndex = 10;
            // 
            // CreateExportSchedulesForm
            // 
            this.ClientSize = new System.Drawing.Size(450, 400);
            this.Controls.Add(this.dataGridViewSchedules);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.buttonSaveSchedule);
            this.Controls.Add(this.dateTimePickerExportDate);
            this.Controls.Add(this.labelExportDate);
            this.Controls.Add(this.textBoxQuantity);
            this.Controls.Add(this.labelQuantity);
            this.Controls.Add(this.textBoxDestination);
            this.Controls.Add(this.labelDestination);
            this.Controls.Add(this.comboBoxExportItems);
            this.Controls.Add(this.labelExportItem);
            this.Name = "CreateExportSchedulesForm";
            this.Text = "Create Export Schedules";
            this.Load += new System.EventHandler(this.CreateExportSchedulesForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSchedules)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}