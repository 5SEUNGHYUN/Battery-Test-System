using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.FMS_Modules
{
    public class CalTrayLoadRequest
    {
        public string ACTION_ID { get; set; }
        public string ACTION_FBS { get; set; }
        public string REQUEST_TIME { get; set; }
        public RequestData REQUEST_DATA { get; set; }

        public CalTrayLoadRequest()
        {
            REQUEST_DATA = new RequestData();
        }

        public class RequestData
        {
            public List<LoadRequest> LOAD_REQUEST;

            public RequestData()
            {
                LOAD_REQUEST = new List<LoadRequest>();
            }
        }
    }
}
