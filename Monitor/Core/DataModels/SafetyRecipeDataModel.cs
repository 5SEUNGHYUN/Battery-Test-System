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

    public class SafetyRecipeDataModel
    {
        [Key]
        public long SafetyRecipeKey { get; set; }
        public long MasterKey { get; set; }

        public string MasterId { get; set; }                             // Master Id

        public string ModeSafeCmd                                        // 충, 방전 모드 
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
        public double SetSafeCurrent                             // 설정전류(0~100,000.0), 0.1mA, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        public double SetSafeVoltage                             // 설정 전압(0~5,000,0), 0.1mV, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        
        public double StartSafeVoltage                           // 시작 전압(설정 전압 이상일 경우 동작, 0~5,000.0), 0.1mV, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        public double StopSafeCurrent                            // 종료 전류(설정 전류 도달하면 정지, 0~100,000,0), 0.1mA, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        public double StopSafeVoltage                           // 종료 전압(설정 전압에 도착하면 정지, 0~5,000.0), 0.1mV, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
       
        public int StopSafeTime                                 // 종료 시간(동작 후 설정 시간 후에 자동정지, 0~3,000), 1min, 정수 표현
        {
            set; get;
        }
        public double StopSafeCapacity                          // 종료 용량(설정 용량 도달 후 자동 정지, 0~200,000,0), 0.1mAh, 소수점 1자리 표현, 10배수로 전송
        {
            set; get;
        }
        public int RestSafeTime                                // 휴지 시간(공정 완료 후 다음 공정을 위한 대기 시간, 0~200), 1min, 정수 표현
        {
            set; get;
        }
        public int SetSafeTime                                 // 발생 시간(Safety 조건에 따른 발생 시간, ms 단위, 정수 표현
        {
            set; get;
        }
        public double CurrentCriteria                             // Current 판단 기준(Safety 판단을 위한 전류 기준치), mA, 정수 표현
        {
            set; get;
        }
        public double VoltageCriteria                             // Voltage 판단 기준(Safety 판단을 위한 전류 기준치), mV, 정수 표현
        {
            set; get;
        }
        public DateTime InsertedDate { get; set; }
        public int Scenario_No                            // 휴지 시간(공정 완료 후 다음 공정을 위한 대기 시간, 0~200), 1min, 정수 표현
        {
            set; get;
        }
    }

}
