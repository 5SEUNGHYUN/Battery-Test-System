using Monitor.Core.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Monitor.userclass.CommunicationDefineClass;

namespace Monitor.Core.DataResults
{
    public class CommunicationResult2 : CommonResult
    {
        public CommunicationResult2()
        {
            lstConnectionTimes = new List<DateTime[]>();
        }

        public CommunicationResult2(ResultSelect _Result)
        {
            Result = _Result;
            lstConnectionTimes = new List<DateTime[]>();
        }

        public List<DateTime[]> lstConnectionTimes { get; set; }
    }
}
