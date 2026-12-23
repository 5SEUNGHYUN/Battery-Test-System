using Monitor.userclass;
using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;


namespace Monitor
{
    //public static readonly ILog Log = LogManager.GetLogger("TextBlock");
    
    static class Program
    {
        public static readonly CalibrationSetValueClass calSetting = new CalibrationSetValueClass();
        /// <summary>
        /// 해당 애플리케이션의 주 진입점입니다.
        /// </summary>
        

        [STAThread]
        static void Main()
        {
            /*
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            ApplicationInstance application = new ApplicationInstance();
            
            application.ApplicationName = "UA Sample Client";
            application.ApplicationType = ApplicationType.ClientAndServer;
            //application.ApplicationType = ApplicationType.Client;
            try
            {
                application.LoadApplicationConfiguration(false).Wait();

                // check the application certificate.
                bool certOK = application.CheckApplicationInstanceCertificate(false, 0).Result;
                if (!certOK)
                {
                    throw new Exception("Application instance certificate invalid!");
                }
                //

                // start the server.
                application.Start(new SampleServer()).Wait();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("OPCUA Create Exception : " + ex.ToString());
            }
            */
            //Dpi.SetProcessDpiAwareness((int)Dpi.DpiAwareness.None);
            //Application.Run(new frmMain(application));    // 원래 battest 실행

            System.Diagnostics.Process[] processes = null;
            string strCurrentProcess = System.Diagnostics.Process.GetCurrentProcess().ProcessName.ToUpper();
            processes = System.Diagnostics.Process.GetProcessesByName(strCurrentProcess);
            if (processes.Length > 1)
            {
                MessageBox.Show($"{System.Diagnostics.Process.GetCurrentProcess().ProcessName} 프로그램이 이미 실행 중입니다."); // 25.10.17 프로그램 중복 실행 방지(2개 켜지면 MonitorBroker 통신 다운됨)
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false); 
            Dpi.SetProcessDpiAwareness((int)Dpi.DpiAwareness.None);
            Application.Run(new frmMain());

        }
    }

    public static class Dpi
    {
        [DllImport("Shcore.dll")]
        public static extern int SetProcessDpiAwareness(int processDpiAwareness);
        /// <summary>
        /// According to https://msdn.microsoft.com/en-us/library/windows/desktop/dn280512(v=vs.85).aspx
        /// </summary>
        public enum DpiAwareness
        {
            None = 0,
            SystemAware = 1,
            PerMonitorAware = 2
        }
    }
}

