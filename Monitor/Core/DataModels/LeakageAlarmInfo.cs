using System;
using System.ComponentModel.DataAnnotations;

namespace Monitor.Core.DataModels
{
    // 20210614 Inserted by HJLEE 수신 현재 SELU 상태 DB 저장 작업

    public class LeakageAlarmInfoModel
    {
        [Key]
        public long LeakageAlmStsKey { get; set; }
        public long MasterKey { get; set; }

        public string MasterId { get; set; }                             // SELU no
        
        public byte LineNo { get; set; }                   // 교차로 이름
        public short ChNum { get; set; }                               // Channel 번호                         
        public short LsuType { get; set; }                             // 신호등 분류 (3색, 4색)
        public string LsuNum { get; set; }                             // LSU No. (1~6)
        public string Direction { get; set; }                          // 방향 표시 (North, East, South, West ...
        public string UseSignal { get; set; }                          // 용도 (Vehicle, Pedestrian)
        public string Sequence { get; set; }                           // 신호등 설치된 순서 (1,2,3,4)
        public string CurSignal { get; set; }                          // 현재 표시 신호등 (Green, Red etc)
        public int DurTime { get; set; }                               // 누전 지속시간 (ms)
        public short DurCurr { get; set; }                             // 누전량 (mA)
        public short LgCnt { get; set; }                               // 누전 발생횟수
        public string Alarm { get; set; }                              // Alarm 발생 여부 (Y, N)
        public short StatusSet { get; set; }                           // 정상 <-> 누전 상태 변화 bit (0:상태 변화 없슴, 1:상태 변화함)
        public short EventMsg { get; set; }                            // 수신 메세지 성격 (0:주기적 메세지, 1:이벤트 메세지)
        // public string NetworkStatus { get; set; }                      // SELU Network Status

        public DateTime InsertedDate { get; set; }
        public DateTime UpdatedDate { get; set; }                      // 누전상태 해제 날짜
    }
}
