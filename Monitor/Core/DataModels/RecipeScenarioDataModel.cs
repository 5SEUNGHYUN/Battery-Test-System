using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Monitor.Core.DataModels
{
    // 20220401 by HJLEE for RecipeScenario Info DB (MasterId별)
    /*
     * Short -> Int
     * Int -> Long으로 변경
     * postgresql uint, ushort 개념 사용 불가
     * Recipe, Contact, Protection 모두 동일
     */

    public class RecipeScenarioDataModel
    {
        [Key]
        public long RecipeScenarioKey { get; set; }
        public long MasterKey { get; set; }

        public string MasterId { get; set; }                             // Master Id

        public string ModeCmd                                           // 충, 방전 모드 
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
        public double SetCurrent                             // 설정전류(0~100,000.0), 0.1mA, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        public double SetVoltage                             // 설정 전압(0~5,000,0), 0.1mV, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        
        public double StartVoltage                           // 시작 전압(설정 전압 이상일 경우 동작, 0~5,000.0), 0.1mV, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        public double StopCurrent                            // 종료 전류(설정 전류 도달하면 정지, 0~100,000,0), 0.1mA, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        public double StopVoltage                            // 종료 전압(설정 전압에 도착하면 정지, 0~5,000.0), 0.1mV, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
       
        public int StopTime                                 // 종료 시간(동작 후 설정 시간 후에 자동정지, 0~3,000), 1min, 정수 표현
        {
            set; get;
        }
        public double StopCapacity                           // 종료 용량(설정 용량 도달 후 자동 정지, 0~200,000,0), 0.1mAh, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        public int RestTime                                 // 휴지 시간(공정 완료 후 다음 공정을 위한 대기 시간, 0~200), 1min, 정수 표현
        {
            set; get;
        }

        public DateTime InsertedDate { get; set; }
        public int Scenario_No                            // 휴지 시간(공정 완료 후 다음 공정을 위한 대기 시간, 0~200), 1min, 정수 표현
        {
            set; get;
        }
        public string ScenarioSequenceNo { get; set; }     // Scenario Sequence 등록, Access (0:No scenario(보낸 순서대로), 1 ~ n : 등록 시나리오)
    }

    public class ContactDataModel
    {
        [Key]
        public long ContactKey { get; set; }
        public long MasterKey { get; set; }

        public string MasterId { get; set; }                             // Master Id

        public double OpCurrent                              // 설정 전류(0~65,000), mA 단위 (정수표현)
        {
            set; get;
        }

        public double OpTime                                 // 전류인가시간(0~65,000), msec 단위 (정수 표현)
        {
            set; get;
        }
        public double ReTime                                 // 설정시간 후 측정(0~65,000), msec 단위, 정수 표현
        {
            set; get;
        }
        public double PassVoltage                            // 초기 정상전압수준(0~5,000), mV, 정수표현
        {
            set; get;
        }
        public double ReverseVoltage                         // 역 전압 기준(0~5,000.0), 0.1mV, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        public double DeltaVmin                              // 전류 인가 전 전압과 전류 인가 후 측정 전압의 최소 차이(0~5,000.0), 0.1mV, 소수점 1자리 표현, 10배수로 전송 
        {
            set; get;
        }
        public double DeltaVmax                              // 전류 인가 전 전압과 전류 인가 후 측정 전압의 최대 차이(0~5,000.0), 0.1mV, 소수점 1자리 표현, 10배수로 전송 
        {
            set; get;
        }

        public DateTime InsertedDate { get; set; }
        public string ScenarioSequenceNo { get; set; }     // Scenario Sequence 등록, Access (0:No scenario(보낸 순서대로), 1 ~ n : 등록 시나리오)
    }

    public class ProtectionDataModel
    {
        [Key]
        public long ProtectionKey { get; set; }
        public long MasterKey { get; set; }

        public string MasterId { get; set; }                             // Master Id

        public double OvProtection                           // 과전압 보호 레벨(0~5,000.0), 0.1mV, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        public double UvProtection                           // 저전압 보호 레벨(0~5,000.0), 0.1mV, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        public double OcProtection                           // 과전류 보호 레벨(0~5,000.0), 0.1mA, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        public double OtProtection                           // 과온도 보호 레벨(0~199.0), 0.1도, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        public double OcapaProtection                        // 과용량 보호 레벨(0~200,000.0), 0.1mAh, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        public int TransitTime                              // 0A에서 설정 정류까지 도달하는 시간(200~500), 1ms, 정수 표현
        {
            set; get;
        }

        public DateTime InsertedDate { get; set; }
        public string ScenarioSequenceNo { get; set; }     // Scenario Sequence 등록, Access (0:No scenario(보낸 순서대로), 1 ~ n : 등록 시나리오)
    }
}
