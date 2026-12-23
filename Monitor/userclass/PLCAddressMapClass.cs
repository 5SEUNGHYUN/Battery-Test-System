using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.userclass
{
    public class PLCAddressMapClass
    {

        #region PreCharge

        public struct RegConnect
        {
            public Int32 PCS_Heartbeat;
            public Int32 SBC_Heartbeat;
            public Int32 PLC_Heartbeat;
        }
        public struct RegPREInput
        {
            public bool SystemOnSw_Power;
            public bool SystemOffSw_Power;
            public bool SystemOnSw_Jig;
            public bool SystemOffSw_Jig;
            public bool MainCdaPressure;
            public bool ShutterUp;
            public bool ShutterDown;
            public bool ForkDetect;
            public bool TrayDetectIn;
            public bool TrayDetectOut;
            public bool TrayDetectWrong1;
            public bool TrayDetectWrong2;
            public bool TrayType1;
            public bool TrayType2;
            public bool TrayType3;
            public bool TrayAlignCylBwd_Inlet1;
            public bool TrayAlignCylFwd_Inlet1;
            public bool TrayAlignCylBwd_Center1;
            public bool TrayAlignCylFwd_Center1;
            public bool TrayAlignCylBwd_Inlet2;
            public bool TrayAlignCylFwd_Inlet2;
            public bool TrayAlignCylBwd_Center2;
            public bool TrayAlignCylFwd_Center2;
            public bool TrayAlignCylBwd_Outlet;
            public bool TrayAlignCylFwd_Outlet;
            public bool AutoCalCylBwd;
            public bool AutoCalCylFwd;
            public bool MainVacValveClose;
            public bool MainVacValveOpen;
            public bool VacSensorLow_Lane1;
            public bool VacSensorHigh_Lane1;
            public bool VacSensorLow_Lane2;
            public bool VacSensorHigh_Lane2;
            public bool VacSensorLow_Lane3;
            public bool VacSensorHigh_Lane3;
            public bool ServoTrayZaxisFls;
            public bool ServoTrayZaxisRls;
            public bool ServoTrayZaxisHome;
            public bool VacTrapWaterlevel;
            public bool GpsMcbOnState_Power;
            public bool GpsMcbIndicatorState_Power;
            public bool GpsRcboLEDState_Power;
            public bool GpsMcbCoolingFanState_Power;
            public bool GpsMcbPowerModuleState_Power;
            public bool GpsMcbTempCtrlState_Power;
            public bool GpsMcbInterfaceBoardState_Power;
            public bool GpsMcbCoolerFanDC24VSmpsState_Power;
            public bool UpsMcbIndicatorState_Power;
            public bool UpsRcboSoketOutletState_Power;
            public bool UpsMcbInterfaceBoardState_Power;
            public bool UpsSafetyDC24VSmpsState_Power;
            public bool WaterCoolingSmpsState_Power;
            public bool SafetySmpsState_Power;
            public bool McbWaterCoolerFan24VState_Power;
            public bool McbSafetyDC24VState_Power;
            public bool McbPLCOutputDC24VState_Power;
            public bool McbServoCtrlDC24VState_Power;
            public bool McbAmbientFanDC24VState_Power;
            public bool GpsRcboLEDState_Remote;
            public bool GpsMcbCoolingFanState_Remote;
            public bool GpsMcbTempCtrlState_Remote;
            public bool GpsMcbFanBoardDC24VSmpsState_Remote;
            public bool GpsMcbCalibrationTrayState_Remote;
            public bool GPSMcbTrayZAxisServoAmpState_Remote;
            public bool McbFanBoard24VState_Remote;
            public bool UpsRcboSocketOutletState_Remote;
            public bool GpsMcbOnState_Main;
            public bool GpsMcbRcdState_Main;
            public bool GpsMcbSpdState_Main;
            public bool GpsMcbIndicatorState_Main;
            public bool GpsRcboLedState_Main;
            public bool GpsMcbCoolingFanState_Main;
            public bool GpsMcbPowerMeterState_Main;
            public bool GpsMcbPowerMeterCtrlState_Main;
            public bool GpsMcbTempCtrlState_Main;
            public bool UpsMcbRcdState_Main;
            public bool UpsMcbSpdState_Main;
            public bool UpsMcbIndicatorState_Main;
            public bool UpsMcbHub24VSmpsState_Main;
            public bool UpsMcbGw24VSmpsState_Main;
            public bool UpsRcboSoketOutletState_Main;
            public bool HubSmpsState_Main;
            public bool GwSmpsState_Main;
            public bool HubMcbDC24VState_Main;
            public bool Gw1McbDC24VState_Main;
            public bool Gw2McbDC24VState_Main;
            public bool HubState_Main;
            public bool TempState_Power;
            public bool TempState_Remote;
            public bool TempState_Main;
            public bool DoorOpenState_Power;
            public bool DoorOpenState_Remote;
            public bool DoorOpenState_Main;
            public bool WaterCoolLeak;
            public bool EmsSw_Power;
            public bool EmsSw_Jig;
            public bool ModeLocal1_Jig;
            public bool ResetSw_Power;
            public bool ModeLocal2_Jig;
            public bool ResetSw_Jig;
            public bool MainCdaPressureOpen1;
            public bool AutoDamperOnFeedback1;
            public bool PowerOff_Power;
            public bool MainCdaPressureOpen2;
            public bool AutoDamperOnFeedback2;
            public bool SafetyDoorLockCenter;
            public bool SafetyDoorLockSide;
            public bool DoorCoolFanRun1_Power;
            public bool DoorCoolFanRun2_Power;
            public bool DoorCoolFanRun1_Remote;
            public bool DoorCoolFanRun2_Remote;
            public bool DoorCoolFanRun1_Main;
            public bool DoorCoolFanRun2_Main;
            public bool WaterCoolingInletFanRunTotal;
            public bool WaterCoolingOutletFanRunTotal;
            public bool HandHMI_Connected;
            public bool ChamberAmbientFanState;
        }

        public struct RegPRE
        {

        }


        [StructLayout(LayoutKind.Explicit)]
        public struct RegInput
        {
            [FieldOffset(0)]
            public RegMANUALInput manu;
            [FieldOffset(0)]
            public RegPREInput pre;
            [FieldOffset(0)]
            public RegDMCInput_Bit dmc;
        }

        public struct RegPREOutput
        {
            public bool ShutterCtrl;
            public bool AlignSideCtrl;
            public bool AlignFrontCtrl;
            public bool CalibrationTrayCylinderCtrl;
            public bool CalibrationTrayPowerCtrl;
            public bool MainVacuumCtrl;
            public bool VacuumLane1Ctrl;
            public bool VacuumLane2Ctrl;
            public bool VacuumLane3Ctrl;
            public bool VentLane1Ctrl;
            public bool VentLane2Ctrl;
            public bool VentLane3Ctrl;
            public bool HVInverterCtrl;
            public bool DoorCenterCtrl;
            public bool DoorSideCtrl;
            public bool DamperCtrl;
            public bool WaterCooling1Ctrl;
            public bool WaterCooling2Ctrl;
            public bool SignalTowerLamp1_Solid;
            public bool SignalTowerLamp2_Solid;
            public bool SignalTowerLamp3_Solid;
            public bool SignalTowerLamp4_Solid;
            public bool SignalTowerLamp5_Solid;
            public bool Buzzer;
            public bool ResetSwitchLamp;
            public bool SystemOffSwitchLamp;
            public bool AlarmLamp;
            public bool E_STOP;
            public bool SignalTowerLamp1_Blink;
            public bool SignalTowerLamp2_Blink;
            public bool SignalTowerLamp3_Blink;
            public bool SignalTowerLamp4_Blink;
            public bool SignalTowerLamp5_Blink;
            public bool InterLockBypass;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct RegOutput
        {
            [FieldOffset(0)]
            public RegMANUALOutput manu;
            [FieldOffset(0)]
            public RegPREOutput pre;
            [FieldOffset(0)]
            public RegDMCOutput dmc;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
        public struct RegPREInterlock
        {
            public ushort CalibrationTrayPower;
            public ushort AlignSideFWD;
            public ushort AlignSideBWD;
            public ushort VacuumLane;
            public ushort VentLane;
            public ushort AlignFrontFWD;
            public ushort AlignFrontBWD;
            public ushort CalibrationTrayCylinderFWD;
            public ushort CalibrationTrayCylinderBWD;
            public ushort ShutterOpen;
            public ushort ShutterClose;
            public ushort MainVacuumOpen;
            public ushort MainVacuumClose;
            public ushort SafetyDoor;
            public ushort DriverUp;
            public ushort DriverDown;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct RegInterlock
        {
            [FieldOffset(0)]
            public RegMANUALInterlock manu;
            [FieldOffset(0)]
            public RegPREInterlock pre;
            [FieldOffset(0)]
            public RegDMCInterlock dmc;
        }

        public struct RegServoValve_Bit
        {
            public bool ServoValveOn;
            public bool ServoValveOff;
        }

        public struct RegServoValve_Value
        {
            public float ServoValveKpa;
        }

        public struct RegWaterCooling
        {
            public float Valve;
        }

        public struct RegFeedbackData
        {
            public float VacuumLane1;
            public float VacuumLane2;
            public float VacuumLane3;
            public float ServoValve;
            public float VacuumOffset1_0_20_Feed;
            public float VacuumOffset1_21_40_Feed;
            public float VacuumOffset1_41_60_Feed;
            public float VacuumOffset1_61_80_Feed;
            public float VacuumOffset1_81_100_Feed;
            public float VacuumOffset2_0_20_Feed;
            public float VacuumOffset2_21_40_Feed;
            public float VacuumOffset2_41_60_Feed;
            public float VacuumOffset2_61_80_Feed;
            public float VacuumOffset2_81_100_Feed;
            public float VacuumOffset3_0_20_Feed;
            public float VacuumOffset3_21_40_Feed;
            public float VacuumOffset3_41_60_Feed;
            public float VacuumOffset3_61_80_Feed;
            public float VacuumOffset3_81_100_Feed;
            public float ServoValveOffset1_0_20_Feed;
            public float ServoValveOffset1_21_40_Feed;
            public float ServoValveOffset1_41_60_Feed;
            public float ServoValveOffset1_61_80_Feed;
            public float ServoValveOffset1_81_100_Feed;
        }

        public struct RegPREMotorDrive_Bit
        {
            public bool DriveCtrl;
            public bool AlarmResetOn;
            public bool AlarmResetOff;
            public bool JogOn;
            public bool JogOff;
            public bool JogDir;
            public bool MoveOn;
            public bool MoveOff;
            public bool HomeLogic;
        }

        public struct RegPREMotorDrive_Value
        {
            public float JogAccel;
            public float JogDaccel;
            public Int32 MovePosIndex;
            public float MoveAccel;
            public float MoveDaccel;
            public float Position_1;
            public float Position_2;
            public float Position_3;
            public float Position_4;
            public float Position_5;
            public float Position_6;
        }

        public struct RegPREMotorDriveRead_Bit
        {
            public bool Ready;
            public bool StandStill;
            public bool Homed;
            public bool Fault;
            public bool Position_Apply;
        }

        public struct RegMotorDriveRead_Value
        {
            public float LagDistance;
            public float CmdPosition;
            public float ActualPosition;
            public float ActualVelocity;
            public float ActualTorque;
            public float Position_1_Feed;
            public float Position_2_Feed;
            public float Position_3_Feed;
            public float Position_4_Feed;
            public float Position_5_Feed;
            public float Position_6_Feed;
        }

        public struct RegPRESetting_Bit
        {
            public bool StateChangeInProgress;
            public bool UnitModeRequested;
            public bool UnitModeChangeInProgress;
            //public bool VacuumOffset_Apply;
        }

        public struct RegSetting_Value
        {
            public float JogSpeed;
            public float MoveSpeed;
            public float VacuumOffset1_0_20_Set;
            public float VacuumOffset1_21_40_Set;
            public float VacuumOffset1_41_60_Set;
            public float VacuumOffset1_61_80_Set;
            public float VacuumOffset1_81_100_Set;
            public float VacuumOffset2_0_20_Set;
            public float VacuumOffset2_21_40_Set;
            public float VacuumOffset2_41_60_Set;
            public float VacuumOffset2_61_80_Set;
            public float VacuumOffset2_81_100_Set;
            public float VacuumOffset3_0_20_Set;
            public float VacuumOffset3_21_40_Set;
            public float VacuumOffset3_41_60_Set;
            public float VacuumOffset3_61_80_Set;
            public float VacuumOffset3_81_100_Set;
            public float ServoValveOffset1_0_20_Set;
            public float ServoValveOffset1_21_40_Set;
            public float ServoValveOffset1_41_60_Set;
            public float ServoValveOffset1_61_80_Set;
            public float ServoValveOffset1_81_100_Set;
            public Int32 UnitModeCurent;
            public Int32 StateCurrent;
            public Int32 StateRequested;
            public Int32 NozzleCount;
        }

        public struct RegIP_Status
        {
            public ushort PLC_CPU_X2_IP_1;
            public ushort PLC_CPU_X2_IP_2;
            public ushort PLC_CPU_X2_IP_3;
            public ushort PLC_CPU_X2_IP_4;
            public ushort PLC_CM1_IP_1;
            public ushort PLC_CM1_IP_2;
            public ushort PLC_CM1_IP_3;
            public ushort PLC_CM1_IP_4;
            public ushort PLC_CM1_IO1_IP_1;
            public ushort PLC_CM1_IO1_IP_2;
            public ushort PLC_CM1_IO1_IP_3;
            public ushort PLC_CM1_IO1_IP_4;
            public ushort PLC_CM1_IO2_IP_1;
            public ushort PLC_CM1_IO2_IP_2;
            public ushort PLC_CM1_IO2_IP_3;
            public ushort PLC_CM1_IO2_IP_4;
            public ushort PLC_CM1_IO3_IP_1;
            public ushort PLC_CM1_IO3_IP_2;
            public ushort PLC_CM1_IO3_IP_3;
            public ushort PLC_CM1_IO3_IP_4;
            public ushort PLC_CM1_IO4_IP_1;
            public ushort PLC_CM1_IO4_IP_2;
            public ushort PLC_CM1_IO4_IP_3;
            public ushort PLC_CM1_IO4_IP_4;
            public ushort PLC_CM1_IO5_IP_1;
            public ushort PLC_CM1_IO5_IP_2;
            public ushort PLC_CM1_IO5_IP_3;
            public ushort PLC_CM1_IO5_IP_4;
            public ushort PLC_CM1_IO6_IP_1;
            public ushort PLC_CM1_IO6_IP_2;
            public ushort PLC_CM1_IO6_IP_3;
            public ushort PLC_CM1_IO6_IP_4;
            public ushort PLC_CM1_HandHMI_IP_1;
            public ushort PLC_CM1_HandHMI_IP_2;
            public ushort PLC_CM1_HandHMI_IP_3;
            public ushort PLC_CM1_HandHMI_IP_4;
            public ushort PLC_CM2_IP_1;
            public ushort PLC_CM2_IP_2;
            public ushort PLC_CM2_IP_3;
            public ushort PLC_CM2_IP_4;
        }

        public struct RegPREIPChange_Bit
        {
            public bool SET_PLC_IP;
        }

        public struct RegIPChange_Value
        {
            public ushort SET_PLC_CPU_X2_IP_1;
            public ushort SET_PLC_CPU_X2_IP_2;
            public ushort SET_PLC_CPU_X2_IP_3;
            public ushort SET_PLC_CPU_X2_IP_4;
            public ushort SET_PLC_CM1_IP_1;
            public ushort SET_PLC_CM1_IP_2;
            public ushort SET_PLC_CM1_IP_3;
            public ushort SET_PLC_CM1_IP_4;
            public ushort SET_PLC_CM1_IO1_IP_1;
            public ushort SET_PLC_CM1_IO1_IP_2;
            public ushort SET_PLC_CM1_IO1_IP_3;
            public ushort SET_PLC_CM1_IO1_IP_4;
            public ushort SET_PLC_CM1_IO2_IP_1;
            public ushort SET_PLC_CM1_IO2_IP_2;
            public ushort SET_PLC_CM1_IO2_IP_3;
            public ushort SET_PLC_CM1_IO2_IP_4;
            public ushort SET_PLC_CM1_IO3_IP_1;
            public ushort SET_PLC_CM1_IO3_IP_2;
            public ushort SET_PLC_CM1_IO3_IP_3;
            public ushort SET_PLC_CM1_IO3_IP_4;
            public ushort SET_PLC_CM1_IO4_IP_1;
            public ushort SET_PLC_CM1_IO4_IP_2;
            public ushort SET_PLC_CM1_IO4_IP_3;
            public ushort SET_PLC_CM1_IO4_IP_4;
            public ushort SET_PLC_CM1_IO5_IP_1;
            public ushort SET_PLC_CM1_IO5_IP_2;
            public ushort SET_PLC_CM1_IO5_IP_3;
            public ushort SET_PLC_CM1_IO5_IP_4;
            public ushort SET_PLC_CM1_IO6_IP_1;
            public ushort SET_PLC_CM1_IO6_IP_2;
            public ushort SET_PLC_CM1_IO6_IP_3;
            public ushort SET_PLC_CM1_IO6_IP_4;
            public ushort SET_PLC_CM1_HandHMI_IP_1;
            public ushort SET_PLC_CM1_HandHMI_IP_2;
            public ushort SET_PLC_CM1_HandHMI_IP_3;
            public ushort SET_PLC_CM1_HandHMI_IP_4;
            public ushort SET_PLC_CM2_IP_1;
            public ushort SET_PLC_CM2_IP_2;
            public ushort SET_PLC_CM2_IP_3;
            public ushort SET_PLC_CM2_IP_4;
        }

        public struct RegAlarmData
        {
            public Int32 _Index;
            public Int32 _ID;
            public Int32 _Category;
            public Int32 _Value;
        }

        [Serializable]
        public struct RegAlarm
        {
            public Int32 AlarmCount;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 100)]
            public RegAlarmData[] Alarms;
        }

#endregion

#region DMC
        public struct RegDMCInput_Bit
        {
            public bool SystemOnSw_Power;
            public bool SystemOffSw_Power;
            public bool SystemOnSw_Jig;
            public bool SystemOffSw_Jig;
            public bool MainCdaPressure;
            public bool ShutterUp;
            public bool ShutterDown;
            public bool ForkDetect;
            public bool TrayDetectIn;
            public bool TrayDetectOut;
            public bool TrayDetectWrong1;
            public bool TrayDetectWrong2;
            public bool TrayType1;
            public bool TrayType2;
            public bool TrayType3;
            public bool TrayAlignCylBwd_Inlet1;
            public bool TrayAlignCylFwd_Inlet1;
            public bool TrayAlignCylBwd_Center1;
            public bool TrayAlignCylFwd_Center1;
            public bool TrayAlignCylBwd_Inlet2;
            public bool TrayAlignCylFwd_Inlet2;
            public bool TrayAlignCylBwd_Center2;
            public bool TrayAlignCylFwd_Center2;
            public bool TrayAlignCylBwd_Outlet;
            public bool TrayAlignCylFwd_Outlet;
            public bool SupplyYCylBwd;
            public bool SupplyYCylFwd;
            public bool SupplyZCylUp;
            public bool SupplyZCylDown;
            public bool DrainYCylBwd;
            public bool DrainYCylFwd;
            public bool MainVacValveClose;
            public bool MainVacValveOpen;
            public bool VacSensorLow_Lane1;
            public bool VacSensorHigh_Lane1;
            public bool ServoTrayXaxisFls;
            public bool ServoTrayXaxisRls;
            public bool ServoTrayXaxisHome;
            public bool GpsMcbOnState_Power;
            public bool GpsMcbIndicatorState_Power;
            public bool GpsRcboLEDState_Power;
            public bool GpsMcbCoolingFanState_Power;
            public bool GpsMcbTempCtrlState_Power;
            public bool UpsMcbIndicatorState_Power;
            public bool UpsRcboSoketOutletState_Power;
            public bool UpsSafetyDC24VSmpsState_Power;
            public bool SafetySmpsState_Power;
            public bool McbSafetyDC24VState_Power;
            public bool McbPLCOutputDC24VState_Power;
            public bool McbServoCtrlDC24VState_Power;
            public bool McbAmbientFanDC24VState_Power;
            public bool GpsRcboLEDState_Remote;
            public bool GpsMcbCoolingFanState_Remote;
            public bool GpsMcbTempCtrlState_Remote;
            public bool GpsMcbAmbientSmpsState_Remote;
            public bool GpsAmbientFanSmpsState_Remote;
            public bool GPSMcbNozzleX_AxisServoAmpState_Remote;
            public bool McbAmbientFanDC24VState_Remote;
            public bool UpsRcboSocketOutletState_Remote;
            public bool GpsMcbOnState_Main;
            public bool GpsMcbRcdState_Main;
            public bool GpsMcbSpdState_Main;
            public bool GpsMcbIndicatorState_Main;
            public bool GpsRcboLedState_Main;
            public bool GpsMcbCoolingFanState_Main;
            public bool GpsMcbPowerMeterState_Main;
            public bool GpsMcbPowerMeterCtrlState_Main;
            public bool GpsMcbTempCtrlState_Main;
            public bool UpsMcbRcdState_Main;
            public bool UpsMcbSpdState_Main;
            public bool UpsMcbIndicatorState_Main;
            public bool UpsMcbHub24VSmpsState_Main;
            public bool UpsMcbGw24VSmpsState_Main;
            public bool UpsRcboSoketOutletState_Main;
            public bool HubSmpsState_Main;
            public bool GwSmpsState_Main;
            public bool HubMcbDC24VState_Main;
            public bool Gw1McbDC24VState_Main;
            public bool Gw2McbDC24VState_Main;
            public bool HubState_Main;
            public bool TempState_Power;
            public bool TempState_Remote;
            public bool TempState_Main;
            public bool DoorOpenState_PowBox;
            public bool DoorOpenState_Remote;
            public bool DoorOpenState_Main;
            public bool EmsSw_Power;
            public bool EmsSw_Jig;
            public bool ModeLocal1_Jig;
            public bool ResetSw_Power;
            public bool ModeLocal2_Jig;
            public bool ResetSw_Jig;
            public bool MainCdaPressureOpen1;
            public bool AutoDamperOnFeedback1;
            public bool PowerOff_Power;
            public bool MainCdaPressureOpen2;
            public bool AutoDamperOnFeedback2;
            public bool SafetyDoorLockCenter;
            public bool SafetyDoorLockSide;
            public bool DoorCoolFanRun1_Power;
            public bool DoorCoolFanRun2_Power;
            public bool DoorCoolFanRun1_Remote;
            public bool DoorCoolFanRun2_Remote;
            public bool DoorCoolFanRun1_Main;
            public bool DoorCoolFanRun2_Main;
            public bool AmbientInletFan1_Chamber;
            public bool AmbientInletFan2_Chamber;
            public bool AmbientInletFan3_Chamber;
            public bool AmbientOutlentFan1_Chamber;
            public bool AmbientOutlentFan2_Chamber;
            public bool AmbientOutlentFan3_Chamber;
            public bool HandHMI_Connected;
            public bool DMCSupplyDrainLeak;
            public bool LeakCheckNozzle_Up;
            public bool LeakCheckNozzle_Down;
            public bool VacTrapLeak;
            public bool TrayAutoCouplerLeak;
            public bool MainN2Pressure1;
            public bool MainN2Pressure2;
            public bool SupplyLevel_Upper;
            public bool SupplyLevel_Lower;
            public bool SupplyLevel_Limit;
            public bool DrainLevel_Upper;
            public bool DrainLevel_Lower;
            public bool DrainLevel_Limit;
            public bool SupplyMainValve_Open;
            public bool SupplyMainValve_Close;
            public bool SupplyMainVent_Open;
            public bool SupplyMainVent_Close;
            public bool SupplyN2Vent_Open;
            public bool SupplyN2Vent_Close;
            public bool SupplyTrayCyl_Open;
            public bool SupplyTrayCyl_Close;
            public bool TrayAutoCouplerN2Valve_Open;
            public bool TrayAutoCouplerN2Valve_Close;
            public bool DrainVentValve_Open;
            public bool DrainVentValve_Close;
            public bool DrainN2Valve_Open;
            public bool DrainN2Valve_Close;
            public bool DrainOutCyl_Open;
            public bool DrainOutCyl_Close;
        }

        public struct RegDMCOutput
        {
            public bool ShutterCtrl;
            public bool AlignSideCtrl;
            public bool AlignFrontCtrl;
            public bool DMCSupplyPipeYCtrl;
            public bool DMCDrainPipeYCtrl;
            public bool DMCPipeZCtrl;
            public bool LeakCheckNozzleCtrl;
            public bool MainVaccumCtrl;
            public bool JigTotalVent;
            public bool VaccumLane1Ctrl;
            public bool VaccumLane2Ctrl;
            public bool VaccumLane3Ctrl;
            public bool VaccumLane4Ctrl;
            public bool VaccumLane5Ctrl;
            public bool VaccumLane6Ctrl;
            public bool VaccumLane7Ctrl;
            public bool VaccumLane8Ctrl;
            public bool VaccumLane9Ctrl;
            public bool VaccumLane10Ctrl;
            public bool VaccumLane11Ctrl;
            public bool VaccumLane12Ctrl;
            public bool VaccumLane13Ctrl;
            public bool VaccumLane14Ctrl;
            public bool VaccumLane15Ctrl;
            public bool VaccumLane16Ctrl;
            public bool VaccumLane17Ctrl;
            public bool VaccumLane18Ctrl;
            public bool VaccumLane19Ctrl;
            public bool VaccumLane20Ctrl;
            public bool VaccumLane21Ctrl;
            public bool VaccumLane22Ctrl;
            public bool VaccumLane23Ctrl;
            public bool VaccumLane24Ctrl;
            public bool TrayAutoCouplerN2Valve;
            public bool SupplyMainValve;
            public bool SupplyVentValve;
            public bool SupplyN2Valve;
            public bool SupplyTrayValve;
            public bool DrainVentValve;
            public bool DrainN2Valve;
            public bool DrainOutValve;
            public bool DoorCenterCtrl;
            public bool DoorSideCtrl;
            public bool DamperCtrl;
            public bool SignalTowerLamp1_Solid;
            public bool SignalTowerLamp2_Solid;
            public bool SignalTowerLamp3_Solid;
            public bool SignalTowerLamp4_Solid;
            public bool SignalTowerLamp5_Solid;
            public bool Buzzer;
            public bool ResetSwitchLamp;
            public bool SystemOffSwitchLamp;
            public bool AlarmLamp;
            public bool E_STOP;
            public bool SignalTowerLamp1_Blink;
            public bool SignalTowerLamp2_Blink;
            public bool SignalTowerLamp3_Blink;
            public bool SignalTowerLamp4_Blink;
            public bool SignalTowerLamp5_Blink;
            public bool Interlock_Bypass;
        }

        public struct RegDMCInterlock
        {
            public ushort AlignSideFWD_Interlock;
            public ushort AlignSideBWD_Interlock;
            public ushort VaccumLane_Interlock;
            public ushort VentLane_Interlock;
            public ushort AlignFrontFWD_Interlock;
            public ushort AlignFrontBWD_Interlock;
            public ushort LeakNozzleFwd_Interlock;
            public ushort LeakNozzleBwd_Interlock;
            public ushort ShutterOpen_Interlock;
            public ushort ShutterClose_Interlock;
            public ushort MainVaccumOpen_Interlock;
            public ushort MainVaccumClose_Interlock;
            public ushort SafetyDoor_Interlock;
            public ushort DriverFwd_Interlock;
            public ushort DriverBwd_Interlock;
            public ushort ZPipeFwd_Interlock;
            public ushort ZPipeBwd_Interlock;
            public ushort SupplyFWD_Interlock;
            public ushort SupplyBWD_Interlock;
            public ushort SupplyYFwd_Interlock;
            public ushort SupplyYBwd_Interlock;
            public ushort DrainYFwd_Interlock;
            public ushort DrainYBwd_Interlock;
            public ushort TrayAutoCouplerN2ValveOpen_Interlock;
            public ushort TrayAutoCouplerN2ValveClose_Interlock;
            public ushort SupplyMainValveOpen_Interlock;
            public ushort SupplyMainValveClose_Interlock;
            public ushort SupplyVentValveOpen_Interlock;
            public ushort SupplyVentValveClose_Interlock;
            public ushort SupplyN2ValveOpen_Interlock;
            public ushort SupplyN2ValveClose_Interlock;
            public ushort SupplyTrayValveOpen_Interlock;
            public ushort SupplyTrayValveClose_Interlock;
            public ushort DrainVentValveOpen_Interlock;
            public ushort DrainVentValveClose_Interlock;
            public ushort DrainN2ValveOpen_Interlock;
            public ushort DrainN2ValveClose_Interlock;
            public ushort DrainOutValveOpen_Interlock;
            public ushort DrainOutValveClose_Interlock;
        }


        public struct RegDMCFeedbackData
        {
            public float VacuumLane1_Feedback;
            public float ServoValve_Feedback;
            public float VacuumOffset1_0_20_Feed;
            public float VacuumOffset1_21_40_Feed;
            public float VacuumOffset1_41_60_Feed;
            public float VacuumOffset1_61_80_Feed;
            public float VacuumOffset1_81_100_Feed;
            public float ServoValveOffset1_0_20_Feed;
            public float ServoValveOffset1_21_40_Feed;
            public float ServoValveOffset1_41_60_Feed;
            public float ServoValveOffset1_61_80_Feed;
            public float ServoValveOffset1_81_100_Feed;
        }


        public struct RegDMCSetting_Value
        {
            public float JogSpeed;
            public float MoveSpeed;
            public float VacuumOffset1_0_20_Set;
            public float VacuumOffset1_21_40_Set;
            public float VacuumOffset1_41_60_Set;
            public float VacuumOffset1_61_80_Set;
            public float VacuumOffset1_81_100_Set;
            public float ServoValveOffset1_0_20_Set;
            public float ServoValveOffset1_21_40_Set;
            public float ServoValveOffset1_41_60_Set;
            public float ServoValveOffset1_61_80_Set;
            public float ServoValveOffset1_81_100_Set;
            public Int32 UnitModeCurent;
            public Int32 StateCurrent;
            public Int32 StateRequested;
        }
#endregion

#region MANUAL
        public struct RegMANUALInput
        {
            public bool SystemOnSw_Power;
            public bool SystemOffSw_Power;
            public bool SystemOnSw_Jig;
            public bool SystemOffSw_Jig;
            public bool MainCdaPressure;
            public bool ShutterUp;
            public bool ShutterDown;
            public bool ForkDetect;
            public bool TrayDetectIn;
            public bool TrayDetectOut;
            public bool TrayDetectWrong1;
            public bool TrayDetectWrong2;
            public bool TrayType1;
            public bool TrayType2;
            public bool TrayType3;
            public bool TrayAlignCylBwd_Inlet1;
            public bool TrayAlignCylFwd_Inlet1;
            public bool TrayAlignCylBwd_Center1;
            public bool TrayAlignCylFwd_Center1;
            public bool TrayAlignCylBwd_Inlet2;
            public bool TrayAlignCylFwd_Inlet2;
            public bool TrayAlignCylBwd_Center2;
            public bool TrayAlignCylFwd_Center2;
            public bool TrayAlignCylBwd_Outlet;
            public bool TrayAlignCylFwd_Outlet;
            public bool TrayShiftBwd;
            public bool TrayShiftFwd;
            public bool GpsMcbOnState_Power;
            public bool GpsMcbIndicatorState_Power;
            public bool GpsRcboLEDState_Power;
            public bool GpsMcbCoolingFanState_Power;
            public bool GpsMcbTempCtrlState_Power;
            public bool UpsMcbIndicatorState_Power;
            public bool UpsRcboSocketOutletState_Power;
            public bool UpsSafetyDC24VSmpsState_Power;
            public bool SafetySmpsState_Power;
            public bool McbSafetyDC24VState_Power;
            public bool McbPLCOutputDC24VState_Power;
            public bool McbHmiDC24VState_Power;
            public bool McbAmbientFanDC24VState_Power;
            public bool GpsRcboLEDState_Remote;
            public bool GpsMcbCoolingFanState_Remote;
            public bool GpsMcbTempCtrlState_Remote;
            public bool GpsMcbAmbientSmpsState_Remote;
            public bool GpsAmbientFanSmpsState_Remote;
            public bool McbAmbientFanDC24VState_Remote;
            public bool UpsRcboSocketOutletState_Remote;
            public bool GpsMcbOnState_Main;
            public bool GpsMcbRcdState_Main;
            public bool GpsMcbSpdState_Main;
            public bool GpsMcbIndicatorState_Main;
            public bool GpsRcboLedState_Main;
            public bool GpsMcbCoolingFanState_Main;
            public bool GpsMcbPowerMeterState_Main;
            public bool GpsMcbPowerMeterCtrlState_Main;
            public bool GpsMcbTempCtrlState_Main;
            public bool UpsMcbSpdState_Main;
            public bool UpsMcbIndicatorState_Main;
            public bool UpsMcbHub24VSmpsState_Main;
            public bool UpsMcbGw24VSmpsState_Main;
            public bool UpsRcboSoketOutletState_Main;
            public bool HubSmpsState_Main;
            public bool GwSmpsState_Main;
            public bool HubMcbDC24VState_Main;
            public bool Gw1McbDC24VState_Main;
            public bool Gw2McbDC24VState_Main;
            public bool HubState_Main;
            public bool TempState_Power;
            public bool TempState_Remote;
            public bool TempState_Main;
            public bool DoorOpenState_PowBox;
            public bool DoorOpenState_Remote;
            public bool DoorOpenState_Main;
            public bool EmsSw_Power;
            public bool EmsSw_Jig;
            public bool ModeLocal1_Jig;
            public bool ResetSw_Power;
            public bool ModeLocal2_Jig;
            public bool ResetSw_Jig;
            public bool MainCdaPressureOpen1;
            public bool AutoDamperOnFeedback1;
            public bool PowerOff_Power;
            public bool MainCdaPressureOpen2;
            public bool AutoDamperOnFeedback2;
            public bool SafetyDoorLockCenter;
            public bool SafetyDoorLockSide;
            public bool DoorCoolFanRun1_Power;
            public bool DoorCoolFanRun2_Power;
            public bool DoorCoolFanRun1_Remote;
            public bool DoorCoolFanRun2_Remote;
            public bool DoorCoolFanRun1_Main;
            public bool DoorCoolFanRun2_Main;
            public bool AmbientInletFan1_Chamber;
            public bool AmbientInletFan2_Chamber;
            public bool AmbientInletFan3_Chamber;
            public bool AmbientOutlentFan1_Chamber;
            public bool AmbientOutlentFan2_Chamber;
            public bool AmbientOutlentFan3_Chamber;
            public bool HandHMI_Connected;
        }

        public struct RegMANUALOutput
        {
            public bool ShutterCtrl;
            public bool AlignSideCtrl;
            public bool AlignFrontCtrl;
            public bool TrayShiftCtrl;
            public bool DoorCenterCtrl;
            public bool DoorSideCtrl;
            public bool DamperCtrl;
            public bool SignalTowerLamp1_Solid;
            public bool SignalTowerLamp2_Solid;
            public bool SignalTowerLamp3_Solid;
            public bool SignalTowerLamp4_Solid;
            public bool SignalTowerLamp5_Solid;
            public bool Buzzer;
            public bool ResetSwitchLamp;
            public bool SystemOffSwitchLamp;
            public bool AlarmLamp;
            public bool ESTOP;
            public bool SignalTowerLamp1_Blink;
            public bool SignalTowerLamp2_Blink;
            public bool SignalTowerLamp3_Blink;
            public bool SignalTowerLamp4_Blink;
            public bool SignalTowerLamp5_Blink;
            public bool Interlock_Bypass;
        }

        public struct RegMANUALInterlock
        {
            public ushort AlignSideFWD;
            public ushort AlignSideBWD;
            public ushort AlignFrontFWD;
            public ushort AlignFrontBWD;
            public ushort TrayShiftFWD;
            public ushort TrayShiftBWD;
            public ushort ShutterOpen;
            public ushort ShutterClose;
            public ushort SafetyDoor;
        }
        
        public struct RegMANUALCellStatus
        {
            public bool Cell1_Status;
            public bool Cell2_Status;
            public bool Cell3_Status;
            public bool Cell4_Status;
            public bool Cell5_Status;
            public bool Cell6_Status;
            public bool Cell7_Status;
            public bool Cell8_Status;
            public bool Cell9_Status;
            public bool Cell10_Status;
            public bool Cell11_Status;
            public bool Cell12_Status;
            public bool Cell13_Status;
            public bool Cell14_Status;
            public bool Cell15_Status;
            public bool Cell16_Status;
            public bool Cell17_Status;
            public bool Cell18_Status;
            public bool Cell19_Status;
            public bool Cell20_Status;
            public bool Cell21_Status;
            public bool Cell22_Status;
            public bool Cell23_Status;
            public bool Cell24_Status;
            public bool Cell25_Status;
            public bool Cell26_Status;
            public bool Cell27_Status;
            public bool Cell28_Status;
            public bool Cell29_Status;
            public bool Cell30_Status;
            public bool Cell31_Status;
            public bool Cell32_Status;
            public bool Cell33_Status;
            public bool Cell34_Status;
            public bool Cell35_Status;
            public bool Cell36_Status;
            public bool Cell37_Status;
            public bool Cell38_Status;
            public bool Cell39_Status;
            public bool Cell40_Status;
            public bool Cell41_Status;
            public bool Cell42_Status;
            public bool Cell43_Status;
            public bool Cell44_Status;
            public bool Cell45_Status;
            public bool Cell46_Status;
            public bool Cell47_Status;
            public bool Cell48_Status;
            public bool Cell49_Status;
            public bool Cell50_Status;
            public bool Cell51_Status;
            public bool Cell52_Status;
            public bool Cell53_Status;
            public bool Cell54_Status;
            public bool Cell55_Status;
            public bool Cell56_Status;
            public bool Cell57_Status;
            public bool Cell58_Status;
            public bool Cell59_Status;
            public bool Cell60_Status;
            public bool Cell61_Status;
            public bool Cell62_Status;
            public bool Cell63_Status;
            public bool Cell64_Status;
            public bool Cell65_Status;
            public bool Cell66_Status;
            public bool Cell67_Status;
            public bool Cell68_Status;
            public bool Cell69_Status;
            public bool Cell70_Status;
            public bool Cell71_Status;
            public bool Cell72_Status;
        }

        public struct RegMANUALSetting_Value
        {
            public Int32 UnitModeCurrent;
            public Int32 StateCurrent;
            public Int32 StateRequested;
        }
#endregion

    }
}
