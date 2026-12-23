using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.FMS_Modules
{
    public class TrayInfo
    {
        public string FBS { get; set; }
        public string trayID { get; set; }
        public int trayLeakMaxRetryCount { get; set; }
        public int trayLeakCount { get; set; }
    }
}
