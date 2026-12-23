using Monitor.Core.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Monitor.userclass.CommunicationDefineClass;

namespace Monitor.Core.DataResults
{
    public class MasterResult : CommonResult
    {
        public MasterResult() { }

        public MasterResult(ResultSelect _Result)
        {
            Result = _Result;
        }

        public MasterModel Customer { get; set; }
    }

    public class SafetyResult : CommonResult
    {
        public SafetyResult() { }

        public SafetyResult(ResultSelect _Result)
        {
            Result = _Result;
        }

        public IntegratedSafetyInfoModel SafetyInfo { get; set; }
    }
}
