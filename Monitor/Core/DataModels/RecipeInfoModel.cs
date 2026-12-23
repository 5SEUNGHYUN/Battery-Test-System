using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Monitor.Core.DataModels
{
    // 20210426 Inserted by HJLEE 수신 누전 정보 DB 저장 작업

    public class RecipeInfoModel
    {
        [Key]
        public long RecipeInfoKey { get; set; }
        public long MasterKey { get; set; }

        // Header 추가
        public short Length { get; set; }                               // 1byte 이상 size의 data도 보낼 수 있도록 short로 length 수정
        public int MasterBoardId { get; set; }                          // Line No(1) + BoxId(1-1) + CIM ID (1) + Master Board Id (1)
        public byte OpCmd { get; set; }                                 // 0x61 (Recipe Send)
        public byte ChNo { get; set; }                                  // 특정 Ch 지정 시 (default : 00), 별도로 지정하지 않는다, (72 ch 단위로 Master Board에서 Channnel Board로 전송
        public byte Reserved { get; set; }                              // 추후 필요 시 지정 사용
        public byte OptBoardId { get; set; }                            // Recipe Data Start  
        public byte OptBoardType { get; set; }
        public byte OptBoardManuCode { get; set; }

        public byte ch1_sts { get; set; }                               // ADC 채널별 현재상태 (Status, 각종 상태)
        public byte ch2_sts { get; set; }                              
        public byte ch3_sts { get; set; }
        public byte ch4_sts { get; set; }
        public byte ch5_sts { get; set; }
        public byte ch6_sts { get; set; }
        public byte ch7_sts { get; set; }
        public byte ch8_sts { get; set; }
        public byte ch9_sts { get; set; }
        public byte ch10_sts { get; set; }
        public byte ch11_sts { get; set; }
        public byte ch12_sts { get; set; }
        public byte ch13_sts { get; set; }
        public byte ch14_sts { get; set; }
        public byte ch15_sts { get; set; }
        public byte ch16_sts { get; set; }

        public byte ch1_lcur { get; set; }                           // ADC 채널당 누전량 (mA)
        public byte ch2_lcur { get; set; }
        public byte ch3_lcur { get; set; }
        public byte ch4_lcur { get; set; }
        public byte ch5_lcur { get; set; }
        public byte ch6_lcur { get; set; }
        public byte ch7_lcur { get; set; }
        public byte ch8_lcur { get; set; }
        public byte ch9_lcur { get; set; }
        public byte ch10_lcur { get; set; }
        public byte ch11_lcur { get; set; }        
        public byte ch12_lcur { get; set; }
        public byte ch13_lcur { get; set; }
        public byte ch14_lcur { get; set; }
        public byte ch15_lcur { get; set; }
        public byte ch16_lcur { get; set; }

        public int ch1_ldurtime { get; set; }                          // ADC 채널당 누전 지속시간 (100mSec * N)
        public int ch2_ldurtime { get; set; }
        public int ch3_ldurtime { get; set; }
        public int ch4_ldurtime { get; set; }
        public int ch5_ldurtime { get; set; }
        public int ch6_ldurtime { get; set; }
        public int ch7_ldurtime { get; set; }
        public int ch8_ldurtime { get; set; }
        public int ch9_ldurtime { get; set; }
        public int ch10_ldurtime { get; set; }
        public int ch11_ldurtime { get; set; }
        public int ch12_ldurtime { get; set; }
        public int ch13_ldurtime { get; set; }
        public int ch14_ldurtime { get; set; }
        public int ch15_ldurtime { get; set; }
        public int ch16_ldurtime { get; set; }

        public byte ch1_lgcnt { get; set; }                         // ADC 채널당 누전 발생 누적 횟수 (최대 200회)
        public byte ch2_lgcnt { get; set; }
        public byte ch3_lgcnt { get; set; }
        public byte ch4_lgcnt { get; set; }
        public byte ch5_lgcnt { get; set; }
        public byte ch6_lgcnt { get; set; }
        public byte ch7_lgcnt { get; set; }
        public byte ch8_lgcnt { get; set; }
        public byte ch9_lgcnt { get; set; }
        public byte ch10_lgcnt { get; set; }
        public byte ch11_lgcnt { get; set; }
        public byte ch12_lgcnt { get; set; }
        public byte ch13_lgcnt { get; set; }
        public byte ch14_lgcnt { get; set; }
        public byte ch15_lgcnt { get; set; }
        public byte ch16_lgcnt { get; set; }

        public byte ch1_dir { get; set; }                         // ADC 채널 방향 표시 (신호등 방향, 북, 동, 남, 서 등)
        public byte ch2_dir { get; set; }
        public byte ch3_dir { get; set; }
        public byte ch4_dir { get; set; }
        public byte ch5_dir { get; set; }
        public byte ch6_dir { get; set; }
        public byte ch7_dir { get; set; }
        public byte ch8_dir { get; set; }
        public byte ch9_dir { get; set; }
        public byte ch10_dir { get; set; }
        public byte ch11_dir { get; set; }
        public byte ch12_dir { get; set; }
        public byte ch13_dir { get; set; }
        public byte ch14_dir { get; set; }
        public byte ch15_dir { get; set; }
        public byte ch16_dir { get; set; }

        public byte ch1_lsu { get; set; }                         // ADC 채널 방향 표시 (신호등 방향, 북, 동, 남, 서 등)
        public byte ch2_lsu { get; set; }
        public byte ch3_lsu { get; set; }
        public byte ch4_lsu { get; set; }
        public byte ch5_lsu { get; set; }
        public byte ch6_lsu { get; set; }
        public byte ch7_lsu { get; set; }
        public byte ch8_lsu { get; set; }
        public byte ch9_lsu { get; set; }
        public byte ch10_lsu { get; set; }
        public byte ch11_lsu { get; set; }
        public byte ch12_lsu { get; set; }
        public byte ch13_lsu { get; set; }
        public byte ch14_lsu { get; set; }
        public byte ch15_lsu { get; set; }
        public byte ch16_lsu { get; set; }

        public short Lcur_limit { get; set; }                           // 누설전류 임계값 (15mA, 5 ~ 29mA))
        public short Ldurtime_limit { get; set; }                       // 누설전류 지속시간 임계값 (범위 30mA 이상, 단위 10msec, Max 36,000, 6분)
        public short Number { get; set; }                               // 누적 카운트 임계값 (N:Number, 1~200)
        public byte Server_ip_address1 { get; set; }                    // Server IP Address1 (IPV4)
        public byte Server_ip_address2 { get; set; }                    // Server IP Address2 (IPV4)
        public byte Server_ip_address3 { get; set; }                    // Server IP Address3 (IPV4)
        public byte Server_ip_address4 { get; set; }                    // Server IP Address4 (IPV4)
        // public string Server_ip_address { get; set; }                // Server IP Address (IPV4)
        public short Server_ip_port { get; set; }                       // Server IP Port
        public short ChUsageOrNot { get; set; }                         // Ch 사용 여부 (ch1 ~ ch16, 0: 미사용, 1:사용)
        public byte ChReset { get; set; }                               // Ch별 누전정보 초기화, 최상위 bit(bit 7) : 모든 채널 누전기록 초기화
        public byte PeriodicReport { get; set; }                        // SELU에서 서버로 현재 SELU 상태 주기적으로 보고하는 주기
        public string AllChReset { get; set; }                          // All Ch Reset bit check (1:Reset, 0:현상유지)

        public DateTime InsertedDate { get; set; }

        internal List<BatTestResultModel> ToList()
        {
            throw new NotImplementedException();
        }
    }
}
