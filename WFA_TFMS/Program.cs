//using System;
using System.Windows.Forms;
using WFA_TFMS.Reports;
using WFA_TFMS.CrystalReport;
using System;

namespace WFA_TFMS
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
           //Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Application.Run(new ContactSupportForm());
            //Application.Run(new AnalyzeProductionWaste());
            // Application.Run(new UpdateOrderStatusForm());
            Application.Run(new Loading());


        }
    }
}
