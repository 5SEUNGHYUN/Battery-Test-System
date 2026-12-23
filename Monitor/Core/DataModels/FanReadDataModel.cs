using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.Core.DataModels
{
    public class FanReadDataModel
    {
        [Key]
        public int GroupEnable { get; set; }
        public int BatteryAutoEnable { get; set; }
        public int AmbientAutoEnable { get; set; }
        public string GroupData1 { get; set; }
        public string GroupData2 { get; set; }
        public string GroupData3 { get; set; }
        public string GroupData4 { get; set; }
        public string GroupData5 { get; set; }
        public int ControlListCnt { get; set; }
        public string ControlList1 { get; set; }
        public string ControlList2 { get; set; }
        public string ControlList3 { get; set; }
        public string ControlList4 { get; set; }
        public string ControlList5 { get; set; }
        public string ControlList6 { get; set; }
        public string ControlList7 { get; set; }
        public string ControlList8 { get; set; }
        public int AControlListCnt { get; set; }
        public string AControlList1 { get; set; }
        public string AControlList2 { get; set; }
        public string AControlList3 { get; set; }
        public string AControlList4 { get; set; }
        public string AControlList5 { get; set; }
        public string AControlList6 { get; set; }
        public string AControlList7 { get; set; }
        public string AControlList8 { get; set; }
    }
}
