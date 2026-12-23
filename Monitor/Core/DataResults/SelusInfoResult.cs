using Monitor.Core.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Monitor.userclass.CommunicationDefineClass;

namespace Monitor.Core.DataResults
{
    public class SelusInfoResult : CommonResult
    {
        public SelusInfoResult()
        {
            CustomersInfo = new List<InfoValues>();
            LoadsInfo = new List<InfoValues>();
            PowersInfo = new List<InfoValues>();
        }

        public SelusInfoResult(ResultSelect _Result)
        {
            Result = _Result;
            CustomersInfo = new List<InfoValues>();
            LoadsInfo = new List<InfoValues>();
            PowersInfo = new List<InfoValues>();
        }

        public List<InfoValues> CustomersInfo { get; set; }
        public List<InfoValues> LoadsInfo { get; set; }
        public List<InfoValues> PowersInfo { get; set; }
    }

    public class InfoValues
    {
        public DateTime date;
        public long tempMasterKey = -1;
        public long contractValue = 0;
        public long communicationValue = 0;
        public long controllableValue = 0;
    }
}
