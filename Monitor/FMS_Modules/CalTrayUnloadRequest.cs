using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.FMS_Modules
{
    public class CalTrayUnloadRequest
    {
        public string ACTION_ID { get; set; }
        public string ACTION_FBS { get; set; }
        public string REQUEST_TIME { get; set; }
        public RequestData REQUEST_DATA { get; set; }

        public CalTrayUnloadRequest()
        {
            REQUEST_DATA = new RequestData();
        }

        public class RequestData
        {
            public List<LoadRequest> UNLOAD_REQUEST;

            public RequestData()
            {
                UNLOAD_REQUEST = new List<LoadRequest>();
            }
        }
    }
}
