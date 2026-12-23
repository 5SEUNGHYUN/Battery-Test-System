using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.FMS_Modules
{
    public class EqpStatusRequest
    {
        public string actionID { get; set; }
        public string actionFBS { get; set; }
        public string requestTime { get; set; }
        public RequestData requestData { get; set; }

        public class RequestData
        {
            public List<RequestFbs> requestFBS;
            
            public RequestData()
            {
                requestFBS = new List<RequestFbs>();
            }
        }
    }
}
