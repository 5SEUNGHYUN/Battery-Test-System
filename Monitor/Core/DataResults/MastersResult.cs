using Monitor.Core.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Monitor.userclass.CommunicationDefineClass;

namespace Monitor.Core.DataResults
{
    public class MastersResult : CommonResult
    {
        public MastersResult()
        {
            Customers = new List<MasterModel>();
        }

        public MastersResult(ResultSelect _Result)
        {
            Result = _Result;
            Customers = new List<MasterModel>();
        }

        public List<MasterModel> Customers { get; set; }
    }
}
