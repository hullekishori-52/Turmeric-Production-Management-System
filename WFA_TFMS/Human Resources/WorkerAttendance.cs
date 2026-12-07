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

    public partial class WorkerAttendance : Form
    {
        int attendanceID;
        TimeSpan parsedCheckIn;
        private AttendanceDatabase attendanceDB = new AttendanceDatabase();
        private int selectedAttendanceID = -1;


        public WorkerAttendance()
        {
            InitializeComponent();
            LoadWorkers();
            dgvviewattendance.CellDoubleClick += dgvviewattendance_CellDoubleClick;

            LoadAttendanceRecords();

        }

        private void LoadAttendanceRecords()
        {
            dgvviewattendance.DataSource = attendanceDB.GetAttendanceRecords();
        }

        private void LoadWorkers()
        {
            attendanceDB.LoadWorkersIntoComboBox(cmbEmployee);
        }

        private void btnSaveAttendance_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbEmployee.SelectedValue == null || dtpAttendanceDate.Value == null || cmbAttendanceStatus.SelectedItem == null)
                {
                    MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int workerID = Convert.ToInt32(cmbEmployee.SelectedValue);
                DateTime date = dtpAttendanceDate.Value.Date;
                TimeSpan? checkIn = dtpIntime.Value.TimeOfDay;
                TimeSpan? checkOut = dtpoutTime.Value.TimeOfDay;
                string status = cmbAttendanceStatus.SelectedItem.ToString();
                string shift = cmbshift.SelectedItem?.ToString();
                decimal overtime = string.IsNullOrWhiteSpace(tbourtimehours.Text) ? 0 : Convert.ToDecimal(tbourtimehours.Text);
                string remarks = tbNotes.Text;

                attendanceDB.SaveAttendance(workerID, date, checkIn, checkOut, status, shift, overtime, remarks);
                MessageBox.Show("Attendance saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAttendanceRecords();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WorkerAttendance_Load(object sender, EventArgs e)
        {
        }

        private void dgvviewattendance_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvviewattendance.Rows[e.RowIndex];

                // Validate AttendanceID
                if (int.TryParse(row.Cells["AttendanceID"].Value?.ToString(), out attendanceID))
                {
                    selectedAttendanceID = attendanceID;
                }
                else
                {
                    MessageBox.Show("Invalid Attendance ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Get Check-In Time
                var checkInValue = row.Cells["CheckInTime"].Value;
                TimeSpan checkInTime = TimeSpan.Zero;
                if (checkInValue != DBNull.Value && checkInValue != null && TimeSpan.TryParse(checkInValue.ToString(), out parsedCheckIn))
                {
                    checkInTime = parsedCheckIn;
                }

                // Get Current Time and Validate
                TimeSpan currentTime = DateTime.Now.TimeOfDay;
                if (currentTime <= checkInTime)
                {
                    MessageBox.Show("Check-Out Time must be greater than Check-In Time!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                dtpoutTime.Value = DateTime.Now; // Set Check-Out to current time
            }
        }

        private void btnupdatecheckouttime_Click(object sender, EventArgs e)
        {
            if (selectedAttendanceID != -1)
            {
                TimeSpan checkOutTime = DateTime.Now.TimeOfDay; // Always use current time

                // Get the Check-In Time from DB
                TimeSpan checkInTime = attendanceDB.GetCheckInTime(selectedAttendanceID);

                if (checkOutTime <= checkInTime)
                {
                    MessageBox.Show("Check-Out Time must be greater than Check-In Time!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                attendanceDB.UpdateOutTime(selectedAttendanceID, checkOutTime);
                MessageBox.Show("Check-Out Time updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAttendanceRecords();
                selectedAttendanceID = -1;
            }
            else
            {
                MessageBox.Show("Please select an attendance record by double-clicking on it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnview_Click(object sender, EventArgs e)
        {
            LoadAttendanceRecords();
        }
    }
    public class AttendanceDatabase
    {

        TimeSpan checkInTime;

        public DataTable GetWorkers()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT WorkerID, WorkerName FROM Worker WHERE Status = 'Active'";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"SQL Error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        public void LoadWorkersIntoComboBox(ComboBox cmbEmployee)
        {
            DataTable workers = GetWorkers();
            if (workers.Rows.Count > 0)
            {
                cmbEmployee.DataSource = workers;
                cmbEmployee.DisplayMember = "WorkerName";
                cmbEmployee.ValueMember = "WorkerID";
            }
            else
            {
                MessageBox.Show("No active workers found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void SaveAttendance(int workerID, DateTime date, TimeSpan? checkIn, TimeSpan? checkOut, string status, string shift, decimal overtime, string remarks)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO WorkerAttendance (WorkerID, AttendanceDate, CheckInTime, CheckOutTime, Status, Shift, OvertimeHours, Remarks) VALUES (@WorkerID, @Date, @CheckIn, @CheckOut, @Status, @Shift, @Overtime, @Remarks)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@WorkerID", workerID);
                        cmd.Parameters.AddWithValue("@Date", date);
                        cmd.Parameters.AddWithValue("@CheckIn", checkIn.HasValue ? (object)checkIn.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@CheckOut", checkOut.HasValue ? (object)checkOut.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@Shift", string.IsNullOrEmpty(shift) ? (object)DBNull.Value : shift);
                        cmd.Parameters.AddWithValue("@Overtime", overtime);
                        cmd.Parameters.AddWithValue("@Remarks", string.IsNullOrEmpty(remarks) ? (object)DBNull.Value : remarks);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"SQL Error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public DataTable GetAttendanceRecords()
        {
            using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
            {
                conn.Open();
                string query = "SELECT A.AttendanceID, W.WorkerName, A.AttendanceDate, A.CheckInTime, A.CheckOutTime, A.Status, A.Shift, A.OvertimeHours, A.Remarks FROM WorkerAttendance A JOIN Worker W ON A.WorkerID = W.WorkerID";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
        public void UpdateOutTime(int attendanceID, TimeSpan checkOutTime)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();
                    string query = "UPDATE WorkerAttendance SET CheckOutTime = @CheckOut WHERE AttendanceID = @AttendanceID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CheckOut", checkOutTime);
                        cmd.Parameters.AddWithValue("@AttendanceID", attendanceID);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public TimeSpan GetCheckInTime(int attendanceID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT CheckInTime FROM WorkerAttendance WHERE AttendanceID = @AttendanceID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@AttendanceID", attendanceID);
                        var result = cmd.ExecuteScalar();
                        if (result != DBNull.Value && result != null && TimeSpan.TryParse(result.ToString(), out checkInTime))
                        {
                            return checkInTime;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return TimeSpan.Zero; // Default to zero if an error occurs        }
        }
    }
}
