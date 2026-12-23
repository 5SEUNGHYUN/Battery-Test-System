using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Monitor.Core.DataModels
{
    // 20181209 Ryu DMViewer RealTimeViewer 작업

    public class MasterRealDataInfoModel
    {
        [Key]
        public long BatTestResultKey { get; set; }
        public long MasterKey { get; set; }
        
        public byte Sequence { get; set; }
        public byte CrossRoadId { get; set; }
        public short OpCmd { get; set; }
        public byte OptBoardId { get; set; }
        public byte OptBoardType { get; set; }
        public byte OptBoardManuCode { get; set; }
        public List<BatTestResultModel> BatTestResultDatas { get; set; }
        
        public long LoadStatus { get; set; }

        public long LoadInputStatus { get; set; }
        public DateTime DcDate { get; set; }
        public DateTime InsertedDate { get; set; }
    }
}
