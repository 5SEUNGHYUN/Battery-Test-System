using Monitor.Core.DataModels;
using Monitor.Core.DataResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Monitor.userclass.CommunicationDefineClass;

namespace IPC_PC.Core.DataResults
{
    public class CommunicationResult : CommonResult
    {
        public CommunicationResult()
        {
            LogHistoryCommunicationModels = new List<LogHistoryCommunicationModel>();
        }

        public CommunicationResult(ResultSelect _Result)
        {
            Result = _Result;
            LogHistoryCommunicationModels = new List<LogHistoryCommunicationModel>();
        }

        public List<LogHistoryCommunicationModel> LogHistoryCommunicationModels { get; set; }
    }
}
