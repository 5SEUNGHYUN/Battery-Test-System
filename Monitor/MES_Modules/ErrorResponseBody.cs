using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.MES_Modules
{
    public class ErrorResponseBody
    {
        public List<Error> errors;

        public class Error
        {
            public string code { get; set; }
            public string message { get; set; }
        }
    }
}
