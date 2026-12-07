using System;
using System.Windows.Forms;

namespace TurmericShopManagement
{
    public partial class CreateExportSchedulesForm : Form
    {
        public CreateExportSchedulesForm()
        {
            InitializeComponent();
        }

        private void CreateExportSchedulesForm_Load(object sender, EventArgs e)
        {
            LoadExportItems();
        }

        private void LoadExportItems()
        {
            // Example export item data (replace with actual database retrieval)
            comboBoxExportItems.Items.Add("Turmeric Powder - 500g");
            comboBoxExportItems.Items.Add("Turmeric Paste - 1L");
            comboBoxExportItems.Items.Add("Turmeric Capsules - 60 pcs");
            comboBoxExportItems.SelectedIndex = 0;
        }

        private void buttonSaveSchedule_Click(object sender, EventArgs e)
        {
            string exportItem = comboBoxExportItems.SelectedItem.ToString();
            string destination = textBoxDestination.Text.Trim();
            DateTime exportDate = dateTimePickerExportDate.Value;
            int quantity;

            if (string.IsNullOrWhiteSpace(destination))
            {
                MessageBox.Show("Please enter a valid destination.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(textBoxQuantity.Text.Trim(), out quantity) || quantity <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Placeholder logic: Replace with database logic to save the schedule
            MessageBox.Show($"Export schedule created:\n\nItem: {exportItem}\nDestination: {destination}\nQuantity: {quantity}\nExport Date: {exportDate.ToShortDateString()}",
                "Schedule Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // TODO: Clear fields and update the DataGridView with new data
            ClearFields();
        }

        private void ClearFields()
        {
            comboBoxExportItems.SelectedIndex = 0;
            textBoxDestination.Clear();
            textBoxQuantity.Clear();
            dateTimePickerExportDate.Value = DateTime.Now;
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}