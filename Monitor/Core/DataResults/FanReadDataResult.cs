using Monitor.Core.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.Core.DataResults
{
    public class FanReadDataResult : CommonResult
    {
        public List<FanReadDataModel> datas { get; set; }
        public FanReadDataResult()
        {
            datas = new List<FanReadDataModel>();
        }
    }
}
