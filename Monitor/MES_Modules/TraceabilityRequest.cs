using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.MES_Modules
{
    public class TraceabilityRequest
    {
        // 24.09.20 Automation Portal 기준 정리, 원복항목 주석 표기
        public class Target
        {
            public string guid { get; set; }
            public string label { get; set; } // 24.09.20 삭제 후 원복
            public string nvid { get; set; } // 24.09.20 삭제 후 원복
        }

        public class Measurement
        {
            //public string chamberFBS { get; set; } // 23.12.13 알렉스 요청 삭제
            public string channel { get; set; } // 23.12.13 알렉스 요청 channel -> channelFBS 변경
                                                // 23.12.14 chamber temp 위치 변경 (알렉스 수정) 
                                                // 24.09.20 사양서 기준 수정 channelFBS -> channel
            public float averageChamberTemperature { get; set; }
            public float minChamberTemperature { get; set; } // step말고 전체에 대한 min,max 온도
            public float maxChamberTemperature { get; set; }
            public string trayCode { get; set; }
        }

        public class OPMeasurement
        {
            public float totalEnergy { get; set; }
            public float totalCapacity { get; set; }
            public float startVoltage { get; set; }
            public float startPowerModuleVoltage { get; set; }
            public float startCellTemperature { get; set; }
            public float minCurrent { get; set; }
            public float minContactRes { get; set; }
            //
            public float minChamberTemperature { get; set; } // 이거 없애면 서버 터짐

            public float minCellTemperature { get; set; }
            public float maxCurrent { get; set; }
            public float maxContactRes { get; set; }
            //
            public float maxChamberTemperature { get; set; }

            public float maxCellTemperature { get; set; }
            public float endVoltage { get; set; }
            public short endValue { get; set; }     // cutoff 정보 - index 따로있는듯 ex) 1: time cutoff.. 정보 찾기
            public float endPowerModuleVoltage { get; set; }
            public float endEnergy { get; set; }
            public float endCellTemperature { get; set; }
            public float endCapacity { get; set; }
            public string endCondition { get; set; }    // 수정 필요 voltage cut-off 이런식으로 적는건지? - 일단 이렇게 하기
            public float averageVoltage { get; set; }
            public float averagePowerModuleVoltage { get; set; }
            public float averageCurrent { get; set; }
            public float averageContactRes { get; set; }
            //
            public float averageChamberTemperature { get; set; }

            public float averageCellTemperature { get; set; }
            public float startChamberVacuum { get; set; }
            public float minChamberVacuum { get; set; }
            public float averageChamberVacuum { get; set; }
            public float maxChamberVacuum { get; set; }
            public float endChamberVacuum { get; set; }
        }

        public struct Operation
        {
            public string judgement { get; set; }
            public string startTime { get; set; }
            public string endTime { get; set; }
            public string operationTypeID { get; set; }
            public string operationID { get; set; }
            public int sequenceNumber { get; set; }
            public bool operationPerformed { get; set; } // 24.09.20 사양서 기준 추가 - HTTP 사용하는경우 MES에서는 무시, 일단 true로 설정하기
            public OPMeasurement measurements { get; set; }
        }

        public class Operations
        {
            public List<Operation> rest { get; set; }
            public List<Operation> cc { get; set; }
            public List<Operation> cccv { get; set; }
            public List<Operation> dc { get; set; }
            public List<Operation> cv { get; set; }
            public List<Operation> dcdv { get; set; }
            public List<Operation> dv { get; set; }
            public List<Operation> ocv { get; set; } // 24.09.20 ocv 항목 recipe에는 있지만 사양서에는 없음
        }

        public struct TraceabilityChannelData
        {
            public string actorFBS { get; set; }
            public Target target { get; set; }
            public string error { get; set; }
            public int errorID { get; set; }
            public int errorValue { get; set; }
            public string judgement { get; set; }
            public bool sampleTag { get; set; }
            public string startTime { get; set; }
            public string endTime { get; set; }
            public string recipe { get; set; }
            public bool processPerformed { get; set; } // 24.09.20 사양서 기준 추가 - HTTP 사용하는경우 MES에서는 무시, 일단 true로 설정하기
            public Measurement measurements { get; set; }
            public Operations operations { get; set; }
        }

        public TraceabilityChannelData[] data = new TraceabilityChannelData[GlobalClass.MAX_CHANNEL];

        public void Init()
        {
            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
            {
                data[i] = new TraceabilityChannelData();
                data[i].target = new Target();
                data[i].measurements = new Measurement();
                data[i].operations = new Operations();

                data[i].operations.rest = new List<Operation>();
                data[i].operations.cc = new List<Operation>();
                data[i].operations.cccv = new List<Operation>();
                data[i].operations.dc = new List<Operation>();
                data[i].operations.cv = new List<Operation>();
                data[i].operations.dcdv = new List<Operation>();
                data[i].operations.dv = new List<Operation>();
                data[i].operations.ocv = new List<Operation>(); // 24.09.20 ocv 항목 recipe에는 있지만 사양서에는 없음
            }
        }
        public void ClearData()
        {
            Array.Clear(data, 0, data.Length);
        }

    }
}
