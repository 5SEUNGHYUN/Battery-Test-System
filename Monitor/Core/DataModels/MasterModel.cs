using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static Monitor.userclass.CommunicationDefineClass;

namespace Monitor.Core.DataModels
{
    /*
     * CustomerModel을 MasterModel로 변경
     * 구성 요소들을 Battery Test를 위한 요소들로 변경 적용 Inserted by HJLEE (20220111)
     * 
     */
    public class MasterModel
    {
        public MasterModel() : base()
        {
            // 20171224 Ryu
            this.Deleted = false;
        }

        [Key]
        public long MasterKey { get; set; }

        public string MasterId { get; set; }
        public string MasterName { get; set; }
        public string NetworkStatus { get; set; }
        // public string CustomerPhone { get; set; }
        public byte LineNo { get; set; }                    // Updated by HJLEE (20220111) for Baterry Test System Insert

        public string BoxId { get; set; }                   // Updated by HJLEE (20220111) for Baterry Test System Insert

        public byte IpcId { get; set; }                     // Updated by HJLEE (20220111) for Baterry Test System Insert  

        // Inserted by HJLEE (20220111) for Battery Test Insert
        public string MasterIpAddress { get; set; }
        public short MasterPort { get; set; }

        public byte CommandOfOpCmd { get; set; }

        public short NoOfChannel { get; set; }

        public string LocBox { get; set; }
        public string RecipeRunStop { get; set; }

        public string RepeatCount { get; set; }

        public string cellID { get; set; }

        //public string PauseToStart { get; set; }
        public string ControlOption { get; set; }           // 23.08.21 Pause, Next 추가로 인한 명칭 변경(PauseToStart -> ControlOption)


        // 23.11.03 calibaration value
        public int caliChargeIndex { get; set; }

        [EnumDataType(typeof(NetworkMode))]
        public NetworkMode NetworkMode { get; set; }

        public DateTime Date { get; set; }
        // Insert End

        // 20171224 Ryu
        // 지워진 내용을 실제 지우지 않고 Deleted = true로 유지하면서 해당 정보를 유지 해 준다.
        public bool Deleted { get; set; }
        public DateTime DeletedTime { get; set; }

        [NotMapped]
        public string AccessToken { get; set; }
        
    }
}
