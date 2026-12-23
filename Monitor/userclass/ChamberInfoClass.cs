using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor
{
    public class ChamberInfoClass
    {
        #region Chamber Info
        public bool enableSBC { get; set; }
        public bool enablePLC { get; set; }

        public int StageNum { get; set; }
        public int Floor { get; set; }
        public int Bay { get; set; }
        public string FBSChamber { get; set; }
        public string FBSPLC { get; set; }
        public string FBSPowerMeter { get; set; }

        private string[] _fbsChannel = new string[GlobalClass.MAX_CHANNEL];
        public string[] FBSChannel
        {
            get { return _fbsChannel; }
            set { _fbsChannel = value; }
        }

        #endregion

        #region FMS & MES Info
        public MESInfoClass mes_info;
        #endregion

        #region PACKML Info
        public PackMLClass packML_info;
        #endregion
    }
}
