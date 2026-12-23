using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.userclass
{
    public class CalibrationSetValueClass
    {
        public List<ErrorRange> rangeVolt { get; set; }
        public List<ErrorRange> rangeCurr { get; set; }

        public List<ErrorRange> rangeVolt_Before { get; set; }
        public List<ErrorRange> rangeCurr_Before { get; set; }

        public List<double> theoreticalOhm { get; set; }
        public List<double> actualOhm { get; set; }
        public List<int> serialNum { get; set; }
        public int controlOption { get; set; }
        public int chargeIndex { get; set; }
        public int useVoltRange { get; set; }
        public int useCurrRange { get; set; }
        public string ch { get; set; } = "-1";
        public int remesureCnt { get; set; }
        public bool multiMode { get; set; }

        public class ErrorRange
        {
            public int rangeDA { get; set; }
            public int rangeAD { get; set; }
            public int rangeFB { get; set; }

            public List<double> calCPoint;      // volt는 discharge 없으니 calCPoint만 사용
            public List<double> checkCPoint;
            public List<double> calDcPoint;
            public List<double> checkDcPoint;

            public int calCPointCnt;
            public int checkCPointCnt;
            public int calDcPointCnt;
            public int checkDcPointCnt;

            public ErrorRange()
            {
                calCPoint = new List<double>();
                checkCPoint = new List<double>();
                calDcPoint = new List<double>();
                checkDcPoint = new List<double>();
            }
        }
    }
}
