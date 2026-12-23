using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Monitor.Core.DataModels
{
    // 20220721 by HJLEE for Box Status DB (Recipe Step별)

    public class BoxStatusInfoModel
    {
        [Key]
        public long BoxStatusInfoKey { get; set; }
        public long BoxKey { get; set; }

        public string MasterId { get; set; }                                // Master Id
        
        public string LocationBox { get; set; }

        public short Total_Step_No { get; set; }                            // 전체 step 번호                         
        
        public string Step1_OpMode { get; set; }                            // Step1의 동작 Mode (CC Charging)
        public string Step1_ModeStep { get; set; }                          // Step1의 Mode + StepNo (CC-01)
        public string Step1_StartTime { get; set; }                       // Step1의 Operation Start Time
        public DateTime Step1_EndTime { get; set; }                         // Step1의 Operation End Time
        public string Step1_Current_ProcessingTime { get; set; }            // Step1의 Operation Processing Time

        public string Step2_OpMode { get; set; }                            // Step2의 동작 Mode
        public string Step2_ModeStep { get; set; }                          // Step1의 Mode + StepNo (CC-01)
        public DateTime Step2_StartTime { get; set; }                       // Step2의 Operation Start Time
        public DateTime Step2_EndTime { get; set; }                         // Step2의 Operation End Time
        public string Step2_Current_ProcessingTime { get; set; }            // Step2의 Operation Processing Time

        public string Step3_OpMode { get; set; }                            // Step3의 동작 Mode
        public string Step3_ModeStep { get; set; }                          // Step3의 Mode + StepNo (CC-01)
        public DateTime Step3_StartTime { get; set; }                       // Step3의 Operation Start Time
        public DateTime Step3_EndTime { get; set; }                         // Step3의 Operation End Time
        public string Step3_Current_ProcessingTime { get; set; }            // Step3의 Operation Processing Time

        public string Step4_OpMode { get; set; }                            // Step4의 동작 Mode
        public string Step4_ModeStep { get; set; }                          // Step4의 Mode + StepNo (CC-01)
        public DateTime Step4_StartTime { get; set; }                       // Step4의 Operation Start Time
        public DateTime Step4_EndTime { get; set; }                         // Step4의 Operation End Time
        public string Step4_Current_ProcessingTime { get; set; }            // Step4의 Operation Processing Time

        public string Step5_OpMode { get; set; }                            // Step5의 동작 Mode
        public string Step5_ModeStep { get; set; }                          // Step5의 Mode + StepNo (CC-01)
        public DateTime Step5_StartTime { get; set; }                       // Step5의 Operation Start Time
        public DateTime Step5_EndTime { get; set; }                         // Step5의 Operation End Time
        public string Step5_Current_ProcessingTime { get; set; }            // Step5의 Operation Processing Time

        public string Step6_OpMode { get; set; }                            // Step6의 동작 Mode
        public string Step6_ModeStep { get; set; }                          // Step6의 Mode + StepNo (CC-01)
        public DateTime Step6_StartTime { get; set; }                       // Step6의 Operation Start Time
        public DateTime Step6_EndTime { get; set; }                         // Step6의 Operation End Time
        public string Step6_Current_ProcessingTime { get; set; }            // Step6의 Operation Processing Time

        public string Step7_OpMode { get; set; }                            // Step7의 동작 Mode
        public string Step7_ModeStep { get; set; }                          // Step7의 Mode + StepNo (CC-01)
        public DateTime Step7_StartTime { get; set; }                       // Step7의 Operation Start Time
        public DateTime Step7_EndTime { get; set; }                         // Step7의 Operation End Time
        public string Step7_Current_ProcessingTime { get; set; }            // Step7의 Operation Processing Time

        public string Step8_OpMode { get; set; }                            // Step8의 동작 Mode
        public string Step8_ModeStep { get; set; }                          // Step8의 Mode + StepNo (CC-01)
        public DateTime Step8_StartTime { get; set; }                       // Step8의 Operation Start Time
        public DateTime Step8_EndTime { get; set; }                         // Step8의 Operation End Time
        public string Step8_Current_ProcessingTime { get; set; }            // Step8의 Operation Processing Time

        public string Step9_OpMode { get; set; }                            // Step9의 동작 Mode
        public string Step9_ModeStep { get; set; }                          // Step9의 Mode + StepNo (CC-01)
        public DateTime Step9_StartTime { get; set; }                       // Step9의 Operation Start Time
        public DateTime Step9_EndTime { get; set; }                         // Step9의 Operation End Time
        public string Step9_Current_ProcessingTime { get; set; }            // Step9의 Operation Processing Time

        public string Step10_OpMode { get; set; }                            // Step10의 동작 Mode
        public string Step10_ModeStep { get; set; }                          // Step10의 Mode + StepNo (CC-01)
        public DateTime Step10_StartTime { get; set; }                       // Step10의 Operation Start Time
        public DateTime Step10_EndTime { get; set; }                         // Step10의 Operation End Time
        public string Step10_Current_ProcessingTime { get; set; }            // Step10의 Operation Processing Time

        public DateTime Total_StartTime { get; set; }                       // Step10의 Operation Start Time
        public DateTime Total_EndTime { get; set; }                         // Step10의 Operation End Time
        public string Total_Current_ProcessingTime { get; set; }            // Step10의 Operation Processing Time

    }

}
