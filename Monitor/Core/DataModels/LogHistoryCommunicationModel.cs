using System;
using System.ComponentModel.DataAnnotations;

namespace Monitor.Core.DataModels
{
    // 20180110 Ryu
    // LogHistory 작업

    public class LogHistoryCommunicationModel : ICloneable
    {
        [Key]
        public long CustomerHitoryKey { get; set; }
        public long MasterKey { get; set; }
        public byte Type { get; set; }
        public int TypeDetail { get; set; }
        public DateTime Date { get; set; }

        public string Text { get; set; }

        public object Clone()
        {
            LogHistoryCommunicationModel logHistoryCommunicationModel = new LogHistoryCommunicationModel();

            logHistoryCommunicationModel.CustomerHitoryKey = CustomerHitoryKey;
            logHistoryCommunicationModel.MasterKey = MasterKey;
            logHistoryCommunicationModel.Type = Type;
            logHistoryCommunicationModel.TypeDetail = TypeDetail;
            logHistoryCommunicationModel.Date = Date;
            logHistoryCommunicationModel.Text = Text;

            return logHistoryCommunicationModel;
        }
    }
}
