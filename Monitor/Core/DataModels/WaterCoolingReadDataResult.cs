using Monitor.Core.DataModels;
using Monitor.Core.DataResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.Core.DataModels
{
    public class WaterCoolingReadDataResult : CommonResult
    {
        public List<WaterCoolingReadDataModel> datas { get; set; }
        public WaterCoolingReadDataResult()
        {
            datas = new List<WaterCoolingReadDataModel>();
        }
    }
}
