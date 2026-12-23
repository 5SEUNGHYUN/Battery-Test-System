using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.Core.DataModels
{
    public class WaterCoolingReadDataModel
    {
        [Key]
        public int AutoEnable { get; set; }
        public int ControlListCnt { get; set; }
        public string ControlList1 { get; set; }
        public string ControlList2 { get; set; }
        public string ControlList3 { get; set; }
        public string ControlList4 { get; set; }
        public string ControlList5 { get; set; }
        public string ControlList6 { get; set; }
        public string ControlList7 { get; set; }
        public string ControlList8 { get; set; }
    }
}
