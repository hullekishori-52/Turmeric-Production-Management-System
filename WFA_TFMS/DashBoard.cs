using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;
using WFA_TFMS;
using WFA_TFMS.Reports;

namespace WFA_TFMS
{
    public partial class DashBoard : Form
    {
        public string Username { get; set; }
        public DashBoard()
        {
            InitializeComponent();
        }
       

        private void DashBoard_Load(object sender, EventArgs e)
        {
            steuplabels();
            CountSuppliers();
            CountWorkers();
            CountCustomer();
            CountVehicle();
            menuStrip1.BackColor = Color.LightSkyBlue;
        }

        private void CountVehicle()
        {

            //showing in lables
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT COUNT(VehicleID) as 'TotalVehicle' From VehicleDetails";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (conn.State != ConnectionState.Open)
                            conn.Open();

                        lblvehicl0.Text = cmd.ExecuteScalar().ToString();


                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void CountCustomer()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT COUNT(CustomerID) as 'TotalCustomer' From Customer";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (conn.State != ConnectionState.Open)
                            conn.Open();

                        lblcus0.Text = cmd.ExecuteScalar().ToString();


                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void CountWorkers()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT COUNT(WorkerID) as 'Totalworker' From Worker";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (conn.State != ConnectionState.Open)
                            conn.Open();

                        lblworker0.Text = cmd.ExecuteScalar().ToString();


                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void CountSuppliers()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString))
                {
                    string query = "SELECT COUNT(SupplierID) as 'TotalSupplier' From Supplier";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (conn.State != ConnectionState.Open)
                            conn.Open();

                        lblsup0.Text = cmd.ExecuteScalar().ToString();


                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //set labels value name
        private void steuplabels()
        {
            lbluser.Text = "Welcome  " + Username;
            lbldate.Text = "Todays is " + System.DateTime.Now.ToLongDateString();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void bc11ToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void humanResourcesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void trackEmployeeAttendanceToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void assingRolesAndResponsibilitiesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void generateHRReportsToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void bcToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void updateOrderStatusToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem73_Click(object sender, EventArgs e)
        {
            
        }

        private void toolStripMenuItem75_Click(object sender, EventArgs e)
        {
            ViewStockForm v = new ViewStockForm();
            v.Show();

            
        }

        private void toolStripMenuItem101_Click(object sender, EventArgs e)
        {
            AnalyzeProductionWaste analyze = new AnalyzeProductionWaste();
            analyze.Show();
        }

        private void toolStripMenuItem74_Click(object sender, EventArgs e)
        {
           AddRawMaterials f = new AddRawMaterials();
            f.Show();
        }

        private void toolStripMenuItem76_Click(object sender, EventArgs e)
        {
           
        }

        private void toolStripMenuItem77_Click(object sender, EventArgs e)
        {
           
        }

        private void toolStripMenuItem78_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem79_Click(object sender, EventArgs e)
        {
            PlanProductScheduleForm p = new PlanProductScheduleForm();
            p.Show();
        }

        private void toolStripMenuItem80_Click(object sender, EventArgs e)
        {
           TrackProduction tr = new TrackProduction();
            tr.Show();
            }

        private void toolStripMenuItem81_Click(object sender, EventArgs e)
        {
            
        }

        private void toolStripMenuItem96_Click(object sender, EventArgs e)
        {
        }

        private void toolStripMenuItem90_Click(object sender, EventArgs e)
        {
            ManageSupplierDetails man = new ManageSupplierDetails();
            man.Show();
        }

        private void toolStripMenuItem116_Click(object sender, EventArgs e)
        {
            AddWorkerDetails addemp = new AddWorkerDetails();
            addemp.Show();
        }

        private void toolStripMenuItem127_Click(object sender, EventArgs e)
        {
            About a = new About();
            a.Show();
        }

        private void toolStripMenuItem95_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem82_Click(object sender, EventArgs e)
        {
           
        }

        private void toolStripMenuItem83_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem84_Click(object sender, EventArgs e)
        {
          
        }

        private void toolStripMenuItem85_Click(object sender, EventArgs e)
        {
        }

        private void toolStripMenuItem86_Click(object sender, EventArgs e)
        {
           
        }

        private void toolStripMenuItem87_Click(object sender, EventArgs e)
        {
          
        }

        private void toolStripMenuItem88_Click(object sender, EventArgs e)
        {
           
        }

        private void toolStripMenuItem91_Click(object sender, EventArgs e)
        {
            PlaceRawMaterialOrderForm place = new PlaceRawMaterialOrderForm();
            place.Show();
        }

        private void toolStripMenuItem93_Click(object sender, EventArgs e)
        {
            
        }

        private void toolStripMenuItem94_Click(object sender, EventArgs e)
        {
            
        }

        private void toolStripMenuItem99_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem105_Click(object sender, EventArgs e)
        {
           
        }

        private void toolStripMenuItem106_Click(object sender, EventArgs e)
        {
           
        }

        private void toolStripMenuItem107_Click(object sender, EventArgs e)
        {
           
        }

        private void toolStripMenuItem108_Click(object sender, EventArgs e)
        {
           
        }

        private void toolStripMenuItem109_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem117_Click(object sender, EventArgs e)
        {
            
        }

        private void toolStripMenuItem118_Click(object sender, EventArgs e)
        {
            WorkerAttendance trempatte = new WorkerAttendance();
            trempatte.Show();
        }

        private void toolStripMenuItem119_Click(object sender, EventArgs e)
        {
          
        }

        private void toolStripMenuItem120_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem121_Click(object sender, EventArgs e)
        {
            UserPreferences userper = new UserPreferences();
            userper.Show();
        }

        private void toolStripMenuItem122_Click(object sender, EventArgs e)
        {
            
        }

        private void toolStripMenuItem123_Click(object sender, EventArgs e)
        {
          
        }

        private void toolStripMenuItem124_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem125_Click(object sender, EventArgs e)
        {
            UserManualForm usermanual = new UserManualForm();
            usermanual.Show();
        }

        private void toolStripMenuItem126_Click(object sender, EventArgs e)
        {
            ContactSupportForm contact = new ContactSupportForm();
            contact.Show();
        }

        private void toolStripMenuItem128_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked_1(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem73_Click_1(object sender, EventArgs e)
        {
            AddRawMaterials rr = new AddRawMaterials();
            rr.Show();
        }

        private void toolStripMenuItem74_Click_1(object sender, EventArgs e)
        {
            ShowFineshedRawMaterials ra = new ShowFineshedRawMaterials();
            ra.Show();
        }

        private void toolStripMenuItem75_Click_1(object sender, EventArgs e)
        {
            ViewStockForm s = new ViewStockForm();
            s.Show();
        }

        private void toolStripMenuItem76_Click_1(object sender, EventArgs e)
        {
           
        }

        private void toolStripMenuItem77_Click_1(object sender, EventArgs e)
        {
           

        }

        private void toolStripMenuItem79_Click_1(object sender, EventArgs e)
        {
            PlanProductScheduleForm plan = new PlanProductScheduleForm();
            plan.Show();
        }

        private void toolStripMenuItem80_Click_1(object sender, EventArgs e)
        {
            TrackProduction pro = new TrackProduction();
            pro.Show();
        }

        private void toolStripMenuItem81_Click_1(object sender, EventArgs e)
        {
          
        }

        private void toolStripMenuItem82_Click_1(object sender, EventArgs e)
        {
           
        }

        private void toolStripMenuItem84_Click_1(object sender, EventArgs e)
        {
            

        }

        private void toolStripMenuItem85_Click_1(object sender, EventArgs e)
        {
           
        }

        private void toolStripMenuItem86_Click_1(object sender, EventArgs e)
        {
          
        }

        private void toolStripMenuItem87_Click_1(object sender, EventArgs e)
        {
           
        }

        private void toolStripMenuItem88_Click_1(object sender, EventArgs e)
        {
           
        }

        private void toolStripMenuItem90_Click_1(object sender, EventArgs e)
        {
            ManageSupplierDetails sup = new ManageSupplierDetails();
            sup.Show();

        }

        private void toolStripMenuItem91_Click_1(object sender, EventArgs e)
        {
            PlaceRawMaterialOrderForm place = new PlaceRawMaterialOrderForm();
            place.Show();
        }

        private void toolStripMenuItem93_Click_1(object sender, EventArgs e)
        {
            
        }

        private void toolStripMenuItem94_Click_1(object sender, EventArgs e)
        {
         
        }

        private void toolStripMenuItem105_Click_1(object sender, EventArgs e)
        {
           
        }

        private void toolStripMenuItem101_Click_1(object sender, EventArgs e)
        {
            AnalyzeProductionWaste analys = new AnalyzeProductionWaste();
            analys.Show();
        }

        private void toolStripMenuItem96_Click_1(object sender, EventArgs e)
        {
        }

        private void toolStripMenuItem98_Click(object sender, EventArgs e)
        {
            
        }

        private void toolStripMenuItem97_Click(object sender, EventArgs e)
        {
            
        }

        private void toolStripMenuItem102_Click(object sender, EventArgs e)
        {
            
        }

        private void toolStripMenuItem103_Click(object sender, EventArgs e)
        {
           
        }

        private void toolStripMenuItem106_Click_1(object sender, EventArgs e)
        {
           
        }

        private void toolStripMenuItem107_Click_1(object sender, EventArgs e)
        {
            
        }

        private void toolStripMenuItem108_Click_1(object sender, EventArgs e)
        {
            
        }

        private void toolStripMenuItem116_Click_1(object sender, EventArgs e)
        {
            AddWorkerDetails add = new AddWorkerDetails();
            add.Show();
        }

        private void toolStripMenuItem117_Click_1(object sender, EventArgs e)
        {
            
        }

        private void toolStripMenuItem118_Click_1(object sender, EventArgs e)
        {
            WorkerAttendance tra = new WorkerAttendance();
            tra.Show();
        }

        private void toolStripMenuItem119_Click_1(object sender, EventArgs e)
        {
         
        }

        private void toolStripMenuItem110_Click(object sender, EventArgs e)
        {
            anaysis anaysis = new anaysis();
            anaysis.Show();
        }

        private void toolStripMenuItem122_Click_1(object sender, EventArgs e)
        {
            
        }

        private void toolStripMenuItem121_Click_1(object sender, EventArgs e)
        {
            UserPreferences user = new UserPreferences();
            user.Show();
        }

        private void toolStripMenuItem123_Click_1(object sender, EventArgs e)
        {
           
        }

        private void toolStripMenuItem127_Click_1(object sender, EventArgs e)
        {
            About a = new About();
            a.Show();
        }

        private void toolStripMenuItem125_Click_1(object sender, EventArgs e)
        {
            UserManualForm u = new UserManualForm();
            u.Show();
        }

        private void toolStripMenuItem126_Click_1(object sender, EventArgs e)
        {
            ContactSupportForm c = new ContactSupportForm();
            c.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ManageUser u = new ManageUser();
            u.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Login2 l = new Login2();
            l.Show();
            this.Close();
        }

        private void prchaseAndSaleToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
           
            
        }

        private void saleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
         
          
        }

        private void toolStripMenuItem70_Click(object sender, EventArgs e)
        {
            AddRawMaterials a = new AddRawMaterials();
            a.Show();
        }

        private void assignRolesAndResponsibilitiesToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void viewStockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewStockForm v = new ViewStockForm();
            v.Show();
        }

        private void reportToolStripMenuItem_Click(object sender, EventArgs e)
        {
          
        }

        private void menuStrip1_ItemClicked_2(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolStripMenuItem70_Click_1(object sender, EventArgs e)
        {
            AddRawMaterials r = new AddRawMaterials();
            r.Show();
        }

        private void toolStripMenuItem69_Click(object sender, EventArgs e)
        {
            
        }

        private void toolStripMenuItem73_Click_2(object sender, EventArgs e)
        {
            ManageSupplierDetails m = new ManageSupplierDetails();
            m.ShowDialog();
            CountSuppliers();
        }

        private void saleToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem114_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem71_Click(object sender, EventArgs e)
        {
        }

        private void showRawMaterialsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowFineshedRawMaterials s = new ShowFineshedRawMaterials();
            s.Show();
        }

        private void materialReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewStockForm v = new ViewStockForm();
            v.Show();
        }

        private void toolStripMenuItem75_Click_2(object sender, EventArgs e)
        {
            PlaceRawMaterialOrderForm p = new PlaceRawMaterialOrderForm();
            p.Show();
        }

        private void toolStripMenuItem77_Click_2(object sender, EventArgs e)
        {
           
        }

        private void supplierPaymentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SupplierPayment pay = new SupplierPayment();
            pay.Show();
        }

        private void toolStripMenuItem79_Click_2(object sender, EventArgs e)
        {
            AddWorkerDetails a = new AddWorkerDetails();
            a.ShowDialog();
            CountWorkers();

        }

        private void toolStripMenuItem81_Click_2(object sender, EventArgs e)
        {
            RolesResposibilities r = new RolesResposibilities();
            r.Show();
        }

        private void workerAttendanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WorkerAttendance w = new WorkerAttendance();
            w.Show();
        }

        private void workerSalaryPaymentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WorkerPayment p = new WorkerPayment();
            p.Show();
        }

        private void toolStripMenuItem84_Click_2(object sender, EventArgs e)
        {
            PlanProductScheduleForm plan = new PlanProductScheduleForm();
            plan.Show();
        }

        private void toolStripMenuItem86_Click_2(object sender, EventArgs e)
        {
            productScheduleshow pro = new productScheduleshow();
            pro.Show();
        }

        private void trackProductionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TrackProduction track = new TrackProduction();
            track.Show();
        }

        private void viewNewPruductListToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            NewProduct n = new NewProduct();
            n.Show();
        }

        private void productionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ProductionForm form = new ProductionForm();
            form.Show();
        }

        private void toolStripMenuItem93_Click_2(object sender, EventArgs e)
        {
            CountCustomer();

            AddCustomer a = new AddCustomer();
            a.ShowDialog();
            CountCustomer();

        }

        private void customerLeadierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Customersale sale = new Customersale();
            sale.Show();
        }

        private void customerPaymentToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Customerpayment payc = new Customerpayment();
            payc.Show();
            
        }

        private void saleToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            
        }

        private void saleToolStripMenuItem_Click_2(object sender, EventArgs e)
        {
            Customersale c = new Customersale();
            c.Show();
        }

        private void analyzeProductionWasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AnalyzeProductionWaste an = new AnalyzeProductionWaste();
            an.Show();
        }

        private void toolStripMenuItem106_Click_2(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString);
            conn.Open();
            try
            {
                string query = "Select * From SupplierPayment";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                adp.Fill(ds, "SupplierPayment");
                DataTable dt = new DataTable();
                adp.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    string appath = Application.StartupPath;
                    string reportpath = @"Reports/SupplierPaymentReport.rdlc";
                    string fullpath = Path.Combine(appath, reportpath);
                    SupplierPaymentReportViewer pv = new SupplierPaymentReportViewer();
                    pv.reportname = fullpath;
                    pv.reportdata = dt;
                    pv.ShowDialog();
                }
                else
                {
                    MessageBox.Show("No Report Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void toolStripMenuItem108_Click_2(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString);
            conn.Open();
            try
            {
                string query = "Select CustomerPaymentId,CustomerID,TotalAmount,Date,PaymentStatus From CustomerPayment";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                adp.Fill(ds, "CustomerPayment");
                DataTable dt = new DataTable();
                adp.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    string appath = Application.StartupPath;
                    string reportpath = @"Reports/CustomerPayReport.rdlc";
                    string fullpath = Path.Combine(appath, reportpath);
                    CustomerPaymentReportViewer pv = new CustomerPaymentReportViewer();
                    pv.reportname = fullpath;
                    pv.reportdata = dt;
                    pv.ShowDialog();
                }
                else
                {
                    MessageBox.Show("No Report Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void workerPaymentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString);
            conn.Open();
            try
            {
                string query = "Select * From WorkerPayment";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                adp.Fill(ds, "WorkerPayment");
                DataTable dt = new DataTable();
                adp.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    string appath = Application.StartupPath;
                    string reportpath = @"Reports/WorkerPayReport.rdlc";
                    string fullpath = Path.Combine(appath, reportpath);
                    WorkerSalarypatReportViewer pv = new WorkerSalarypatReportViewer();
                    pv.reportname = fullpath;
                    pv.reportdata = dt;
                    pv.ShowDialog();
                }
                else
                {
                    MessageBox.Show("No Report Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void toolStripMenuItem121_Click_2(object sender, EventArgs e)
        {
            UserPreferences u = new UserPreferences();
            u.Show();
        }

        private void toolStripMenuItem123_Click_2(object sender, EventArgs e)
        {
            ManageUser ur = new ManageUser();
            ur.Show();
        }

        private void toolStripMenuItem126_Click_2(object sender, EventArgs e)
        {
            UserManualForm f = new UserManualForm();
            f.Show();
        }

        private void aboutUsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            About ab = new About();
            ab.Show();
        }

        private void vehicleDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CountVehicle();
            VehicleDetails v = new VehicleDetails();
            v.ShowDialog();
           
        }

        private void transportationCostToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VehicalTransportaioncost vc = new VehicalTransportaioncost();
            vc.Show();
        }

        private void purchaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PlaceRawMaterialOrderForm p = new PlaceRawMaterialOrderForm();
            p.Show();
        }

        private void contactSupportToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void invoiceDetailsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Invoiceform2 i = new Invoiceform2();
            i.Show();
        }

        private void supplierReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString);
            conn.Open();
            try
            {
                string query = "Select * From Supplier";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                adp.Fill(ds, "Supplier");
                DataTable dt = new DataTable();
                adp.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    string appath = Application.StartupPath;
                    string reportpath = @"Reports/SupplierReport.rdlc";
                    string fullpath = Path.Combine(appath, reportpath);
                    SupplierwenReport rv = new SupplierwenReport();
                    rv.reportname = fullpath;
                    rv.reportdata = dt;
                    rv.ShowDialog();
                }
                else
                {
                    MessageBox.Show("No Report Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void workerReportsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString);
            conn.Open();
            try
            {
                string query = "Select WorkerID,WorkerName,PhoneNo,Email,Role,Position,Department,Qualification,address,HireDate,Salary,Status From Worker";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                adp.Fill(ds, "Worker");
                DataTable dt = new DataTable();
                adp.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    string appath = Application.StartupPath;
                    string reportpath = @"Reports/WorkerReport.rdlc";
                    string fullpath = Path.Combine(appath, reportpath);
                    WorkerReportView wv = new WorkerReportView();
                    wv.reportname = fullpath;
                    wv.reportdata = dt;
                    wv.ShowDialog();
                }
                else
                {
                    MessageBox.Show("No Report Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void customerReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString);
            conn.Open();
            try
            {
                string query = "Select * From Customer";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                adp.Fill(ds, "Customer");
                DataTable dt = new DataTable();
                adp.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    string appath = Application.StartupPath;
                    string reportpath = @"Reports/CustomerReport.rdlc";
                    string fullpath = Path.Combine(appath, reportpath);
                    CustomerReportViewer cv = new CustomerReportViewer();
                    cv.reportname = fullpath;
                    cv.reportdata = dt;
                    cv.ShowDialog();
                }
                else
                {
                    MessageBox.Show("No Report Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void inventoryAnalyticsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString);
            conn.Open();
            try
            {
                string query = "Select * From RawMaterials";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                adp.Fill(ds, "RawMaterials");
                DataTable dt = new DataTable();
                adp.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    string appath = Application.StartupPath;
                    string reportpath = @"Reports/InventoryReport.rdlc";
                    string fullpath = Path.Combine(appath, reportpath);
                    InventoryReportViewer Iv = new InventoryReportViewer();
                    Iv.reportname = fullpath;
                    Iv.reportdata = dt;
                    Iv.ShowDialog();
                }
                else
                {
                    MessageBox.Show("No Report Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void invoiceReportToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString);
            conn.Open();
            try
            {
                string query = "Select InvoiceID,CustomerID,ProductionID,InvoiceDate,TotalAmount,GST,Discount,GrandTotal,PaymentStatus From Invoice";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                adp.Fill(ds, "Invoice");
                DataTable dt = new DataTable();
                adp.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    string appath = Application.StartupPath;
                    string reportpath = @"Reports/InvoiceReport.rdlc";
                    string fullpath = Path.Combine(appath, reportpath);
                    InvoiceReportviwer iv = new InvoiceReportviwer();
                    iv.reportname = fullpath;
                    iv.reportdata = dt;
                    iv.ShowDialog();
                }
                else
                {
                    MessageBox.Show("No Report Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void menuStrip1_ItemClicked_3(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void vehicalReportToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString);
            conn.Open();
            try
            {
                string query = "Select * From VehicleDetails";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                adp.Fill(ds, "VehicleDetails");
                DataTable dt = new DataTable();
                adp.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    string appath = Application.StartupPath;
                    string reportpath = @"Reports/VehicleReport.rdlc";
                    string fullpath = Path.Combine(appath, reportpath);
                    VehicleReportViewer vr = new VehicleReportViewer();
                    vr.reportname = fullpath;
                    vr.reportdata = dt;
                    vr.ShowDialog();
                }
                else
                {
                    MessageBox.Show("No Report Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void inToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString);
            conn.Open();
            try
            {
                string query = "Select InvoiceID,CustomerID,ProductionID,InvoiceDate,TotalAmount,GST,Discount,GrandTotal,PaymentStatus From Invoice";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                adp.Fill(ds, "Invoice");
                DataTable dt = new DataTable();
                adp.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    string appath = Application.StartupPath;
                    string reportpath = @"Reports/InvoiceReport.rdlc";
                    string fullpath = Path.Combine(appath, reportpath);
                    InvoiceReportviwer rv = new InvoiceReportviwer();
                    rv.reportname = fullpath;
                    rv.reportdata = dt;
                    rv.ShowDialog();
                }
                else
                {
                    MessageBox.Show("No Report Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void toolStripMenuItem113_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString);
            conn.Open();
            try
            {
                string query = "Select * From CustomerLedgers";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                adp.Fill(ds, "CustomerLeadgers");
                DataTable dt = new DataTable();
                adp.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    string appath = Application.StartupPath;
                    string reportpath = @"Reports/SaleRport.rdlc";
                    string fullpath = Path.Combine(appath, reportpath);
                    SaleReportViewer cv = new SaleReportViewer();
                    cv.reportname = fullpath;
                    cv.reportdata = dt;
                    cv.ShowDialog();
                }
                else
                {
                    MessageBox.Show("No Report Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void toolStripMenuItem111_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(ProjectConnection.ConnectionString);
            conn.Open();
            try
            {
                string query = "Select * From Production";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                adp.Fill(ds, "Production");
                DataTable dt = new DataTable();
                adp.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    string appath = Application.StartupPath;
                    string reportpath = @"Reports/ProductionReport.rdlc";
                    string fullpath = Path.Combine(appath, reportpath);
                    ProductionReportViewer pv = new ProductionReportViewer();
                    pv.reportname = fullpath;
                    pv.reportdata = dt;
                    pv.ShowDialog();
                }
                else
                {
                    MessageBox.Show("No Report Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void supplierInvoiceFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SupplierInvoice n = new SupplierInvoice();
            n.ShowDialog();
        }
    }

    
}