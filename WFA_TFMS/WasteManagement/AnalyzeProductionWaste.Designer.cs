namespace WFA_TFMS
{
    partial class AnalyzeProductionWaste
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Button to load production waste data
        /// </summary>
        private System.Windows.Forms.Button btnLoadWasteData;

        /// <summary>
        /// DataGridView to display production waste records
        /// </summary>
        private System.Windows.Forms.DataGridView dgvWasteRecords;

        /// <summary>
        /// Button to analyze selected waste records
        /// </summary>
        private System.Windows.Forms.Button btnAnalyzeWaste;

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.btnLoadWasteData = new System.Windows.Forms.Button();
            this.dgvWasteRecords = new System.Windows.Forms.DataGridView();
            this.btnAnalyzeWaste = new System.Windows.Forms.Button();
            this.txtWasteType = new System.Windows.Forms.TextBox();
            this.cmbProductionID = new System.Windows.Forms.ComboBox();
            this.dtpWasteDate = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.lblNotes = new System.Windows.Forms.Label();
            this.lblWasteDate = new System.Windows.Forms.Label();
            this.lblWasteQuantity = new System.Windows.Forms.Label();
            this.lblWasteType = new System.Windows.Forms.Label();
            this.numWasteQuantity = new System.Windows.Forms.NumericUpDown();
            this.rtbNotes = new System.Windows.Forms.RichTextBox();
            this.chartWasteAnalysis = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnAddWaste = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnUpdateWaste = new System.Windows.Forms.Button();
            this.btnDeleteWaste = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWasteRecords)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWasteQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartWasteAnalysis)).BeginInit();
            this.SuspendLayout();
            // 
            // btnLoadWasteData
            // 
            this.btnLoadWasteData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnLoadWasteData.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoadWasteData.Location = new System.Drawing.Point(510, 178);
            this.btnLoadWasteData.Name = "btnLoadWasteData";
            this.btnLoadWasteData.Size = new System.Drawing.Size(209, 34);
            this.btnLoadWasteData.TabIndex = 0;
            this.btnLoadWasteData.Text = "Load Waste Data";
            this.btnLoadWasteData.UseVisualStyleBackColor = false;
            // 
            // dgvWasteRecords
            // 
            this.dgvWasteRecords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvWasteRecords.Location = new System.Drawing.Point(524, 218);
            this.dgvWasteRecords.Name = "dgvWasteRecords";
            this.dgvWasteRecords.Size = new System.Drawing.Size(463, 455);
            this.dgvWasteRecords.TabIndex = 1;
            this.dgvWasteRecords.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProductionWaste_CellContentClick);
            // 
            // btnAnalyzeWaste
            // 
            this.btnAnalyzeWaste.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnAnalyzeWaste.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnalyzeWaste.Location = new System.Drawing.Point(993, 175);
            this.btnAnalyzeWaste.Name = "btnAnalyzeWaste";
            this.btnAnalyzeWaste.Size = new System.Drawing.Size(230, 37);
            this.btnAnalyzeWaste.TabIndex = 6;
            this.btnAnalyzeWaste.Text = "Analyze Waste Data";
            this.btnAnalyzeWaste.UseVisualStyleBackColor = false;
            // 
            // txtWasteType
            // 
            this.txtWasteType.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWasteType.Location = new System.Drawing.Point(283, 190);
            this.txtWasteType.Name = "txtWasteType";
            this.txtWasteType.Size = new System.Drawing.Size(210, 30);
            this.txtWasteType.TabIndex = 8;
            // 
            // cmbProductionID
            // 
            this.cmbProductionID.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbProductionID.FormattingEnabled = true;
            this.cmbProductionID.Location = new System.Drawing.Point(283, 139);
            this.cmbProductionID.Name = "cmbProductionID";
            this.cmbProductionID.Size = new System.Drawing.Size(210, 33);
            this.cmbProductionID.TabIndex = 9;
            // 
            // dtpWasteDate
            // 
            this.dtpWasteDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpWasteDate.Location = new System.Drawing.Point(275, 312);
            this.dtpWasteDate.Name = "dtpWasteDate";
            this.dtpWasteDate.Size = new System.Drawing.Size(200, 30);
            this.dtpWasteDate.TabIndex = 10;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(45, 144);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(232, 22);
            this.label2.TabIndex = 11;
            this.label2.Text = "Select production batch :";
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotes.Location = new System.Drawing.Point(59, 371);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(133, 22);
            this.lblNotes.TabIndex = 12;
            this.lblNotes.Text = "Note/ Remark";
            // 
            // lblWasteDate
            // 
            this.lblWasteDate.AutoSize = true;
            this.lblWasteDate.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWasteDate.Location = new System.Drawing.Point(59, 312);
            this.lblWasteDate.Name = "lblWasteDate";
            this.lblWasteDate.Size = new System.Drawing.Size(149, 22);
            this.lblWasteDate.TabIndex = 13;
            this.lblWasteDate.Text = "Pick waste date";
            // 
            // lblWasteQuantity
            // 
            this.lblWasteQuantity.AutoSize = true;
            this.lblWasteQuantity.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWasteQuantity.Location = new System.Drawing.Point(45, 255);
            this.lblWasteQuantity.Name = "lblWasteQuantity";
            this.lblWasteQuantity.Size = new System.Drawing.Size(209, 22);
            this.lblWasteQuantity.TabIndex = 14;
            this.lblWasteQuantity.Text = "Enter waste quantity :";
            // 
            // lblWasteType
            // 
            this.lblWasteType.AutoSize = true;
            this.lblWasteType.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWasteType.Location = new System.Drawing.Point(53, 190);
            this.lblWasteType.Name = "lblWasteType";
            this.lblWasteType.Size = new System.Drawing.Size(171, 22);
            this.lblWasteType.TabIndex = 15;
            this.lblWasteType.Text = "Enter waste type :";
            // 
            // numWasteQuantity
            // 
            this.numWasteQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numWasteQuantity.Location = new System.Drawing.Point(275, 258);
            this.numWasteQuantity.Name = "numWasteQuantity";
            this.numWasteQuantity.Size = new System.Drawing.Size(200, 30);
            this.numWasteQuantity.TabIndex = 18;
            // 
            // rtbNotes
            // 
            this.rtbNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbNotes.Location = new System.Drawing.Point(275, 362);
            this.rtbNotes.Name = "rtbNotes";
            this.rtbNotes.Size = new System.Drawing.Size(200, 96);
            this.rtbNotes.TabIndex = 19;
            this.rtbNotes.Text = "";
            // 
            // chartWasteAnalysis
            // 
            chartArea1.Name = "ChartArea1";
            this.chartWasteAnalysis.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartWasteAnalysis.Legends.Add(legend1);
            this.chartWasteAnalysis.Location = new System.Drawing.Point(993, 218);
            this.chartWasteAnalysis.Name = "chartWasteAnalysis";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartWasteAnalysis.Series.Add(series1);
            this.chartWasteAnalysis.Size = new System.Drawing.Size(300, 444);
            this.chartWasteAnalysis.TabIndex = 20;
            this.chartWasteAnalysis.Text = "chart1";
            // 
            // btnAddWaste
            // 
            this.btnAddWaste.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnAddWaste.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddWaste.Location = new System.Drawing.Point(12, 492);
            this.btnAddWaste.Name = "btnAddWaste";
            this.btnAddWaste.Size = new System.Drawing.Size(106, 82);
            this.btnAddWaste.TabIndex = 21;
            this.btnAddWaste.Text = "Add new waste record";
            this.btnAddWaste.UseVisualStyleBackColor = false;
            this.btnAddWaste.Click += new System.EventHandler(this.btnAddWaste_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnClose.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(398, 486);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(106, 94);
            this.btnClose.TabIndex = 22;
            this.btnClose.Text = "Close the form";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnUpdateWaste
            // 
            this.btnUpdateWaste.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnUpdateWaste.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateWaste.Location = new System.Drawing.Point(261, 492);
            this.btnUpdateWaste.Name = "btnUpdateWaste";
            this.btnUpdateWaste.Size = new System.Drawing.Size(106, 82);
            this.btnUpdateWaste.TabIndex = 24;
            this.btnUpdateWaste.Text = "Modify waste entry";
            this.btnUpdateWaste.UseVisualStyleBackColor = false;
            this.btnUpdateWaste.Click += new System.EventHandler(this.btnUpdateWaste_Click);
            // 
            // btnDeleteWaste
            // 
            this.btnDeleteWaste.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnDeleteWaste.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteWaste.Location = new System.Drawing.Point(129, 492);
            this.btnDeleteWaste.Name = "btnDeleteWaste";
            this.btnDeleteWaste.Size = new System.Drawing.Size(106, 82);
            this.btnDeleteWaste.TabIndex = 25;
            this.btnDeleteWaste.Text = "Delete selected record";
            this.btnDeleteWaste.UseVisualStyleBackColor = false;
            this.btnDeleteWaste.Click += new System.EventHandler(this.btnDeleteWaste_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Modern No. 20", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(45, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(304, 38);
            this.label1.TabIndex = 26;
            this.label1.Text = "Production Waste";
            // 
            // AnalyzeProductionWaste
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gold;
            this.ClientSize = new System.Drawing.Size(1318, 720);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnDeleteWaste);
            this.Controls.Add(this.btnUpdateWaste);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnAddWaste);
            this.Controls.Add(this.chartWasteAnalysis);
            this.Controls.Add(this.rtbNotes);
            this.Controls.Add(this.numWasteQuantity);
            this.Controls.Add(this.lblWasteType);
            this.Controls.Add(this.lblWasteQuantity);
            this.Controls.Add(this.lblWasteDate);
            this.Controls.Add(this.lblNotes);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtpWasteDate);
            this.Controls.Add(this.cmbProductionID);
            this.Controls.Add(this.txtWasteType);
            this.Controls.Add(this.btnAnalyzeWaste);
            this.Controls.Add(this.dgvWasteRecords);
            this.Controls.Add(this.btnLoadWasteData);
            this.Name = "AnalyzeProductionWaste";
            this.Text = "Analyze Production Waste";
            this.Load += new System.EventHandler(this.AnalyzeProductionWaste_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvWasteRecords)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWasteQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartWasteAnalysis)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #region Event Handlers

        

        #endregion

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

        private System.Windows.Forms.TextBox txtWasteType;
        private System.Windows.Forms.ComboBox cmbProductionID;
        private System.Windows.Forms.DateTimePicker dtpWasteDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.Label lblWasteDate;
        private System.Windows.Forms.Label lblWasteQuantity;
        private System.Windows.Forms.Label lblWasteType;
        private System.Windows.Forms.NumericUpDown numWasteQuantity;
        private System.Windows.Forms.RichTextBox rtbNotes;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartWasteAnalysis;
        private System.Windows.Forms.Button btnAddWaste;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnUpdateWaste;
        private System.Windows.Forms.Button btnDeleteWaste;
        private System.Windows.Forms.Label label1;
    }
}