using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.MES_Modules
{
    public class HealthRequest
    {
        public Data data { get; set; }

        public class Data
        {
            public string time { get; set; } // the current time on the client 
            public string osVersion { get; set; } // the system architecture, e.g. linux/arm - window
            public Int64 iniSize { get; set; } // the size of an int value in bits: 32 or 64 - 32
            public Int64 cpuCount { get; set; } // the number of CPU cores (phys+virt) as reported by /proc/cpuinfo - int coreCount = Environment.ProcessorCount;
            public float cpuLoad1Min { get; set; } // the 1min load average as reported by 'uptime'  - 1.0?
            public float cpuLoad5Min { get; set; } // the 5min load average as reported by 'uptime'  - 1.0?
            public float cpuLoad15Min { get; set; } // the 15min load average as reported by 'uptime'  - 1.0?
            public Int64 memAvail { get; set; } // the amount of available memory in bytes - 1?
            /*
             * // 메모리 정보 가져오기
               var memoryInfo = new Microsoft.VisualBasic.Devices.ComputerInfo();
               // 사용 가능한 물리 메모리 바이트 단위
               long availablePhysicalMemory = memoryInfo.AvailablePhysicalMemory;
             */
            public Int64 memFree { get; set; } // the amount of free memory in bytes - 1?
            public Int64 memSwap { get; set; } // the amount of used swap memory in bytes - 1?
            /*
            "cpuLoad1Min": 1.0, // the 1min load average as reported by 'uptime'. 
            "cpuLoad5Min": 1.0, // the 5min load average as reported by 'uptime'. 
            "cpuLoad15Min": 1.0, // the 15min load average as reported by 'uptime'. 
            "memAvail":1, // the amount of available memory in bytes. 
            "memFree": 1, // the amount of free memory in bytes. 
            "memSwap": 1, // the amount of used swap memory in bytes. 
            */
        }

    }
}
