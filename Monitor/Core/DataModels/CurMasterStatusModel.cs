using System;
using System.ComponentModel.DataAnnotations;

namespace Monitor.Core.DataModels
{
    // 20210614 Inserted by HJLEE 수신 현재 SELU 상태 DB 저장 작업

    public class CurMasterStatusModel
    {
        [Key]
        public long CurSeluStsKey { get; set; }
        public long MasterKey { get; set; }

        // 현재 Channel 상태의 상단에 출력될 정보 추가(20220216) by HJLEE
        public string MasterId { get; set; }                              // MasterId
        public string MasterName { get; set; }                            // MasterName

        public short LineNo { get; set; }                                  // 시험할 Battery Line Number

        public string BoxId { get; set; }                                   // 시험할 BoxId
       
        public short IpcId { get; set; }                                   // IPC Id

        public string MasterIpAddress { get; set; }                       // Master Board IP Address
        public short MasterPort { get; set; }                             // Master Port

        public short CommandOfOpCmd { get; set; }                            // Channel Board의 수

        public short NoOfChannel { get; set; }                            // 수용된 Channel의 수 (Master Board당)
        public string LocBox { get; set; }                                // 시험할 Bay의 위치

        public short ChNum { get; set; }                                  // Test Measurement 수신 Ch의 Number
        public string ChSts { get; set; }                                 // Channel의 상태 (정상, Fault 및 구체적 Fault 발생 내용)
        public string ChErr { get; set; }                                 // Battery 시험중 Error 발생 내역
        public short MinTemp { get; set; }                                // Ch12의 최소 온도                            
        public short MaxTemp { get; set; }                                // Ch12의 최대 온도
        public short ChStepNo { get; set; }                               // 시험 Step No
        public string Voltage { get; set; }                               // Test 중의 측정된 전압
        public string Current { get; set; }                               // Test 중의 측정된 전류
        public string Capacity { get; set; }                              // Test 중의 측정된 전력량

        public DateTime InsertedDate { get; set; }
    }
}
