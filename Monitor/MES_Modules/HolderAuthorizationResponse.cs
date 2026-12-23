using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.MES_Modules
{
    public class HolderAuthorizationResponse
    {
        public List<Data> data { get; set; }

        public class Data
        {
            public Target target { get; set; }
            public List<Items> items { get; set; }
            public bool authorized { get; set; }
            public string reason { get; set; }
            public int reasonCode { get; set; }

            public Data()
            {
                target = new Target();
                items = new List<Items>();
            }

            public class Target
            {
                public string nvid { get; set; }
                public string label { get; set; }
            }

            // 여기있는게 맞는건지? -> Items 내부로 옮기기 - 안되면 밖으로 -> RecipeInformationResponse, TraceabilityRequest도 동일
            //public class ItemsTarget
            //{
            //    public string nvid { get; set; }
            //    public string guid { get; set; }
            //    public string label { get; set; }
            //}

            public class Items
            {
                public ItemsTarget target { get; set; }
                public int position { get; set; }
                public bool authorized { get; set; } // 23.12.11 authizead로 되어있어서 실제 true로 내려와도 false로 받음. 수정완료
                public string reason { get; set; }
                public int reasonCode { get; set; }

                public Items()
                {
                    target = new ItemsTarget();
                }

                public class ItemsTarget
                {
                    public string nvid { get; set; }
                    public string guid { get; set; }
                    public string label { get; set; }
                }
            }
        }
    }
}
