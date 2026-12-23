using System;
using System.ComponentModel.DataAnnotations;

namespace Monitor.Core.DataModels
{
    // 20181209 Ryu DMViewer RealTimeViewer 작업

    public class MasterInfoModel
    {
        [Key]
        public long SeluInfoKey { get; set; }
        public long MasterKey { get; set; }
        public int CommunicationPeriod { get; set; }
        public string ServerIP { get; set; }
        public int Port { get; set; }
        public int CommunicationTimeOut { get; set; }
        public DateTime DCTime { get; set; }
        
    }
}
