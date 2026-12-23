using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace Monitor.Core.DataModels
{
    // 20210426 Inserted by HJLEE 수신 누전 정보 DB 저장 작업

    public class BatTestResultModel
    {
        [Key]
        public long BatTestResultKey { get; set; }
        public long MasterKey { get; set; }

        // Header 추가
        public short Length { get; set; }                   // 1152 bytes 이상의 data도 받을 수 있도록 short로 length 수정
        public uint MasterBoardId { get; set; }
        
        public short OpCmd { get; set; }
        public byte StartChNo { get; set; }
        public byte EndChNo { get; set; }
        
        public List<StsMeasurementData> StsMeasurementDatas { get; set; }
        public byte XorCode { get; set; }
        public DateTime InsertedDate { get; set; }
        public List<Dictionary<string, string>> StsMeasurementDataDetailList               // Dictionary List를 받는 부분
        {
            set; get;
        }
        internal List<BatTestResultModel> ToList()
        {
            throw new NotImplementedException();
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class StsMeasurementData
    {
        [Key]
        public long StsMeasurementKey { get; set; }
        public byte Ch1Sts                                  // Ch1의 상태
        {
            set; get;
        }

        public byte Ch2Sts                                  // Ch2의 상태
        {
            set; get;
        }
        /*
         * 
         * 전력전자 연구소 문의 (어떤 bit를 check할 것인지 ???), 추가 검토 필요
         * 0x00(0000) 첫번째 bit (0:ready, 1:RestTime)
         * 0x01(0001) 두번째 bit (0:ready, 1:CC 충전)
         * 0x02(0010) 세번째 bit (0:ready, 1:CCCV 충전)
         * 0x04(0100) 네번째 bit (0:ready, 1:CC 방전)
         * 0x08(1000) 다섯번째 bit (0:ready, 1:OCV)
         * Reserved bit : 3(0x03), 6(0x06), 7(0x07) 번째 bit
         * 
         */
        public byte Ch1Err                               // 설정전류(0~100,000.0), 0.1mA, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        public byte Ch2Err                             // 설정 전압(0~5,000,0), 0.1mV, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        public ushort Ch12MinTemp                                // 현재 Scenario의 Step No (StepNo와 동일값)
        {
            set; get;
        }
        public ushort Ch12MaxTemp                                // 현재 Scenario의 Step No (StepNo와 동일값)
        {
            set; get;
        }
        public ushort Ch1_StepNo                           // 시작 전압(설정 전압 이상일 경우 동작, 0~5,000.0), 0.1mV, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        public uint Ch1Voltage                              // 종료 전류(설정 전류 도달하면 정지, 0~100,000,0), 0.1mA, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        public uint Ch1Current                            // 종료 전압(설정 전압에 도착하면 정지, 0~5,000.0), 0.1mV, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        public ushort Ch2_StepNo                           // 시작 전압(설정 전압 이상일 경우 동작, 0~5,000.0), 0.1mV, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        public uint Ch2Voltage                              // 종료 전류(설정 전류 도달하면 정지, 0~100,000,0), 0.1mA, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        public uint Ch2Current                            // 종료 전압(설정 전압에 도착하면 정지, 0~5,000.0), 0.1mV, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        
        public uint Ch1Capacity                             // 종료 용량(설정 용량 도달 후 자동 정지, 0~200,000,0), 0.1mAh, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        public uint Ch2Capacity                             // 종료 용량(설정 용량 도달 후 자동 정지, 0~200,000,0), 0.1mAh, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        
    }
}
