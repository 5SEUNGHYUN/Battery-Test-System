using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Monitor.userclass.EnumClass;

namespace Monitor
{
    public class MESInfoClass
    {
        #region MES Info

        // pass message certification
        public bool holderResultFail { get; set; }  // 중괄호는 안에서 private 인수를 바꾸는 경우 사용
        public bool recipeResultFail { get; set; }  // 중괄호는 안에서 private 인수를 바꾸는 경우 사용
        public bool recipeOkRes { get; set; }
        public bool infedOkRes { get; set; }
        public bool manualRun { get; set; }


        public bool recipeRetry { get; set; }

        // recipe
        public RecipePackData rcp { get; set; }

        // message items
        public string Holder_UUID { get; set; }
        public string Recipe_UUID { get; set; }
        public string Traceability_UUID { get; set; }

        public string Infeed_UUID { get; set; }
        public string Outfeed_UUID { get; set; }


        public int Holder_Attemp { get; set; }
        public int Recipe_Attemp { get; set; }
        public int Traceability_Attemp { get; set; }

        public int Infeed_Attemp { get; set; }
        public int Outfeed_Attemp { get; set; }

        // message info
        public string RecipeID { get; set; }
        public string SelCh { get; set; }
        public int RunCellCnt { get; set; }

        private bool[] _useCh = new bool[GlobalClass.MAX_CHANNEL];
        public bool[] UseCh
        {
            get { return _useCh; }
            set { _useCh = value; }
        }

        private string[] _cellID = new string[GlobalClass.MAX_CHANNEL];
        public string[] CellID
        {
            get { return _cellID; }
            set { _cellID = value; }
        }

        private string[] _opStartTime = new string[GlobalClass.MAX_CHANNEL];
        public string[] OpStartTime
        {
            get { return _opStartTime; }
            set { _opStartTime = value; }
        }

        public int RetryCount { get; set; }

        public MES_STATE State { get; set; }


        #endregion

    }
}
