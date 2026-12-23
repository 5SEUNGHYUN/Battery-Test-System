using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.FMS_Modules
{
    public class JigStatusSingle
    {
        public string actionID { get; set; }
        public string actionFBS { get; set; }
        public string requestTime { get; set; }
        public RequestData requestData { get; set; }

        public JigStatusSingle()
        {
            requestData = new RequestData();
        }

        public class RequestData
        {
            public List<JigStatus> jigInformation;

            public RequestData()
            {
                jigInformation = new List<JigStatus>();
            }
        }
    }
}
