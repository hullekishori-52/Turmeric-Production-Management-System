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
    public partial class UserPreferences : Form
    {
        public UserPreferences()
        {
            InitializeComponent();
        }

        private void UserPreferences_Load(object sender, EventArgs e)
        {
            LoadPreferences();

        }

        private void LoadPreferences()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT TOP 1 Them, EnableNotification, Language FROM UserPreferences ORDER BY id ASC";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                cmbTheme.SelectedItem = reader["Them"].ToString();
                                chkEnableNotifications.Checked = Convert.ToBoolean(reader["EnableNotification"]);
                                cmbLanguage.SelectedItem = reader["Language"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading preferences: " + ex.Message);
            }
        }

        private void btnSavePreferences_Click(object sender, EventArgs e)
        {
            SavePreferences(cmbTheme.SelectedItem?.ToString() ?? "Default", chkEnableNotifications.Checked, cmbLanguage.SelectedItem?.ToString() ?? "English");

        }



        private void SavePreferences(string theme, Boolean enableNotifications, string language)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();
                    string query = "MERGE INTO UserPreferences AS target " +
                                   "USING (SELECT 1 AS ID) AS source " +
                                   "ON target.id = source.ID " +
                                   "WHEN MATCHED THEN UPDATE SET Them = @Theme, EnableNotification = @EnableNotification, Language = @Language " +
                                   "WHEN NOT MATCHED THEN INSERT (id, Them, EnableNotification, Language) VALUES (1, @Theme, @EnableNotification, @Language);";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Theme", theme);
                        cmd.Parameters.AddWithValue("@EnableNotification",  enableNotifications);
                        cmd.Parameters.AddWithValue("@Language", language);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Successfully submited userpreferenc to our data");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving preferences: " + ex.Message);
            }
        }
    }
}
