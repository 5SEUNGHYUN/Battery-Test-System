using Monitor.Core.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.Core.DataResults
{
    public class UserResult : CommonResult
    {
        public UserResult()
        {
            Users = new List<UserModel>();
        }

        public List<UserModel> Users { get; set; }
    }
}
