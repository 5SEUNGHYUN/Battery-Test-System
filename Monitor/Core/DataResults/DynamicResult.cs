using Monitor.Core.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.Core.DataResults
{
    public class DynamicResult : CommonResult
    {
        public DynamicResult()
        {
            Datas = new List<dynamic>();
        }

        public List<dynamic> Datas { get; set; }
    }

}
