using System;
using System.ComponentModel.DataAnnotations;

namespace Monitor.Core.DataModels
{
    // 20210802 by HJLEE for 현재 SELU 상태 DB (MasterId, Channel별)

    public class MasterRcvMeasurementModel
    {
        [Key]
        public long CurChMeasureKey { get; set; }
        public long MasterKey { get; set; }

        public string MasterId { get; set; }                                // Master Id
        
        public short Ch1_ChNum { get; set; }                                // Channel 번호                         
        public short Ch1_ChStepNo { get; set; }                             // Ch1의 Step No
        public string Ch1_OpMode { get; set; }                              // Ch1의 Operation Mode
        public string Ch1_StopCondition { get; set; }                       // Ch1의 정지 조건
        public string Ch1_Fault { get; set; }                               // Ch1의 Fault 내역
        public short Ch2_ChNum { get; set; }                                // Channel 번호    
        public short Ch2_ChStepNo { get; set; }                             // Ch2의 Step No
        public string Ch2_OpMode { get; set; }                              // Ch2의 Operation Mode
        public string Ch2_StopCondition { get; set; }                       // Ch2의 정지 조건
        public string Ch2_Fault { get; set; }                               // Ch2의 Fault 내역
        public short Ch3_ChNum { get; set; }                                // Channel 번호  
        public short Ch3_ChStepNo { get; set; }                             // Ch3의 Step No
        public string Ch3_OpMode { get; set; }                              // Ch3의 Operation Mode
        public string Ch3_StopCondition { get; set; }                       // Ch3의 정지 조건
        public string Ch3_Fault { get; set; }                               // Ch3의 Fault 내역
        public short Ch4_ChNum { get; set; }                                // Channel 번호
        public short Ch4_ChStepNo { get; set; }                             // Ch4의 Step No
        public string Ch4_OpMode { get; set; }                              // Ch4의 Operation Mode
        public string Ch4_StopCondition { get; set; }                       // Ch4의 정지 조건
        public string Ch4_Fault { get; set; }                               // Ch4의 Fault 내역
        public short Ch5_ChNum { get; set; }                                // Channel 번호
        public short Ch5_ChStepNo { get; set; }                             // Ch5의 Step No
        public string Ch5_OpMode { get; set; }                              // Ch5의 Operation Mode
        public string Ch5_StopCondition { get; set; }                       // Ch5의 정지 조건
        public string Ch5_Fault { get; set; }                               // Ch5의 Fault 내역
        public short Ch6_ChNum { get; set; }                                // Channel 번호 
        public short Ch6_ChStepNo { get; set; }                             // Ch6의 Step No
        public string Ch6_OpMode { get; set; }                              // Ch6의 Operation Mode
        public string Ch6_StopCondition { get; set; }                       // Ch6의 정지 조건
        public string Ch6_Fault { get; set; }                               // Ch6의 Fault 내역
        public short Ch7_ChNum { get; set; }                                // Channel 번호  
        public short Ch7_ChStepNo { get; set; }                             // Ch7의 Step No
        public string Ch7_OpMode { get; set; }                              // Ch7의 Operation Mode
        public string Ch7_StopCondition { get; set; }                       // Ch7의 정지 조건
        public string Ch7_Fault { get; set; }                               // Ch7의 Fault 내역
        public short Ch8_ChNum { get; set; }                                // Channel 번호  
        public short Ch8_ChStepNo { get; set; }                             // Ch8의 Step No
        public string Ch8_OpMode { get; set; }                              // Ch8의 Operation Mode
        public string Ch8_StopCondition { get; set; }                       // Ch8의 정지 조건
        public string Ch8_Fault { get; set; }                               // Ch8의 Fault 내역
        public double Ch1_Voltage { get; set; }                             // 전압
        public double Ch1_Current { get; set; }                             // 전류
        public double Ch1_Capacity { get; set; }                            // 전력
        
        public double Ch2_Voltage { get; set; }                             // 전압
        public double Ch2_Current { get; set; }                             // 전류
        public double Ch2_Capacity { get; set; }                            // 전력
        public double Ch1_BoardTemp { get; set; }                           // Ch1 Board 온도
        public double Ch2_BoardTemp { get; set; }                           // Ch2 Board 온도
        public string Ch1_Complete { get; set; }                            // Ch1의 동작 여부
        public string Ch2_Complete { get; set; }                            // Ch2의 동작 여부
        public double Ch3_Voltage { get; set; }                             // 전압
        public double Ch3_Current { get; set; }                             // 전류
        public double Ch3_Capacity { get; set; }                            // 전력

        public double Ch4_Voltage { get; set; }                             // 전압
        public double Ch4_Current { get; set; }                             // 전류
        public double Ch4_Capacity { get; set; }                            // 전력
        public double Ch3_BoardTemp { get; set; }                           // Ch3 Board 온도
        public double Ch4_BoardTemp { get; set; }                           // Ch4 Board 온도
        public string Ch3_Complete { get; set; }                            // Ch3의 동작 여부
        public string Ch4_Complete { get; set; }                            // Ch4의 동작 여부
        public double Ch5_Voltage { get; set; }                             // 전압
        public double Ch5_Current { get; set; }                             // 전류
        public double Ch5_Capacity { get; set; }                            // 전력

        public double Ch6_Voltage { get; set; }                             // 전압
        public double Ch6_Current { get; set; }                             // 전류
        public double Ch6_Capacity { get; set; }                            // 전력
        public double Ch5_BoardTemp { get; set; }                           // Ch5 Board 온도
        public double Ch6_BoardTemp { get; set; }                           // Ch6 Board 온도
        public string Ch5_Complete { get; set; }                            // Ch5의 동작 여부
        public string Ch6_Complete { get; set; }                            // Ch6의 동작 여부
        public double Ch7_Voltage { get; set; }                             // 전압
        public double Ch7_Current { get; set; }                             // 전류
        public double Ch7_Capacity { get; set; }                            // 전력

        public double Ch8_Voltage { get; set; }                             // 전압
        public double Ch8_Current { get; set; }                             // 전류
        public double Ch8_Capacity { get; set; }                            // 전력
        public double Ch7_BoardTemp { get; set; }                           // Ch7 Board 온도
        public double Ch8_BoardTemp { get; set; }                           // Ch8 Board 온도
        public string Ch7_Complete { get; set; }                            // Ch5의 동작 여부
        public string Ch8_Complete { get; set; }                            // Ch6의 동작 여부
        public double Ch1_BatTemp { get; set; }                             // Ch1 Battery Temperature
        public double Ch2_BatTemp { get; set; }                             // Ch2 Battery Temperature
        public double Ch3_BatTemp { get; set; }                             // Ch3 Battery Temperature
        public double Ch4_BatTemp { get; set; }                             // Ch4 Battery Temperature
        public double Ch5_BatTemp { get; set; }                             // Ch5 Battery Temperature
        public double Ch6_BatTemp { get; set; }                             // Ch6 Battery Temperature
        public double Ch7_BatTemp { get; set; }                             // Ch7 Battery Temperature
        public double Ch8_BatTemp { get; set; }                             // Ch8 Battery Temperature
        public DateTime InsertedDate { get; set; }
        public string AfterRecipeRcv { get; set; }                          // Recipe 이후 수신한 data의 구별자 (DB generation 구분자, 측정 Data 처음부터 마지막까지)
    }

    public class AnswerBackMeasurementModel
    {
        [Key]
        public long CurBatTempMeasureKey { get; set; }
        public long MasterKey { get; set; }

        public string MasterId { get; set; }                                // Master Id
        
        public double Ch1_BatTemp { get; set; }                             // Ch1 Battery Temperature
        public double Ch2_BatTemp { get; set; }                             // Ch2 Battery Temperature
        public double Ch3_BatTemp { get; set; }                             // Ch3 Battery Temperature
        public double Ch4_BatTemp { get; set; }                             // Ch4 Battery Temperature
        public double Ch5_BatTemp { get; set; }                             // Ch5 Battery Temperature
        public double Ch6_BatTemp { get; set; }                             // Ch6 Battery Temperature
        public double Ch7_BatTemp { get; set; }                             // Ch7 Battery Temperature
        public double Ch8_BatTemp { get; set; }                             // Ch8 Battery Temperature
        public double Ch9_BatTemp { get; set; }                             // Ch9 Battery Temperature
        public double Ch10_BatTemp { get; set; }                            // Ch10 Battery Temperature
        public double Ch11_BatTemp { get; set; }                            // Ch11 Battery Temperature
        public double Ch12_BatTemp { get; set; }                            // Ch12 Battery Temperature
        public double Ch13_BatTemp { get; set; }                            // Ch13 Battery Temperature
        public double Ch14_BatTemp { get; set; }                            // Ch14 Battery Temperature
        public double Ch15_BatTemp { get; set; }                            // Ch15 Battery Temperature
        public double Ch16_BatTemp { get; set; }                            // Ch16 Battery Temperature
        public double Ch17_BatTemp { get; set; }                            // Ch17 Battery Temperature
        public double Ch18_BatTemp { get; set; }                            // Ch18 Battery Temperature
        public double Ch19_BatTemp { get; set; }                            // Ch19 Battery Temperature
        public double Ch20_BatTemp { get; set; }                            // Ch20 Battery Temperature
        public double Ch21_BatTemp { get; set; }                            // Ch21 Battery Temperature
        public double Ch22_BatTemp { get; set; }                            // Ch22 Battery Temperature
        public double Ch23_BatTemp { get; set; }                            // Ch23 Battery Temperature
        public double Ch24_BatTemp { get; set; }                            // Ch24 Battery Temperature
        public double Ch25_BatTemp { get; set; }                            // Ch25 Battery Temperature
        public double Ch26_BatTemp { get; set; }                            // Ch26 Battery Temperature
        public double Ch27_BatTemp { get; set; }                            // Ch27 Battery Temperature
        public double Ch28_BatTemp { get; set; }                            // Ch28 Battery Temperature
        public double Ch29_BatTemp { get; set; }                            // Ch29 Battery Temperature
        public double Ch30_BatTemp { get; set; }                            // Ch30 Battery Temperature
        public double Ch31_BatTemp { get; set; }                            // Ch31 Battery Temperature
        public double Ch32_BatTemp { get; set; }                            // Ch32 Battery Temperature
        public double Ch33_BatTemp { get; set; }                            // Ch33 Battery Temperature
        public double Ch34_BatTemp { get; set; }                            // Ch34 Battery Temperature
        public double Ch35_BatTemp { get; set; }                            // Ch35 Battery Temperature
        public double Ch36_BatTemp { get; set; }                            // Ch36 Battery Temperature
        public double Ch37_BatTemp { get; set; }                            // Ch37 Battery Temperature
        public double Ch38_BatTemp { get; set; }                            // Ch38 Battery Temperature
        public double Ch39_BatTemp { get; set; }                            // Ch39 Battery Temperature
        public double Ch40_BatTemp { get; set; }                            // Ch40 Battery Temperature
        public double Ch41_BatTemp { get; set; }                            // Ch41 Battery Temperature
        public double Ch42_BatTemp { get; set; }                            // Ch42 Battery Temperature
        public double Ch43_BatTemp { get; set; }                            // Ch43 Battery Temperature
        public double Ch44_BatTemp { get; set; }                            // Ch44 Battery Temperature
        public double Ch45_BatTemp { get; set; }                            // Ch45 Battery Temperature
        public double Ch46_BatTemp { get; set; }                            // Ch46 Battery Temperature
        public double Ch47_BatTemp { get; set; }                            // Ch47 Battery Temperature
        public double Ch48_BatTemp { get; set; }                            // Ch48 Battery Temperature
        public double Ch49_BatTemp { get; set; }                            // Ch49 Battery Temperature
        public double Ch50_BatTemp { get; set; }                            // Ch50 Battery Temperature
        public double Ch51_BatTemp { get; set; }                            // Ch51 Battery Temperature
        public double Ch52_BatTemp { get; set; }                            // Ch52 Battery Temperature
        public double Ch53_BatTemp { get; set; }                            // Ch53 Battery Temperature
        public double Ch54_BatTemp { get; set; }                            // Ch54 Battery Temperature
        public double Ch55_BatTemp { get; set; }                            // Ch55 Battery Temperature
        public double Ch56_BatTemp { get; set; }                            // Ch56 Battery Temperature
        public double Ch57_BatTemp { get; set; }                            // Ch57 Battery Temperature
        public double Ch58_BatTemp { get; set; }                            // Ch58 Battery Temperature
        public double Ch59_BatTemp { get; set; }                            // Ch59 Battery Temperature
        public double Ch60_BatTemp { get; set; }                            // Ch60 Battery Temperature
        public double Ch61_BatTemp { get; set; }                            // Ch61 Battery Temperature
        public double Ch62_BatTemp { get; set; }                            // Ch62 Battery Temperature
        public double Ch63_BatTemp { get; set; }                            // Ch63 Battery Temperature
        public double Ch64_BatTemp { get; set; }                            // Ch64 Battery Temperature
        public double Ch65_BatTemp { get; set; }                            // Ch65 Battery Temperature
        public double Ch66_BatTemp { get; set; }                            // Ch66 Battery Temperature
        public double Ch67_BatTemp { get; set; }                            // Ch67 Battery Temperature
        public double Ch68_BatTemp { get; set; }                            // Ch68 Battery Temperature
        public double Ch69_BatTemp { get; set; }                            // Ch69 Battery Temperature
        public double Ch70_BatTemp { get; set; }                            // Ch70 Battery Temperature
        public double Ch71_BatTemp { get; set; }                            // Ch71 Battery Temperature
        public double Ch72_BatTemp { get; set; }                            // Ch72 Battery Temperature

        public DateTime InsertedDate { get; set; }
        public string WithputRecipeRcv { get; set; }                        // Recipe 없이 수신한 data의 구별자 (DB generation 구분자, 측정 Data 처음부터 마지막까지)
    }

    public class MasterStringRcvMeasurementModel
    {
        [Key]
        public long CurChMeasureKey { get; set; }
        public long MasterKey { get; set; }

        public string MasterId { get; set; }                                // Master Id

        public short Ch1_ChNum { get; set; }                                // Channel 번호                         
        public short Ch1_ChStepNo { get; set; }                             // Ch1의 Step No
        public string Ch1_OpMode { get; set; }                              // Ch1의 Operation Mode
        public string Ch1_StopCondition { get; set; }                       // Ch1의 정지 조건
        public string Ch1_Fault { get; set; }                               // Ch1의 Fault 내역
        public short Ch2_ChNum { get; set; }                                // Channel 번호    
        public short Ch2_ChStepNo { get; set; }                             // Ch2의 Step No
        public string Ch2_OpMode { get; set; }                              // Ch2의 Operation Mode
        public string Ch2_StopCondition { get; set; }                       // Ch2의 정지 조건
        public string Ch2_Fault { get; set; }                               // Ch2의 Fault 내역
        public short Ch3_ChNum { get; set; }                                // Channel 번호  
        public short Ch3_ChStepNo { get; set; }                             // Ch3의 Step No
        public string Ch3_OpMode { get; set; }                              // Ch3의 Operation Mode
        public string Ch3_StopCondition { get; set; }                       // Ch3의 정지 조건
        public string Ch3_Fault { get; set; }                               // Ch3의 Fault 내역
        public short Ch4_ChNum { get; set; }                                // Channel 번호
        public short Ch4_ChStepNo { get; set; }                             // Ch4의 Step No
        public string Ch4_OpMode { get; set; }                              // Ch4의 Operation Mode
        public string Ch4_StopCondition { get; set; }                       // Ch4의 정지 조건
        public string Ch4_Fault { get; set; }                               // Ch4의 Fault 내역
        public short Ch5_ChNum { get; set; }                                // Channel 번호
        public short Ch5_ChStepNo { get; set; }                             // Ch5의 Step No
        public string Ch5_OpMode { get; set; }                              // Ch5의 Operation Mode
        public string Ch5_StopCondition { get; set; }                       // Ch5의 정지 조건
        public string Ch5_Fault { get; set; }                               // Ch5의 Fault 내역
        public short Ch6_ChNum { get; set; }                                // Channel 번호 
        public short Ch6_ChStepNo { get; set; }                             // Ch6의 Step No
        public string Ch6_OpMode { get; set; }                              // Ch6의 Operation Mode
        public string Ch6_StopCondition { get; set; }                       // Ch6의 정지 조건
        public string Ch6_Fault { get; set; }                               // Ch6의 Fault 내역
        public short Ch7_ChNum { get; set; }                                // Channel 번호  
        public short Ch7_ChStepNo { get; set; }                             // Ch7의 Step No
        public string Ch7_OpMode { get; set; }                              // Ch7의 Operation Mode
        public string Ch7_StopCondition { get; set; }                       // Ch7의 정지 조건
        public string Ch7_Fault { get; set; }                               // Ch7의 Fault 내역
        public short Ch8_ChNum { get; set; }                                // Channel 번호  
        public short Ch8_ChStepNo { get; set; }                             // Ch8의 Step No
        public string Ch8_OpMode { get; set; }                              // Ch8의 Operation Mode
        public string Ch8_StopCondition { get; set; }                       // Ch8의 정지 조건
        public string Ch8_Fault { get; set; }                               // Ch8의 Fault 내역
        public double Ch1_Voltage { get; set; }                             // 전압
        public double Ch1_Current { get; set; }                             // 전류
        public double Ch1_Capacity { get; set; }                            // 전력

        public double Ch2_Voltage { get; set; }                             // 전압
        public double Ch2_Current { get; set; }                             // 전류
        public double Ch2_Capacity { get; set; }                            // 전력
        public double Ch12_Temperature { get; set; }                        // 온도
        public string Ch1_Complete { get; set; }                            // Ch1의 동작 여부
        public string Ch2_Complete { get; set; }                            // Ch2의 동작 여부
        public double Ch3_Voltage { get; set; }                             // 전압
        public double Ch3_Current { get; set; }                             // 전류
        public double Ch3_Capacity { get; set; }                            // 전력

        public double Ch4_Voltage { get; set; }                             // 전압
        public double Ch4_Current { get; set; }                             // 전류
        public double Ch4_Capacity { get; set; }                            // 전력
        public double Ch34_Temperature { get; set; }                        // 온도
        public string Ch3_Complete { get; set; }                            // Ch3의 동작 여부
        public string Ch4_Complete { get; set; }                            // Ch4의 동작 여부
        public double Ch5_Voltage { get; set; }                             // 전압
        public double Ch5_Current { get; set; }                             // 전류
        public double Ch5_Capacity { get; set; }                            // 전력

        public double Ch6_Voltage { get; set; }                             // 전압
        public double Ch6_Current { get; set; }                             // 전류
        public double Ch6_Capacity { get; set; }                            // 전력
        public double Ch56_Temperature { get; set; }                        // 온도
        public string Ch5_Complete { get; set; }                            // Ch5의 동작 여부
        public string Ch6_Complete { get; set; }                            // Ch6의 동작 여부
        public double Ch7_Voltage { get; set; }                             // 전압
        public double Ch7_Current { get; set; }                             // 전류
        public double Ch7_Capacity { get; set; }                            // 전력

        public double Ch8_Voltage { get; set; }                             // 전압
        public double Ch8_Current { get; set; }                             // 전류
        public double Ch8_Capacity { get; set; }                            // 전력
        public double Ch78_Temperature { get; set; }                        // 온도
        public string Ch7_Complete { get; set; }                            // Ch5의 동작 여부
        public string Ch8_Complete { get; set; }                            // Ch6의 동작 여부
        public double Ch1_BatTemp { get; set; }                             // Ch1 Battery Temperature
        public double Ch2_BatTemp { get; set; }                             // Ch2 Battery Temperature
        public double Ch3_BatTemp { get; set; }                             // Ch3 Battery Temperature
        public double Ch4_BatTemp { get; set; }                             // Ch4 Battery Temperature
        public double Ch5_BatTemp { get; set; }                             // Ch5 Battery Temperature
        public double Ch6_BatTemp { get; set; }                             // Ch6 Battery Temperature
        public double Ch7_BatTemp { get; set; }                             // Ch7 Battery Temperature
        public double Ch8_BatTemp { get; set; }                             // Ch8 Battery Temperature
        public String InsertedDate { get; set; }                            // DateTime -> String으로 변경
        public string AfterRecipeRcv { get; set; }                          // Recipe 이후 수신한 data의 구별자 (DB generation 구분자, 측정 Data 처음부터 마지막까지)
    }

    public class MasterRcv16MeasurementModel
    {
        [Key]
        public long CurCh16MeasureKey { get; set; }
        public long MasterKey { get; set; }

        public string MasterId { get; set; }                                // Master Id

        public short Ch1_ChNum { get; set; }                                // Channel 번호                         
        public short Ch1_ChStepNo { get; set; }                             // Ch1의 Step No
        public string Ch1_OpMode { get; set; }                              // Ch1의 Operation Mode
        public string Ch1_StopCondition { get; set; }                       // Ch1의 정지 조건
        public string Ch1_Fault { get; set; }                               // Ch1의 Fault 내역
        public short Ch2_ChNum { get; set; }                                // Channel 번호    
        public short Ch2_ChStepNo { get; set; }                             // Ch2의 Step No
        public string Ch2_OpMode { get; set; }                              // Ch2의 Operation Mode
        public string Ch2_StopCondition { get; set; }                       // Ch2의 정지 조건
        public string Ch2_Fault { get; set; }                               // Ch2의 Fault 내역
        public short Ch3_ChNum { get; set; }                                // Channel 번호  
        public short Ch3_ChStepNo { get; set; }                             // Ch3의 Step No
        public string Ch3_OpMode { get; set; }                              // Ch3의 Operation Mode
        public string Ch3_StopCondition { get; set; }                       // Ch3의 정지 조건
        public string Ch3_Fault { get; set; }                               // Ch3의 Fault 내역
        public short Ch4_ChNum { get; set; }                                // Channel 번호
        public short Ch4_ChStepNo { get; set; }                             // Ch4의 Step No
        public string Ch4_OpMode { get; set; }                              // Ch4의 Operation Mode
        public string Ch4_StopCondition { get; set; }                       // Ch4의 정지 조건
        public string Ch4_Fault { get; set; }                               // Ch4의 Fault 내역
        public short Ch5_ChNum { get; set; }                                // Channel 번호
        public short Ch5_ChStepNo { get; set; }                             // Ch5의 Step No
        public string Ch5_OpMode { get; set; }                              // Ch5의 Operation Mode
        public string Ch5_StopCondition { get; set; }                       // Ch5의 정지 조건
        public string Ch5_Fault { get; set; }                               // Ch5의 Fault 내역
        public short Ch6_ChNum { get; set; }                                // Channel 번호 
        public short Ch6_ChStepNo { get; set; }                             // Ch6의 Step No
        public string Ch6_OpMode { get; set; }                              // Ch6의 Operation Mode
        public string Ch6_StopCondition { get; set; }                       // Ch6의 정지 조건
        public string Ch6_Fault { get; set; }                               // Ch6의 Fault 내역
        public short Ch7_ChNum { get; set; }                                // Channel 번호  
        public short Ch7_ChStepNo { get; set; }                             // Ch7의 Step No
        public string Ch7_OpMode { get; set; }                              // Ch7의 Operation Mode
        public string Ch7_StopCondition { get; set; }                       // Ch7의 정지 조건
        public string Ch7_Fault { get; set; }                               // Ch7의 Fault 내역
        public short Ch8_ChNum { get; set; }                                // Channel 번호  
        public short Ch8_ChStepNo { get; set; }                             // Ch8의 Step No
        public string Ch8_OpMode { get; set; }                              // Ch8의 Operation Mode
        public string Ch8_StopCondition { get; set; }                       // Ch8의 정지 조건
        public string Ch8_Fault { get; set; }                               // Ch8의 Fault 내역
        public short Ch9_ChNum { get; set; }                                // Channel 번호  
        public short Ch9_ChStepNo { get; set; }                             // Ch9의 Step No
        public string Ch9_OpMode { get; set; }                              // Ch9의 Operation Mode
        public string Ch9_StopCondition { get; set; }                       // Ch9의 정지 조건
        public string Ch9_Fault { get; set; }                               // Ch9의 Fault 내역
        public short Ch10_ChNum { get; set; }                                // Channel 번호  
        public short Ch10_ChStepNo { get; set; }                             // Ch10의 Step No
        public string Ch10_OpMode { get; set; }                              // Ch10의 Operation Mode
        public string Ch10_StopCondition { get; set; }                       // Ch10의 정지 조건
        public string Ch10_Fault { get; set; }                               // Ch10의 Fault 내역
        public short Ch11_ChNum { get; set; }                                // Channel 번호  
        public short Ch11_ChStepNo { get; set; }                             // Ch11의 Step No
        public string Ch11_OpMode { get; set; }                              // Ch11의 Operation Mode
        public string Ch11_StopCondition { get; set; }                       // Ch11의 정지 조건
        public string Ch11_Fault { get; set; }                               // Ch11의 Fault 내역
        public short Ch12_ChNum { get; set; }                                // Channel 번호  
        public short Ch12_ChStepNo { get; set; }                             // Ch12의 Step No
        public string Ch12_OpMode { get; set; }                              // Ch12의 Operation Mode
        public string Ch12_StopCondition { get; set; }                       // Ch12의 정지 조건
        public string Ch12_Fault { get; set; }                               // Ch12의 Fault 내역
        public short Ch13_ChNum { get; set; }                                // Channel 번호  
        public short Ch13_ChStepNo { get; set; }                             // Ch13의 Step No
        public string Ch13_OpMode { get; set; }                              // Ch13의 Operation Mode
        public string Ch13_StopCondition { get; set; }                       // Ch13의 정지 조건
        public string Ch13_Fault { get; set; }                               // Ch13의 Fault 내역
        public short Ch14_ChNum { get; set; }                                // Channel 번호  
        public short Ch14_ChStepNo { get; set; }                             // Ch14의 Step No
        public string Ch14_OpMode { get; set; }                              // Ch14의 Operation Mode
        public string Ch14_StopCondition { get; set; }                       // Ch14의 정지 조건
        public string Ch14_Fault { get; set; }                               // Ch14의 Fault 내역
        public short Ch15_ChNum { get; set; }                                // Channel 번호  
        public short Ch15_ChStepNo { get; set; }                             // Ch15의 Step No
        public string Ch15_OpMode { get; set; }                              // Ch15의 Operation Mode
        public string Ch15_StopCondition { get; set; }                       // Ch15의 정지 조건
        public string Ch15_Fault { get; set; }                               // Ch15의 Fault 내역
        public short Ch16_ChNum { get; set; }                                // Channel 번호  
        public short Ch16_ChStepNo { get; set; }                             // Ch16의 Step No
        public string Ch16_OpMode { get; set; }                              // Ch16의 Operation Mode
        public string Ch16_StopCondition { get; set; }                       // Ch16의 정지 조건
        public string Ch16_Fault { get; set; }                               // Ch16의 Fault 내역
        public double Ch1_Voltage { get; set; }                             // 전압
        public double Ch1_Current { get; set; }                             // 전류
        public double Ch1_Capacity { get; set; }                            // 전력

        public double Ch2_Voltage { get; set; }                             // 전압
        public double Ch2_Current { get; set; }                             // 전류
        public double Ch2_Capacity { get; set; }                            // 전력
        public double Ch1_BoardTemp { get; set; }                           // Ch1 Board 온도
        public double Ch2_BoardTemp { get; set; }                           // Ch2 Board 온도
        public string Ch1_Complete { get; set; }                            // Ch1의 동작 여부
        public string Ch2_Complete { get; set; }                            // Ch2의 동작 여부
        public double Ch3_Voltage { get; set; }                             // 전압
        public double Ch3_Current { get; set; }                             // 전류
        public double Ch3_Capacity { get; set; }                            // 전력

        public double Ch4_Voltage { get; set; }                             // 전압
        public double Ch4_Current { get; set; }                             // 전류
        public double Ch4_Capacity { get; set; }                            // 전력        
        public double Ch3_BoardTemp { get; set; }                           // Ch3 Board 온도
        public double Ch4_BoardTemp { get; set; }                           // Ch4 Board 온도
        public string Ch3_Complete { get; set; }                            // Ch3의 동작 여부
        public string Ch4_Complete { get; set; }                            // Ch4의 동작 여부
        public double Ch5_Voltage { get; set; }                             // 전압
        public double Ch5_Current { get; set; }                             // 전류
        public double Ch5_Capacity { get; set; }                            // 전력

        public double Ch6_Voltage { get; set; }                             // 전압
        public double Ch6_Current { get; set; }                             // 전류
        public double Ch6_Capacity { get; set; }                            // 전력
        public double Ch5_BoardTemp { get; set; }                           // Ch5 Board 온도
        public double Ch6_BoardTemp { get; set; }                           // Ch6 Board 온도
        public string Ch5_Complete { get; set; }                            // Ch5의 동작 여부
        public string Ch6_Complete { get; set; }                            // Ch6의 동작 여부
        public double Ch7_Voltage { get; set; }                             // 전압
        public double Ch7_Current { get; set; }                             // 전류
        public double Ch7_Capacity { get; set; }                            // 전력

        public double Ch8_Voltage { get; set; }                             // 전압
        public double Ch8_Current { get; set; }                             // 전류
        public double Ch8_Capacity { get; set; }                            // 전력
        public double Ch7_BoardTemp { get; set; }                           // Ch7 Board 온도
        public double Ch8_BoardTemp { get; set; }                           // Ch8 Board 온도
        public string Ch7_Complete { get; set; }                            // Ch7의 동작 여부
        public string Ch8_Complete { get; set; }                            // Ch8의 동작 여부
        
        public double Ch9_Voltage { get; set; }                             // 전압
        public double Ch9_Current { get; set; }                             // 전류
        public double Ch9_Capacity { get; set; }                            // 전력
        public double Ch10_Voltage { get; set; }                             // 전압
        public double Ch10_Current { get; set; }                             // 전류
        public double Ch10_Capacity { get; set; }                            // 전력
        public double Ch9_BoardTemp { get; set; }                            // Ch9 Board 온도
        public double Ch10_BoardTemp { get; set; }                           // Ch10 Board 온도
        public string Ch9_Complete { get; set; }                             // Ch9의 동작 여부
        public string Ch10_Complete { get; set; }                            // Ch10의 동작 여부

        public double Ch11_Voltage { get; set; }                             // 전압
        public double Ch11_Current { get; set; }                             // 전류
        public double Ch11_Capacity { get; set; }                            // 전력
        public double Ch12_Voltage { get; set; }                             // 전압
        public double Ch12_Current { get; set; }                             // 전류
        public double Ch12_Capacity { get; set; }                            // 전력
        public double Ch11_BoardTemp { get; set; }                           // Ch11 Board 온도
        public double Ch12_BoardTemp { get; set; }                           // Ch12 Board 온도
        public string Ch11_Complete { get; set; }                            // Ch11의 동작 여부
        public string Ch12_Complete { get; set; }                            // Ch12의 동작 여부

        public double Ch13_Voltage { get; set; }                             // 전압
        public double Ch13_Current { get; set; }                             // 전류
        public double Ch13_Capacity { get; set; }                            // 전력
        public double Ch14_Voltage { get; set; }                             // 전압
        public double Ch14_Current { get; set; }                             // 전류
        public double Ch14_Capacity { get; set; }                            // 전력
        public double Ch13_BoardTemp { get; set; }                           // Ch13 Board 온도
        public double Ch14_BoardTemp { get; set; }                           // Ch14 Board 온도
        public string Ch13_Complete { get; set; }                            // Ch13의 동작 여부
        public string Ch14_Complete { get; set; }                            // Ch14의 동작 여부

        public double Ch15_Voltage { get; set; }                             // 전압
        public double Ch15_Current { get; set; }                             // 전류
        public double Ch15_Capacity { get; set; }                            // 전력
        public double Ch16_Voltage { get; set; }                             // 전압
        public double Ch16_Current { get; set; }                             // 전류
        public double Ch16_Capacity { get; set; }                            // 전력
        public double Ch15_BoardTemp { get; set; }                           // Ch15 Board 온도
        public double Ch16_BoardTemp { get; set; }                           // Ch16 Board 온도
        public string Ch15_Complete { get; set; }                            // Ch15의 동작 여부
        public string Ch16_Complete { get; set; }                            // Ch16의 동작 여부
        public double Ch1_BatTemp { get; set; }                               // Ch1 Battery Temperature
        public double Ch2_BatTemp { get; set; }                               // Ch2 Battery Temperature
        public double Ch3_BatTemp { get; set; }                               // Ch3 Battery Temperature
        public double Ch4_BatTemp { get; set; }                               // Ch4 Battery Temperature
        public double Ch5_BatTemp { get; set; }                               // Ch5 Battery Temperature
        public double Ch6_BatTemp { get; set; }                               // Ch6 Battery Temperature
        public double Ch7_BatTemp { get; set; }                               // Ch7 Battery Temperature
        public double Ch8_BatTemp { get; set; }                               // Ch8 Battery Temperature
        public double Ch9_BatTemp { get; set; }                               // Ch9 Battery Temperature
        public double Ch10_BatTemp { get; set; }                              // Ch10 Battery Temperature
        public double Ch11_BatTemp { get; set; }                              // Ch11 Battery Temperature
        public double Ch12_BatTemp { get; set; }                              // Ch12 Battery Temperature
        public double Ch13_BatTemp { get; set; }                              // Ch13 Battery Temperature
        public double Ch14_BatTemp { get; set; }                              // Ch14 Battery Temperature
        public double Ch15_BatTemp { get; set; }                              // Ch15 Battery Temperature
        public double Ch16_BatTemp { get; set; }                              // Ch16 Battery Temperature
        public DateTime InsertedDate { get; set; }
        public string AfterRecipeRcv { get; set; }                          // Recipe 이후 수신한 data의 구별자 (DB generation 구분자, 측정 Data 처음부터 마지막까지)
    }

    public class MasterRcv36MeasurementModel
    {
        [Key]
        public long CurCh36MeasureKey { get; set; }
        public long MasterKey { get; set; }

        public string MasterId { get; set; }                                // Master Id

        public short Ch1_ChNum { get; set; }                                // Channel 번호                         
        public short Ch1_ChStepNo { get; set; }                             // Ch1의 Step No
        public string Ch1_OpMode { get; set; }                              // Ch1의 Operation Mode
        public string Ch1_StopCondition { get; set; }                       // Ch1의 정지 조건
        public string Ch1_Fault { get; set; }                               // Ch1의 Fault 내역
        public short Ch2_ChNum { get; set; }                                // Channel 번호    
        public short Ch2_ChStepNo { get; set; }                             // Ch2의 Step No
        public string Ch2_OpMode { get; set; }                              // Ch2의 Operation Mode
        public string Ch2_StopCondition { get; set; }                       // Ch2의 정지 조건
        public string Ch2_Fault { get; set; }                               // Ch2의 Fault 내역
        
        public short Ch3_ChNum { get; set; }                                // Channel 번호  
        public short Ch3_ChStepNo { get; set; }                             // Ch3의 Step No
        public string Ch3_OpMode { get; set; }                              // Ch3의 Operation Mode
        public string Ch3_StopCondition { get; set; }                       // Ch3의 정지 조건
        public string Ch3_Fault { get; set; }                               // Ch3의 Fault 내역
        public short Ch4_ChNum { get; set; }                                // Channel 번호
        public short Ch4_ChStepNo { get; set; }                             // Ch4의 Step No
        public string Ch4_OpMode { get; set; }                              // Ch4의 Operation Mode
        public string Ch4_StopCondition { get; set; }                       // Ch4의 정지 조건
        public string Ch4_Fault { get; set; }                               // Ch4의 Fault 내역
        
        public short Ch5_ChNum { get; set; }                                // Channel 번호
        public short Ch5_ChStepNo { get; set; }                             // Ch5의 Step No
        public string Ch5_OpMode { get; set; }                              // Ch5의 Operation Mode
        public string Ch5_StopCondition { get; set; }                       // Ch5의 정지 조건
        public string Ch5_Fault { get; set; }                               // Ch5의 Fault 내역
        public short Ch6_ChNum { get; set; }                                // Channel 번호 
        public short Ch6_ChStepNo { get; set; }                             // Ch6의 Step No
        public string Ch6_OpMode { get; set; }                              // Ch6의 Operation Mode
        public string Ch6_StopCondition { get; set; }                       // Ch6의 정지 조건
        public string Ch6_Fault { get; set; }                               // Ch6의 Fault 내역
        
        public short Ch7_ChNum { get; set; }                                // Channel 번호  
        public short Ch7_ChStepNo { get; set; }                             // Ch7의 Step No
        public string Ch7_OpMode { get; set; }                              // Ch7의 Operation Mode
        public string Ch7_StopCondition { get; set; }                       // Ch7의 정지 조건
        public string Ch7_Fault { get; set; }                               // Ch7의 Fault 내역
        public short Ch8_ChNum { get; set; }                                // Channel 번호  
        public short Ch8_ChStepNo { get; set; }                             // Ch8의 Step No
        public string Ch8_OpMode { get; set; }                              // Ch8의 Operation Mode
        public string Ch8_StopCondition { get; set; }                       // Ch8의 정지 조건
        public string Ch8_Fault { get; set; }                               // Ch8의 Fault 내역
        
        public short Ch9_ChNum { get; set; }                                // Channel 번호  
        public short Ch9_ChStepNo { get; set; }                             // Ch9의 Step No
        public string Ch9_OpMode { get; set; }                              // Ch9의 Operation Mode
        public string Ch9_StopCondition { get; set; }                       // Ch9의 정지 조건
        public string Ch9_Fault { get; set; }                               // Ch9의 Fault 내역
        public short Ch10_ChNum { get; set; }                                // Channel 번호  
        public short Ch10_ChStepNo { get; set; }                             // Ch10의 Step No
        public string Ch10_OpMode { get; set; }                              // Ch10의 Operation Mode
        public string Ch10_StopCondition { get; set; }                       // Ch10의 정지 조건
        public string Ch10_Fault { get; set; }                               // Ch10의 Fault 내역
        
        public short Ch11_ChNum { get; set; }                                // Channel 번호  
        public short Ch11_ChStepNo { get; set; }                             // Ch11의 Step No
        public string Ch11_OpMode { get; set; }                              // Ch11의 Operation Mode
        public string Ch11_StopCondition { get; set; }                       // Ch11의 정지 조건
        public string Ch11_Fault { get; set; }                               // Ch11의 Fault 내역
        public short Ch12_ChNum { get; set; }                                // Channel 번호  
        public short Ch12_ChStepNo { get; set; }                             // Ch12의 Step No
        public string Ch12_OpMode { get; set; }                              // Ch12의 Operation Mode
        public string Ch12_StopCondition { get; set; }                       // Ch12의 정지 조건
        public string Ch12_Fault { get; set; }                               // Ch12의 Fault 내역
        
        public short Ch13_ChNum { get; set; }                                // Channel 번호  
        public short Ch13_ChStepNo { get; set; }                             // Ch13의 Step No
        public string Ch13_OpMode { get; set; }                              // Ch13의 Operation Mode
        public string Ch13_StopCondition { get; set; }                       // Ch13의 정지 조건
        public string Ch13_Fault { get; set; }                               // Ch13의 Fault 내역
        public short Ch14_ChNum { get; set; }                                // Channel 번호  
        public short Ch14_ChStepNo { get; set; }                             // Ch14의 Step No
        public string Ch14_OpMode { get; set; }                              // Ch14의 Operation Mode
        public string Ch14_StopCondition { get; set; }                       // Ch14의 정지 조건
        public string Ch14_Fault { get; set; }                               // Ch14의 Fault 내역
        
        public short Ch15_ChNum { get; set; }                                // Channel 번호  
        public short Ch15_ChStepNo { get; set; }                             // Ch15의 Step No
        public string Ch15_OpMode { get; set; }                              // Ch15의 Operation Mode
        public string Ch15_StopCondition { get; set; }                       // Ch15의 정지 조건
        public string Ch15_Fault { get; set; }                               // Ch15의 Fault 내역
        public short Ch16_ChNum { get; set; }                                // Channel 번호  
        public short Ch16_ChStepNo { get; set; }                             // Ch16의 Step No
        public string Ch16_OpMode { get; set; }                              // Ch16의 Operation Mode
        public string Ch16_StopCondition { get; set; }                       // Ch16의 정지 조건
        public string Ch16_Fault { get; set; }                               // Ch16의 Fault 내역

        public short Ch17_ChNum { get; set; }                                // Channel 번호  
        public short Ch17_ChStepNo { get; set; }                             // Ch17의 Step No
        public string Ch17_OpMode { get; set; }                              // Ch17의 Operation Mode
        public string Ch17_StopCondition { get; set; }                       // Ch17의 정지 조건
        public string Ch17_Fault { get; set; }                               // Ch17의 Fault 내역
        public short Ch18_ChNum { get; set; }                                // Channel 번호  
        public short Ch18_ChStepNo { get; set; }                             // Ch18의 Step No
        public string Ch18_OpMode { get; set; }                              // Ch18의 Operation Mode
        public string Ch18_StopCondition { get; set; }                       // Ch18의 정지 조건
        public string Ch18_Fault { get; set; }                               // Ch18의 Fault 내역

        public short Ch19_ChNum { get; set; }                                // Channel 번호  
        public short Ch19_ChStepNo { get; set; }                             // Ch19의 Step No
        public string Ch19_OpMode { get; set; }                              // Ch19의 Operation Mode
        public string Ch19_StopCondition { get; set; }                       // Ch19의 정지 조건
        public string Ch19_Fault { get; set; }                               // Ch19의 Fault 내역
        public short Ch20_ChNum { get; set; }                                // Channel 번호  
        public short Ch20_ChStepNo { get; set; }                             // Ch20의 Step No
        public string Ch20_OpMode { get; set; }                              // Ch20의 Operation Mode
        public string Ch20_StopCondition { get; set; }                       // Ch20의 정지 조건
        public string Ch20_Fault { get; set; }                               // Ch20의 Fault 내역

        public short Ch21_ChNum { get; set; }                                // Channel 번호  
        public short Ch21_ChStepNo { get; set; }                             // Ch21의 Step No
        public string Ch21_OpMode { get; set; }                              // Ch21의 Operation Mode
        public string Ch21_StopCondition { get; set; }                       // Ch21의 정지 조건
        public string Ch21_Fault { get; set; }                               // Ch21의 Fault 내역
        public short Ch22_ChNum { get; set; }                                // Channel 번호  
        public short Ch22_ChStepNo { get; set; }                             // Ch22의 Step No
        public string Ch22_OpMode { get; set; }                              // Ch22의 Operation Mode
        public string Ch22_StopCondition { get; set; }                       // Ch22의 정지 조건
        public string Ch22_Fault { get; set; }                               // Ch22의 Fault 내역

        public short Ch23_ChNum { get; set; }                                // Channel 번호  
        public short Ch23_ChStepNo { get; set; }                             // Ch23의 Step No
        public string Ch23_OpMode { get; set; }                              // Ch23의 Operation Mode
        public string Ch23_StopCondition { get; set; }                       // Ch23의 정지 조건
        public string Ch23_Fault { get; set; }                               // Ch23의 Fault 내역
        public short Ch24_ChNum { get; set; }                                // Channel 번호  
        public short Ch24_ChStepNo { get; set; }                             // Ch24의 Step No
        public string Ch24_OpMode { get; set; }                              // Ch24의 Operation Mode
        public string Ch24_StopCondition { get; set; }                       // Ch24의 정지 조건
        public string Ch24_Fault { get; set; }                               // Ch24의 Fault 내역

        public short Ch25_ChNum { get; set; }                                // Channel 번호  
        public short Ch25_ChStepNo { get; set; }                             // Ch25의 Step No
        public string Ch25_OpMode { get; set; }                              // Ch25의 Operation Mode
        public string Ch25_StopCondition { get; set; }                       // Ch25의 정지 조건
        public string Ch25_Fault { get; set; }                               // Ch25의 Fault 내역
        public short Ch26_ChNum { get; set; }                                // Channel 번호  
        public short Ch26_ChStepNo { get; set; }                             // Ch26의 Step No
        public string Ch26_OpMode { get; set; }                              // Ch26의 Operation Mode
        public string Ch26_StopCondition { get; set; }                       // Ch26의 정지 조건
        public string Ch26_Fault { get; set; }                               // Ch26의 Fault 내역

        public short Ch27_ChNum { get; set; }                                // Channel 번호  
        public short Ch27_ChStepNo { get; set; }                             // Ch27의 Step No
        public string Ch27_OpMode { get; set; }                              // Ch27의 Operation Mode
        public string Ch27_StopCondition { get; set; }                       // Ch27의 정지 조건
        public string Ch27_Fault { get; set; }                               // Ch27의 Fault 내역
        public short Ch28_ChNum { get; set; }                                // Channel 번호  
        public short Ch28_ChStepNo { get; set; }                             // Ch28의 Step No
        public string Ch28_OpMode { get; set; }                              // Ch28의 Operation Mode
        public string Ch28_StopCondition { get; set; }                       // Ch28의 정지 조건
        public string Ch28_Fault { get; set; }                               // Ch28의 Fault 내역

        public short Ch29_ChNum { get; set; }                                // Channel 번호  
        public short Ch29_ChStepNo { get; set; }                             // Ch29의 Step No
        public string Ch29_OpMode { get; set; }                              // Ch29의 Operation Mode
        public string Ch29_StopCondition { get; set; }                       // Ch29의 정지 조건
        public string Ch29_Fault { get; set; }                               // Ch29의 Fault 내역
        public short Ch30_ChNum { get; set; }                                // Channel 번호  
        public short Ch30_ChStepNo { get; set; }                             // Ch30의 Step No
        public string Ch30_OpMode { get; set; }                              // Ch30의 Operation Mode
        public string Ch30_StopCondition { get; set; }                       // Ch30의 정지 조건
        public string Ch30_Fault { get; set; }                               // Ch30의 Fault 내역

        public short Ch31_ChNum { get; set; }                                // Channel 번호  
        public short Ch31_ChStepNo { get; set; }                             // Ch31의 Step No
        public string Ch31_OpMode { get; set; }                              // Ch31의 Operation Mode
        public string Ch31_StopCondition { get; set; }                       // Ch31의 정지 조건
        public string Ch31_Fault { get; set; }                               // Ch31의 Fault 내역
        public short Ch32_ChNum { get; set; }                                // Channel 번호  
        public short Ch32_ChStepNo { get; set; }                             // Ch32의 Step No
        public string Ch32_OpMode { get; set; }                              // Ch32의 Operation Mode
        public string Ch32_StopCondition { get; set; }                       // Ch32의 정지 조건
        public string Ch32_Fault { get; set; }                               // Ch32의 Fault 내역

        public short Ch33_ChNum { get; set; }                                // Channel 번호  
        public short Ch33_ChStepNo { get; set; }                             // Ch33의 Step No
        public string Ch33_OpMode { get; set; }                              // Ch33의 Operation Mode
        public string Ch33_StopCondition { get; set; }                       // Ch33의 정지 조건
        public string Ch33_Fault { get; set; }                               // Ch33의 Fault 내역
        public short Ch34_ChNum { get; set; }                                // Channel 번호  
        public short Ch34_ChStepNo { get; set; }                             // Ch34의 Step No
        public string Ch34_OpMode { get; set; }                              // Ch34의 Operation Mode
        public string Ch34_StopCondition { get; set; }                       // Ch34의 정지 조건
        public string Ch34_Fault { get; set; }                               // Ch34의 Fault 내역

        public short Ch35_ChNum { get; set; }                                // Channel 번호  
        public short Ch35_ChStepNo { get; set; }                             // Ch35의 Step No
        public string Ch35_OpMode { get; set; }                              // Ch35의 Operation Mode
        public string Ch35_StopCondition { get; set; }                       // Ch35의 정지 조건
        public string Ch35_Fault { get; set; }                               // Ch35의 Fault 내역
        public short Ch36_ChNum { get; set; }                                // Channel 번호  
        public short Ch36_ChStepNo { get; set; }                             // Ch36의 Step No
        public string Ch36_OpMode { get; set; }                              // Ch36의 Operation Mode
        public string Ch36_StopCondition { get; set; }                       // Ch36의 정지 조건
        public string Ch36_Fault { get; set; }                               // Ch36의 Fault 내역

        public double Ch1_Voltage { get; set; }                             // 전압
        public double Ch1_Current { get; set; }                             // 전류
        public double Ch1_Capacity { get; set; }                            // 전력

        public double Ch2_Voltage { get; set; }                             // 전압
        public double Ch2_Current { get; set; }                             // 전류
        public double Ch2_Capacity { get; set; }                            // 전력
        public double Ch1_BoardTemp { get; set; }                           // Ch1 Board 온도
        public double Ch2_BoardTemp { get; set; }                           // Ch2 Board 온도
        public string Ch1_Complete { get; set; }                            // Ch1의 동작 여부
        public string Ch2_Complete { get; set; }                            // Ch2의 동작 여부
        
        public double Ch3_Voltage { get; set; }                             // 전압
        public double Ch3_Current { get; set; }                             // 전류
        public double Ch3_Capacity { get; set; }                            // 전력

        public double Ch4_Voltage { get; set; }                             // 전압
        public double Ch4_Current { get; set; }                             // 전류
        public double Ch4_Capacity { get; set; }                            // 전력        
        public double Ch3_BoardTemp { get; set; }                           // Ch3 Board 온도
        public double Ch4_BoardTemp { get; set; }                           // Ch4 Board 온도
        public string Ch3_Complete { get; set; }                            // Ch3의 동작 여부
        public string Ch4_Complete { get; set; }                            // Ch4의 동작 여부
        
        public double Ch5_Voltage { get; set; }                             // 전압
        public double Ch5_Current { get; set; }                             // 전류
        public double Ch5_Capacity { get; set; }                            // 전력

        public double Ch6_Voltage { get; set; }                             // 전압
        public double Ch6_Current { get; set; }                             // 전류
        public double Ch6_Capacity { get; set; }                            // 전력
        public double Ch5_BoardTemp { get; set; }                           // Ch5 Board 온도
        public double Ch6_BoardTemp { get; set; }                           // Ch6 Board 온도
        public string Ch5_Complete { get; set; }                            // Ch5의 동작 여부
        public string Ch6_Complete { get; set; }                            // Ch6의 동작 여부
        
        public double Ch7_Voltage { get; set; }                             // 전압
        public double Ch7_Current { get; set; }                             // 전류
        public double Ch7_Capacity { get; set; }                            // 전력

        public double Ch8_Voltage { get; set; }                             // 전압
        public double Ch8_Current { get; set; }                             // 전류
        public double Ch8_Capacity { get; set; }                            // 전력
        public double Ch7_BoardTemp { get; set; }                           // Ch7 Board 온도
        public double Ch8_BoardTemp { get; set; }                           // Ch8 Board 온도
        public string Ch7_Complete { get; set; }                            // Ch7의 동작 여부
        public string Ch8_Complete { get; set; }                            // Ch8의 동작 여부

        public double Ch9_Voltage { get; set; }                             // 전압
        public double Ch9_Current { get; set; }                             // 전류
        public double Ch9_Capacity { get; set; }                            // 전력
        public double Ch10_Voltage { get; set; }                             // 전압
        public double Ch10_Current { get; set; }                             // 전류
        public double Ch10_Capacity { get; set; }                            // 전력
        public double Ch9_BoardTemp { get; set; }                            // Ch9 Board 온도
        public double Ch10_BoardTemp { get; set; }                           // Ch10 Board 온도
        public string Ch9_Complete { get; set; }                             // Ch9의 동작 여부
        public string Ch10_Complete { get; set; }                            // Ch10의 동작 여부

        public double Ch11_Voltage { get; set; }                             // 전압
        public double Ch11_Current { get; set; }                             // 전류
        public double Ch11_Capacity { get; set; }                            // 전력
        public double Ch12_Voltage { get; set; }                             // 전압
        public double Ch12_Current { get; set; }                             // 전류
        public double Ch12_Capacity { get; set; }                            // 전력
        public double Ch11_BoardTemp { get; set; }                           // Ch11 Board 온도
        public double Ch12_BoardTemp { get; set; }                           // Ch12 Board 온도
        public string Ch11_Complete { get; set; }                            // Ch11의 동작 여부
        public string Ch12_Complete { get; set; }                            // Ch12의 동작 여부

        public double Ch13_Voltage { get; set; }                             // 전압
        public double Ch13_Current { get; set; }                             // 전류
        public double Ch13_Capacity { get; set; }                            // 전력
        public double Ch14_Voltage { get; set; }                             // 전압
        public double Ch14_Current { get; set; }                             // 전류
        public double Ch14_Capacity { get; set; }                            // 전력
        public double Ch13_BoardTemp { get; set; }                           // Ch13 Board 온도
        public double Ch14_BoardTemp { get; set; }                           // Ch14 Board 온도
        public string Ch13_Complete { get; set; }                            // Ch13의 동작 여부
        public string Ch14_Complete { get; set; }                            // Ch14의 동작 여부

        public double Ch15_Voltage { get; set; }                             // 전압
        public double Ch15_Current { get; set; }                             // 전류
        public double Ch15_Capacity { get; set; }                            // 전력
        public double Ch16_Voltage { get; set; }                             // 전압
        public double Ch16_Current { get; set; }                             // 전류
        public double Ch16_Capacity { get; set; }                            // 전력
        public double Ch15_BoardTemp { get; set; }                           // Ch15 Board 온도
        public double Ch16_BoardTemp { get; set; }                           // Ch16 Board 온도
        public string Ch15_Complete { get; set; }                            // Ch15의 동작 여부
        public string Ch16_Complete { get; set; }                            // Ch16의 동작 여부

        public double Ch17_Voltage { get; set; }                             // 전압
        public double Ch17_Current { get; set; }                             // 전류
        public double Ch17_Capacity { get; set; }                            // 전력
        public double Ch18_Voltage { get; set; }                             // 전압
        public double Ch18_Current { get; set; }                             // 전류
        public double Ch18_Capacity { get; set; }                            // 전력
        public double Ch17_BoardTemp { get; set; }                           // Ch17 Board 온도
        public double Ch18_BoardTemp { get; set; }                           // Ch18 Board 온도
        public string Ch17_Complete { get; set; }                            // Ch17의 동작 여부
        public string Ch18_Complete { get; set; }                            // Ch18의 동작 여부

        public double Ch19_Voltage { get; set; }                             // 전압
        public double Ch19_Current { get; set; }                             // 전류
        public double Ch19_Capacity { get; set; }                            // 전력
        public double Ch20_Voltage { get; set; }                             // 전압
        public double Ch20_Current { get; set; }                             // 전류
        public double Ch20_Capacity { get; set; }                            // 전력
        public double Ch19_BoardTemp { get; set; }                           // Ch19 Board 온도
        public double Ch20_BoardTemp { get; set; }                           // Ch20 Board 온도
        public string Ch19_Complete { get; set; }                            // Ch19의 동작 여부
        public string Ch20_Complete { get; set; }                            // Ch20의 동작 여부

        public double Ch21_Voltage { get; set; }                             // 전압
        public double Ch21_Current { get; set; }                             // 전류
        public double Ch21_Capacity { get; set; }                            // 전력
        public double Ch22_Voltage { get; set; }                             // 전압
        public double Ch22_Current { get; set; }                             // 전류
        public double Ch22_Capacity { get; set; }                            // 전력
        public double Ch21_BoardTemp { get; set; }                           // Ch21 Board 온도
        public double Ch22_BoardTemp { get; set; }                           // Ch22 Board 온도
        public string Ch21_Complete { get; set; }                            // Ch21의 동작 여부
        public string Ch22_Complete { get; set; }                            // Ch22의 동작 여부

        public double Ch23_Voltage { get; set; }                             // 전압
        public double Ch23_Current { get; set; }                             // 전류
        public double Ch23_Capacity { get; set; }                            // 전력
        public double Ch24_Voltage { get; set; }                             // 전압
        public double Ch24_Current { get; set; }                             // 전류
        public double Ch24_Capacity { get; set; }                            // 전력
        public double Ch23_BoardTemp { get; set; }                           // Ch23 Board 온도
        public double Ch24_BoardTemp { get; set; }                           // Ch24 Board 온도
        public string Ch23_Complete { get; set; }                            // Ch23의 동작 여부
        public string Ch24_Complete { get; set; }                            // Ch24의 동작 여부

        public double Ch25_Voltage { get; set; }                             // 전압
        public double Ch25_Current { get; set; }                             // 전류
        public double Ch25_Capacity { get; set; }                            // 전력
        public double Ch26_Voltage { get; set; }                             // 전압
        public double Ch26_Current { get; set; }                             // 전류
        public double Ch26_Capacity { get; set; }                            // 전력
        public double Ch25_BoardTemp { get; set; }                           // Ch25 Board 온도
        public double Ch26_BoardTemp { get; set; }                           // Ch26 Board 온도
        public string Ch25_Complete { get; set; }                            // Ch25의 동작 여부
        public string Ch26_Complete { get; set; }                            // Ch26의 동작 여부

        public double Ch27_Voltage { get; set; }                             // 전압
        public double Ch27_Current { get; set; }                             // 전류
        public double Ch27_Capacity { get; set; }                            // 전력
        public double Ch28_Voltage { get; set; }                             // 전압
        public double Ch28_Current { get; set; }                             // 전류
        public double Ch28_Capacity { get; set; }                            // 전력
        public double Ch27_BoardTemp { get; set; }                           // Ch27 Board 온도
        public double Ch28_BoardTemp { get; set; }                           // Ch28 Board 온도
        public string Ch27_Complete { get; set; }                            // Ch27의 동작 여부
        public string Ch28_Complete { get; set; }                            // Ch28의 동작 여부

        public double Ch29_Voltage { get; set; }                             // 전압
        public double Ch29_Current { get; set; }                             // 전류
        public double Ch29_Capacity { get; set; }                            // 전력
        public double Ch30_Voltage { get; set; }                             // 전압
        public double Ch30_Current { get; set; }                             // 전류
        public double Ch30_Capacity { get; set; }                            // 전력
        public double Ch29_BoardTemp { get; set; }                           // Ch29 Board 온도
        public double Ch30_BoardTemp { get; set; }                           // Ch30 Board 온도
        public string Ch29_Complete { get; set; }                            // Ch29의 동작 여부
        public string Ch30_Complete { get; set; }                            // Ch30의 동작 여부

        public double Ch31_Voltage { get; set; }                             // 전압
        public double Ch31_Current { get; set; }                             // 전류
        public double Ch31_Capacity { get; set; }                            // 전력
        public double Ch32_Voltage { get; set; }                             // 전압
        public double Ch32_Current { get; set; }                             // 전류
        public double Ch32_Capacity { get; set; }                            // 전력
        public double Ch31_BoardTemp { get; set; }                           // Ch31 Board 온도
        public double Ch32_BoardTemp { get; set; }                           // Ch32 Board 온도
        public string Ch31_Complete { get; set; }                            // Ch31의 동작 여부
        public string Ch32_Complete { get; set; }                            // Ch32의 동작 여부

        public double Ch33_Voltage { get; set; }                             // 전압
        public double Ch33_Current { get; set; }                             // 전류
        public double Ch33_Capacity { get; set; }                            // 전력
        public double Ch34_Voltage { get; set; }                             // 전압
        public double Ch34_Current { get; set; }                             // 전류
        public double Ch34_Capacity { get; set; }                            // 전력
        public double Ch33_BoardTemp { get; set; }                           // Ch33 Board 온도
        public double Ch34_BoardTemp { get; set; }                           // Ch34 Board 온도
        public string Ch33_Complete { get; set; }                            // Ch33의 동작 여부
        public string Ch34_Complete { get; set; }                            // Ch34의 동작 여부

        public double Ch35_Voltage { get; set; }                             // 전압
        public double Ch35_Current { get; set; }                             // 전류
        public double Ch35_Capacity { get; set; }                            // 전력
        public double Ch36_Voltage { get; set; }                             // 전압
        public double Ch36_Current { get; set; }                             // 전류
        public double Ch36_Capacity { get; set; }                            // 전력
        public double Ch35_BoardTemp { get; set; }                           // Ch35 Board 온도
        public double Ch36_BoardTemp { get; set; }                           // Ch36 Board 온도
        public string Ch35_Complete { get; set; }                            // Ch35의 동작 여부
        public string Ch36_Complete { get; set; }                            // Ch36의 동작 여부
        public double Ch1_BatTemp { get; set; }                               // Ch1 Battery Temperature
        public double Ch2_BatTemp { get; set; }                               // Ch2 Battery Temperature
        public double Ch3_BatTemp { get; set; }                               // Ch3 Battery Temperature
        public double Ch4_BatTemp { get; set; }                               // Ch4 Battery Temperature
        public double Ch5_BatTemp { get; set; }                               // Ch5 Battery Temperature
        public double Ch6_BatTemp { get; set; }                               // Ch6 Battery Temperature
        public double Ch7_BatTemp { get; set; }                               // Ch7 Battery Temperature
        public double Ch8_BatTemp { get; set; }                               // Ch8 Battery Temperature
        public double Ch9_BatTemp { get; set; }                               // Ch9 Battery Temperature
        public double Ch10_BatTemp { get; set; }                              // Ch10 Battery Temperature
        public double Ch11_BatTemp { get; set; }                              // Ch11 Battery Temperature
        public double Ch12_BatTemp { get; set; }                              // Ch12 Battery Temperature
        public double Ch13_BatTemp { get; set; }                              // Ch13 Battery Temperature
        public double Ch14_BatTemp { get; set; }                              // Ch14 Battery Temperature
        public double Ch15_BatTemp { get; set; }                              // Ch15 Battery Temperature
        public double Ch16_BatTemp { get; set; }                              // Ch16 Battery Temperature
        public double Ch17_BatTemp { get; set; }                              // Ch17 Battery Temperature
        public double Ch18_BatTemp { get; set; }                              // Ch18 Battery Temperature
        public double Ch19_BatTemp { get; set; }                              // Ch19 Battery Temperature
        public double Ch20_BatTemp { get; set; }                              // Ch20 Battery Temperature
        public double Ch21_BatTemp { get; set; }                              // Ch21 Battery Temperature
        public double Ch22_BatTemp { get; set; }                              // Ch22 Battery Temperature
        public double Ch23_BatTemp { get; set; }                              // Ch23 Battery Temperature
        public double Ch24_BatTemp { get; set; }                              // Ch24 Battery Temperature
        public double Ch25_BatTemp { get; set; }                              // Ch25 Battery Temperature
        public double Ch26_BatTemp { get; set; }                              // Ch26 Battery Temperature
        public double Ch27_BatTemp { get; set; }                              // Ch27 Battery Temperature
        public double Ch28_BatTemp { get; set; }                              // Ch28 Battery Temperature
        public double Ch29_BatTemp { get; set; }                              // Ch29 Battery Temperature
        public double Ch30_BatTemp { get; set; }                              // Ch30 Battery Temperature
        public double Ch31_BatTemp { get; set; }                              // Ch31 Battery Temperature
        public double Ch32_BatTemp { get; set; }                              // Ch32 Battery Temperature
        public double Ch33_BatTemp { get; set; }                              // Ch33 Battery Temperature
        public double Ch34_BatTemp { get; set; }                              // Ch34 Battery Temperature
        public double Ch35_BatTemp { get; set; }                              // Ch35 Battery Temperature
        public double Ch36_BatTemp { get; set; }                              // Ch36 Battery Temperature
        public DateTime InsertedDate { get; set; }
        public string AfterRecipeRcv { get; set; }                          // Recipe 이후 수신한 data의 구별자 (DB generation 구분자, 측정 Data 처음부터 마지막까지)
    }

    public class MasterRcv72MeasurementModel
    {
        [Key]
        public long CurCh72MeasureKey { get; set; }
        public long MasterKey { get; set; }

        public string MasterId { get; set; }                                // Master Id

        public short Ch1_ChNum { get; set; }                                // Channel 번호                         
        public short Ch1_ChStepNo { get; set; }                             // Ch1의 Step No
        public string Ch1_OpMode { get; set; }                              // Ch1의 Operation Mode
        public string Ch1_StopCondition { get; set; }                       // Ch1의 정지 조건
        public string Ch1_Fault { get; set; }                               // Ch1의 Fault 내역
        public short Ch2_ChNum { get; set; }                                // Channel 번호    
        public short Ch2_ChStepNo { get; set; }                             // Ch2의 Step No
        public string Ch2_OpMode { get; set; }                              // Ch2의 Operation Mode
        public string Ch2_StopCondition { get; set; }                       // Ch2의 정지 조건
        public string Ch2_Fault { get; set; }                               // Ch2의 Fault 내역

        public short Ch3_ChNum { get; set; }                                // Channel 번호  
        public short Ch3_ChStepNo { get; set; }                             // Ch3의 Step No
        public string Ch3_OpMode { get; set; }                              // Ch3의 Operation Mode
        public string Ch3_StopCondition { get; set; }                       // Ch3의 정지 조건
        public string Ch3_Fault { get; set; }                               // Ch3의 Fault 내역
        public short Ch4_ChNum { get; set; }                                // Channel 번호
        public short Ch4_ChStepNo { get; set; }                             // Ch4의 Step No
        public string Ch4_OpMode { get; set; }                              // Ch4의 Operation Mode
        public string Ch4_StopCondition { get; set; }                       // Ch4의 정지 조건
        public string Ch4_Fault { get; set; }                               // Ch4의 Fault 내역

        public short Ch5_ChNum { get; set; }                                // Channel 번호
        public short Ch5_ChStepNo { get; set; }                             // Ch5의 Step No
        public string Ch5_OpMode { get; set; }                              // Ch5의 Operation Mode
        public string Ch5_StopCondition { get; set; }                       // Ch5의 정지 조건
        public string Ch5_Fault { get; set; }                               // Ch5의 Fault 내역
        public short Ch6_ChNum { get; set; }                                // Channel 번호 
        public short Ch6_ChStepNo { get; set; }                             // Ch6의 Step No
        public string Ch6_OpMode { get; set; }                              // Ch6의 Operation Mode
        public string Ch6_StopCondition { get; set; }                       // Ch6의 정지 조건
        public string Ch6_Fault { get; set; }                               // Ch6의 Fault 내역

        public short Ch7_ChNum { get; set; }                                // Channel 번호  
        public short Ch7_ChStepNo { get; set; }                             // Ch7의 Step No
        public string Ch7_OpMode { get; set; }                              // Ch7의 Operation Mode
        public string Ch7_StopCondition { get; set; }                       // Ch7의 정지 조건
        public string Ch7_Fault { get; set; }                               // Ch7의 Fault 내역
        public short Ch8_ChNum { get; set; }                                // Channel 번호  
        public short Ch8_ChStepNo { get; set; }                             // Ch8의 Step No
        public string Ch8_OpMode { get; set; }                              // Ch8의 Operation Mode
        public string Ch8_StopCondition { get; set; }                       // Ch8의 정지 조건
        public string Ch8_Fault { get; set; }                               // Ch8의 Fault 내역

        public short Ch9_ChNum { get; set; }                                // Channel 번호  
        public short Ch9_ChStepNo { get; set; }                             // Ch9의 Step No
        public string Ch9_OpMode { get; set; }                              // Ch9의 Operation Mode
        public string Ch9_StopCondition { get; set; }                       // Ch9의 정지 조건
        public string Ch9_Fault { get; set; }                               // Ch9의 Fault 내역
        public short Ch10_ChNum { get; set; }                                // Channel 번호  
        public short Ch10_ChStepNo { get; set; }                             // Ch10의 Step No
        public string Ch10_OpMode { get; set; }                              // Ch10의 Operation Mode
        public string Ch10_StopCondition { get; set; }                       // Ch10의 정지 조건
        public string Ch10_Fault { get; set; }                               // Ch10의 Fault 내역

        public short Ch11_ChNum { get; set; }                                // Channel 번호  
        public short Ch11_ChStepNo { get; set; }                             // Ch11의 Step No
        public string Ch11_OpMode { get; set; }                              // Ch11의 Operation Mode
        public string Ch11_StopCondition { get; set; }                       // Ch11의 정지 조건
        public string Ch11_Fault { get; set; }                               // Ch11의 Fault 내역
        public short Ch12_ChNum { get; set; }                                // Channel 번호  
        public short Ch12_ChStepNo { get; set; }                             // Ch12의 Step No
        public string Ch12_OpMode { get; set; }                              // Ch12의 Operation Mode
        public string Ch12_StopCondition { get; set; }                       // Ch12의 정지 조건
        public string Ch12_Fault { get; set; }                               // Ch12의 Fault 내역

        public short Ch13_ChNum { get; set; }                                // Channel 번호  
        public short Ch13_ChStepNo { get; set; }                             // Ch13의 Step No
        public string Ch13_OpMode { get; set; }                              // Ch13의 Operation Mode
        public string Ch13_StopCondition { get; set; }                       // Ch13의 정지 조건
        public string Ch13_Fault { get; set; }                               // Ch13의 Fault 내역
        public short Ch14_ChNum { get; set; }                                // Channel 번호  
        public short Ch14_ChStepNo { get; set; }                             // Ch14의 Step No
        public string Ch14_OpMode { get; set; }                              // Ch14의 Operation Mode
        public string Ch14_StopCondition { get; set; }                       // Ch14의 정지 조건
        public string Ch14_Fault { get; set; }                               // Ch14의 Fault 내역

        public short Ch15_ChNum { get; set; }                                // Channel 번호  
        public short Ch15_ChStepNo { get; set; }                             // Ch15의 Step No
        public string Ch15_OpMode { get; set; }                              // Ch15의 Operation Mode
        public string Ch15_StopCondition { get; set; }                       // Ch15의 정지 조건
        public string Ch15_Fault { get; set; }                               // Ch15의 Fault 내역
        public short Ch16_ChNum { get; set; }                                // Channel 번호  
        public short Ch16_ChStepNo { get; set; }                             // Ch16의 Step No
        public string Ch16_OpMode { get; set; }                              // Ch16의 Operation Mode
        public string Ch16_StopCondition { get; set; }                       // Ch16의 정지 조건
        public string Ch16_Fault { get; set; }                               // Ch16의 Fault 내역

        public short Ch17_ChNum { get; set; }                                // Channel 번호  
        public short Ch17_ChStepNo { get; set; }                             // Ch17의 Step No
        public string Ch17_OpMode { get; set; }                              // Ch17의 Operation Mode
        public string Ch17_StopCondition { get; set; }                       // Ch17의 정지 조건
        public string Ch17_Fault { get; set; }                               // Ch17의 Fault 내역
        public short Ch18_ChNum { get; set; }                                // Channel 번호  
        public short Ch18_ChStepNo { get; set; }                             // Ch18의 Step No
        public string Ch18_OpMode { get; set; }                              // Ch18의 Operation Mode
        public string Ch18_StopCondition { get; set; }                       // Ch18의 정지 조건
        public string Ch18_Fault { get; set; }                               // Ch18의 Fault 내역

        public short Ch19_ChNum { get; set; }                                // Channel 번호  
        public short Ch19_ChStepNo { get; set; }                             // Ch19의 Step No
        public string Ch19_OpMode { get; set; }                              // Ch19의 Operation Mode
        public string Ch19_StopCondition { get; set; }                       // Ch19의 정지 조건
        public string Ch19_Fault { get; set; }                               // Ch19의 Fault 내역
        public short Ch20_ChNum { get; set; }                                // Channel 번호  
        public short Ch20_ChStepNo { get; set; }                             // Ch20의 Step No
        public string Ch20_OpMode { get; set; }                              // Ch20의 Operation Mode
        public string Ch20_StopCondition { get; set; }                       // Ch20의 정지 조건
        public string Ch20_Fault { get; set; }                               // Ch20의 Fault 내역

        public short Ch21_ChNum { get; set; }                                // Channel 번호  
        public short Ch21_ChStepNo { get; set; }                             // Ch21의 Step No
        public string Ch21_OpMode { get; set; }                              // Ch21의 Operation Mode
        public string Ch21_StopCondition { get; set; }                       // Ch21의 정지 조건
        public string Ch21_Fault { get; set; }                               // Ch21의 Fault 내역
        public short Ch22_ChNum { get; set; }                                // Channel 번호  
        public short Ch22_ChStepNo { get; set; }                             // Ch22의 Step No
        public string Ch22_OpMode { get; set; }                              // Ch22의 Operation Mode
        public string Ch22_StopCondition { get; set; }                       // Ch22의 정지 조건
        public string Ch22_Fault { get; set; }                               // Ch22의 Fault 내역

        public short Ch23_ChNum { get; set; }                                // Channel 번호  
        public short Ch23_ChStepNo { get; set; }                             // Ch23의 Step No
        public string Ch23_OpMode { get; set; }                              // Ch23의 Operation Mode
        public string Ch23_StopCondition { get; set; }                       // Ch23의 정지 조건
        public string Ch23_Fault { get; set; }                               // Ch23의 Fault 내역
        public short Ch24_ChNum { get; set; }                                // Channel 번호  
        public short Ch24_ChStepNo { get; set; }                             // Ch24의 Step No
        public string Ch24_OpMode { get; set; }                              // Ch24의 Operation Mode
        public string Ch24_StopCondition { get; set; }                       // Ch24의 정지 조건
        public string Ch24_Fault { get; set; }                               // Ch24의 Fault 내역

        public short Ch25_ChNum { get; set; }                                // Channel 번호  
        public short Ch25_ChStepNo { get; set; }                             // Ch25의 Step No
        public string Ch25_OpMode { get; set; }                              // Ch25의 Operation Mode
        public string Ch25_StopCondition { get; set; }                       // Ch25의 정지 조건
        public string Ch25_Fault { get; set; }                               // Ch25의 Fault 내역
        public short Ch26_ChNum { get; set; }                                // Channel 번호  
        public short Ch26_ChStepNo { get; set; }                             // Ch26의 Step No
        public string Ch26_OpMode { get; set; }                              // Ch26의 Operation Mode
        public string Ch26_StopCondition { get; set; }                       // Ch26의 정지 조건
        public string Ch26_Fault { get; set; }                               // Ch26의 Fault 내역

        public short Ch27_ChNum { get; set; }                                // Channel 번호  
        public short Ch27_ChStepNo { get; set; }                             // Ch27의 Step No
        public string Ch27_OpMode { get; set; }                              // Ch27의 Operation Mode
        public string Ch27_StopCondition { get; set; }                       // Ch27의 정지 조건
        public string Ch27_Fault { get; set; }                               // Ch27의 Fault 내역
        public short Ch28_ChNum { get; set; }                                // Channel 번호  
        public short Ch28_ChStepNo { get; set; }                             // Ch28의 Step No
        public string Ch28_OpMode { get; set; }                              // Ch28의 Operation Mode
        public string Ch28_StopCondition { get; set; }                       // Ch28의 정지 조건
        public string Ch28_Fault { get; set; }                               // Ch28의 Fault 내역

        public short Ch29_ChNum { get; set; }                                // Channel 번호  
        public short Ch29_ChStepNo { get; set; }                             // Ch29의 Step No
        public string Ch29_OpMode { get; set; }                              // Ch29의 Operation Mode
        public string Ch29_StopCondition { get; set; }                       // Ch29의 정지 조건
        public string Ch29_Fault { get; set; }                               // Ch29의 Fault 내역
        public short Ch30_ChNum { get; set; }                                // Channel 번호  
        public short Ch30_ChStepNo { get; set; }                             // Ch30의 Step No
        public string Ch30_OpMode { get; set; }                              // Ch30의 Operation Mode
        public string Ch30_StopCondition { get; set; }                       // Ch30의 정지 조건
        public string Ch30_Fault { get; set; }                               // Ch30의 Fault 내역

        public short Ch31_ChNum { get; set; }                                // Channel 번호  
        public short Ch31_ChStepNo { get; set; }                             // Ch31의 Step No
        public string Ch31_OpMode { get; set; }                              // Ch31의 Operation Mode
        public string Ch31_StopCondition { get; set; }                       // Ch31의 정지 조건
        public string Ch31_Fault { get; set; }                               // Ch31의 Fault 내역
        public short Ch32_ChNum { get; set; }                                // Channel 번호  
        public short Ch32_ChStepNo { get; set; }                             // Ch32의 Step No
        public string Ch32_OpMode { get; set; }                              // Ch32의 Operation Mode
        public string Ch32_StopCondition { get; set; }                       // Ch32의 정지 조건
        public string Ch32_Fault { get; set; }                               // Ch32의 Fault 내역

        public short Ch33_ChNum { get; set; }                                // Channel 번호  
        public short Ch33_ChStepNo { get; set; }                             // Ch33의 Step No
        public string Ch33_OpMode { get; set; }                              // Ch33의 Operation Mode
        public string Ch33_StopCondition { get; set; }                       // Ch33의 정지 조건
        public string Ch33_Fault { get; set; }                               // Ch33의 Fault 내역
        public short Ch34_ChNum { get; set; }                                // Channel 번호  
        public short Ch34_ChStepNo { get; set; }                             // Ch34의 Step No
        public string Ch34_OpMode { get; set; }                              // Ch34의 Operation Mode
        public string Ch34_StopCondition { get; set; }                       // Ch34의 정지 조건
        public string Ch34_Fault { get; set; }                               // Ch34의 Fault 내역

        public short Ch35_ChNum { get; set; }                                // Channel 번호  
        public short Ch35_ChStepNo { get; set; }                             // Ch35의 Step No
        public string Ch35_OpMode { get; set; }                              // Ch35의 Operation Mode
        public string Ch35_StopCondition { get; set; }                       // Ch35의 정지 조건
        public string Ch35_Fault { get; set; }                               // Ch35의 Fault 내역
        public short Ch36_ChNum { get; set; }                                // Channel 번호  
        public short Ch36_ChStepNo { get; set; }                             // Ch36의 Step No
        public string Ch36_OpMode { get; set; }                              // Ch36의 Operation Mode
        public string Ch36_StopCondition { get; set; }                       // Ch36의 정지 조건
        public string Ch36_Fault { get; set; }                               // Ch36의 Fault 내역

        public short Ch37_ChNum { get; set; }                                // Channel 번호  
        public short Ch37_ChStepNo { get; set; }                             // Ch37의 Step No
        public string Ch37_OpMode { get; set; }                              // Ch37의 Operation Mode
        public string Ch37_StopCondition { get; set; }                       // Ch37의 정지 조건
        public string Ch37_Fault { get; set; }                               // Ch37의 Fault 내역
        public short Ch38_ChNum { get; set; }                                // Channel 번호  
        public short Ch38_ChStepNo { get; set; }                             // Ch38의 Step No
        public string Ch38_OpMode { get; set; }                              // Ch38의 Operation Mode
        public string Ch38_StopCondition { get; set; }                       // Ch38의 정지 조건
        public string Ch38_Fault { get; set; }                               // Ch38의 Fault 내역

        public short Ch39_ChNum { get; set; }                                // Channel 번호  
        public short Ch39_ChStepNo { get; set; }                             // Ch38의 Step No
        public string Ch39_OpMode { get; set; }                              // Ch39의 Operation Mode
        public string Ch39_StopCondition { get; set; }                       // Ch39의 정지 조건
        public string Ch39_Fault { get; set; }                               // Ch39의 Fault 내역
        public short Ch40_ChNum { get; set; }                                // Channel 번호  
        public short Ch40_ChStepNo { get; set; }                             // Ch40의 Step No
        public string Ch40_OpMode { get; set; }                              // Ch40의 Operation Mode
        public string Ch40_StopCondition { get; set; }                       // Ch40의 정지 조건
        public string Ch40_Fault { get; set; }                               // Ch40의 Fault 내역

        public short Ch41_ChNum { get; set; }                                // Channel 번호  
        public short Ch41_ChStepNo { get; set; }                             // Ch41의 Step No
        public string Ch41_OpMode { get; set; }                              // Ch41의 Operation Mode
        public string Ch41_StopCondition { get; set; }                       // Ch41의 정지 조건
        public string Ch41_Fault { get; set; }                               // Ch41의 Fault 내역
        public short Ch42_ChNum { get; set; }                                // Channel 번호  
        public short Ch42_ChStepNo { get; set; }                             // Ch42의 Step No
        public string Ch42_OpMode { get; set; }                              // Ch42의 Operation Mode
        public string Ch42_StopCondition { get; set; }                       // Ch42의 정지 조건
        public string Ch42_Fault { get; set; }                               // Ch42의 Fault 내역

        public short Ch43_ChNum { get; set; }                                // Channel 번호  
        public short Ch43_ChStepNo { get; set; }                             // Ch43의 Step No
        public string Ch43_OpMode { get; set; }                              // Ch43의 Operation Mode
        public string Ch43_StopCondition { get; set; }                       // Ch43의 정지 조건
        public string Ch43_Fault { get; set; }                               // Ch43의 Fault 내역
        public short Ch44_ChNum { get; set; }                                // Channel 번호  
        public short Ch44_ChStepNo { get; set; }                             // Ch44의 Step No
        public string Ch44_OpMode { get; set; }                              // Ch44의 Operation Mode
        public string Ch44_StopCondition { get; set; }                       // Ch44의 정지 조건
        public string Ch44_Fault { get; set; }                               // Ch44의 Fault 내역

        public short Ch45_ChNum { get; set; }                                // Channel 번호  
        public short Ch45_ChStepNo { get; set; }                             // Ch45의 Step No
        public string Ch45_OpMode { get; set; }                              // Ch45의 Operation Mode
        public string Ch45_StopCondition { get; set; }                       // Ch45의 정지 조건
        public string Ch45_Fault { get; set; }                               // Ch45의 Fault 내역
        public short Ch46_ChNum { get; set; }                                // Channel 번호  
        public short Ch46_ChStepNo { get; set; }                             // Ch46의 Step No
        public string Ch46_OpMode { get; set; }                              // Ch46의 Operation Mode
        public string Ch46_StopCondition { get; set; }                       // Ch46의 정지 조건
        public string Ch46_Fault { get; set; }                               // Ch46의 Fault 내역

        public short Ch47_ChNum { get; set; }                                // Channel 번호  
        public short Ch47_ChStepNo { get; set; }                             // Ch47의 Step No
        public string Ch47_OpMode { get; set; }                              // Ch47의 Operation Mode
        public string Ch47_StopCondition { get; set; }                       // Ch47의 정지 조건
        public string Ch47_Fault { get; set; }                               // Ch47의 Fault 내역
        public short Ch48_ChNum { get; set; }                                // Channel 번호  
        public short Ch48_ChStepNo { get; set; }                             // Ch48의 Step No
        public string Ch48_OpMode { get; set; }                              // Ch48의 Operation Mode
        public string Ch48_StopCondition { get; set; }                       // Ch48의 정지 조건
        public string Ch48_Fault { get; set; }                               // Ch48의 Fault 내역

        public short Ch49_ChNum { get; set; }                                // Channel 번호  
        public short Ch49_ChStepNo { get; set; }                             // Ch49의 Step No
        public string Ch49_OpMode { get; set; }                              // Ch49의 Operation Mode
        public string Ch49_StopCondition { get; set; }                       // Ch49의 정지 조건
        public string Ch49_Fault { get; set; }                               // Ch49의 Fault 내역
        public short Ch50_ChNum { get; set; }                                // Channel 번호  
        public short Ch50_ChStepNo { get; set; }                             // Ch50의 Step No
        public string Ch50_OpMode { get; set; }                              // Ch50의 Operation Mode
        public string Ch50_StopCondition { get; set; }                       // Ch50의 정지 조건
        public string Ch50_Fault { get; set; }                               // Ch50의 Fault 내역

        public short Ch51_ChNum { get; set; }                                // Channel 번호  
        public short Ch51_ChStepNo { get; set; }                             // Ch51의 Step No
        public string Ch51_OpMode { get; set; }                              // Ch51의 Operation Mode
        public string Ch51_StopCondition { get; set; }                       // Ch51의 정지 조건
        public string Ch51_Fault { get; set; }                               // Ch51의 Fault 내역
        public short Ch52_ChNum { get; set; }                                // Channel 번호  
        public short Ch52_ChStepNo { get; set; }                             // Ch52의 Step No
        public string Ch52_OpMode { get; set; }                              // Ch52의 Operation Mode
        public string Ch52_StopCondition { get; set; }                       // Ch52의 정지 조건
        public string Ch52_Fault { get; set; }                               // Ch52의 Fault 내역

        public short Ch53_ChNum { get; set; }                                // Channel 번호  
        public short Ch53_ChStepNo { get; set; }                             // Ch53의 Step No
        public string Ch53_OpMode { get; set; }                              // Ch53의 Operation Mode
        public string Ch53_StopCondition { get; set; }                       // Ch53의 정지 조건
        public string Ch53_Fault { get; set; }                               // Ch53의 Fault 내역
        public short Ch54_ChNum { get; set; }                                // Channel 번호  
        public short Ch54_ChStepNo { get; set; }                             // Ch54의 Step No
        public string Ch54_OpMode { get; set; }                              // Ch54의 Operation Mode
        public string Ch54_StopCondition { get; set; }                       // Ch54의 정지 조건
        public string Ch54_Fault { get; set; }                               // Ch54의 Fault 내역

        public short Ch55_ChNum { get; set; }                                // Channel 번호  
        public short Ch55_ChStepNo { get; set; }                             // Ch55의 Step No
        public string Ch55_OpMode { get; set; }                              // Ch55의 Operation Mode
        public string Ch55_StopCondition { get; set; }                       // Ch55의 정지 조건
        public string Ch55_Fault { get; set; }                               // Ch55의 Fault 내역
        public short Ch56_ChNum { get; set; }                                // Channel 번호  
        public short Ch56_ChStepNo { get; set; }                             // Ch56의 Step No
        public string Ch56_OpMode { get; set; }                              // Ch56의 Operation Mode
        public string Ch56_StopCondition { get; set; }                       // Ch56의 정지 조건
        public string Ch56_Fault { get; set; }                               // Ch56의 Fault 내역

        public short Ch57_ChNum { get; set; }                                // Channel 번호  
        public short Ch57_ChStepNo { get; set; }                             // Ch57의 Step No
        public string Ch57_OpMode { get; set; }                              // Ch57의 Operation Mode
        public string Ch57_StopCondition { get; set; }                       // Ch57의 정지 조건
        public string Ch57_Fault { get; set; }                               // Ch57의 Fault 내역
        public short Ch58_ChNum { get; set; }                                // Channel 번호  
        public short Ch58_ChStepNo { get; set; }                             // Ch58의 Step No
        public string Ch58_OpMode { get; set; }                              // Ch58의 Operation Mode
        public string Ch58_StopCondition { get; set; }                       // Ch58의 정지 조건
        public string Ch58_Fault { get; set; }                               // Ch58의 Fault 내역

        public short Ch59_ChNum { get; set; }                                // Channel 번호  
        public short Ch59_ChStepNo { get; set; }                             // Ch59의 Step No
        public string Ch59_OpMode { get; set; }                              // Ch59의 Operation Mode
        public string Ch59_StopCondition { get; set; }                       // Ch59의 정지 조건
        public string Ch59_Fault { get; set; }                               // Ch59의 Fault 내역
        public short Ch60_ChNum { get; set; }                                // Channel 번호  
        public short Ch60_ChStepNo { get; set; }                             // Ch60의 Step No
        public string Ch60_OpMode { get; set; }                              // Ch60의 Operation Mode
        public string Ch60_StopCondition { get; set; }                       // Ch60의 정지 조건
        public string Ch60_Fault { get; set; }                               // Ch60의 Fault 내역

        public short Ch61_ChNum { get; set; }                                // Channel 번호  
        public short Ch61_ChStepNo { get; set; }                             // Ch61의 Step No
        public string Ch61_OpMode { get; set; }                              // Ch61의 Operation Mode
        public string Ch61_StopCondition { get; set; }                       // Ch61의 정지 조건
        public string Ch61_Fault { get; set; }                               // Ch61의 Fault 내역
        public short Ch62_ChNum { get; set; }                                // Channel 번호  
        public short Ch62_ChStepNo { get; set; }                             // Ch62의 Step No
        public string Ch62_OpMode { get; set; }                              // Ch62의 Operation Mode
        public string Ch62_StopCondition { get; set; }                       // Ch62의 정지 조건
        public string Ch62_Fault { get; set; }                               // Ch62의 Fault 내역

        public short Ch63_ChNum { get; set; }                                // Channel 번호  
        public short Ch63_ChStepNo { get; set; }                             // Ch63의 Step No
        public string Ch63_OpMode { get; set; }                              // Ch63의 Operation Mode
        public string Ch63_StopCondition { get; set; }                       // Ch63의 정지 조건
        public string Ch63_Fault { get; set; }                               // Ch63의 Fault 내역
        public short Ch64_ChNum { get; set; }                                // Channel 번호  
        public short Ch64_ChStepNo { get; set; }                             // Ch64의 Step No
        public string Ch64_OpMode { get; set; }                              // Ch64의 Operation Mode
        public string Ch64_StopCondition { get; set; }                       // Ch64의 정지 조건
        public string Ch64_Fault { get; set; }                               // Ch64의 Fault 내역

        public short Ch65_ChNum { get; set; }                                // Channel 번호  
        public short Ch65_ChStepNo { get; set; }                             // Ch65의 Step No
        public string Ch65_OpMode { get; set; }                              // Ch65의 Operation Mode
        public string Ch65_StopCondition { get; set; }                       // Ch65의 정지 조건
        public string Ch65_Fault { get; set; }                               // Ch65의 Fault 내역
        public short Ch66_ChNum { get; set; }                                // Channel 번호  
        public short Ch66_ChStepNo { get; set; }                             // Ch66의 Step No
        public string Ch66_OpMode { get; set; }                              // Ch66의 Operation Mode
        public string Ch66_StopCondition { get; set; }                       // Ch66의 정지 조건
        public string Ch66_Fault { get; set; }                               // Ch66의 Fault 내역

        public short Ch67_ChNum { get; set; }                                // Channel 번호  
        public short Ch67_ChStepNo { get; set; }                             // Ch67의 Step No
        public string Ch67_OpMode { get; set; }                              // Ch67의 Operation Mode
        public string Ch67_StopCondition { get; set; }                       // Ch67의 정지 조건
        public string Ch67_Fault { get; set; }                               // Ch67의 Fault 내역
        public short Ch68_ChNum { get; set; }                                // Channel 번호  
        public short Ch68_ChStepNo { get; set; }                             // Ch68의 Step No
        public string Ch68_OpMode { get; set; }                              // Ch68의 Operation Mode
        public string Ch68_StopCondition { get; set; }                       // Ch68의 정지 조건
        public string Ch68_Fault { get; set; }                               // Ch68의 Fault 내역

        public short Ch69_ChNum { get; set; }                                // Channel 번호  
        public short Ch69_ChStepNo { get; set; }                             // Ch69의 Step No
        public string Ch69_OpMode { get; set; }                              // Ch69의 Operation Mode
        public string Ch69_StopCondition { get; set; }                       // Ch69의 정지 조건
        public string Ch69_Fault { get; set; }                               // Ch69의 Fault 내역
        public short Ch70_ChNum { get; set; }                                // Channel 번호  
        public short Ch70_ChStepNo { get; set; }                             // Ch70의 Step No
        public string Ch70_OpMode { get; set; }                              // Ch70의 Operation Mode
        public string Ch70_StopCondition { get; set; }                       // Ch70의 정지 조건
        public string Ch70_Fault { get; set; }                               // Ch70의 Fault 내역

        public short Ch71_ChNum { get; set; }                                // Channel 번호  
        public short Ch71_ChStepNo { get; set; }                             // Ch71의 Step No
        public string Ch71_OpMode { get; set; }                              // Ch71의 Operation Mode
        public string Ch71_StopCondition { get; set; }                       // Ch71의 정지 조건
        public string Ch71_Fault { get; set; }                               // Ch71의 Fault 내역
        public short Ch72_ChNum { get; set; }                                // Channel 번호  
        public short Ch72_ChStepNo { get; set; }                             // Ch72의 Step No
        public string Ch72_OpMode { get; set; }                              // Ch72의 Operation Mode
        public string Ch72_StopCondition { get; set; }                       // Ch72의 정지 조건
        public string Ch72_Fault { get; set; }                               // Ch72의 Fault 내역

        public double Ch1_Voltage { get; set; }                             // 전압
        public double Ch1_Current { get; set; }                             // 전류
        public double Ch1_Capacity { get; set; }                            // 전력

        public double Ch2_Voltage { get; set; }                             // 전압
        public double Ch2_Current { get; set; }                             // 전류
        public double Ch2_Capacity { get; set; }                            // 전력
        public double Ch1_BoardTemp { get; set; }                           // Ch1 Board 온도
        public double Ch2_BoardTemp { get; set; }                           // Ch2 Board 온도
        public string Ch1_Complete { get; set; }                            // Ch1의 동작 여부
        public string Ch2_Complete { get; set; }                            // Ch2의 동작 여부

        public double Ch3_Voltage { get; set; }                             // 전압
        public double Ch3_Current { get; set; }                             // 전류
        public double Ch3_Capacity { get; set; }                            // 전력

        public double Ch4_Voltage { get; set; }                             // 전압
        public double Ch4_Current { get; set; }                             // 전류
        public double Ch4_Capacity { get; set; }                            // 전력
        public double Ch3_BoardTemp { get; set; }                           // Ch3 Board 온도
        public double Ch4_BoardTemp { get; set; }                           // Ch4 Board 온도
        public string Ch3_Complete { get; set; }                            // Ch3의 동작 여부
        public string Ch4_Complete { get; set; }                            // Ch4의 동작 여부

        public double Ch5_Voltage { get; set; }                             // 전압
        public double Ch5_Current { get; set; }                             // 전류
        public double Ch5_Capacity { get; set; }                            // 전력

        public double Ch6_Voltage { get; set; }                             // 전압
        public double Ch6_Current { get; set; }                             // 전류
        public double Ch6_Capacity { get; set; }                            // 전력
        public double Ch5_BoardTemp { get; set; }                           // Ch5 Board 온도
        public double Ch6_BoardTemp { get; set; }                           // Ch6 Board 온도
        public string Ch5_Complete { get; set; }                            // Ch5의 동작 여부
        public string Ch6_Complete { get; set; }                            // Ch6의 동작 여부

        public double Ch7_Voltage { get; set; }                             // 전압
        public double Ch7_Current { get; set; }                             // 전류
        public double Ch7_Capacity { get; set; }                            // 전력

        public double Ch8_Voltage { get; set; }                             // 전압
        public double Ch8_Current { get; set; }                             // 전류
        public double Ch8_Capacity { get; set; }                            // 전력
        public double Ch7_BoardTemp { get; set; }                           // Ch7 Board 온도
        public double Ch8_BoardTemp { get; set; }                           // Ch8 Board 온도
        public string Ch7_Complete { get; set; }                            // Ch7의 동작 여부
        public string Ch8_Complete { get; set; }                            // Ch8의 동작 여부

        public double Ch9_Voltage { get; set; }                             // 전압
        public double Ch9_Current { get; set; }                             // 전류
        public double Ch9_Capacity { get; set; }                            // 전력
        public double Ch10_Voltage { get; set; }                             // 전압
        public double Ch10_Current { get; set; }                             // 전류
        public double Ch10_Capacity { get; set; }                            // 전력
        public double Ch9_BoardTemp { get; set; }                            // Ch9 Board 온도
        public double Ch10_BoardTemp { get; set; }                           // Ch10 Board 온도
        public string Ch9_Complete { get; set; }                             // Ch9의 동작 여부
        public string Ch10_Complete { get; set; }                            // Ch10의 동작 여부

        public double Ch11_Voltage { get; set; }                             // 전압
        public double Ch11_Current { get; set; }                             // 전류
        public double Ch11_Capacity { get; set; }                            // 전력
        public double Ch12_Voltage { get; set; }                             // 전압
        public double Ch12_Current { get; set; }                             // 전류
        public double Ch12_Capacity { get; set; }                            // 전력
        public double Ch11_BoardTemp { get; set; }                           // Ch11 Board 온도
        public double Ch12_BoardTemp { get; set; }                           // Ch12 Board 온도
        public string Ch11_Complete { get; set; }                            // Ch11의 동작 여부
        public string Ch12_Complete { get; set; }                            // Ch12의 동작 여부

        public double Ch13_Voltage { get; set; }                             // 전압
        public double Ch13_Current { get; set; }                             // 전류
        public double Ch13_Capacity { get; set; }                            // 전력
        public double Ch14_Voltage { get; set; }                             // 전압
        public double Ch14_Current { get; set; }                             // 전류
        public double Ch14_Capacity { get; set; }                            // 전력
        public double Ch13_BoardTemp { get; set; }                           // Ch13 Board 온도
        public double Ch14_BoardTemp { get; set; }                           // Ch14 Board 온도
        public string Ch13_Complete { get; set; }                            // Ch13의 동작 여부
        public string Ch14_Complete { get; set; }                            // Ch14의 동작 여부

        public double Ch15_Voltage { get; set; }                             // 전압
        public double Ch15_Current { get; set; }                             // 전류
        public double Ch15_Capacity { get; set; }                            // 전력
        public double Ch16_Voltage { get; set; }                             // 전압
        public double Ch16_Current { get; set; }                             // 전류
        public double Ch16_Capacity { get; set; }                            // 전력
        public double Ch15_BoardTemp { get; set; }                           // Ch15 Board 온도
        public double Ch16_BoardTemp { get; set; }                           // Ch16 Board 온도
        public string Ch15_Complete { get; set; }                            // Ch15의 동작 여부
        public string Ch16_Complete { get; set; }                            // Ch16의 동작 여부

        public double Ch17_Voltage { get; set; }                             // 전압
        public double Ch17_Current { get; set; }                             // 전류
        public double Ch17_Capacity { get; set; }                            // 전력
        public double Ch18_Voltage { get; set; }                             // 전압
        public double Ch18_Current { get; set; }                             // 전류
        public double Ch18_Capacity { get; set; }                            // 전력
        public double Ch17_BoardTemp { get; set; }                           // Ch17 Board 온도
        public double Ch18_BoardTemp { get; set; }                           // Ch18 Board 온도
        public string Ch17_Complete { get; set; }                            // Ch17의 동작 여부
        public string Ch18_Complete { get; set; }                            // Ch18의 동작 여부

        public double Ch19_Voltage { get; set; }                             // 전압
        public double Ch19_Current { get; set; }                             // 전류
        public double Ch19_Capacity { get; set; }                            // 전력
        public double Ch20_Voltage { get; set; }                             // 전압
        public double Ch20_Current { get; set; }                             // 전류
        public double Ch20_Capacity { get; set; }                            // 전력
        public double Ch19_BoardTemp { get; set; }                           // Ch19 Board 온도
        public double Ch20_BoardTemp { get; set; }                           // Ch20 Board 온도
        public string Ch19_Complete { get; set; }                            // Ch19의 동작 여부
        public string Ch20_Complete { get; set; }                            // Ch20의 동작 여부

        public double Ch21_Voltage { get; set; }                             // 전압
        public double Ch21_Current { get; set; }                             // 전류
        public double Ch21_Capacity { get; set; }                            // 전력
        public double Ch22_Voltage { get; set; }                             // 전압
        public double Ch22_Current { get; set; }                             // 전류
        public double Ch22_Capacity { get; set; }                            // 전력
        public double Ch21_BoardTemp { get; set; }                           // Ch21 Board 온도
        public double Ch22_BoardTemp { get; set; }                           // Ch22 Board 온도
        public string Ch21_Complete { get; set; }                            // Ch21의 동작 여부
        public string Ch22_Complete { get; set; }                            // Ch22의 동작 여부

        public double Ch23_Voltage { get; set; }                             // 전압
        public double Ch23_Current { get; set; }                             // 전류
        public double Ch23_Capacity { get; set; }                            // 전력
        public double Ch24_Voltage { get; set; }                             // 전압
        public double Ch24_Current { get; set; }                             // 전류
        public double Ch24_Capacity { get; set; }                            // 전력
        public double Ch23_BoardTemp { get; set; }                           // Ch23 Board 온도
        public double Ch24_BoardTemp { get; set; }                           // Ch24 Board 온도
        public string Ch23_Complete { get; set; }                            // Ch23의 동작 여부
        public string Ch24_Complete { get; set; }                            // Ch24의 동작 여부

        public double Ch25_Voltage { get; set; }                             // 전압
        public double Ch25_Current { get; set; }                             // 전류
        public double Ch25_Capacity { get; set; }                            // 전력
        public double Ch26_Voltage { get; set; }                             // 전압
        public double Ch26_Current { get; set; }                             // 전류
        public double Ch26_Capacity { get; set; }                            // 전력
        public double Ch25_BoardTemp { get; set; }                           // Ch25 Board 온도
        public double Ch26_BoardTemp { get; set; }                           // Ch26 Board 온도
        public string Ch25_Complete { get; set; }                            // Ch25의 동작 여부
        public string Ch26_Complete { get; set; }                            // Ch26의 동작 여부

        public double Ch27_Voltage { get; set; }                             // 전압
        public double Ch27_Current { get; set; }                             // 전류
        public double Ch27_Capacity { get; set; }                            // 전력
        public double Ch28_Voltage { get; set; }                             // 전압
        public double Ch28_Current { get; set; }                             // 전류
        public double Ch28_Capacity { get; set; }                            // 전력
        public double Ch27_BoardTemp { get; set; }                           // Ch27 Board 온도
        public double Ch28_BoardTemp { get; set; }                           // Ch28 Board 온도
        public string Ch27_Complete { get; set; }                            // Ch27의 동작 여부
        public string Ch28_Complete { get; set; }                            // Ch28의 동작 여부

        public double Ch29_Voltage { get; set; }                             // 전압
        public double Ch29_Current { get; set; }                             // 전류
        public double Ch29_Capacity { get; set; }                            // 전력
        public double Ch30_Voltage { get; set; }                             // 전압
        public double Ch30_Current { get; set; }                             // 전류
        public double Ch30_Capacity { get; set; }                            // 전력
        public double Ch29_BoardTemp { get; set; }                           // Ch29 Board 온도
        public double Ch30_BoardTemp { get; set; }                           // Ch30 Board 온도
        public string Ch29_Complete { get; set; }                            // Ch29의 동작 여부
        public string Ch30_Complete { get; set; }                            // Ch30의 동작 여부

        public double Ch31_Voltage { get; set; }                             // 전압
        public double Ch31_Current { get; set; }                             // 전류
        public double Ch31_Capacity { get; set; }                            // 전력
        public double Ch32_Voltage { get; set; }                             // 전압
        public double Ch32_Current { get; set; }                             // 전류
        public double Ch32_Capacity { get; set; }                            // 전력
        public double Ch31_BoardTemp { get; set; }                           // Ch31 Board 온도
        public double Ch32_BoardTemp { get; set; }                           // Ch32 Board 온도
        public string Ch31_Complete { get; set; }                            // Ch31의 동작 여부
        public string Ch32_Complete { get; set; }                            // Ch32의 동작 여부

        public double Ch33_Voltage { get; set; }                             // 전압
        public double Ch33_Current { get; set; }                             // 전류
        public double Ch33_Capacity { get; set; }                            // 전력
        public double Ch34_Voltage { get; set; }                             // 전압
        public double Ch34_Current { get; set; }                             // 전류
        public double Ch34_Capacity { get; set; }                            // 전력
        public double Ch33_BoardTemp { get; set; }                           // Ch33 Board 온도
        public double Ch34_BoardTemp { get; set; }                           // Ch34 Board 온도
        public string Ch33_Complete { get; set; }                            // Ch33의 동작 여부
        public string Ch34_Complete { get; set; }                            // Ch34의 동작 여부

        public double Ch35_Voltage { get; set; }                             // 전압
        public double Ch35_Current { get; set; }                             // 전류
        public double Ch35_Capacity { get; set; }                            // 전력
        public double Ch36_Voltage { get; set; }                             // 전압
        public double Ch36_Current { get; set; }                             // 전류
        public double Ch36_Capacity { get; set; }                            // 전력
        public double Ch35_BoardTemp { get; set; }                           // Ch35 Board 온도
        public double Ch36_BoardTemp { get; set; }                           // Ch36 Board 온도
        public string Ch35_Complete { get; set; }                            // Ch35의 동작 여부
        public string Ch36_Complete { get; set; }                            // Ch36의 동작 여부

        public double Ch37_Voltage { get; set; }                             // 전압
        public double Ch37_Current { get; set; }                             // 전류
        public double Ch37_Capacity { get; set; }                            // 전력
        public double Ch38_Voltage { get; set; }                             // 전압
        public double Ch38_Current { get; set; }                             // 전류
        public double Ch38_Capacity { get; set; }                            // 전력
        public double Ch37_BoardTemp { get; set; }                           // Ch37 Board 온도
        public double Ch38_BoardTemp { get; set; }                           // Ch38 Board 온도
        public string Ch37_Complete { get; set; }                            // Ch37의 동작 여부
        public string Ch38_Complete { get; set; }                            // Ch38의 동작 여부

        public double Ch39_Voltage { get; set; }                             // 전압
        public double Ch39_Current { get; set; }                             // 전류
        public double Ch39_Capacity { get; set; }                            // 전력
        public double Ch40_Voltage { get; set; }                             // 전압
        public double Ch40_Current { get; set; }                             // 전류
        public double Ch40_Capacity { get; set; }                            // 전력
        public double Ch39_BoardTemp { get; set; }                           // Ch39 Board 온도
        public double Ch40_BoardTemp { get; set; }                           // Ch40 Board 온도
        public string Ch39_Complete { get; set; }                            // Ch39의 동작 여부
        public string Ch40_Complete { get; set; }                            // Ch40의 동작 여부

        public double Ch41_Voltage { get; set; }                             // 전압
        public double Ch41_Current { get; set; }                             // 전류
        public double Ch41_Capacity { get; set; }                            // 전력
        public double Ch42_Voltage { get; set; }                             // 전압
        public double Ch42_Current { get; set; }                             // 전류
        public double Ch42_Capacity { get; set; }                            // 전력
        public double Ch41_BoardTemp { get; set; }                           // Ch41 Board 온도
        public double Ch42_BoardTemp { get; set; }                           // Ch42 Board 온도
        public string Ch41_Complete { get; set; }                            // Ch41의 동작 여부
        public string Ch42_Complete { get; set; }                            // Ch42의 동작 여부

        public double Ch43_Voltage { get; set; }                             // 전압
        public double Ch43_Current { get; set; }                             // 전류
        public double Ch43_Capacity { get; set; }                            // 전력
        public double Ch44_Voltage { get; set; }                             // 전압
        public double Ch44_Current { get; set; }                             // 전류
        public double Ch44_Capacity { get; set; }                            // 전력
        public double Ch43_BoardTemp { get; set; }                           // Ch43 Board 온도
        public double Ch44_BoardTemp { get; set; }                           // Ch44 Board 온도
        public string Ch43_Complete { get; set; }                            // Ch43의 동작 여부
        public string Ch44_Complete { get; set; }                            // Ch44의 동작 여부

        public double Ch45_Voltage { get; set; }                             // 전압
        public double Ch45_Current { get; set; }                             // 전류
        public double Ch45_Capacity { get; set; }                            // 전력
        public double Ch46_Voltage { get; set; }                             // 전압
        public double Ch46_Current { get; set; }                             // 전류
        public double Ch46_Capacity { get; set; }                            // 전력
        public double Ch45_BoardTemp { get; set; }                           // Ch45 Board 온도
        public double Ch46_BoardTemp { get; set; }                           // Ch46 Board 온도
        public string Ch45_Complete { get; set; }                            // Ch45의 동작 여부
        public string Ch46_Complete { get; set; }                            // Ch46의 동작 여부

        public double Ch47_Voltage { get; set; }                             // 전압
        public double Ch47_Current { get; set; }                             // 전류
        public double Ch47_Capacity { get; set; }                            // 전력
        public double Ch48_Voltage { get; set; }                             // 전압
        public double Ch48_Current { get; set; }                             // 전류
        public double Ch48_Capacity { get; set; }                            // 전력
        public double Ch47_BoardTemp { get; set; }                           // Ch47 Board 온도
        public double Ch48_BoardTemp { get; set; }                           // Ch48 Board 온도
        public string Ch47_Complete { get; set; }                            // Ch47의 동작 여부
        public string Ch48_Complete { get; set; }                            // Ch48의 동작 여부

        public double Ch49_Voltage { get; set; }                             // 전압
        public double Ch49_Current { get; set; }                             // 전류
        public double Ch49_Capacity { get; set; }                            // 전력
        public double Ch50_Voltage { get; set; }                             // 전압
        public double Ch50_Current { get; set; }                             // 전류
        public double Ch50_Capacity { get; set; }                            // 전력
        public double Ch49_BoardTemp { get; set; }                           // Ch49 Board 온도
        public double Ch50_BoardTemp { get; set; }                           // Ch50 Board 온도
        public string Ch49_Complete { get; set; }                            // Ch49의 동작 여부
        public string Ch50_Complete { get; set; }                            // Ch50의 동작 여부

        public double Ch51_Voltage { get; set; }                             // 전압
        public double Ch51_Current { get; set; }                             // 전류
        public double Ch51_Capacity { get; set; }                            // 전력
        public double Ch52_Voltage { get; set; }                             // 전압
        public double Ch52_Current { get; set; }                             // 전류
        public double Ch52_Capacity { get; set; }                            // 전력
        public double Ch51_BoardTemp { get; set; }                           // Ch51 Board 온도
        public double Ch52_BoardTemp { get; set; }                           // Ch52 Board 온도
        public string Ch51_Complete { get; set; }                            // Ch51의 동작 여부
        public string Ch52_Complete { get; set; }                            // Ch52의 동작 여부

        public double Ch53_Voltage { get; set; }                             // 전압
        public double Ch53_Current { get; set; }                             // 전류
        public double Ch53_Capacity { get; set; }                            // 전력
        public double Ch54_Voltage { get; set; }                             // 전압
        public double Ch54_Current { get; set; }                             // 전류
        public double Ch54_Capacity { get; set; }                            // 전력
        public double Ch53_BoardTemp { get; set; }                           // Ch53 Board 온도
        public double Ch54_BoardTemp { get; set; }                           // Ch54 Board 온도
        public string Ch53_Complete { get; set; }                            // Ch53의 동작 여부
        public string Ch54_Complete { get; set; }                            // Ch54의 동작 여부

        public double Ch55_Voltage { get; set; }                             // 전압
        public double Ch55_Current { get; set; }                             // 전류
        public double Ch55_Capacity { get; set; }                            // 전력
        public double Ch56_Voltage { get; set; }                             // 전압
        public double Ch56_Current { get; set; }                             // 전류
        public double Ch56_Capacity { get; set; }                            // 전력
        public double Ch55_BoardTemp { get; set; }                           // Ch55 Board 온도
        public double Ch56_BoardTemp { get; set; }                           // Ch56 Board 온도
        public string Ch55_Complete { get; set; }                            // Ch55의 동작 여부
        public string Ch56_Complete { get; set; }                            // Ch56의 동작 여부

        public double Ch57_Voltage { get; set; }                             // 전압
        public double Ch57_Current { get; set; }                             // 전류
        public double Ch57_Capacity { get; set; }                            // 전력
        public double Ch58_Voltage { get; set; }                             // 전압
        public double Ch58_Current { get; set; }                             // 전류
        public double Ch58_Capacity { get; set; }                            // 전력
        public double Ch57_BoardTemp { get; set; }                           // Ch57 Board 온도
        public double Ch58_BoardTemp { get; set; }                           // Ch58 Board 온도
        public string Ch57_Complete { get; set; }                            // Ch57의 동작 여부
        public string Ch58_Complete { get; set; }                            // Ch58의 동작 여부

        public double Ch59_Voltage { get; set; }                             // 전압
        public double Ch59_Current { get; set; }                             // 전류
        public double Ch59_Capacity { get; set; }                            // 전력
        public double Ch60_Voltage { get; set; }                             // 전압
        public double Ch60_Current { get; set; }                             // 전류
        public double Ch60_Capacity { get; set; }                            // 전력
        public double Ch59_BoardTemp { get; set; }                           // Ch59 Board 온도
        public double Ch60_BoardTemp { get; set; }                           // Ch60 Board 온도
        public string Ch59_Complete { get; set; }                            // Ch59의 동작 여부
        public string Ch60_Complete { get; set; }                            // Ch60의 동작 여부

        public double Ch61_Voltage { get; set; }                             // 전압
        public double Ch61_Current { get; set; }                             // 전류
        public double Ch61_Capacity { get; set; }                            // 전력
        public double Ch62_Voltage { get; set; }                             // 전압
        public double Ch62_Current { get; set; }                             // 전류
        public double Ch62_Capacity { get; set; }                            // 전력
        public double Ch61_BoardTemp { get; set; }                           // Ch61 Board 온도
        public double Ch62_BoardTemp { get; set; }                           // Ch62 Board 온도
        public string Ch61_Complete { get; set; }                            // Ch61의 동작 여부
        public string Ch62_Complete { get; set; }                            // Ch62의 동작 여부

        public double Ch63_Voltage { get; set; }                             // 전압
        public double Ch63_Current { get; set; }                             // 전류
        public double Ch63_Capacity { get; set; }                            // 전력
        public double Ch64_Voltage { get; set; }                             // 전압
        public double Ch64_Current { get; set; }                             // 전류
        public double Ch64_Capacity { get; set; }                            // 전력
        public double Ch6364_Temperature { get; set; }                       // 온도
        public double Ch63_BoardTemp { get; set; }                           // Ch63 Board 온도
        public double Ch64_BoardTemp { get; set; }                           // Ch64 Board 온도
        public string Ch63_Complete { get; set; }                            // Ch63의 동작 여부
        public string Ch64_Complete { get; set; }                            // Ch64의 동작 여부

        public double Ch65_Voltage { get; set; }                             // 전압
        public double Ch65_Current { get; set; }                             // 전류
        public double Ch65_Capacity { get; set; }                            // 전력
        public double Ch66_Voltage { get; set; }                             // 전압
        public double Ch66_Current { get; set; }                             // 전류
        public double Ch66_Capacity { get; set; }                            // 전력
        public double Ch65_BoardTemp { get; set; }                           // Ch65 Board 온도
        public double Ch66_BoardTemp { get; set; }                           // Ch66 Board 온도
        public string Ch65_Complete { get; set; }                            // Ch65의 동작 여부
        public string Ch66_Complete { get; set; }                            // Ch66의 동작 여부

        public double Ch67_Voltage { get; set; }                             // 전압
        public double Ch67_Current { get; set; }                             // 전류
        public double Ch67_Capacity { get; set; }                            // 전력
        public double Ch68_Voltage { get; set; }                             // 전압
        public double Ch68_Current { get; set; }                             // 전류
        public double Ch68_Capacity { get; set; }                            // 전력
        public double Ch67_BoardTemp { get; set; }                           // Ch67 Board 온도
        public double Ch68_BoardTemp { get; set; }                           // Ch68 Board 온도
        public string Ch67_Complete { get; set; }                            // Ch67의 동작 여부
        public string Ch68_Complete { get; set; }                            // Ch68의 동작 여부

        public double Ch69_Voltage { get; set; }                             // 전압
        public double Ch69_Current { get; set; }                             // 전류
        public double Ch69_Capacity { get; set; }                            // 전력
        public double Ch70_Voltage { get; set; }                             // 전압
        public double Ch70_Current { get; set; }                             // 전류
        public double Ch70_Capacity { get; set; }                            // 전력
        public double Ch69_BoardTemp { get; set; }                           // Ch69 Board 온도
        public double Ch70_BoardTemp { get; set; }                           // Ch70 Board 온도
        public string Ch69_Complete { get; set; }                            // Ch69의 동작 여부
        public string Ch70_Complete { get; set; }                            // Ch70의 동작 여부

        public double Ch71_Voltage { get; set; }                             // 전압
        public double Ch71_Current { get; set; }                             // 전류
        public double Ch71_Capacity { get; set; }                            // 전력
        public double Ch72_Voltage { get; set; }                             // 전압
        public double Ch72_Current { get; set; }                             // 전류
        public double Ch72_Capacity { get; set; }                            // 전력
        public double Ch71_BoardTemp { get; set; }                           // Ch71 Board 온도
        public double Ch72_BoardTemp { get; set; }                           // Ch72 Board 온도
        public string Ch71_Complete { get; set; }                            // Ch69의 동작 여부
        public string Ch72_Complete { get; set; }                            // Ch70의 동작 여부
        public double Ch1_BatTemp { get; set; }                               // Ch1 Battery Temperature
        public double Ch2_BatTemp { get; set; }                               // Ch2 Battery Temperature
        public double Ch3_BatTemp { get; set; }                               // Ch3 Battery Temperature
        public double Ch4_BatTemp { get; set; }                               // Ch4 Battery Temperature
        public double Ch5_BatTemp { get; set; }                               // Ch5 Battery Temperature
        public double Ch6_BatTemp { get; set; }                               // Ch6 Battery Temperature
        public double Ch7_BatTemp { get; set; }                               // Ch7 Battery Temperature
        public double Ch8_BatTemp { get; set; }                               // Ch8 Battery Temperature
        public double Ch9_BatTemp { get; set; }                               // Ch9 Battery Temperature
        public double Ch10_BatTemp { get; set; }                              // Ch10 Battery Temperature
        public double Ch11_BatTemp { get; set; }                              // Ch11 Battery Temperature
        public double Ch12_BatTemp { get; set; }                              // Ch12 Battery Temperature
        public double Ch13_BatTemp { get; set; }                              // Ch13 Battery Temperature
        public double Ch14_BatTemp { get; set; }                              // Ch14 Battery Temperature
        public double Ch15_BatTemp { get; set; }                              // Ch15 Battery Temperature
        public double Ch16_BatTemp { get; set; }                              // Ch16 Battery Temperature
        public double Ch17_BatTemp { get; set; }                              // Ch17 Battery Temperature
        public double Ch18_BatTemp { get; set; }                              // Ch18 Battery Temperature
        public double Ch19_BatTemp { get; set; }                              // Ch19 Battery Temperature
        public double Ch20_BatTemp { get; set; }                              // Ch20 Battery Temperature
        public double Ch21_BatTemp { get; set; }                              // Ch21 Battery Temperature
        public double Ch22_BatTemp { get; set; }                              // Ch22 Battery Temperature
        public double Ch23_BatTemp { get; set; }                              // Ch23 Battery Temperature
        public double Ch24_BatTemp { get; set; }                              // Ch24 Battery Temperature
        public double Ch25_BatTemp { get; set; }                              // Ch25 Battery Temperature
        public double Ch26_BatTemp { get; set; }                              // Ch26 Battery Temperature
        public double Ch27_BatTemp { get; set; }                              // Ch27 Battery Temperature
        public double Ch28_BatTemp { get; set; }                              // Ch28 Battery Temperature
        public double Ch29_BatTemp { get; set; }                              // Ch29 Battery Temperature
        public double Ch30_BatTemp { get; set; }                              // Ch30 Battery Temperature
        public double Ch31_BatTemp { get; set; }                              // Ch31 Battery Temperature
        public double Ch32_BatTemp { get; set; }                              // Ch32 Battery Temperature
        public double Ch33_BatTemp { get; set; }                              // Ch33 Battery Temperature
        public double Ch34_BatTemp { get; set; }                              // Ch34 Battery Temperature
        public double Ch35_BatTemp { get; set; }                              // Ch35 Battery Temperature
        public double Ch36_BatTemp { get; set; }                              // Ch36 Battery Temperature
        public double Ch37_BatTemp { get; set; }                              // Ch37 Battery Temperature
        public double Ch38_BatTemp { get; set; }                              // Ch38 Battery Temperature
        public double Ch39_BatTemp { get; set; }                              // Ch39 Battery Temperature
        public double Ch40_BatTemp { get; set; }                              // Ch40 Battery Temperature
        public double Ch41_BatTemp { get; set; }                              // Ch41 Battery Temperature
        public double Ch42_BatTemp { get; set; }                              // Ch42 Battery Temperature
        public double Ch43_BatTemp { get; set; }                              // Ch43 Battery Temperature
        public double Ch44_BatTemp { get; set; }                              // Ch44 Battery Temperature
        public double Ch45_BatTemp { get; set; }                              // Ch45 Battery Temperature
        public double Ch46_BatTemp { get; set; }                              // Ch46 Battery Temperature
        public double Ch47_BatTemp { get; set; }                              // Ch47 Battery Temperature
        public double Ch48_BatTemp { get; set; }                              // Ch48 Battery Temperature
        public double Ch49_BatTemp { get; set; }                              // Ch49 Battery Temperature
        public double Ch50_BatTemp { get; set; }                              // Ch50 Battery Temperature
        public double Ch51_BatTemp { get; set; }                              // Ch51 Battery Temperature
        public double Ch52_BatTemp { get; set; }                              // Ch52 Battery Temperature
        public double Ch53_BatTemp { get; set; }                              // Ch53 Battery Temperature
        public double Ch54_BatTemp { get; set; }                              // Ch54 Battery Temperature
        public double Ch55_BatTemp { get; set; }                              // Ch55 Battery Temperature
        public double Ch56_BatTemp { get; set; }                              // Ch56 Battery Temperature
        public double Ch57_BatTemp { get; set; }                              // Ch57 Battery Temperature
        public double Ch58_BatTemp { get; set; }                              // Ch58 Battery Temperature
        public double Ch59_BatTemp { get; set; }                              // Ch59 Battery Temperature
        public double Ch60_BatTemp { get; set; }                              // Ch60 Battery Temperature
        public double Ch61_BatTemp { get; set; }                              // Ch61 Battery Temperature
        public double Ch62_BatTemp { get; set; }                              // Ch62 Battery Temperature
        public double Ch63_BatTemp { get; set; }                              // Ch63 Battery Temperature
        public double Ch64_BatTemp { get; set; }                              // Ch64 Battery Temperature
        public double Ch65_BatTemp { get; set; }                              // Ch65 Battery Temperature
        public double Ch66_BatTemp { get; set; }                              // Ch66 Battery Temperature
        public double Ch67_BatTemp { get; set; }                              // Ch67 Battery Temperature
        public double Ch68_BatTemp { get; set; }                              // Ch68 Battery Temperature
        public double Ch69_BatTemp { get; set; }                              // Ch69 Battery Temperature
        public double Ch70_BatTemp { get; set; }                              // Ch70 Battery Temperature
        public double Ch71_BatTemp { get; set; }                              // Ch71 Battery Temperature
        public double Ch72_BatTemp { get; set; }                              // Ch72 Battery Temperature
        public DateTime InsertedDate { get; set; }
        public string AfterRecipeRcv { get; set; }                          // Recipe 이후 수신한 data의 구별자 (DB generation 구분자, 측정 Data 처음부터 마지막까지)
    }

    public class MasterStatusModel
    {
        [Key]
        public long CurChStatusKey { get; set; }
        public long MasterKey { get; set; }
        public string MasterId { get; set; }                             // Master Id
        public short Ch1_ChNum { get; set; }                              // Channel1 번호                         
        public string Ch1_RecipeOkOrNot { get; set; }                     // Channel1 Recipe 정상 수신 ?  
        public short Ch2_ChNum { get; set; }                              // Channel2 번호                         
        public string Ch2_RecipeOkOrNot { get; set; }                     // Channel2 Recipe 정상 수신 ?
        public short Ch3_ChNum { get; set; }                              // Channel3 번호                                 
        public string Ch3_RecipeOkOrNot { get; set; }                     // Channel3 Recipe 정상 수신 ?
        public short Ch4_ChNum { get; set; }                              // Channel4 번호                                 
        public string Ch4_RecipeOkOrNot { get; set; }                     // Channel4 Recipe 정상 수신 ?
        public short Ch5_ChNum { get; set; }                              // Channel5 번호                                  
        public string Ch5_RecipeOkOrNot { get; set; }                     // Channel5 Recipe 정상 수신 ?
        public short Ch6_ChNum { get; set; }                              // Channel6 번호                                 
        public string Ch6_RecipeOkOrNot { get; set; }                     // Channel6 Recipe 정상 수신 ?
        public short Ch7_ChNum { get; set; }                              // Channel7 번호                                  
        public string Ch7_RecipeOkOrNot { get; set; }                     // Channel7 Recipe 정상 수신 ?
        public short Ch8_ChNum { get; set; }                              // Channel8 번호                                  
        public string Ch8_RecipeOkOrNot { get; set; }                     // Channel8 Recipe 정상 수신 ?
        public DateTime InsertedDate { get; set; }
    }

    public class Master16StatusModel
    {
        [Key]
        public long CurCh16StatusKey { get; set; }
        public long MasterKey { get; set; }
        public string MasterId { get; set; }                             // Master Id
        public short Ch1_ChNum { get; set; }                              // Channel1 번호                         
        public string Ch1_RecipeOkOrNot { get; set; }                     // Channel1 Recipe 정상 수신 ?  
        public short Ch2_ChNum { get; set; }                              // Channel2 번호                         
        public string Ch2_RecipeOkOrNot { get; set; }                     // Channel2 Recipe 정상 수신 ?
        public short Ch3_ChNum { get; set; }                              // Channel3 번호                                 
        public string Ch3_RecipeOkOrNot { get; set; }                     // Channel3 Recipe 정상 수신 ?
        public short Ch4_ChNum { get; set; }                              // Channel4 번호                                 
        public string Ch4_RecipeOkOrNot { get; set; }                     // Channel4 Recipe 정상 수신 ?
        public short Ch5_ChNum { get; set; }                              // Channel5 번호                                  
        public string Ch5_RecipeOkOrNot { get; set; }                     // Channel5 Recipe 정상 수신 ?
        public short Ch6_ChNum { get; set; }                              // Channel6 번호                                 
        public string Ch6_RecipeOkOrNot { get; set; }                     // Channel6 Recipe 정상 수신 ?
        public short Ch7_ChNum { get; set; }                              // Channel7 번호                                  
        public string Ch7_RecipeOkOrNot { get; set; }                     // Channel7 Recipe 정상 수신 ?
        public short Ch8_ChNum { get; set; }                              // Channel8 번호                                  
        public string Ch8_RecipeOkOrNot { get; set; }                     // Channel8 Recipe 정상 수신 ?
        public short Ch9_ChNum { get; set; }                              // Channel9 번호                         
        public string Ch9_RecipeOkOrNot { get; set; }                     // Channel9 Recipe 정상 수신 ?  
        public short Ch10_ChNum { get; set; }                              // Channel10 번호                         
        public string Ch10_RecipeOkOrNot { get; set; }                     // Channel10 Recipe 정상 수신 ?
        public short Ch11_ChNum { get; set; }                              // Channel11 번호                                 
        public string Ch11_RecipeOkOrNot { get; set; }                     // Channel11 Recipe 정상 수신 ?
        public short Ch12_ChNum { get; set; }                              // Channel12 번호                                 
        public string Ch12_RecipeOkOrNot { get; set; }                     // Channel12 Recipe 정상 수신 ?
        public short Ch13_ChNum { get; set; }                              // Channel13 번호                                  
        public string Ch13_RecipeOkOrNot { get; set; }                     // Channel13 Recipe 정상 수신 ?
        public short Ch14_ChNum { get; set; }                              // Channel14 번호                                 
        public string Ch14_RecipeOkOrNot { get; set; }                     // Channel14 Recipe 정상 수신 ?
        public short Ch15_ChNum { get; set; }                              // Channel15 번호                                  
        public string Ch15_RecipeOkOrNot { get; set; }                     // Channel15 Recipe 정상 수신 ?
        public short Ch16_ChNum { get; set; }                              // Channel16 번호                                  
        public string Ch16_RecipeOkOrNot { get; set; }                     // Channel16 Recipe 정상 수신 ?
        public DateTime InsertedDate { get; set; }
    }

    public class Master36StatusModel
    {
        [Key]
        public long CurCh36StatusKey { get; set; }
        public long MasterKey { get; set; }
        public string MasterId { get; set; }                             // Master Id
        public short Ch1_ChNum { get; set; }                              // Channel1 번호                         
        public string Ch1_RecipeOkOrNot { get; set; }                     // Channel1 Recipe 정상 수신 ?  
        public short Ch2_ChNum { get; set; }                              // Channel2 번호                         
        public string Ch2_RecipeOkOrNot { get; set; }                     // Channel2 Recipe 정상 수신 ?
        public short Ch3_ChNum { get; set; }                              // Channel3 번호                                 
        public string Ch3_RecipeOkOrNot { get; set; }                     // Channel3 Recipe 정상 수신 ?
        public short Ch4_ChNum { get; set; }                              // Channel4 번호                                 
        public string Ch4_RecipeOkOrNot { get; set; }                     // Channel4 Recipe 정상 수신 ?
        public short Ch5_ChNum { get; set; }                              // Channel5 번호                                  
        public string Ch5_RecipeOkOrNot { get; set; }                     // Channel5 Recipe 정상 수신 ?
        public short Ch6_ChNum { get; set; }                              // Channel6 번호                                 
        public string Ch6_RecipeOkOrNot { get; set; }                     // Channel6 Recipe 정상 수신 ?
        public short Ch7_ChNum { get; set; }                              // Channel7 번호                                  
        public string Ch7_RecipeOkOrNot { get; set; }                     // Channel7 Recipe 정상 수신 ?
        public short Ch8_ChNum { get; set; }                              // Channel8 번호                                  
        public string Ch8_RecipeOkOrNot { get; set; }                     // Channel8 Recipe 정상 수신 ?
        public short Ch9_ChNum { get; set; }                              // Channel9 번호                         
        public string Ch9_RecipeOkOrNot { get; set; }                     // Channel9 Recipe 정상 수신 ?  
        public short Ch10_ChNum { get; set; }                              // Channel10 번호                         
        public string Ch10_RecipeOkOrNot { get; set; }                     // Channel10 Recipe 정상 수신 ?
        public short Ch11_ChNum { get; set; }                              // Channel11 번호                                 
        public string Ch11_RecipeOkOrNot { get; set; }                     // Channel11 Recipe 정상 수신 ?
        public short Ch12_ChNum { get; set; }                              // Channel12 번호                                 
        public string Ch12_RecipeOkOrNot { get; set; }                     // Channel12 Recipe 정상 수신 ?
        public short Ch13_ChNum { get; set; }                              // Channel13 번호                                  
        public string Ch13_RecipeOkOrNot { get; set; }                     // Channel13 Recipe 정상 수신 ?
        public short Ch14_ChNum { get; set; }                              // Channel14 번호                                 
        public string Ch14_RecipeOkOrNot { get; set; }                     // Channel14 Recipe 정상 수신 ?
        public short Ch15_ChNum { get; set; }                              // Channel15 번호                                  
        public string Ch15_RecipeOkOrNot { get; set; }                     // Channel15 Recipe 정상 수신 ?
        public short Ch16_ChNum { get; set; }                              // Channel16 번호                                  
        public string Ch16_RecipeOkOrNot { get; set; }                     // Channel16 Recipe 정상 수신 ?
        public short Ch17_ChNum { get; set; }                              // Channel17 번호                         
        public string Ch17_RecipeOkOrNot { get; set; }                     // Channel17 Recipe 정상 수신 ?  
        public short Ch18_ChNum { get; set; }                              // Channel18 번호                         
        public string Ch18_RecipeOkOrNot { get; set; }                     // Channel18 Recipe 정상 수신 ?
        public short Ch19_ChNum { get; set; }                              // Channel19 번호                                 
        public string Ch19_RecipeOkOrNot { get; set; }                     // Channel19 Recipe 정상 수신 ?
        public short Ch20_ChNum { get; set; }                              // Channel20 번호                                 
        public string Ch20_RecipeOkOrNot { get; set; }                     // Channel20 Recipe 정상 수신 ?
        public short Ch21_ChNum { get; set; }                              // Channel21 번호                                  
        public string Ch21_RecipeOkOrNot { get; set; }                     // Channel21 Recipe 정상 수신 ?
        public short Ch22_ChNum { get; set; }                              // Channel22 번호                                 
        public string Ch22_RecipeOkOrNot { get; set; }                     // Channel22 Recipe 정상 수신 ?
        public short Ch23_ChNum { get; set; }                              // Channel23 번호                                  
        public string Ch23_RecipeOkOrNot { get; set; }                     // Channel23 Recipe 정상 수신 ?
        public short Ch24_ChNum { get; set; }                              // Channel24 번호                                  
        public string Ch24_RecipeOkOrNot { get; set; }                     // Channel24 Recipe 정상 수신 ?
        public short Ch25_ChNum { get; set; }                              // Channel25 번호                         
        public string Ch25_RecipeOkOrNot { get; set; }                     // Channel25 Recipe 정상 수신 ?  
        public short Ch26_ChNum { get; set; }                              // Channel26 번호                         
        public string Ch26_RecipeOkOrNot { get; set; }                     // Channel26 Recipe 정상 수신 ?
        public short Ch27_ChNum { get; set; }                              // Channel27 번호                                 
        public string Ch27_RecipeOkOrNot { get; set; }                     // Channel27 Recipe 정상 수신 ?
        public short Ch28_ChNum { get; set; }                              // Channel28 번호                                 
        public string Ch28_RecipeOkOrNot { get; set; }                     // Channel28 Recipe 정상 수신 ?
        public short Ch29_ChNum { get; set; }                              // Channel29 번호                                  
        public string Ch29_RecipeOkOrNot { get; set; }                     // Channel29 Recipe 정상 수신 ?
        public short Ch30_ChNum { get; set; }                              // Channel30 번호                                 
        public string Ch30_RecipeOkOrNot { get; set; }                     // Channel30 Recipe 정상 수신 ?
        public short Ch31_ChNum { get; set; }                              // Channel31 번호                                  
        public string Ch31_RecipeOkOrNot { get; set; }                     // Channel31 Recipe 정상 수신 ?
        public short Ch32_ChNum { get; set; }                              // Channel32 번호                                  
        public string Ch32_RecipeOkOrNot { get; set; }                     // Channel32 Recipe 정상 수신 ?
        public short Ch33_ChNum { get; set; }                              // Channel33 번호                                  
        public string Ch33_RecipeOkOrNot { get; set; }                     // Channel33 Recipe 정상 수신 ?
        public short Ch34_ChNum { get; set; }                              // Channel34 번호                                 
        public string Ch34_RecipeOkOrNot { get; set; }                     // Channel34 Recipe 정상 수신 ?
        public short Ch35_ChNum { get; set; }                              // Channel35 번호                                  
        public string Ch35_RecipeOkOrNot { get; set; }                     // Channel35 Recipe 정상 수신 ?
        public short Ch36_ChNum { get; set; }                              // Channel36 번호                                  
        public string Ch36_RecipeOkOrNot { get; set; }                     // Channel36 Recipe 정상 수신 ?
        public DateTime InsertedDate { get; set; }
    }

    public class Master72StatusModel
    {
        [Key]
        public long CurCh72StatusKey { get; set; }
        public long MasterKey { get; set; }
        public string MasterId { get; set; }                             // Master Id
        public short Ch1_ChNum { get; set; }                              // Channel1 번호                         
        public string Ch1_RecipeOkOrNot { get; set; }                     // Channel1 Recipe 정상 수신 ?  
        public short Ch2_ChNum { get; set; }                              // Channel2 번호                         
        public string Ch2_RecipeOkOrNot { get; set; }                     // Channel2 Recipe 정상 수신 ?
        public short Ch3_ChNum { get; set; }                              // Channel3 번호                                 
        public string Ch3_RecipeOkOrNot { get; set; }                     // Channel3 Recipe 정상 수신 ?
        public short Ch4_ChNum { get; set; }                              // Channel4 번호                                 
        public string Ch4_RecipeOkOrNot { get; set; }                     // Channel4 Recipe 정상 수신 ?
        public short Ch5_ChNum { get; set; }                              // Channel5 번호                                  
        public string Ch5_RecipeOkOrNot { get; set; }                     // Channel5 Recipe 정상 수신 ?
        public short Ch6_ChNum { get; set; }                              // Channel6 번호                                 
        public string Ch6_RecipeOkOrNot { get; set; }                     // Channel6 Recipe 정상 수신 ?
        public short Ch7_ChNum { get; set; }                              // Channel7 번호                                  
        public string Ch7_RecipeOkOrNot { get; set; }                     // Channel7 Recipe 정상 수신 ?
        public short Ch8_ChNum { get; set; }                              // Channel8 번호                                  
        public string Ch8_RecipeOkOrNot { get; set; }                     // Channel8 Recipe 정상 수신 ?
        public short Ch9_ChNum { get; set; }                              // Channel9 번호                         
        public string Ch9_RecipeOkOrNot { get; set; }                     // Channel9 Recipe 정상 수신 ?  
        public short Ch10_ChNum { get; set; }                              // Channel10 번호                         
        public string Ch10_RecipeOkOrNot { get; set; }                     // Channel10 Recipe 정상 수신 ?
        public short Ch11_ChNum { get; set; }                              // Channel11 번호                                 
        public string Ch11_RecipeOkOrNot { get; set; }                     // Channel11 Recipe 정상 수신 ?
        public short Ch12_ChNum { get; set; }                              // Channel12 번호                                 
        public string Ch12_RecipeOkOrNot { get; set; }                     // Channel12 Recipe 정상 수신 ?
        public short Ch13_ChNum { get; set; }                              // Channel13 번호                                  
        public string Ch13_RecipeOkOrNot { get; set; }                     // Channel13 Recipe 정상 수신 ?
        public short Ch14_ChNum { get; set; }                              // Channel14 번호                                 
        public string Ch14_RecipeOkOrNot { get; set; }                     // Channel14 Recipe 정상 수신 ?
        public short Ch15_ChNum { get; set; }                              // Channel15 번호                                  
        public string Ch15_RecipeOkOrNot { get; set; }                     // Channel15 Recipe 정상 수신 ?
        public short Ch16_ChNum { get; set; }                              // Channel16 번호                                  
        public string Ch16_RecipeOkOrNot { get; set; }                     // Channel16 Recipe 정상 수신 ?
        public short Ch17_ChNum { get; set; }                              // Channel17 번호                         
        public string Ch17_RecipeOkOrNot { get; set; }                     // Channel17 Recipe 정상 수신 ?  
        public short Ch18_ChNum { get; set; }                              // Channel18 번호                         
        public string Ch18_RecipeOkOrNot { get; set; }                     // Channel18 Recipe 정상 수신 ?
        public short Ch19_ChNum { get; set; }                              // Channel19 번호                                 
        public string Ch19_RecipeOkOrNot { get; set; }                     // Channel19 Recipe 정상 수신 ?
        public short Ch20_ChNum { get; set; }                              // Channel20 번호                                 
        public string Ch20_RecipeOkOrNot { get; set; }                     // Channel20 Recipe 정상 수신 ?
        public short Ch21_ChNum { get; set; }                              // Channel21 번호                                  
        public string Ch21_RecipeOkOrNot { get; set; }                     // Channel21 Recipe 정상 수신 ?
        public short Ch22_ChNum { get; set; }                              // Channel22 번호                                 
        public string Ch22_RecipeOkOrNot { get; set; }                     // Channel22 Recipe 정상 수신 ?
        public short Ch23_ChNum { get; set; }                              // Channel23 번호                                  
        public string Ch23_RecipeOkOrNot { get; set; }                     // Channel23 Recipe 정상 수신 ?
        public short Ch24_ChNum { get; set; }                              // Channel24 번호                                  
        public string Ch24_RecipeOkOrNot { get; set; }                     // Channel24 Recipe 정상 수신 ?
        public short Ch25_ChNum { get; set; }                              // Channel25 번호                         
        public string Ch25_RecipeOkOrNot { get; set; }                     // Channel25 Recipe 정상 수신 ?  
        public short Ch26_ChNum { get; set; }                              // Channel26 번호                         
        public string Ch26_RecipeOkOrNot { get; set; }                     // Channel26 Recipe 정상 수신 ?
        public short Ch27_ChNum { get; set; }                              // Channel27 번호                                 
        public string Ch27_RecipeOkOrNot { get; set; }                     // Channel27 Recipe 정상 수신 ?
        public short Ch28_ChNum { get; set; }                              // Channel28 번호                                 
        public string Ch28_RecipeOkOrNot { get; set; }                     // Channel28 Recipe 정상 수신 ?
        public short Ch29_ChNum { get; set; }                              // Channel29 번호                                  
        public string Ch29_RecipeOkOrNot { get; set; }                     // Channel29 Recipe 정상 수신 ?
        public short Ch30_ChNum { get; set; }                              // Channel30 번호                                 
        public string Ch30_RecipeOkOrNot { get; set; }                     // Channel30 Recipe 정상 수신 ?
        public short Ch31_ChNum { get; set; }                              // Channel31 번호                                  
        public string Ch31_RecipeOkOrNot { get; set; }                     // Channel31 Recipe 정상 수신 ?
        public short Ch32_ChNum { get; set; }                              // Channel32 번호                                  
        public string Ch32_RecipeOkOrNot { get; set; }                     // Channel32 Recipe 정상 수신 ?
        public short Ch33_ChNum { get; set; }                              // Channel33 번호                                  
        public string Ch33_RecipeOkOrNot { get; set; }                     // Channel33 Recipe 정상 수신 ?
        public short Ch34_ChNum { get; set; }                              // Channel34 번호                                 
        public string Ch34_RecipeOkOrNot { get; set; }                     // Channel34 Recipe 정상 수신 ?
        public short Ch35_ChNum { get; set; }                              // Channel35 번호                                  
        public string Ch35_RecipeOkOrNot { get; set; }                     // Channel35 Recipe 정상 수신 ?
        public short Ch36_ChNum { get; set; }                              // Channel36 번호                                  
        public string Ch36_RecipeOkOrNot { get; set; }                     // Channel36 Recipe 정상 수신 ?
        public short Ch37_ChNum { get; set; }                              // Channel37 번호                         
        public string Ch37_RecipeOkOrNot { get; set; }                     // Channel37 Recipe 정상 수신 ?  
        public short Ch38_ChNum { get; set; }                              // Channel38 번호                         
        public string Ch38_RecipeOkOrNot { get; set; }                     // Channel38 Recipe 정상 수신 ?
        public short Ch39_ChNum { get; set; }                              // Channel39 번호                                 
        public string Ch39_RecipeOkOrNot { get; set; }                     // Channel39 Recipe 정상 수신 ?
        public short Ch40_ChNum { get; set; }                              // Channel40 번호                                 
        public string Ch40_RecipeOkOrNot { get; set; }                     // Channel40 Recipe 정상 수신 ?
        public short Ch41_ChNum { get; set; }                              // Channel41 번호                                  
        public string Ch41_RecipeOkOrNot { get; set; }                     // Channel41 Recipe 정상 수신 ?
        public short Ch42_ChNum { get; set; }                              // Channel42 번호                                 
        public string Ch42_RecipeOkOrNot { get; set; }                     // Channel42 Recipe 정상 수신 ?
        public short Ch43_ChNum { get; set; }                              // Channel43 번호                                  
        public string Ch43_RecipeOkOrNot { get; set; }                     // Channel43 Recipe 정상 수신 ?
        public short Ch44_ChNum { get; set; }                              // Channel44 번호                                  
        public string Ch44_RecipeOkOrNot { get; set; }                     // Channel44 Recipe 정상 수신 ?
        public short Ch45_ChNum { get; set; }                              // Channel45 번호                         
        public string Ch45_RecipeOkOrNot { get; set; }                     // Channel45 Recipe 정상 수신 ?  
        public short Ch46_ChNum { get; set; }                              // Channel46 번호                         
        public string Ch46_RecipeOkOrNot { get; set; }                     // Channel46 Recipe 정상 수신 ?
        public short Ch47_ChNum { get; set; }                              // Channel47 번호                                 
        public string Ch47_RecipeOkOrNot { get; set; }                     // Channel47 Recipe 정상 수신 ?
        public short Ch48_ChNum { get; set; }                              // Channel48 번호                                 
        public string Ch48_RecipeOkOrNot { get; set; }                     // Channel48 Recipe 정상 수신 ?
        public short Ch49_ChNum { get; set; }                              // Channel49 번호                                  
        public string Ch49_RecipeOkOrNot { get; set; }                     // Channel49 Recipe 정상 수신 ?
        public short Ch50_ChNum { get; set; }                              // Channel50 번호                                 
        public string Ch50_RecipeOkOrNot { get; set; }                     // Channel50 Recipe 정상 수신 ?
        public short Ch51_ChNum { get; set; }                              // Channel51 번호                                  
        public string Ch51_RecipeOkOrNot { get; set; }                     // Channel51 Recipe 정상 수신 ?
        public short Ch52_ChNum { get; set; }                              // Channel52 번호                                  
        public string Ch52_RecipeOkOrNot { get; set; }                     // Channel52 Recipe 정상 수신 ?
        public short Ch53_ChNum { get; set; }                              // Channel53 번호                         
        public string Ch53_RecipeOkOrNot { get; set; }                     // Channel53 Recipe 정상 수신 ?  
        public short Ch54_ChNum { get; set; }                              // Channel54 번호                         
        public string Ch54_RecipeOkOrNot { get; set; }                     // Channel54 Recipe 정상 수신 ?
        public short Ch55_ChNum { get; set; }                              // Channel55 번호                                 
        public string Ch55_RecipeOkOrNot { get; set; }                     // Channel55 Recipe 정상 수신 ?
        public short Ch56_ChNum { get; set; }                              // Channel56 번호                                 
        public string Ch56_RecipeOkOrNot { get; set; }                     // Channel56 Recipe 정상 수신 ?
        public short Ch57_ChNum { get; set; }                              // Channel57 번호                                  
        public string Ch57_RecipeOkOrNot { get; set; }                     // Channel57 Recipe 정상 수신 ?
        public short Ch58_ChNum { get; set; }                              // Channel58 번호                                 
        public string Ch58_RecipeOkOrNot { get; set; }                     // Channel58 Recipe 정상 수신 ?
        public short Ch59_ChNum { get; set; }                              // Channel59 번호                                  
        public string Ch59_RecipeOkOrNot { get; set; }                     // Channel59 Recipe 정상 수신 ?
        public short Ch60_ChNum { get; set; }                              // Channel60 번호                                  
        public string Ch60_RecipeOkOrNot { get; set; }                     // Channel60 Recipe 정상 수신 ?
        public short Ch61_ChNum { get; set; }                              // Channel61 번호                         
        public string Ch61_RecipeOkOrNot { get; set; }                     // Channel61 Recipe 정상 수신 ?  
        public short Ch62_ChNum { get; set; }                              // Channel62 번호                         
        public string Ch62_RecipeOkOrNot { get; set; }                     // Channel62 Recipe 정상 수신 ?
        public short Ch63_ChNum { get; set; }                              // Channel63 번호                                 
        public string Ch63_RecipeOkOrNot { get; set; }                     // Channel63 Recipe 정상 수신 ?
        public short Ch64_ChNum { get; set; }                              // Channel64 번호                                 
        public string Ch64_RecipeOkOrNot { get; set; }                     // Channel64 Recipe 정상 수신 ?
        public short Ch65_ChNum { get; set; }                              // Channel65 번호                                  
        public string Ch65_RecipeOkOrNot { get; set; }                     // Channel65 Recipe 정상 수신 ?
        public short Ch66_ChNum { get; set; }                              // Channel66 번호                                 
        public string Ch66_RecipeOkOrNot { get; set; }                     // Channel66 Recipe 정상 수신 ?
        public short Ch67_ChNum { get; set; }                              // Channel67 번호                                  
        public string Ch67_RecipeOkOrNot { get; set; }                     // Channel67 Recipe 정상 수신 ?
        public short Ch68_ChNum { get; set; }                              // Channel68 번호                                  
        public string Ch68_RecipeOkOrNot { get; set; }                     // Channel68 Recipe 정상 수신 ?
        public short Ch69_ChNum { get; set; }                              // Channel69 번호                                  
        public string Ch69_RecipeOkOrNot { get; set; }                     // Channel69 Recipe 정상 수신 ?
        public short Ch70_ChNum { get; set; }                              // Channel70 번호                                 
        public string Ch70_RecipeOkOrNot { get; set; }                     // Channel70 Recipe 정상 수신 ?
        public short Ch71_ChNum { get; set; }                              // Channel71 번호                                  
        public string Ch71_RecipeOkOrNot { get; set; }                     // Channel71 Recipe 정상 수신 ?
        public short Ch72_ChNum { get; set; }                              // Channel72 번호                                  
        public string Ch72_RecipeOkOrNot { get; set; }                     // Channel72 Recipe 정상 수신 ?
        public DateTime InsertedDate { get; set; }
    }

    public class MasterStatusResultModel
    {
        [Key]
        public long CurChStsResultKey { get; set; }
        public long MasterKey { get; set; }

        public string MasterId { get; set; }                             // Master Id

        public short Ch1_ChNum { get; set; }                              // Channel 번호                         
        public string Ch1_ChSts { get; set; }                             // Channel 상태  
        public string Ch1_ChErr { get; set; }                             // Channel Error
        public double Ch1_MinTemp { get; set; }                           // 최소 온도 
        public double Ch1_MaxTemp { get; set; }                           // 최대 온도

        public short Ch2_ChNum { get; set; }                              // Channel 번호                         
        public string Ch2_ChSts { get; set; }                             // Channel 상태  
        public string Ch2_ChErr { get; set; }                             // Channel Error
        public double Ch2_MinTemp { get; set; }                           // 최소 온도 
        public double Ch2_MaxTemp { get; set; }                           // 최대 온도

        public short Ch3_ChNum { get; set; }                              // Channel 번호                         
        public string Ch3_ChSts { get; set; }                             // Channel 상태  
        public string Ch3_ChErr { get; set; }                             // Channel Error
        public double Ch3_MinTemp { get; set; }                           // 최소 온도 
        public double Ch3_MaxTemp { get; set; }                           // 최대 온도

        public short Ch4_ChNum { get; set; }                              // Channel 번호                         
        public string Ch4_ChSts { get; set; }                             // Channel 상태  
        public string Ch4_ChErr { get; set; }                             // Channel Error
        public double Ch4_MinTemp { get; set; }                           // 최소 온도 
        public double Ch4_MaxTemp { get; set; }                           // 최대 온도

        public short Ch5_ChNum { get; set; }                              // Channel 번호                         
        public string Ch5_ChSts { get; set; }                             // Channel 상태  
        public string Ch5_ChErr { get; set; }                             // Channel Error
        public double Ch5_MinTemp { get; set; }                           // 최소 온도 
        public double Ch5_MaxTemp { get; set; }                           // 최대 온도

        public short Ch6_ChNum { get; set; }                              // Channel 번호                         
        public string Ch6_ChSts { get; set; }                             // Channel 상태  
        public string Ch6_ChErr { get; set; }                             // Channel Error
        public double Ch6_MinTemp { get; set; }                           // 최소 온도 
        public double Ch6_MaxTemp { get; set; }                           // 최대 온도

        public short Ch7_ChNum { get; set; }                              // Channel 번호                         
        public string Ch7_ChSts { get; set; }                             // Channel 상태  
        public string Ch7_ChErr { get; set; }                             // Channel Error
        public double Ch7_MinTemp { get; set; }                           // 최소 온도 
        public double Ch7_MaxTemp { get; set; }                           // 최대 온도

        public short Ch8_ChNum { get; set; }                              // Channel 번호                         
        public string Ch8_ChSts { get; set; }                             // Channel 상태  
        public string Ch8_ChErr { get; set; }                             // Channel Error
        public double Ch8_MinTemp { get; set; }                           // 최소 온도 
        public double Ch8_MaxTemp { get; set; }                           // 최대 온도

        public DateTime InsertedDate { get; set; }
    }

    public class MasterContactModel
    {
        [Key]
        public long CurChContactKey { get; set; }
        public long MasterKey { get; set; }
        public string MasterId { get; set; }                             // Master Id
        
        public short Ch1_ChNum { get; set; }                              // Channel1 번호                         
        public string Ch1_ChContactSts { get; set; }                             // Channel1 상태  
        public string Ch1_ContactResponse { get; set; }                             // Channel1 Error
        public short Ch2_ChNum { get; set; }                              // Channel2 번호                         
        public string Ch2_ChContactSts { get; set; }                             // Channel2 상태  
        public string Ch2_ContactResponse { get; set; }                             // Channel2 Error
        public short Ch3_ChNum { get; set; }                              // Channel3 번호                         
        public string Ch3_ChContactSts { get; set; }                             // Channel3 상태  
        public string Ch3_ContactResponse { get; set; }                             // Channel3 Error
        public short Ch4_ChNum { get; set; }                              // Channel4 번호                         
        public string Ch4_ChContactSts { get; set; }                             // Channel4 상태  
        public string Ch4_ContactResponse { get; set; }                             // Channel4 Error
        public short Ch5_ChNum { get; set; }                              // Channel5 번호                         
        public string Ch5_ChContactSts { get; set; }                             // Channel5 상태  
        public string Ch5_ContactResponse { get; set; }                             // Channel5 Error
        public short Ch6_ChNum { get; set; }                              // Channel6 번호                         
        public string Ch6_ChContactSts { get; set; }                             // Channel6 상태  
        public string Ch6_ContactResponse { get; set; }                             // Channel6 Error
        public short Ch7_ChNum { get; set; }                              // Channel7 번호                         
        public string Ch7_ChContactSts { get; set; }                             // Channel7 상태  
        public string Ch7_ContactResponse { get; set; }                             // Channel7 Error
        public short Ch8_ChNum { get; set; }                              // Channel8 번호                         
        public string Ch8_ChContactSts { get; set; }                             // Channel8 상태  
        public string Ch8_ContactResponse { get; set; }
        
        public DateTime InsertedDate { get; set; }
    }

    public class Master16ContactModel
    {
        [Key]
        public long CurCh16ContactKey { get; set; }
        public long MasterKey { get; set; }
        public string MasterId { get; set; }                             // Master Id

        public short Ch1_ChNum { get; set; }                              // Channel1 번호                         
        public string Ch1_ChContactSts { get; set; }                      // Channel1 상태  
        public string Ch1_ContactResponse { get; set; }                   // Channel1 Error
        public short Ch2_ChNum { get; set; }                              // Channel2 번호                         
        public string Ch2_ChContactSts { get; set; }                      // Channel2 상태  
        public string Ch2_ContactResponse { get; set; }                   // Channel2 Error
        public short Ch3_ChNum { get; set; }                              // Channel3 번호                         
        public string Ch3_ChContactSts { get; set; }                      // Channel3 상태  
        public string Ch3_ContactResponse { get; set; }                   // Channel3 Error
        public short Ch4_ChNum { get; set; }                              // Channel4 번호                         
        public string Ch4_ChContactSts { get; set; }                      // Channel4 상태  
        public string Ch4_ContactResponse { get; set; }                   // Channel4 Error
        public short Ch5_ChNum { get; set; }                              // Channel5 번호                         
        public string Ch5_ChContactSts { get; set; }                      // Channel5 상태  
        public string Ch5_ContactResponse { get; set; }                   // Channel5 Error
        public short Ch6_ChNum { get; set; }                              // Channel6 번호                         
        public string Ch6_ChContactSts { get; set; }                      // Channel6 상태  
        public string Ch6_ContactResponse { get; set; }                   // Channel6 Error
        public short Ch7_ChNum { get; set; }                              // Channel7 번호                         
        public string Ch7_ChContactSts { get; set; }                      // Channel7 상태  
        public string Ch7_ContactResponse { get; set; }                   // Channel7 Error
        public short Ch8_ChNum { get; set; }                              // Channel8 번호                         
        public string Ch8_ChContactSts { get; set; }                      // Channel8 상태  
        public string Ch8_ContactResponse { get; set; }
        public short Ch9_ChNum { get; set; }                              // Channel9 번호                         
        public string Ch9_ChContactSts { get; set; }                      // Channel9 상태  
        public string Ch9_ContactResponse { get; set; }                   // Channel9 Error
        public short Ch10_ChNum { get; set; }                             // Channel10 번호                         
        public string Ch10_ChContactSts { get; set; }                     // Channel10 상태  
        public string Ch10_ContactResponse { get; set; }                  // Channel10 Error
        public short Ch11_ChNum { get; set; }                             // Channel11 번호                         
        public string Ch11_ChContactSts { get; set; }                     // Channel11 상태  
        public string Ch11_ContactResponse { get; set; }                  // Channel11 Error
        public short Ch12_ChNum { get; set; }                             // Channel12 번호                         
        public string Ch12_ChContactSts { get; set; }                     // Channel12 상태  
        public string Ch12_ContactResponse { get; set; }                  // Channel12 Error
        public short Ch13_ChNum { get; set; }                             // Channel13 번호                         
        public string Ch13_ChContactSts { get; set; }                     // Channel13 상태  
        public string Ch13_ContactResponse { get; set; }                  // Channel13 Error
        public short Ch14_ChNum { get; set; }                             // Channel14 번호                         
        public string Ch14_ChContactSts { get; set; }                     // Channel14 상태  
        public string Ch14_ContactResponse { get; set; }                  // Channel14 Error
        public short Ch15_ChNum { get; set; }                             // Channel15 번호                         
        public string Ch15_ChContactSts { get; set; }                     // Channel15 상태  
        public string Ch15_ContactResponse { get; set; }                  // Channel15 Error
        public short Ch16_ChNum { get; set; }                             // Channel16 번호                         
        public string Ch16_ChContactSts { get; set; }                     // Channel16 상태  
        public string Ch16_ContactResponse { get; set; }

        public DateTime InsertedDate { get; set; }
    }

    public class Master36ContactModel
    {
        [Key]
        public long CurCh36ContactKey { get; set; }
        public long MasterKey { get; set; }
        public string MasterId { get; set; }                             // Master Id

        public short Ch1_ChNum { get; set; }                              // Channel1 번호                         
        public string Ch1_ChContactSts { get; set; }                      // Channel1 상태  
        public string Ch1_ContactResponse { get; set; }                   // Channel1 Error
        public short Ch2_ChNum { get; set; }                              // Channel2 번호                         
        public string Ch2_ChContactSts { get; set; }                      // Channel2 상태  
        public string Ch2_ContactResponse { get; set; }                   // Channel2 Error
        public short Ch3_ChNum { get; set; }                              // Channel3 번호                         
        public string Ch3_ChContactSts { get; set; }                      // Channel3 상태  
        public string Ch3_ContactResponse { get; set; }                   // Channel3 Error
        public short Ch4_ChNum { get; set; }                              // Channel4 번호                         
        public string Ch4_ChContactSts { get; set; }                      // Channel4 상태  
        public string Ch4_ContactResponse { get; set; }                   // Channel4 Error
        public short Ch5_ChNum { get; set; }                              // Channel5 번호                         
        public string Ch5_ChContactSts { get; set; }                      // Channel5 상태  
        public string Ch5_ContactResponse { get; set; }                   // Channel5 Error
        public short Ch6_ChNum { get; set; }                              // Channel6 번호                         
        public string Ch6_ChContactSts { get; set; }                      // Channel6 상태  
        public string Ch6_ContactResponse { get; set; }                   // Channel6 Error
        public short Ch7_ChNum { get; set; }                              // Channel7 번호                         
        public string Ch7_ChContactSts { get; set; }                      // Channel7 상태  
        public string Ch7_ContactResponse { get; set; }                   // Channel7 Error
        public short Ch8_ChNum { get; set; }                              // Channel8 번호                         
        public string Ch8_ChContactSts { get; set; }                      // Channel8 상태  
        public string Ch8_ContactResponse { get; set; }
        public short Ch9_ChNum { get; set; }                              // Channel9 번호                         
        public string Ch9_ChContactSts { get; set; }                      // Channel9 상태  
        public string Ch9_ContactResponse { get; set; }                   // Channel9 Error
        public short Ch10_ChNum { get; set; }                             // Channel10 번호                         
        public string Ch10_ChContactSts { get; set; }                     // Channel10 상태  
        public string Ch10_ContactResponse { get; set; }                  // Channel10 Error
        public short Ch11_ChNum { get; set; }                             // Channel11 번호                         
        public string Ch11_ChContactSts { get; set; }                     // Channel11 상태  
        public string Ch11_ContactResponse { get; set; }                  // Channel11 Error
        public short Ch12_ChNum { get; set; }                             // Channel12 번호                         
        public string Ch12_ChContactSts { get; set; }                     // Channel12 상태  
        public string Ch12_ContactResponse { get; set; }                  // Channel12 Error
        public short Ch13_ChNum { get; set; }                             // Channel13 번호                         
        public string Ch13_ChContactSts { get; set; }                     // Channel13 상태  
        public string Ch13_ContactResponse { get; set; }                  // Channel13 Error
        public short Ch14_ChNum { get; set; }                             // Channel14 번호                         
        public string Ch14_ChContactSts { get; set; }                     // Channel14 상태  
        public string Ch14_ContactResponse { get; set; }                  // Channel14 Error
        public short Ch15_ChNum { get; set; }                             // Channel15 번호                         
        public string Ch15_ChContactSts { get; set; }                     // Channel15 상태  
        public string Ch15_ContactResponse { get; set; }                  // Channel15 Error
        public short Ch16_ChNum { get; set; }                             // Channel16 번호                         
        public string Ch16_ChContactSts { get; set; }                     // Channel16 상태  
        public string Ch16_ContactResponse { get; set; }
        public short Ch17_ChNum { get; set; }                              // Channel17 번호                         
        public string Ch17_ChContactSts { get; set; }                      // Channel17 상태  
        public string Ch17_ContactResponse { get; set; }                   // Channel17 Error
        public short Ch18_ChNum { get; set; }                              // Channel18 번호                         
        public string Ch18_ChContactSts { get; set; }                      // Channel18 상태  
        public string Ch18_ContactResponse { get; set; }                   // Channel18 Error
        public short Ch19_ChNum { get; set; }                              // Channel19 번호                         
        public string Ch19_ChContactSts { get; set; }                      // Channel19 상태  
        public string Ch19_ContactResponse { get; set; }                   // Channel19 Error
        public short Ch20_ChNum { get; set; }                              // Channel20 번호                         
        public string Ch20_ChContactSts { get; set; }                      // Channel20 상태  
        public string Ch20_ContactResponse { get; set; }                   // Channel20 Error
        public short Ch21_ChNum { get; set; }                              // Channel21 번호                         
        public string Ch21_ChContactSts { get; set; }                      // Channel21 상태  
        public string Ch21_ContactResponse { get; set; }                   // Channel21 Error
        public short Ch22_ChNum { get; set; }                              // Channel22 번호                         
        public string Ch22_ChContactSts { get; set; }                      // Channel22 상태  
        public string Ch22_ContactResponse { get; set; }                   // Channel22 Error
        public short Ch23_ChNum { get; set; }                              // Channel23 번호                         
        public string Ch23_ChContactSts { get; set; }                      // Channel23 상태  
        public string Ch23_ContactResponse { get; set; }                   // Channel23 Error
        public short Ch24_ChNum { get; set; }                              // Channel24 번호                         
        public string Ch24_ChContactSts { get; set; }                      // Channel24 상태  
        public string Ch24_ContactResponse { get; set; }
        public short Ch25_ChNum { get; set; }                              // Channe25 번호                         
        public string Ch25_ChContactSts { get; set; }                      // Channe25 상태  
        public string Ch25_ContactResponse { get; set; }                   // Channe25 Error
        public short Ch26_ChNum { get; set; }                             // Channel26 번호                         
        public string Ch26_ChContactSts { get; set; }                     // Channel26 상태  
        public string Ch26_ContactResponse { get; set; }                  // Channel26 Error
        public short Ch27_ChNum { get; set; }                             // Channel27 번호                         
        public string Ch27_ChContactSts { get; set; }                     // Channel27 상태  
        public string Ch27_ContactResponse { get; set; }                  // Channel27 Error
        public short Ch28_ChNum { get; set; }                             // Channel28 번호                         
        public string Ch28_ChContactSts { get; set; }                     // Channel28 상태  
        public string Ch28_ContactResponse { get; set; }                  // Channel28 Error
        public short Ch29_ChNum { get; set; }                             // Channel29 번호                         
        public string Ch29_ChContactSts { get; set; }                     // Channel29 상태  
        public string Ch29_ContactResponse { get; set; }                  // Channel29 Error
        public short Ch30_ChNum { get; set; }                             // Channel30 번호                         
        public string Ch30_ChContactSts { get; set; }                     // Channel30 상태  
        public string Ch30_ContactResponse { get; set; }                  // Channel30 Error
        public short Ch31_ChNum { get; set; }                             // Channel31 번호                         
        public string Ch31_ChContactSts { get; set; }                     // Channel31 상태  
        public string Ch31_ContactResponse { get; set; }                  // Channel31 Error
        public short Ch32_ChNum { get; set; }                             // Channel32 번호                         
        public string Ch32_ChContactSts { get; set; }                     // Channel32 상태  
        public string Ch32_ContactResponse { get; set; }
        public short Ch33_ChNum { get; set; }                             // Channel33 번호 
        public string Ch33_ChContactSts { get; set; }                     // Channel33 상태  
        public string Ch33_ContactResponse { get; set; }                  // Channel33 Error
        public short Ch34_ChNum { get; set; }                             // Channel34 번호                         
        public string Ch34_ChContactSts { get; set; }                     // Channel34 상태  
        public string Ch34_ContactResponse { get; set; }                  // Channel34 Error
        public short Ch35_ChNum { get; set; }                             // Channel35 번호                         
        public string Ch35_ChContactSts { get; set; }                     // Channel35 상태  
        public string Ch35_ContactResponse { get; set; }                  // Channel35 Error
        public short Ch36_ChNum { get; set; }                             // Channel36 번호                         
        public string Ch36_ChContactSts { get; set; }                     // Channel36 상태  
        public string Ch36_ContactResponse { get; set; }

        public DateTime InsertedDate { get; set; }
    }


    public class Master72ContactModel
    {
        [Key]
        public long CurCh72ContactKey { get; set; }
        public long MasterKey { get; set; }
        public string MasterId { get; set; }                             // Master Id

        public short Ch1_ChNum { get; set; }                              // Channel1 번호                         
        public string Ch1_ChContactSts { get; set; }                      // Channel1 상태  
        public string Ch1_ContactResponse { get; set; }                   // Channel1 Error
        public short Ch2_ChNum { get; set; }                              // Channel2 번호                         
        public string Ch2_ChContactSts { get; set; }                      // Channel2 상태  
        public string Ch2_ContactResponse { get; set; }                   // Channel2 Error
        public short Ch3_ChNum { get; set; }                              // Channel3 번호                         
        public string Ch3_ChContactSts { get; set; }                      // Channel3 상태  
        public string Ch3_ContactResponse { get; set; }                   // Channel3 Error
        public short Ch4_ChNum { get; set; }                              // Channel4 번호                         
        public string Ch4_ChContactSts { get; set; }                      // Channel4 상태  
        public string Ch4_ContactResponse { get; set; }                   // Channel4 Error
        public short Ch5_ChNum { get; set; }                              // Channel5 번호                         
        public string Ch5_ChContactSts { get; set; }                      // Channel5 상태  
        public string Ch5_ContactResponse { get; set; }                   // Channel5 Error
        public short Ch6_ChNum { get; set; }                              // Channel6 번호                         
        public string Ch6_ChContactSts { get; set; }                      // Channel6 상태  
        public string Ch6_ContactResponse { get; set; }                   // Channel6 Error
        public short Ch7_ChNum { get; set; }                              // Channel7 번호                         
        public string Ch7_ChContactSts { get; set; }                      // Channel7 상태  
        public string Ch7_ContactResponse { get; set; }                   // Channel7 Error
        public short Ch8_ChNum { get; set; }                              // Channel8 번호                         
        public string Ch8_ChContactSts { get; set; }                      // Channel8 상태  
        public string Ch8_ContactResponse { get; set; }
        public short Ch9_ChNum { get; set; }                              // Channel9 번호                         
        public string Ch9_ChContactSts { get; set; }                      // Channel9 상태  
        public string Ch9_ContactResponse { get; set; }                   // Channel9 Error
        public short Ch10_ChNum { get; set; }                             // Channel10 번호                         
        public string Ch10_ChContactSts { get; set; }                     // Channel10 상태  
        public string Ch10_ContactResponse { get; set; }                  // Channel10 Error
        public short Ch11_ChNum { get; set; }                             // Channel11 번호                         
        public string Ch11_ChContactSts { get; set; }                     // Channel11 상태  
        public string Ch11_ContactResponse { get; set; }                  // Channel11 Error
        public short Ch12_ChNum { get; set; }                             // Channel12 번호                         
        public string Ch12_ChContactSts { get; set; }                     // Channel12 상태  
        public string Ch12_ContactResponse { get; set; }                  // Channel12 Error
        public short Ch13_ChNum { get; set; }                             // Channel13 번호                         
        public string Ch13_ChContactSts { get; set; }                     // Channel13 상태  
        public string Ch13_ContactResponse { get; set; }                  // Channel13 Error
        public short Ch14_ChNum { get; set; }                             // Channel14 번호                         
        public string Ch14_ChContactSts { get; set; }                     // Channel14 상태  
        public string Ch14_ContactResponse { get; set; }                  // Channel14 Error
        public short Ch15_ChNum { get; set; }                             // Channel15 번호                         
        public string Ch15_ChContactSts { get; set; }                     // Channel15 상태  
        public string Ch15_ContactResponse { get; set; }                  // Channel15 Error
        public short Ch16_ChNum { get; set; }                             // Channel16 번호                         
        public string Ch16_ChContactSts { get; set; }                     // Channel16 상태  
        public string Ch16_ContactResponse { get; set; }
        public short Ch17_ChNum { get; set; }                              // Channel17 번호                         
        public string Ch17_ChContactSts { get; set; }                      // Channel17 상태  
        public string Ch17_ContactResponse { get; set; }                   // Channel17 Error
        public short Ch18_ChNum { get; set; }                              // Channel18 번호                         
        public string Ch18_ChContactSts { get; set; }                      // Channel18 상태  
        public string Ch18_ContactResponse { get; set; }                   // Channel18 Error
        public short Ch19_ChNum { get; set; }                              // Channel19 번호                         
        public string Ch19_ChContactSts { get; set; }                      // Channel19 상태  
        public string Ch19_ContactResponse { get; set; }                   // Channel19 Error
        public short Ch20_ChNum { get; set; }                              // Channel20 번호                         
        public string Ch20_ChContactSts { get; set; }                      // Channel20 상태  
        public string Ch20_ContactResponse { get; set; }                   // Channel20 Error
        public short Ch21_ChNum { get; set; }                              // Channel21 번호                         
        public string Ch21_ChContactSts { get; set; }                      // Channel21 상태  
        public string Ch21_ContactResponse { get; set; }                   // Channel21 Error
        public short Ch22_ChNum { get; set; }                              // Channel22 번호                         
        public string Ch22_ChContactSts { get; set; }                      // Channel22 상태  
        public string Ch22_ContactResponse { get; set; }                   // Channel22 Error
        public short Ch23_ChNum { get; set; }                              // Channel23 번호                         
        public string Ch23_ChContactSts { get; set; }                      // Channel23 상태  
        public string Ch23_ContactResponse { get; set; }                   // Channel23 Error
        public short Ch24_ChNum { get; set; }                              // Channel24 번호                         
        public string Ch24_ChContactSts { get; set; }                      // Channel24 상태  
        public string Ch24_ContactResponse { get; set; }
        public short Ch25_ChNum { get; set; }                              // Channe25 번호                         
        public string Ch25_ChContactSts { get; set; }                      // Channe25 상태  
        public string Ch25_ContactResponse { get; set; }                   // Channe25 Error
        public short Ch26_ChNum { get; set; }                             // Channel26 번호                         
        public string Ch26_ChContactSts { get; set; }                     // Channel26 상태  
        public string Ch26_ContactResponse { get; set; }                  // Channel26 Error
        public short Ch27_ChNum { get; set; }                             // Channel27 번호                         
        public string Ch27_ChContactSts { get; set; }                     // Channel27 상태  
        public string Ch27_ContactResponse { get; set; }                  // Channel27 Error
        public short Ch28_ChNum { get; set; }                             // Channel28 번호                         
        public string Ch28_ChContactSts { get; set; }                     // Channel28 상태  
        public string Ch28_ContactResponse { get; set; }                  // Channel28 Error
        public short Ch29_ChNum { get; set; }                             // Channel29 번호                         
        public string Ch29_ChContactSts { get; set; }                     // Channel29 상태  
        public string Ch29_ContactResponse { get; set; }                  // Channel29 Error
        public short Ch30_ChNum { get; set; }                             // Channel30 번호                         
        public string Ch30_ChContactSts { get; set; }                     // Channel30 상태  
        public string Ch30_ContactResponse { get; set; }                  // Channel30 Error
        public short Ch31_ChNum { get; set; }                             // Channel31 번호                         
        public string Ch31_ChContactSts { get; set; }                     // Channel31 상태  
        public string Ch31_ContactResponse { get; set; }                  // Channel31 Error
        public short Ch32_ChNum { get; set; }                             // Channel32 번호                         
        public string Ch32_ChContactSts { get; set; }                     // Channel32 상태  
        public string Ch32_ContactResponse { get; set; }
        public short Ch33_ChNum { get; set; }                             // Channel33 번호 
        public string Ch33_ChContactSts { get; set; }                     // Channel33 상태  
        public string Ch33_ContactResponse { get; set; }                  // Channel33 Error
        public short Ch34_ChNum { get; set; }                             // Channel34 번호                         
        public string Ch34_ChContactSts { get; set; }                     // Channel34 상태  
        public string Ch34_ContactResponse { get; set; }                  // Channel34 Error
        public short Ch35_ChNum { get; set; }                             // Channel35 번호                         
        public string Ch35_ChContactSts { get; set; }                     // Channel35 상태  
        public string Ch35_ContactResponse { get; set; }                  // Channel35 Error
        public short Ch36_ChNum { get; set; }                             // Channel36 번호                         
        public string Ch36_ChContactSts { get; set; }                     // Channel36 상태  
        public string Ch36_ContactResponse { get; set; }
        public short Ch37_ChNum { get; set; }                              // Channel37 번호                         
        public string Ch37_ChContactSts { get; set; }                      // Channel37 상태  
        public string Ch37_ContactResponse { get; set; }                   // Channel37 Error
        public short Ch38_ChNum { get; set; }                              // Channel38 번호                         
        public string Ch38_ChContactSts { get; set; }                      // Channel38 상태  
        public string Ch38_ContactResponse { get; set; }                   // Channel38 Error
        public short Ch39_ChNum { get; set; }                              // Channel39 번호                         
        public string Ch39_ChContactSts { get; set; }                      // Channel39 상태  
        public string Ch39_ContactResponse { get; set; }                   // Channel39 Error
        public short Ch40_ChNum { get; set; }                              // Channel40 번호                         
        public string Ch40_ChContactSts { get; set; }                      // Channel40 상태  
        public string Ch40_ContactResponse { get; set; }                   // Channel40 Error
        public short Ch41_ChNum { get; set; }                              // Channel41 번호                         
        public string Ch41_ChContactSts { get; set; }                      // Channel41 상태  
        public string Ch41_ContactResponse { get; set; }                   // Channel41 Error
        public short Ch42_ChNum { get; set; }                              // Channel42 번호                         
        public string Ch42_ChContactSts { get; set; }                      // Channel42 상태  
        public string Ch42_ContactResponse { get; set; }                   // Channel42 Error
        public short Ch43_ChNum { get; set; }                              // Channel43 번호                         
        public string Ch43_ChContactSts { get; set; }                      // Channel43 상태  
        public string Ch43_ContactResponse { get; set; }                   // Channel43 Error
        public short Ch44_ChNum { get; set; }                              // Channel44 번호                         
        public string Ch44_ChContactSts { get; set; }                      // Channel44 상태  
        public string Ch44_ContactResponse { get; set; }
        public short Ch45_ChNum { get; set; }                              // Channel45 번호                         
        public string Ch45_ChContactSts { get; set; }                      // Channel45 상태  
        public string Ch45_ContactResponse { get; set; }                   // Channel45 Error
        public short Ch46_ChNum { get; set; }                             // Channel46 번호                         
        public string Ch46_ChContactSts { get; set; }                     // Channel46 상태  
        public string Ch46_ContactResponse { get; set; }                  // Channel46 Error
        public short Ch47_ChNum { get; set; }                             // Channel47 번호                         
        public string Ch47_ChContactSts { get; set; }                     // Channel47 상태  
        public string Ch47_ContactResponse { get; set; }                  // Channel47 Error
        public short Ch48_ChNum { get; set; }                             // Channel48 번호                         
        public string Ch48_ChContactSts { get; set; }                     // Channel48 상태  
        public string Ch48_ContactResponse { get; set; }                  // Channel48 Error
        public short Ch49_ChNum { get; set; }                             // Channel49 번호                         
        public string Ch49_ChContactSts { get; set; }                     // Channel49 상태  
        public string Ch49_ContactResponse { get; set; }                  // Channel49 Error
        public short Ch50_ChNum { get; set; }                             // Channel50 번호                         
        public string Ch50_ChContactSts { get; set; }                     // Channel50 상태  
        public string Ch50_ContactResponse { get; set; }                  // Channel50 Error
        public short Ch51_ChNum { get; set; }                             // Channel51 번호                         
        public string Ch51_ChContactSts { get; set; }                     // Channel51 상태  
        public string Ch51_ContactResponse { get; set; }                  // Channel51 Error
        public short Ch52_ChNum { get; set; }                             // Channel52 번호                         
        public string Ch52_ChContactSts { get; set; }                     // Channel52 상태  
        public string Ch52_ContactResponse { get; set; }
        public short Ch53_ChNum { get; set; }                              // Channel53 번호                         
        public string Ch53_ChContactSts { get; set; }                      // Channel53 상태  
        public string Ch53_ContactResponse { get; set; }                   // Channel53 Error
        public short Ch54_ChNum { get; set; }                              // Channel54 번호                         
        public string Ch54_ChContactSts { get; set; }                      // Channel54 상태  
        public string Ch54_ContactResponse { get; set; }                   // Channel54 Error
        public short Ch55_ChNum { get; set; }                              // Channel55 번호                         
        public string Ch55_ChContactSts { get; set; }                      // Channel55 상태  
        public string Ch55_ContactResponse { get; set; }                   // Channel55 Error
        public short Ch56_ChNum { get; set; }                              // Channel56 번호                         
        public string Ch56_ChContactSts { get; set; }                      // Channel56 상태  
        public string Ch56_ContactResponse { get; set; }                   // Channel56 Error
        public short Ch57_ChNum { get; set; }                              // Channel57 번호                         
        public string Ch57_ChContactSts { get; set; }                      // Channel57 상태  
        public string Ch57_ContactResponse { get; set; }                   // Channel57 Error
        public short Ch58_ChNum { get; set; }                              // Channel58 번호                         
        public string Ch58_ChContactSts { get; set; }                      // Channel58 상태  
        public string Ch58_ContactResponse { get; set; }                   // Channel58 Error
        public short Ch59_ChNum { get; set; }                              // Channel59 번호                         
        public string Ch59_ChContactSts { get; set; }                      // Channel59 상태  
        public string Ch59_ContactResponse { get; set; }                   // Channel59 Error
        public short Ch60_ChNum { get; set; }                              // Channel60 번호                         
        public string Ch60_ChContactSts { get; set; }                      // Channel60 상태  
        public string Ch60_ContactResponse { get; set; }
        public short Ch61_ChNum { get; set; }                              // Channel61 번호                         
        public string Ch61_ChContactSts { get; set; }                      // Channel61 상태  
        public string Ch61_ContactResponse { get; set; }                   // Channel61 Error
        public short Ch62_ChNum { get; set; }                             // Channel62 번호                         
        public string Ch62_ChContactSts { get; set; }                     // Channel62 상태  
        public string Ch62_ContactResponse { get; set; }                  // Channel62 Error
        public short Ch63_ChNum { get; set; }                             // Channel63 번호                         
        public string Ch63_ChContactSts { get; set; }                     // Channel63 상태  
        public string Ch63_ContactResponse { get; set; }                  // Channel63 Error
        public short Ch64_ChNum { get; set; }                             // Channel64 번호                         
        public string Ch64_ChContactSts { get; set; }                     // Channel64 상태  
        public string Ch64_ContactResponse { get; set; }                  // Channel64 Error
        public short Ch65_ChNum { get; set; }                             // Channel65 번호                         
        public string Ch65_ChContactSts { get; set; }                     // Channel65 상태  
        public string Ch65_ContactResponse { get; set; }                  // Channel65 Error
        public short Ch66_ChNum { get; set; }                             // Channel66 번호                         
        public string Ch66_ChContactSts { get; set; }                     // Channel66 상태  
        public string Ch66_ContactResponse { get; set; }                  // Channel66 Error
        public short Ch67_ChNum { get; set; }                             // Channel67 번호                         
        public string Ch67_ChContactSts { get; set; }                     // Channel67 상태  
        public string Ch67_ContactResponse { get; set; }                  // Channel67 Error
        public short Ch68_ChNum { get; set; }                             // Channel68 번호                         
        public string Ch68_ChContactSts { get; set; }                     // Channel68 상태  
        public string Ch68_ContactResponse { get; set; }
        public short Ch69_ChNum { get; set; }                             // Channel69 번호 
        public string Ch69_ChContactSts { get; set; }                     // Channel69 상태  
        public string Ch69_ContactResponse { get; set; }                  // Channel69 Error
        public short Ch70_ChNum { get; set; }                             // Channel70 번호                         
        public string Ch70_ChContactSts { get; set; }                     // Channel70 상태  
        public string Ch70_ContactResponse { get; set; }                  // Channel70 Error
        public short Ch71_ChNum { get; set; }                             // Channel71 번호                         
        public string Ch71_ChContactSts { get; set; }                     // Channel71 상태  
        public string Ch71_ContactResponse { get; set; }                  // Channel71 Error
        public short Ch72_ChNum { get; set; }                             // Channel72 번호                         
        public string Ch72_ChContactSts { get; set; }                     // Channel72 상태  
        public string Ch72_ContactResponse { get; set; }

        public DateTime InsertedDate { get; set; }
    }
}
