using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.MES_Modules
{
    public class OutfeedRequest
    {
        public List<Data> data { get; set; }

        public class Data
        {
            public Target target { get; set; }
            public string outfeedTime { get; set; }
            public string toEquipmentFBS { get; set; } 
            public string fromLocationFBS { get; set; }   // performed by a stacker crane - S/C FBS 어떻게 알 수 있는지?

            public Data()
            {
                target = new Target();
            }

            public class Target
            {
                //public string guid { get; set; }
                public string label { get; set; }  // tray id 맞는지 확인 필요
                //public string nvid { get; set; }
            }
        }
    }
}
