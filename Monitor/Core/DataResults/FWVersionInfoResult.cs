using Monitor.Core.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.Core.DataResults
{
    public class FWVersionInfoResult : CommonResult
    {
        public FWVersionInfoResult()
        {
            Datas = new List<FWVersionInfoModel>();
        }

        public List<FWVersionInfoModel> Datas { get; set; }
    }
}
