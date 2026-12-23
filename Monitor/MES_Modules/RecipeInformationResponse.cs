using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.MES_Modules
{
    public class RecipeInformationResponse
    {
        public List<Data> data { get; set; }

        public class Data
        {
            public Target target { get; set; }
            public string id { get; set; }
            public OutputProduct outputProduct { get; set; }
            public List<GlobalSetpoint> globalSetpoints { get; set; }
            public List<Operation> operations { get; set; }

            public Data()
            {
                target = new Target();
                outputProduct = new OutputProduct();
                globalSetpoints = new List<GlobalSetpoint>();
                operations = new List<Operation>();
            }

            public class Target
            {
                public string nvid { get; set; }
                public string label { get; set; }
            }

            public class OutputProduct
            {
                public string item { get; set; }
                public string unit { get; set; }
                public int quantity { get; set; }
                public string name { get; set; }
            }

            public class GlobalSetpoint
            {
                public string id { get; set; } // 실제 알렉스 보내준 샘플엔 없음 - 예전에 받은 json에만 있음
                public string name { get; set; }
                public float value { get; set; } 
                // 24.03.20 Min, Max, Unit 삭제 - 알렉스 요청 - 필요없는 정보
                //public float setPointToleranceMin { get; set; }
                //public float setPointToleranceMax { get; set; }
                //public string unit { get; set; }
            }

            public class Operation
            {
                public string id { get; set; } // 실제 알렉스 보내준 샘플엔 없음 - 예전에 받은 json에만 있음
                public string name { get; set; }
                public int sequenceNumber { get; set; }
                public List<Setpoint> setpoints { get; set; }

                public Operation()
                {
                    setpoints = new List<Setpoint>();
                }

                public class Setpoint
                {
                    public string id { get; set; }
                    public string name { get; set; }
                    public float value { get; set; }
                }
            }
        }
    }
}
