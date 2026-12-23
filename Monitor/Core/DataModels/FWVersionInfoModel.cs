using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Monitor.Core.DataModels
{
    public class FWVersionInfoModel
    {
        [Key]
        public string Fw_version { get; set; }
        public string Kernel_version { get; set; }
        public string Temp_version { get; set; }
        public string Fan_version { get; set; }
    }


}
