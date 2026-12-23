using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.FMS_Modules
{
    public class ManualCommandSingle
    {
        public string actionID { get; set; }
        public string actionFBS { get; set; }
        public string requestTime { get; set; }
        public RequestData requestData { get; set; }

        public ManualCommandSingle()
        {
            requestData = new RequestData();
        }

        public class RequestData
        {
            public ManualCommand manualCommand;

            public RequestData()
            {
                manualCommand = new ManualCommand();
            }
        }
    }
}
