using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.FMS_Modules
{
    public class TrayInformatioin
    {
        public string actionID { get; set; }
        public string actionFBS { get; set; }
        public string requestTime { get; set; }
        public RequestData requestData { get; set; }

        public class RequestData
        {   
            public List<TrayInfo> trayInfo;

            public RequestData()
            {
                trayInfo = new List<TrayInfo>();
            }
        }
    }
}
