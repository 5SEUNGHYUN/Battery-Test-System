using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.FMS_Modules
{
    public class ResponseBody
    {
        public string actionID { get; set; }
        public string responseTime { get; set; }
        public string responseCode { get; set; }
        public string responseMessage { get; set; }
    }
}
