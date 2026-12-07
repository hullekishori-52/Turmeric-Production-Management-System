namespace WFA_TFMS
{
    partial class UserPreferences
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// ComboBox for selecting a theme
        /// </summary>
        private System.Windows.Forms.ComboBox cmbTheme;

        /// <summary>
        /// CheckBox for enabling notifications
        /// </summary>
        private System.Windows.Forms.CheckBox chkEnableNotifications;

        /// <summary>
        /// ComboBox for setting the default language
        /// </summary>
        private System.Windows.Forms.ComboBox cmbLanguage;

        /// <summary>
        /// Button to save preferences
        /// </summary>
        private System.Windows.Forms.Button btnSavePreferences;

        /// <summary>
        /// Label for theme selection
        /// </summary>
        private System.Windows.Forms.Label lblTheme;

        /// <summary>
        /// Label for language selection
        /// </summary>
        private System.Windows.Forms.Label lblLanguage;

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbTheme = new System.Windows.Forms.ComboBox();
            this.chkEnableNotifications = new System.Windows.Forms.CheckBox();
            this.cmbLanguage = new System.Windows.Forms.ComboBox();
            this.btnSavePreferences = new System.Windows.Forms.Button();
            this.lblTheme = new System.Windows.Forms.Label();
            this.lblLanguage = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // cmbTheme
            // 
            this.cmbTheme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTheme.FormattingEnabled = true;
            this.cmbTheme.Items.AddRange(new object[] {
            "Light",
            "Dark",
            "System Default"});
            this.cmbTheme.Location = new System.Drawing.Point(150, 15);
            this.cmbTheme.Name = "cmbTheme";
            this.cmbTheme.Size = new System.Drawing.Size(200, 24);
            this.cmbTheme.TabIndex = 0;
            // 
            // chkEnableNotifications
            // 
            this.chkEnableNotifications.AutoSize = true;
            this.chkEnableNotifications.Location = new System.Drawing.Point(150, 50);
            this.chkEnableNotifications.Name = "chkEnableNotifications";
            this.chkEnableNotifications.Size = new System.Drawing.Size(155, 21);
            this.chkEnableNotifications.TabIndex = 1;
            this.chkEnableNotifications.Text = "Enable Notifications";
            this.chkEnableNotifications.UseVisualStyleBackColor = true;
            // 
            // cmbLanguage
            // 
            this.cmbLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLanguage.FormattingEnabled = true;
            this.cmbLanguage.Items.AddRange(new object[] {
            "English",
            "Spanish",
            "French",
            "German"});
            this.cmbLanguage.Location = new System.Drawing.Point(150, 85);
            this.cmbLanguage.Name = "cmbLanguage";
            this.cmbLanguage.Size = new System.Drawing.Size(200, 24);
            this.cmbLanguage.TabIndex = 2;
            // 
            // btnSavePreferences
            // 
            this.btnSavePreferences.Location = new System.Drawing.Point(150, 120);
            this.btnSavePreferences.Name = "btnSavePreferences";
            this.btnSavePreferences.Size = new System.Drawing.Size(120, 23);
            this.btnSavePreferences.TabIndex = 3;
            this.btnSavePreferences.Text = "Save Preferences";
            this.btnSavePreferences.UseVisualStyleBackColor = true;
            this.btnSavePreferences.Click += new System.EventHandler(this.btnSavePreferences_Click);
            // 
            // lblTheme
            // 
            this.lblTheme.AutoSize = true;
            this.lblTheme.Location = new System.Drawing.Point(50, 18);
            this.lblTheme.Name = "lblTheme";
            this.lblTheme.Size = new System.Drawing.Size(56, 17);
            this.lblTheme.TabIndex = 4;
            this.lblTheme.Text = "Theme:";
            // 
            // lblLanguage
            // 
            this.lblLanguage.AutoSize = true;
            this.lblLanguage.Location = new System.Drawing.Point(50, 88);
            this.lblLanguage.Name = "lblLanguage";
            this.lblLanguage.Size = new System.Drawing.Size(76, 17);
            this.lblLanguage.TabIndex = 5;
            this.lblLanguage.Text = "Language:";
            // 
            // UserPreferences
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(638, 171);
            this.Controls.Add(this.lblLanguage);
            this.Controls.Add(this.lblTheme);
            this.Controls.Add(this.btnSavePreferences);
            this.Controls.Add(this.cmbLanguage);
            this.Controls.Add(this.chkEnableNotifications);
            this.Controls.Add(this.cmbTheme);
            this.Name = "UserPreferences";
            this.Text = "User Preferences";
            this.Load += new System.EventHandler(this.UserPreferences_Load);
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
    }
}