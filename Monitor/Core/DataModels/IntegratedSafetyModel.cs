using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Monitor.Core.DataModels
{
    // 20220603 Inserted by HJLEE Safety Conditions Reference Setting

    public class IntegratedSafetyInfoModel
    {
        [Key]
        public long IntegratedSafetyInfoKey { get; set; }
        public long SafetyKey { get; set; }

        // Header 추가
        public int AbnormalCurrent { get; set; }                           // Battery Current Abnormal while Charging CC
        public string OverCurrent { get; set; }                            // OverCurrent
        public string OverVoltage { get; set; }                            // OverVoltage
        public string UnderVoltage { get; set; }                           // UnderVoltage
        public string ContVoltageDrop { get; set; }                        // Continuous Voltage Drop during Charging
        public string InstanCurrentRise { get; set; }                      // Instantaneous Current Rise in Charging CV Section
        public string ContCurrentRise { get; set; }                        // Continuous Current Rise in Charging CV Section
        public string VoltageRise { get; set; }                            // Voltage Rise After Charging is Finished
        public string VoltageInstanRise { get; set; }                      // Voltage Instantaneous Rise during Diascharge
        public string NoVoltageChange { get; set; }                        // No Voltage Change during CC Charging
        public string VoltageDeviation { get; set; }                       // Voltage Deviation between Channels during Charging
        public string CurrentGen { get; set; }                             // Current Generration after Process End
        public string ReverseInsert { get; set; }                          // Reverse Insert
        public string AbnormalTemp { get; set; }                           // Abnormal Temperature
        public string SmokeGen { get; set; }                               // Smoke Generation
        public string EmergencyStop { get; set; }                          // Emergency Stop
        public string PcScanTime { get; set; }                             // Abnormal Temperature
        public string BlackOut { get; set; }                               // BlackOut
        public string TrayAnomalyDet { get; set; }                         // Tray Orientation Anomaly Detection
        public string BatCapacityLimit { get; set; }                       // Battery Capacity Limit
        public DateTime InsertedDate { get; set; }
    }
}
