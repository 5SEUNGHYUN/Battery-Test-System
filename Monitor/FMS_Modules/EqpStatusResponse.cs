using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.FMS_Modules
{
    public class EqpStatusResponse : ResponseBody
    {
        public ResponseData responseData { get; set; }

        public class ResponseData
        {
            // 23.09.20 EQP_STATUS -> EQP_INFORMATION 변경
            public List<EqpStatus> eqpInformation;

            public ResponseData()
            {
                eqpInformation = new List<EqpStatus>();
            }
        }
    }
}
