using Monitor.Core.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Monitor.userclass.CommunicationDefineClass;

namespace Monitor.Core.DataResults
{
    public class LeakageAlarmInfoResult : CommonResult
    {
        public LeakageAlarmInfoResult()
        {
            LeakageAlmInfos = new List<LeakageAlarmInfoModel>();
        }

        public LeakageAlarmInfoResult(ResultSelect _Result)
        {
            Result = _Result;
            LeakageAlmInfos = new List<LeakageAlarmInfoModel>();
            
        }

        public List<LeakageAlarmInfoModel> LeakageAlmInfos { get; set; }
        public LeakageAlarmInfoModel LeakageAlmInfo { get; internal set; }
        
    }
    
}
