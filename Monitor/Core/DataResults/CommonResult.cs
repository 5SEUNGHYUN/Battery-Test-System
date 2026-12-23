
using static Monitor.userclass.CommunicationDefineClass;

namespace Monitor.Core.DataResults
{
    public class CommonResult
    {
        private ResultSelect _Result;

        public CommonResult()
        {
            _Result = ResultSelect.FAIL;
            Explanation = _Result.ToString();
        }

        public CommonResult(ResultSelect Result)
        {
            _Result = Result;
            Explanation = _Result.ToString();
        }

        public ResultSelect Result
        {
            get { return _Result; }
            set
            {
                _Result = value;
                Explanation = value.ToString();
            }
        }

        public string Explanation { get; set; }
    }
}
