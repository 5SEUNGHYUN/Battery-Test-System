using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.FMS_Modules
{
    public class JigStatusResponse : ResponseBody
    {
        public ResponseData responseData { get; set; }

        public class ResponseData
        {
            public List<JigStatus> jigInformation;

            public ResponseData()
            {
                jigInformation = new List<JigStatus>();
            }
        }
    }
}
