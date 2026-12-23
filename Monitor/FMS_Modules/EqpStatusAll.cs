using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.FMS_Modules
{
    public class EqpStatusAll
    {
        public string actionID { get; set; }
        public string actionFBS { get; set; }
        public string requestTime { get; set; }
        public RequestData requestData { get; set; }

        public EqpStatusAll()
        {
            requestData = new RequestData();
        }

        public class RequestData
        {
            public List<EqpStatus> eqpInformation;
            public List<PowerPerBay> powerPerBay;

            public RequestData()
            {
                eqpInformation = new List<EqpStatus>();
                powerPerBay = new List<PowerPerBay>();
            }
        }
    }
}
