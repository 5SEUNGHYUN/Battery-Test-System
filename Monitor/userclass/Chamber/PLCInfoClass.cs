using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Monitor.userclass.PLCAddressMapClass;

namespace Monitor.userclass.Chamber
{
    public class PLCInfoClass
    {
        private bool data_recv = false;
        public bool PLC_Data_recv
        {
            get
            {
                return data_recv;
            }
            set
            {
                data_recv = value;
            }
        }

        public RegConnect PLC_Connect = new RegConnect();
        public RegInput PLC_Input = new RegInput();
        public RegOutput PLC_Output = new RegOutput();
        public RegInterlock PLC_Interlock = new RegInterlock();

        public RegServoValve_Bit PLC_Servo_Valve_Bit = new RegServoValve_Bit();
        public RegServoValve_Value PLC_Servo_Valve_Value = new RegServoValve_Value();
        public RegWaterCooling PLC_WaterCooling = new RegWaterCooling();
        public RegPREMotorDrive_Bit PLC_Motor_Drive_Bit = new RegPREMotorDrive_Bit();
        public RegPREMotorDrive_Value PLC_Motor_Drive_Value = new RegPREMotorDrive_Value();
        public RegPREMotorDriveRead_Bit PLC_Motor_Drive_Read_Bit = new RegPREMotorDriveRead_Bit();
        public RegMotorDriveRead_Value PLC_Motor_Drive_Read_Value = new RegMotorDriveRead_Value();
        public RegPRESetting_Bit PLC_Setting_Bit = new RegPRESetting_Bit();
        public RegSetting_Value PLC_Setting_Value = new RegSetting_Value();
        public RegIP_Status PLC_IP_Status = new RegIP_Status();
        public RegPREIPChange_Bit PLC_IP_Change_Bit = new RegPREIPChange_Bit();
        public RegIPChange_Value PLC_IP_Change_Value = new RegIPChange_Value();
        public RegAlarm PLC_Alarm = new RegAlarm();
        public RegFeedbackData PLC_Feedback_Data = new RegFeedbackData();

        public RegDMCOutput DMC_Output = new RegDMCOutput();
        public RegDMCInterlock DMC_Interlock = new RegDMCInterlock();
        public RegDMCFeedbackData DMC_Feedback_Data = new RegDMCFeedbackData();
        public RegDMCSetting_Value DMC_Setting_Value = new RegDMCSetting_Value();

        public RegMANUALInput MANUAL_Input = new RegMANUALInput();
        public RegMANUALOutput MANUAL_Output = new RegMANUALOutput();
        public RegMANUALInterlock MANUAL_Interlock = new RegMANUALInterlock();

        public RegMANUALCellStatus MANUAL_CellStatusPCS = new RegMANUALCellStatus();
        public RegMANUALCellStatus MANUAL_CellStatusPLC = new RegMANUALCellStatus();
        public RegMANUALSetting_Value MANUAL_Setting_Value = new RegMANUALSetting_Value();
    }
}
