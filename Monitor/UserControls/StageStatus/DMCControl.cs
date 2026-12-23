using Monitor.form;
using Monitor.userclass;
using Monitor.UserControls.subcontrol;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Monitor.userclass.EnumClass;
using Monitor.userclass.Chamber;
using System.Windows.Media.Media3D;
using HelixToolkit.Wpf;

namespace Monitor.UserControls.StageStatus
{
    public partial class DMCControl : UserControl
    {
        public DMCControl()
        {
            InitializeComponent();

            dgvIoList.DoubleBuffered(true);

            cbSelectIO.Items.Clear();
            cbSelectIO.DataSource = Enum.GetValues(typeof(SELECT_IO_FA3_DMC));


            dgvIoList.Rows.Add(40);
            cbSelectIO.SelectedIndex = 0;

            dgvVacOffset.Rows.Add(5);
            dgvVacOffset.Rows[0].Cells[0].Value = "0~20";
            dgvVacOffset.Rows[1].Cells[0].Value = "21~40";
            dgvVacOffset.Rows[2].Cells[0].Value = "41~60";
            dgvVacOffset.Rows[3].Cells[0].Value = "61~80";
            dgvVacOffset.Rows[4].Cells[0].Value = "81~100";
            dgvVacOffset.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            timerRenew.Enabled = true;
        }

        SELECT_IO SelectIO = SELECT_IO.ControlInterface;
        SELECT_IO OldSelectIO = SELECT_IO.Vacuum;
        int old_sel_chamber = -1;

        private void timerRenew_Tick(object sender, EventArgs e)
        {
            timerRenew.Enabled = false;
            int sel_chamber = GlobalClass.GetChamberIndex();
            if (sel_chamber >= 0)
            {
                var pic = GlobalClass.Chamber[sel_chamber].Plc;
                var chamber = GlobalClass.Chamber[sel_chamber];
                if (chamber.station != STATION.DMC) return;
                this.SuspendLayout();
                //dgvIoList.VirtualMode = true;
                if (OldSelectIO != SelectIO)
                {
                    dgvIoList.Columns[3].Visible = false;
                    dgvIoList.Columns[2].Visible = true;
                    for (int i = 0; i < dgvIoList.Rows.Count; i++) dgvIoList.Rows[i].Visible = false;
                }

                if (chamber.station == STATION.DMC)
                {
                    int item_row = 0;
                    switch (SelectIO)
                    {
                        case (SELECT_IO)SELECT_IO_FA3_DMC.PowerBox:
                            IoListDataSet(item_row++, "SystemOnSw", pic.PLC_Input.dmc.SystemOnSw_Power);
                            IoListDataSet(item_row++, "SystemOffSw", pic.PLC_Input.dmc.SystemOffSw_Power);
                            IoListDataSet(item_row++, "GpsMcbOnState", pic.PLC_Input.dmc.GpsMcbOnState_Power);
                            IoListDataSet(item_row++, "GpsMcbIndicatorState", pic.PLC_Input.dmc.GpsMcbIndicatorState_Power);
                            IoListDataSet(item_row++, "GpsRcboLEDState", pic.PLC_Input.dmc.GpsRcboLEDState_Power);
                            IoListDataSet(item_row++, "GpsMcbCoolingFanState", pic.PLC_Input.dmc.GpsMcbCoolingFanState_Power);
                            IoListDataSet(item_row++, "GpsMcbTempCtrlState", pic.PLC_Input.dmc.GpsMcbTempCtrlState_Power);
                            IoListDataSet(item_row++, "UpsMcbIndicatorState", pic.PLC_Input.dmc.UpsMcbIndicatorState_Power);
                            IoListDataSet(item_row++, "UpsRcboSoketOutletState", pic.PLC_Input.dmc.UpsRcboSoketOutletState_Power);
                            IoListDataSet(item_row++, "UpsSafetyDC24VSmpsState", pic.PLC_Input.dmc.UpsSafetyDC24VSmpsState_Power);
                            IoListDataSet(item_row++, "SafetySmpsState", pic.PLC_Input.dmc.SafetySmpsState_Power);
                            IoListDataSet(item_row++, "McbSafetyDC24VState", pic.PLC_Input.dmc.McbSafetyDC24VState_Power);
                            IoListDataSet(item_row++, "McbPLCOutputDC24VState", pic.PLC_Input.dmc.McbPLCOutputDC24VState_Power);
                            IoListDataSet(item_row++, "McbServoCtrlDC24VState", pic.PLC_Input.dmc.McbServoCtrlDC24VState_Power);
                            IoListDataSet(item_row++, "McbAmbientFanDC24VState", pic.PLC_Input.dmc.McbAmbientFanDC24VState_Power);
                            IoListDataSet(item_row++, "TempState", pic.PLC_Input.dmc.TempState_Power);
                            IoListDataSet(item_row++, "DoorOpenState", pic.PLC_Input.dmc.DoorOpenState_PowBox);
                            IoListDataSet(item_row++, "EmsSw", pic.PLC_Input.dmc.EmsSw_Power);
                            IoListDataSet(item_row++, "ResetSw_Power", pic.PLC_Input.dmc.ResetSw_Power);
                            IoListDataSet(item_row++, "PowerOff", pic.PLC_Input.dmc.PowerOff_Power);
                            IoListDataSet(item_row++, "DoorCoolFanRun1", pic.PLC_Input.dmc.DoorCoolFanRun1_Power);
                            IoListDataSet(item_row++, "DoorCoolFanRun2", pic.PLC_Input.dmc.DoorCoolFanRun2_Power);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3_DMC.RemoteBox:
                            IoListDataSet(item_row++, "GpsRcboLEDState", pic.PLC_Input.dmc.GpsRcboLEDState_Remote);
                            IoListDataSet(item_row++, "GpsMcbCoolingFanState", pic.PLC_Input.dmc.GpsMcbCoolingFanState_Remote);
                            IoListDataSet(item_row++, "GpsMcbTempCtrlState", pic.PLC_Input.dmc.GpsMcbTempCtrlState_Remote);
                            IoListDataSet(item_row++, "GpsMcbAmbientSmpsState", pic.PLC_Input.dmc.GpsMcbAmbientSmpsState_Remote);
                            IoListDataSet(item_row++, "GpsAmbientFanSmpsState", pic.PLC_Input.dmc.GpsAmbientFanSmpsState_Remote);
                            IoListDataSet(item_row++, "GPSMcbNozzleX_AxisServoAmpState", pic.PLC_Input.dmc.GPSMcbNozzleX_AxisServoAmpState_Remote);
                            IoListDataSet(item_row++, "McbAmbientFanDC24VState", pic.PLC_Input.dmc.McbAmbientFanDC24VState_Remote);
                            IoListDataSet(item_row++, "UpsRcboSocketOutletState", pic.PLC_Input.dmc.UpsRcboSocketOutletState_Remote);
                            IoListDataSet(item_row++, "TempState", pic.PLC_Input.dmc.TempState_Remote);
                            IoListDataSet(item_row++, "DoorOpenState", pic.PLC_Input.dmc.DoorOpenState_Remote);
                            IoListDataSet(item_row++, "DoorCoolFanRun1", pic.PLC_Input.dmc.DoorCoolFanRun1_Remote);
                            IoListDataSet(item_row++, "DoorCoolFanRun2", pic.PLC_Input.dmc.DoorCoolFanRun2_Remote);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3_DMC.MainBox:
                            IoListDataSet(item_row++, "GpsMcbOnState", pic.PLC_Input.dmc.GpsMcbOnState_Main);
                            IoListDataSet(item_row++, "GpsMcbRcdState", pic.PLC_Input.dmc.GpsMcbRcdState_Main);
                            IoListDataSet(item_row++, "GpsMcbSpdState", pic.PLC_Input.dmc.GpsMcbSpdState_Main);
                            IoListDataSet(item_row++, "GpsMcbIndicatorState", pic.PLC_Input.dmc.GpsMcbIndicatorState_Main);
                            IoListDataSet(item_row++, "GpsRcboLedState", pic.PLC_Input.dmc.GpsRcboLedState_Main);
                            IoListDataSet(item_row++, "GpsMcbCoolingFanState", pic.PLC_Input.dmc.GpsMcbCoolingFanState_Main);
                            IoListDataSet(item_row++, "GpsMcbPowerMeterState", pic.PLC_Input.dmc.GpsMcbPowerMeterState_Main);
                            IoListDataSet(item_row++, "GpsMcbPowerMeterCtrlState", pic.PLC_Input.dmc.GpsMcbPowerMeterCtrlState_Main);
                            IoListDataSet(item_row++, "GpsMcbTempCtrlState", pic.PLC_Input.dmc.GpsMcbTempCtrlState_Main);
                            IoListDataSet(item_row++, "UpsMcbRcdState", pic.PLC_Input.dmc.UpsMcbRcdState_Main);
                            IoListDataSet(item_row++, "UpsMcbSpdState", pic.PLC_Input.dmc.UpsMcbSpdState_Main);
                            IoListDataSet(item_row++, "UpsMcbIndicatorState", pic.PLC_Input.dmc.UpsMcbIndicatorState_Main);
                            IoListDataSet(item_row++, "UpsMcbHub24VSmpsState", pic.PLC_Input.dmc.UpsMcbHub24VSmpsState_Main);
                            IoListDataSet(item_row++, "UpsMcbGw24VSmpsState", pic.PLC_Input.dmc.UpsMcbGw24VSmpsState_Main);
                            IoListDataSet(item_row++, "UpsRcboSoketOutletState", pic.PLC_Input.dmc.UpsRcboSoketOutletState_Main);
                            IoListDataSet(item_row++, "HubSmpsState", pic.PLC_Input.dmc.HubSmpsState_Main);
                            IoListDataSet(item_row++, "GwSmpsState", pic.PLC_Input.dmc.GwSmpsState_Main);
                            IoListDataSet(item_row++, "HubMcbDC24VState", pic.PLC_Input.dmc.HubMcbDC24VState_Main);
                            IoListDataSet(item_row++, "Gw1McbDC24VState", pic.PLC_Input.dmc.Gw1McbDC24VState_Main);
                            IoListDataSet(item_row++, "Gw2McbDC24VState", pic.PLC_Input.dmc.Gw2McbDC24VState_Main);
                            IoListDataSet(item_row++, "HubState", pic.PLC_Input.dmc.HubState_Main);
                            IoListDataSet(item_row++, "TempState", pic.PLC_Input.dmc.TempState_Main);
                            IoListDataSet(item_row++, "DoorOpenState", pic.PLC_Input.dmc.DoorOpenState_Main);
                            IoListDataSet(item_row++, "DoorCoolFanRun1", pic.PLC_Input.dmc.DoorCoolFanRun1_Main);
                            IoListDataSet(item_row++, "DoorCoolFanRun2", pic.PLC_Input.dmc.DoorCoolFanRun2_Main);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3_DMC.Tray:
                            IoListDataSet(item_row++, "ForkDetect", pic.PLC_Input.dmc.ForkDetect);
                            IoListDataSet(item_row++, "TrayDetectIn", pic.PLC_Input.dmc.TrayDetectIn);
                            IoListDataSet(item_row++, "TrayDetectOut", pic.PLC_Input.dmc.TrayDetectOut);
                            IoListDataSet(item_row++, "TrayDetectWrong1", pic.PLC_Input.dmc.TrayDetectWrong1);
                            IoListDataSet(item_row++, "TrayDetectWrong2", pic.PLC_Input.dmc.TrayDetectWrong2);
                            IoListDataSet(item_row++, "TrayType1", pic.PLC_Input.dmc.TrayType1);
                            IoListDataSet(item_row++, "TrayType2", pic.PLC_Input.dmc.TrayType2);
                            IoListDataSet(item_row++, "TrayType3", pic.PLC_Input.dmc.TrayType3);
                            IoListDataSet(item_row++, "TrayAlignCylBwd_Inlet1", pic.PLC_Input.dmc.TrayAlignCylBwd_Inlet1);
                            IoListDataSet(item_row++, "TrayAlignCylFwd_Inlet1", pic.PLC_Input.dmc.TrayAlignCylFwd_Inlet1);
                            IoListDataSet(item_row++, "TrayAlignCylBwd_Center1", pic.PLC_Input.dmc.TrayAlignCylBwd_Center1);
                            IoListDataSet(item_row++, "TrayAlignCylFwd_Center1", pic.PLC_Input.dmc.TrayAlignCylFwd_Center1);
                            IoListDataSet(item_row++, "TrayAlignCylBwd_Inlet2", pic.PLC_Input.dmc.TrayAlignCylBwd_Inlet2);
                            IoListDataSet(item_row++, "TrayAlignCylFwd_Inlet2", pic.PLC_Input.dmc.TrayAlignCylFwd_Inlet2);
                            IoListDataSet(item_row++, "TrayAlignCylBwd_Center2", pic.PLC_Input.dmc.TrayAlignCylBwd_Center2);
                            IoListDataSet(item_row++, "TrayAlignCylFwd_Center2", pic.PLC_Input.dmc.TrayAlignCylFwd_Center2);
                            IoListDataSet(item_row++, "TrayAlignCylBwd_Outlet", pic.PLC_Input.dmc.TrayAlignCylBwd_Outlet);
                            IoListDataSet(item_row++, "TrayAlignCylFwd_Outlet", pic.PLC_Input.dmc.TrayAlignCylFwd_Outlet);
                            IoListDataSet(item_row++, "SupplyYCylBwd", pic.PLC_Input.dmc.SupplyYCylBwd);
                            IoListDataSet(item_row++, "SupplyYCylFwd", pic.PLC_Input.dmc.SupplyYCylFwd);
                            IoListDataSet(item_row++, "SupplyZCyUp", pic.PLC_Input.dmc.SupplyZCylUp);
                            IoListDataSet(item_row++, "SupplyZCyDown", pic.PLC_Input.dmc.SupplyZCylDown);
                            IoListDataSet(item_row++, "DrainYCylBwd", pic.PLC_Input.dmc.DrainYCylBwd);
                            IoListDataSet(item_row++, "DrainYCylFwd", pic.PLC_Input.dmc.DrainYCylFwd);
                            IoListDataSet(item_row++, "ServoTrayXaxisFls", pic.PLC_Input.dmc.ServoTrayXaxisFls);
                            IoListDataSet(item_row++, "ServoTrayXaxisRls", pic.PLC_Input.dmc.ServoTrayXaxisRls);
                            IoListDataSet(item_row++, "ServoTrayXaxisHome", pic.PLC_Input.dmc.ServoTrayXaxisHome);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3_DMC.JigUnit:
                            IoListDataSet(item_row++, "SystemOnSw", pic.PLC_Input.dmc.SystemOnSw_Jig);
                            IoListDataSet(item_row++, "SystemOffSw", pic.PLC_Input.dmc.SystemOffSw_Jig);
                            IoListDataSet(item_row++, "EmsSw", pic.PLC_Input.dmc.EmsSw_Jig);
                            IoListDataSet(item_row++, "ModeProductSw", pic.PLC_Input.dmc.ModeLocal1_Jig);
                            IoListDataSet(item_row++, "ModeMaintSw", pic.PLC_Input.dmc.ModeLocal2_Jig);
                            IoListDataSet(item_row++, "ResetSw", pic.PLC_Input.dmc.ResetSw_Jig);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3_DMC.Vacuum:
                            dgvIoList.Columns[2].Visible = false;
                            dgvIoList.Columns[3].Visible = true;
                            IoListDataValueSet(item_row++, "MainVacValveClose", pic.PLC_Input.dmc.MainVacValveClose ? 1 : 0);
                            IoListDataValueSet(item_row++, "MainVacValveOpen", pic.PLC_Input.dmc.MainVacValveOpen ? 1 : 0);
                            IoListDataValueSet(item_row++, "VacSensorLow_Lane1", pic.PLC_Input.dmc.VacSensorLow_Lane1 ? 1 : 0);
                            IoListDataValueSet(item_row++, "VacSensorHigh_Lane1", pic.PLC_Input.dmc.VacSensorHigh_Lane1 ? 1 : 0);
                            IoListDataValueSet(item_row++, "DMCSupplyDrainLeak", pic.PLC_Input.dmc.DMCSupplyDrainLeak ? 1 : 0);
                            IoListDataValueSet(item_row++, "LeackCheckNozzle_Up", pic.PLC_Input.dmc.LeakCheckNozzle_Up ? 1 : 0);
                            IoListDataValueSet(item_row++, "LeackCheckNozzle_Down", pic.PLC_Input.dmc.LeakCheckNozzle_Down ? 1 : 0);
                            IoListDataValueSet(item_row++, "VacTrapLeak", pic.PLC_Input.dmc.VacTrapLeak ? 1 : 0);
                            IoListDataValueSet(item_row++, "TrayAutoCouplerLeak", pic.PLC_Input.dmc.TrayAutoCouplerLeak ? 1 : 0);
                            IoListDataValueSet(item_row++, "MainN2Pressure1", pic.PLC_Input.dmc.MainN2Pressure1 ? 1 : 0);
                            IoListDataValueSet(item_row++, "MainN2Pressure2", pic.PLC_Input.dmc.MainN2Pressure2 ? 1 : 0);
                            IoListDataValueSet(item_row++, "SupplyLevel_Upper", pic.PLC_Input.dmc.SupplyLevel_Upper ? 1 : 0);
                            IoListDataValueSet(item_row++, "SupplyLevel_Lower", pic.PLC_Input.dmc.SupplyLevel_Lower ? 1 : 0);
                            IoListDataValueSet(item_row++, "SupplyLevel_Limit", pic.PLC_Input.dmc.SupplyLevel_Limit ? 1 : 0);
                            IoListDataValueSet(item_row++, "DrainLevel_Upper", pic.PLC_Input.dmc.DrainLevel_Upper ? 1 : 0);
                            IoListDataValueSet(item_row++, "DrainLevel_Lower", pic.PLC_Input.dmc.DrainLevel_Lower ? 1 : 0);
                            IoListDataValueSet(item_row++, "DrainLevel_Limit", pic.PLC_Input.dmc.DrainLevel_Limit ? 1 : 0);
                            IoListDataValueSet(item_row++, "SupplyMainValve_Open", pic.PLC_Input.dmc.SupplyMainValve_Open ? 1 : 0);
                            IoListDataValueSet(item_row++, "SupplyMainValve_Close", pic.PLC_Input.dmc.SupplyMainValve_Close ? 1 : 0);
                            IoListDataValueSet(item_row++, "SupplyMainVent_Open", pic.PLC_Input.dmc.SupplyMainVent_Open ? 1 : 0);
                            IoListDataValueSet(item_row++, "SupplyMainVent_Close", pic.PLC_Input.dmc.SupplyMainVent_Close ? 1 : 0);
                            IoListDataValueSet(item_row++, "SupplyN2Vent_Open", pic.PLC_Input.dmc.SupplyN2Vent_Open ? 1 : 0);
                            IoListDataValueSet(item_row++, "SupplyN2Vent_Close", pic.PLC_Input.dmc.SupplyN2Vent_Close ? 1 : 0);
                            IoListDataValueSet(item_row++, "SupplyTrayCyl_Open", pic.PLC_Input.dmc.SupplyTrayCyl_Open ? 1 : 0);
                            IoListDataValueSet(item_row++, "SupplyTrayCyl_Close", pic.PLC_Input.dmc.SupplyTrayCyl_Close ? 1 : 0);
                            IoListDataValueSet(item_row++, "TrayAutoCouplerN2Valve_Open", pic.PLC_Input.dmc.TrayAutoCouplerN2Valve_Open ? 1 : 0);
                            IoListDataValueSet(item_row++, "TrayAutoCouplerN2Valve_Close", pic.PLC_Input.dmc.TrayAutoCouplerN2Valve_Close ? 1 : 0);
                            IoListDataValueSet(item_row++, "DrainVentVlave_Open", pic.PLC_Input.dmc.DrainVentValve_Open ? 1 : 0);
                            IoListDataValueSet(item_row++, "DrainVentVlave_Close", pic.PLC_Input.dmc.DrainVentValve_Close ? 1 : 0);
                            IoListDataValueSet(item_row++, "DrainN2Vlave_Open", pic.PLC_Input.dmc.DrainN2Valve_Open ? 1 : 0);
                            IoListDataValueSet(item_row++, "DrainN2Vlave_Close", pic.PLC_Input.dmc.DrainN2Valve_Close ? 1 : 0);
                            IoListDataValueSet(item_row++, "DrainOutCyl_Open", pic.PLC_Input.dmc.DrainOutCyl_Open ? 1 : 0);
                            IoListDataValueSet(item_row++, "DrainOutCyl_Close", pic.PLC_Input.dmc.DrainOutCyl_Close ? 1 : 0);
                            IoListDataValueSet(item_row++, "ServoValveOn", pic.PLC_Servo_Valve_Bit.ServoValveOn ? 1 : 0);
                            IoListDataValueSet(item_row++, "ServoValveOff", pic.PLC_Servo_Valve_Bit.ServoValveOff ? 1 : 0);
                            IoListDataValueSet(item_row++, "ServoValveKpa", pic.PLC_Servo_Valve_Value.ServoValveKpa);
                            IoListDataValueSet(item_row++, "ServoValve_Feedback", pic.DMC_Feedback_Data.ServoValve_Feedback);
                            IoListDataValueSet(item_row++, "VacuumLane1_Feedback", pic.DMC_Feedback_Data.VacuumLane1_Feedback);
                            IoListDataValueSet(item_row++, "Lane 1 Offset (Range:01-20)", pic.DMC_Feedback_Data.VacuumOffset1_0_20_Feed);
                            IoListDataValueSet(item_row++, "Lane 1 Offset (Range:21-40)", pic.DMC_Feedback_Data.VacuumOffset1_21_40_Feed);
                            IoListDataValueSet(item_row++, "Lane 1 Offset (Range:41-60)", pic.DMC_Feedback_Data.VacuumOffset1_41_60_Feed);
                            IoListDataValueSet(item_row++, "Lane 1 Offset (Range:61-80)", pic.DMC_Feedback_Data.VacuumOffset1_61_80_Feed);
                            IoListDataValueSet(item_row++, "Lane 1 Offset (Range:81-100)", pic.DMC_Feedback_Data.VacuumOffset1_81_100_Feed);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3_DMC.Motor:
                            dgvIoList.Columns[2].Visible = false;
                            dgvIoList.Columns[3].Visible = true;
                            IoListDataValueSet(item_row++, "Ready", pic.PLC_Motor_Drive_Read_Bit.Ready ? 1 : 0);
                            IoListDataValueSet(item_row++, "StandStill", pic.PLC_Motor_Drive_Read_Bit.StandStill ? 1 : 0);
                            IoListDataValueSet(item_row++, "Homed", pic.PLC_Motor_Drive_Read_Bit.Homed ? 1 : 0);
                            IoListDataValueSet(item_row++, "Fault", pic.PLC_Motor_Drive_Read_Bit.Fault ? 1 : 0);
                            IoListDataValueSet(item_row++, "LagDistance", pic.PLC_Motor_Drive_Read_Value.LagDistance);
                            IoListDataValueSet(item_row++, "CmdPosition", pic.PLC_Motor_Drive_Read_Value.CmdPosition);
                            IoListDataValueSet(item_row++, "ActualPosition", pic.PLC_Motor_Drive_Read_Value.ActualPosition);
                            IoListDataValueSet(item_row++, "ActualVelocity", pic.PLC_Motor_Drive_Read_Value.ActualVelocity);
                            IoListDataValueSet(item_row++, "ActualTorque", pic.PLC_Motor_Drive_Read_Value.ActualTorque);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3_DMC.Door:
                            IoListDataSet(item_row++, "ShutterUp", pic.PLC_Input.dmc.ShutterUp);
                            IoListDataSet(item_row++, "ShutterDown", pic.PLC_Input.dmc.ShutterDown);
                            IoListDataSet(item_row++, "SafetyDoorLockCenter", pic.PLC_Input.dmc.SafetyDoorLockCenter);
                            IoListDataSet(item_row++, "SafetyDoorLockSide", pic.PLC_Input.dmc.SafetyDoorLockSide);
                            
                            break;

                        case (SELECT_IO)SELECT_IO_FA3_DMC.Other:
                            dgvIoList.Columns[2].Visible = false;
                            dgvIoList.Columns[3].Visible = true;
                            IoListDataValueSet(item_row++, "AutoDamperOnFeedback1", pic.PLC_Input.dmc.AutoDamperOnFeedback1 ? 1 : 0);
                            IoListDataValueSet(item_row++, "AutoDamperOnFeedback2", pic.PLC_Input.dmc.AutoDamperOnFeedback2 ? 1 : 0);
                            IoListDataSet(item_row++, "MainCdaPressure", pic.PLC_Input.dmc.MainCdaPressure);
                            IoListDataSet(item_row++, "MainCdaPressureOpen1", pic.PLC_Input.dmc.MainCdaPressureOpen1);
                            IoListDataSet(item_row++, "MainCdaPressureOpen2", pic.PLC_Input.dmc.MainCdaPressureOpen2);
                            IoListDataSet(item_row++, "AmbientInletFan1", pic.PLC_Input.dmc.AmbientInletFan1_Chamber);
                            IoListDataSet(item_row++, "AmbientInletFan2", pic.PLC_Input.dmc.AmbientInletFan2_Chamber);
                            IoListDataSet(item_row++, "AmbientInletFan3", pic.PLC_Input.dmc.AmbientInletFan3_Chamber);
                            IoListDataSet(item_row++, "AmbientOutlentFan1", pic.PLC_Input.dmc.AmbientOutlentFan1_Chamber);
                            IoListDataSet(item_row++, "AmbientOutlentFan2", pic.PLC_Input.dmc.AmbientOutlentFan2_Chamber);
                            IoListDataSet(item_row++, "AmbientOutlentFan3", pic.PLC_Input.dmc.AmbientOutlentFan3_Chamber);
                            IoListDataSet(item_row++, "HandHMI_Connected", pic.PLC_Input.dmc.HandHMI_Connected);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3_DMC.Output:
                            dgvIoList.Columns[2].Visible = false;
                            dgvIoList.Columns[3].Visible = true;
                            IoListDataValueSet(item_row++, "ShutterCtrl", pic.PLC_Output.dmc.ShutterCtrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "AlignSideCtrl", pic.PLC_Output.dmc.AlignSideCtrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "AlignFrontCtrl", pic.PLC_Output.dmc.AlignFrontCtrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "SupplyPipeYCtrl", pic.PLC_Output.dmc.DMCSupplyPipeYCtrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "DrainPipeYCtrl", pic.PLC_Output.dmc.DMCDrainPipeYCtrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "PipeZCtrl", pic.PLC_Output.dmc.DMCPipeZCtrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "LeakCheckNozzleCtrl", pic.PLC_Output.dmc.LeakCheckNozzleCtrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "MainVaccumCtrl", pic.PLC_Output.dmc.MainVaccumCtrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "JigTotalVent", pic.PLC_Output.dmc.JigTotalVent ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane1Ctrl", pic.PLC_Output.dmc.VaccumLane1Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane2Ctrl", pic.PLC_Output.dmc.VaccumLane2Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane3Ctrl", pic.PLC_Output.dmc.VaccumLane3Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane4Ctrl", pic.PLC_Output.dmc.VaccumLane4Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane5Ctrl", pic.PLC_Output.dmc.VaccumLane5Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane6Ctrl", pic.PLC_Output.dmc.VaccumLane6Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane7Ctrl", pic.PLC_Output.dmc.VaccumLane7Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane8Ctrl", pic.PLC_Output.dmc.VaccumLane8Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane9Ctrl", pic.PLC_Output.dmc.VaccumLane9Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane10Ctrl", pic.PLC_Output.dmc.VaccumLane10Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane11Ctrl", pic.PLC_Output.dmc.VaccumLane11Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane12Ctrl", pic.PLC_Output.dmc.VaccumLane12Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane13Ctrl", pic.PLC_Output.dmc.VaccumLane13Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane14Ctrl", pic.PLC_Output.dmc.VaccumLane14Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane15Ctrl", pic.PLC_Output.dmc.VaccumLane15Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane16Ctrl", pic.PLC_Output.dmc.VaccumLane16Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane17Ctrl", pic.PLC_Output.dmc.VaccumLane17Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane18Ctrl", pic.PLC_Output.dmc.VaccumLane18Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane19Ctrl", pic.PLC_Output.dmc.VaccumLane19Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane20Ctrl", pic.PLC_Output.dmc.VaccumLane20Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane21Ctrl", pic.PLC_Output.dmc.VaccumLane21Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane22Ctrl", pic.PLC_Output.dmc.VaccumLane22Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane23Ctrl", pic.PLC_Output.dmc.VaccumLane23Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "VaccumLane24Ctrl", pic.PLC_Output.dmc.VaccumLane24Ctrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "TrayAutoCouplerN2Valve", pic.PLC_Output.dmc.TrayAutoCouplerN2Valve ? 1 : 0);
                            IoListDataValueSet(item_row++, "SupplyMainValve", pic.PLC_Output.dmc.SupplyMainValve ? 1 : 0);
                            IoListDataValueSet(item_row++, "SupplyVentValve", pic.PLC_Output.dmc.SupplyVentValve ? 1 : 0);
                            IoListDataValueSet(item_row++, "SupplyN2Valve", pic.PLC_Output.dmc.SupplyN2Valve ? 1 : 0);
                            IoListDataValueSet(item_row++, "SupplyTrayValve", pic.PLC_Output.dmc.SupplyTrayValve ? 1 : 0);
                            IoListDataValueSet(item_row++, "DrainVentValve", pic.PLC_Output.dmc.DrainVentValve ? 1 : 0);
                            IoListDataValueSet(item_row++, "DrainN2Valve", pic.PLC_Output.dmc.DrainN2Valve ? 1 : 0);
                            IoListDataValueSet(item_row++, "DrainOutValve", pic.PLC_Output.dmc.DrainOutValve ? 1 : 0);
                            IoListDataValueSet(item_row++, "DoorCenterCtrl", pic.PLC_Output.dmc.DoorCenterCtrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "DoorSideCtrl", pic.PLC_Output.dmc.DoorSideCtrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "DamperCtrl", pic.PLC_Output.dmc.DamperCtrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "TowerLamp1_Solid", pic.PLC_Output.dmc.SignalTowerLamp1_Solid ? 1 : 0);
                            IoListDataValueSet(item_row++, "TowerLamp2_Solid", pic.PLC_Output.dmc.SignalTowerLamp2_Solid ? 1 : 0);
                            IoListDataValueSet(item_row++, "TowerLamp3_Solid", pic.PLC_Output.dmc.SignalTowerLamp3_Solid ? 1 : 0);
                            IoListDataValueSet(item_row++, "TowerLamp4_Solid", pic.PLC_Output.dmc.SignalTowerLamp4_Solid ? 1 : 0);
                            IoListDataValueSet(item_row++, "TowerLamp5_Solid", pic.PLC_Output.dmc.SignalTowerLamp5_Solid ? 1 : 0);
                            IoListDataValueSet(item_row++, "Buzzer", pic.PLC_Output.dmc.Buzzer ? 1 : 0);
                            IoListDataValueSet(item_row++, "ResetSwitchLamp", pic.PLC_Output.dmc.ResetSwitchLamp ? 1 : 0);
                            IoListDataValueSet(item_row++, "SystemOffSwitchLamp", pic.PLC_Output.dmc.SystemOffSwitchLamp ? 1 : 0);
                            IoListDataValueSet(item_row++, "AlarmLamp", pic.PLC_Output.dmc.AlarmLamp ? 1 : 0);
                            IoListDataValueSet(item_row++, "E_STOP", pic.PLC_Output.dmc.E_STOP ? 1 : 0);
                            IoListDataValueSet(item_row++, "TowerLamp1_Blink", pic.PLC_Output.dmc.SignalTowerLamp1_Blink ? 1 : 0);
                            IoListDataValueSet(item_row++, "TowerLamp2_Blink", pic.PLC_Output.dmc.SignalTowerLamp2_Blink ? 1 : 0);
                            IoListDataValueSet(item_row++, "TowerLamp3_Blink", pic.PLC_Output.dmc.SignalTowerLamp3_Blink ? 1 : 0);
                            IoListDataValueSet(item_row++, "TowerLamp4_Blink", pic.PLC_Output.dmc.SignalTowerLamp4_Blink ? 1 : 0);
                            IoListDataValueSet(item_row++, "TowerLamp5_Blink", pic.PLC_Output.dmc.SignalTowerLamp5_Blink ? 1 : 0);
                            IoListDataValueSet(item_row++, "InterLockBypass", pic.PLC_Output.dmc.Interlock_Bypass ? 1 : 0);
                            break;
                    }

                    ToggleStateSet(togJog, pic.PLC_Motor_Drive_Bit.JogOn);
                    ToggleStateSet(togSideAlign, pic.PLC_Input.dmc.TrayAlignCylFwd_Inlet1 && pic.PLC_Input.dmc.TrayAlignCylFwd_Inlet2 && pic.PLC_Input.dmc.TrayAlignCylFwd_Outlet, pic.PLC_Input.dmc.TrayAlignCylBwd_Inlet1 && pic.PLC_Input.dmc.TrayAlignCylBwd_Inlet2 && pic.PLC_Input.dmc.TrayAlignCylBwd_Outlet);
                    ToggleStateSet(togFrontAlign, (pic.PLC_Input.dmc.TrayAlignCylFwd_Center1 && pic.PLC_Input.dmc.TrayAlignCylFwd_Center2), (pic.PLC_Input.dmc.TrayAlignCylBwd_Center1 && pic.PLC_Input.dmc.TrayAlignCylBwd_Center2));
                    ToggleStateSet(togTrayUpDown, pic.PLC_Input.dmc.SupplyZCylUp, pic.PLC_Input.dmc.SupplyZCylDown);
                    ToggleStateSet(togMainVacuum, pic.PLC_Input.dmc.MainVacValveOpen, pic.PLC_Input.dmc.MainVacValveClose);
                    //ToggleStateSet(togVacuum, pic.PLC_Input.dmc.MainVacValveOpen, pic.PLC_Input.dmc.MainVacValveClose); //보류
                    ToggleStateSet(togVent, pic.PLC_Output.dmc.JigTotalVent);
                    ToggleStateSet(togLeakCheck, pic.PLC_Input.dmc.LeakCheckNozzle_Up, pic.PLC_Input.dmc.LeakCheckNozzle_Down);
                    ToggleStateSet(togFMainValve, pic.PLC_Output.dmc.SupplyMainValve);
                    ToggleStateSet(togFVentValve, pic.PLC_Output.dmc.SupplyVentValve);
                    ToggleStateSet(togFN2Valve, pic.PLC_Output.dmc.SupplyN2Valve);
                    ToggleStateSet(togFTrayValve, pic.PLC_Output.dmc.SupplyTrayValve);
                    ToggleStateSet(togFPipeY, pic.PLC_Input.dmc.SupplyYCylFwd, pic.PLC_Input.dmc.SupplyYCylBwd);
                    ToggleStateSet(togFPipeZ, pic.PLC_Input.dmc.SupplyZCylUp, pic.PLC_Input.dmc.SupplyZCylDown);
                    ToggleStateSet(togDCouplerValve, pic.PLC_Output.dmc.TrayAutoCouplerN2Valve);
                    ToggleStateSet(togDVentValve, pic.PLC_Output.dmc.DrainVentValve);
                    ToggleStateSet(togDN2Valve, pic.PLC_Output.dmc.DrainN2Valve);
                    ToggleStateSet(togDOutValve, pic.PLC_Output.dmc.DrainOutValve);
                    ToggleStateSet(togDPipeY, pic.PLC_Output.dmc.DMCDrainPipeYCtrl);
                    ToggleStateSet(togHpr1, pic.PLC_Output.dmc.VaccumLane1Ctrl);
                    ToggleStateSet(togHpr2, pic.PLC_Output.dmc.VaccumLane2Ctrl);
                    ToggleStateSet(togHpr3, pic.PLC_Output.dmc.VaccumLane3Ctrl);
                    ToggleStateSet(togHpr4, pic.PLC_Output.dmc.VaccumLane4Ctrl);
                    ToggleStateSet(togHpr5, pic.PLC_Output.dmc.VaccumLane5Ctrl);
                    ToggleStateSet(togHpr6, pic.PLC_Output.dmc.VaccumLane6Ctrl);
                    ToggleStateSet(togHpr7, pic.PLC_Output.dmc.VaccumLane7Ctrl);
                    ToggleStateSet(togHpr8, pic.PLC_Output.dmc.VaccumLane8Ctrl);
                    ToggleStateSet(togHpr9, pic.PLC_Output.dmc.VaccumLane9Ctrl);
                    ToggleStateSet(togHpr10, pic.PLC_Output.dmc.VaccumLane10Ctrl);
                    ToggleStateSet(togHpr11, pic.PLC_Output.dmc.VaccumLane11Ctrl);
                    ToggleStateSet(togHpr12, pic.PLC_Output.dmc.VaccumLane12Ctrl);
                    ToggleStateSet(togHpr13, pic.PLC_Output.dmc.VaccumLane13Ctrl);
                    ToggleStateSet(togHpr14, pic.PLC_Output.dmc.VaccumLane14Ctrl);
                    ToggleStateSet(togHpr15, pic.PLC_Output.dmc.VaccumLane15Ctrl);
                    ToggleStateSet(togHpr16, pic.PLC_Output.dmc.VaccumLane16Ctrl);
                    ToggleStateSet(togHpr17, pic.PLC_Output.dmc.VaccumLane17Ctrl);
                    ToggleStateSet(togHpr18, pic.PLC_Output.dmc.VaccumLane18Ctrl);
                    ToggleStateSet(togHpr19, pic.PLC_Output.dmc.VaccumLane19Ctrl);
                    ToggleStateSet(togHpr20, pic.PLC_Output.dmc.VaccumLane20Ctrl);
                    ToggleStateSet(togHpr21, pic.PLC_Output.dmc.VaccumLane21Ctrl);
                    ToggleStateSet(togHpr22, pic.PLC_Output.dmc.VaccumLane22Ctrl);
                    ToggleStateSet(togHpr23, pic.PLC_Output.dmc.VaccumLane23Ctrl);
                    ToggleStateSet(togHpr24, pic.PLC_Output.dmc.VaccumLane24Ctrl);
                    ToggleStateSet(togShutter, pic.PLC_Input.dmc.ShutterUp, pic.PLC_Input.dmc.ShutterDown);
                    ToggleStateSet(togDamper, pic.PLC_Input.dmc.AutoDamperOnFeedback1, pic.PLC_Input.dmc.AutoDamperOnFeedback2); //확인필요
                }

                if (old_sel_chamber != sel_chamber)
                {
                    old_sel_chamber = sel_chamber;
                    DMCControl_Load(null, null);
                }
                //dgvIoList.VirtualMode = false;
                this.ResumeLayout();
                OldSelectIO = SelectIO;
            }
            timerRenew.Enabled = true;
        }

        private void DMCControl_Load(object sender, EventArgs e)
        {
            if (SettingInfoClass.SiteSelect != SITE_SELECT.PRE_FA3)
            {
                int sel_chamber = GlobalClass.GetChamberIndex();
                if (sel_chamber >= 0)
                {
                    var pic = GlobalClass.Chamber[sel_chamber].Plc;

                    togSideAlign.Checked = pic.PLC_Output.dmc.AlignSideCtrl;
                    togFrontAlign.Checked = pic.PLC_Output.dmc.AlignFrontCtrl;
                    togTrayUpDown.Checked = pic.PLC_Output.dmc.DMCPipeZCtrl;
                    togJog.Checked = pic.PLC_Motor_Drive_Bit.JogOn;

                    togMainVacuum.Checked = pic.PLC_Output.dmc.MainVaccumCtrl; //베큠은 메인하나인지? 밑에 베큠은 필요없는건지? 확인필요
                    //togVacuum.Checked = pic.PLC_Output.dmc.MainVaccumCtrl;
                    togVent.Checked = pic.PLC_Output.dmc.JigTotalVent; //확인필요
                    togLeakCheck.Checked = pic.PLC_Output.dmc.LeakCheckNozzleCtrl;

                    togFMainValve.Checked = pic.PLC_Output.dmc.SupplyMainValve;
                    togFVentValve.Checked = pic.PLC_Output.dmc.SupplyVentValve;
                    togFN2Valve.Checked = pic.PLC_Output.dmc.SupplyN2Valve;
                    togFTrayValve.Checked = pic.PLC_Output.dmc.SupplyTrayValve;
                    togFPipeY.Checked = pic.PLC_Output.dmc.DMCSupplyPipeYCtrl;
                    togFPipeZ.Checked = pic.PLC_Output.dmc.DMCPipeZCtrl; //위에서 중복인데.. 확인필요

                    togDCouplerValve.Checked = pic.PLC_Output.dmc.TrayAutoCouplerN2Valve;
                    togDVentValve.Checked = pic.PLC_Output.dmc.DrainVentValve;
                    togDN2Valve.Checked = pic.PLC_Output.dmc.DrainN2Valve;
                    togDOutValve.Checked = pic.PLC_Output.dmc.DrainOutValve;
                    togDPipeY.Checked = pic.PLC_Output.dmc.DMCDrainPipeYCtrl;

                    togHpr1.Checked = pic.PLC_Output.dmc.VaccumLane1Ctrl;
                    togHpr2.Checked = pic.PLC_Output.dmc.VaccumLane2Ctrl;
                    togHpr3.Checked = pic.PLC_Output.dmc.VaccumLane3Ctrl;
                    togHpr4.Checked = pic.PLC_Output.dmc.VaccumLane4Ctrl;
                    togHpr5.Checked = pic.PLC_Output.dmc.VaccumLane5Ctrl;
                    togHpr6.Checked = pic.PLC_Output.dmc.VaccumLane6Ctrl;
                    togHpr7.Checked = pic.PLC_Output.dmc.VaccumLane7Ctrl;
                    togHpr8.Checked = pic.PLC_Output.dmc.VaccumLane8Ctrl;
                    togHpr9.Checked = pic.PLC_Output.dmc.VaccumLane9Ctrl;
                    togHpr10.Checked = pic.PLC_Output.dmc.VaccumLane10Ctrl;
                    togHpr11.Checked = pic.PLC_Output.dmc.VaccumLane11Ctrl;
                    togHpr12.Checked = pic.PLC_Output.dmc.VaccumLane12Ctrl;
                    togHpr13.Checked = pic.PLC_Output.dmc.VaccumLane13Ctrl;
                    togHpr14.Checked = pic.PLC_Output.dmc.VaccumLane14Ctrl;
                    togHpr15.Checked = pic.PLC_Output.dmc.VaccumLane15Ctrl;
                    togHpr16.Checked = pic.PLC_Output.dmc.VaccumLane16Ctrl;
                    togHpr17.Checked = pic.PLC_Output.dmc.VaccumLane17Ctrl;
                    togHpr18.Checked = pic.PLC_Output.dmc.VaccumLane18Ctrl;
                    togHpr19.Checked = pic.PLC_Output.dmc.VaccumLane19Ctrl;
                    togHpr20.Checked = pic.PLC_Output.dmc.VaccumLane20Ctrl;
                    togHpr21.Checked = pic.PLC_Output.dmc.VaccumLane21Ctrl;
                    togHpr22.Checked = pic.PLC_Output.dmc.VaccumLane22Ctrl;
                    togHpr23.Checked = pic.PLC_Output.dmc.VaccumLane23Ctrl;
                    togHpr24.Checked = pic.PLC_Output.dmc.VaccumLane24Ctrl;

                    togShutter.Checked = pic.PLC_Output.dmc.ShutterCtrl;
                    togDamper.Checked = pic.PLC_Output.dmc.DamperCtrl;

                    txtJogSpd.Text = pic.PLC_Setting_Value.JogSpeed.ToString("F1");
                    txtMoveSpd.Text = pic.PLC_Setting_Value.MoveSpeed.ToString("F1");
                    txtVelocity.Text = pic.PLC_Motor_Drive_Value.MoveAccel.ToString("F1");
                    txtMoveTimeOut.Text = SettingInfoClass.plcSettings[sel_chamber].DMC_MoveTime;

                    if (pic.PLC_Setting_Value.MoveSpeed == 0 || pic.PLC_Setting_Value.JogSpeed == 0 || pic.PLC_Motor_Drive_Value.MoveAccel == 0)
                    {
                        int move_timeout_value = 0;
                        if (SettingInfoClass.plcSettings[sel_chamber].DMC_MoveTime!=null)
                        move_timeout_value = int.Parse(SettingInfoClass.plcSettings[sel_chamber].DMC_MoveTime) / 1000;
                        txtMoveTimeOut.Text = move_timeout_value.ToString();
                        txtJogSpd.Text = SettingInfoClass.plcSettings[sel_chamber].DMC_JogSpd;
                        txtMoveSpd.Text = SettingInfoClass.plcSettings[sel_chamber].DMC_MoveSpd;
                        txtVelocity.Text = SettingInfoClass.plcSettings[sel_chamber].DMC_Velocity;

                        //밑에 sel_chamber+1 부분 확인필요
                        IniClass.SetIniValue("CHAMBER" + (sel_chamber + 1).ToString(), "MoveTimeOut", (move_timeout_value * 1000).ToString(), SettingInfoClass.IniPath);
                        IniClass.SetIniValue("CHAMBER" + (sel_chamber + 1).ToString(), "JogSpd", SettingInfoClass.plcSettings[sel_chamber].DMC_JogSpd, SettingInfoClass.IniPath);
                        IniClass.SetIniValue("CHAMBER" + (sel_chamber + 1).ToString(), "MoveSpd", SettingInfoClass.plcSettings[sel_chamber].DMC_MoveSpd, SettingInfoClass.IniPath);
                        IniClass.SetIniValue("CHAMBER" + (sel_chamber + 1).ToString(), "Velocity", SettingInfoClass.plcSettings[sel_chamber].DMC_Velocity, SettingInfoClass.IniPath);
                    }
                }
            }
        }

        private void Control_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox cb = sender as CheckBox;
            CONTROL_COMMAND cmd = CONTROL_COMMAND.NONE;
            float fdata = 0f;

            int index = GlobalClass.GetChamberIndex();
            if (index < 0) return;
            var chamber = GlobalClass.Chamber[index];

            switch (cb.Name)
            {
                case "togSideAlign":
                    if (cb.Checked) cmd = CONTROL_COMMAND.SIDE_ALIGN_FWD;
                    else cmd = CONTROL_COMMAND.SIDE_ALIGN_BWD;
                    break;

                case "togFrontAlign":
                    break;

                case "togTrayUpDown":
                    break;

                case "togMainVacuum":
                    break;

                case "togVacuum":
                    break;

                case "togVent":
                    break;

                case "togLeakCheck":
                    break;

                case "togFMainValve":
                    break;

                case "togFVentValve":
                    break;

                case "togFN2Valve":
                    break;

                case "togFTrayValve":
                    break;

                case "togFPipeY":
                    break;

                case "togFPipeZ":
                    break;

                case "togDCouplerValve":
                    break;

                case "togDVentValve":
                    break;

                case "togDN2Valve":
                    break;

                case "togDOutValve":
                    break;

                case "togDPipeY":
                    break;

                case "togHpr1":
                    break;

                case "togHpr2":
                    break;

                case "togHpr3":
                    break;

                case "togHpr4":
                    break;

                case "togHpr5":
                    break;

                case "togHpr6":
                    break;

                case "togHpr7":
                    break;

                case "togHpr8":
                    break;

                case "togHpr9":
                    break;

                case "togHpr10":
                    break;

                case "togHpr11":
                    break;

                case "togHpr12":
                    break;

                case "togHpr13":
                    break;

                case "togHpr14":
                    break;

                case "togHpr15":
                    break;

                case "togHpr16":
                    break;

                case "togHpr17":
                    break;

                case "togHpr18":
                    break;

                case "togHpr19":
                    break;

                case "togHpr20":
                    break;

                case "togHpr21":
                    break;

                case "togHpr22":
                    break;

                case "togHpr23":
                    break;

                case "togHpr24":
                    break;

                case "togShutter":
                    break;

                case "togDamper":
                    break;
            }

            if (cmd != CONTROL_COMMAND.NONE)
            {
                ControlCommandData ccd = new ControlCommandData();
                ccd.cmd = cmd;
                ccd.data = fdata;
                if (index >= 0) GlobalClass.Chamber[index].PLCCommand(ccd);
            }
        }

        private void IoListDataSet(int row_index, string name, bool val)
        {
            dgvIoList.Rows[row_index].Visible = true;
            dgvIoList.Rows[row_index].Cells[0].Value = (row_index + 1).ToString();
            dgvIoList.Rows[row_index].Cells[1].Value = GlobalFunctionClass.AddSpacesBetweenCapitalLetters(name);
            if (val) dgvIoList.Rows[row_index].Cells[2].Value = Properties.Resources.ok;
            else dgvIoList.Rows[row_index].Cells[2].Value = Properties.Resources.ng_red;
        }

        private void IoListDataValueSet(int row_index, string name, double val)
        {
            dgvIoList.Rows[row_index].Visible = true;
            dgvIoList.Rows[row_index].Cells[0].Value = (row_index + 1).ToString();
            dgvIoList.Rows[row_index].Cells[1].Value = GlobalFunctionClass.AddSpacesBetweenCapitalLetters(name);
            dgvIoList.Rows[row_index].Cells[3].Value = val.ToString("F1");
        }

        private void ToggleStateSet(BCCustomControls.BCControls.BCToggleButton ctl, bool check)
        {

            if (ctl.Checked)
            {
                if (check)
                    ctl.OnBackColor = Color.LightBlue;
                else ctl.OnBackColor = Color.Silver;
            }
            else
            {
                if (!check)
                    ctl.OffBackColor = Color.LightBlue;
                else ctl.OffBackColor = Color.Silver;
            }
        }

        private void ToggleStateSet(BCCustomControls.BCControls.BCToggleButton ctl, bool check1, bool check2)
        {

            if (ctl.Checked)
            {
                if (check1)
                    ctl.OnBackColor = Color.LightBlue;
                else ctl.OnBackColor = Color.Silver;
            }
            else
            {
                if (check2)
                    ctl.OffBackColor = Color.LightBlue;
                else ctl.OffBackColor = Color.Silver;
            }
        }

        private void togJog_CheckedChanged(object sender, EventArgs e)
        {
            if (togJog.Checked)
            {
                btnServoLeft.ImageIndex = imgPlcControl.Images.IndexOfKey("left.png");
                btnServoRight.ImageIndex = imgPlcControl.Images.IndexOfKey("right.png");
            }
            else
            {
                btnServoLeft.ImageIndex = imgPlcControl.Images.IndexOfKey("leftload.png");
                btnServoRight.ImageIndex = imgPlcControl.Images.IndexOfKey("rightload.png");
            }
        }

        private void Control_Click(object sender, EventArgs e)
        {
            float fdat = 0f;
            float fval = 0f;
            Button btn = sender as Button;
            CONTROL_COMMAND cmd = CONTROL_COMMAND.NONE;
            int index = GlobalClass.GetChamberIndex();
            SITE_SELECT site_sel = SettingInfoClass.SiteSelect;
            if (index < 0) return;
            var chamber = GlobalClass.Chamber[index];

            switch (chamber.station)
            {
                case STATION.DMC:

                    switch (btn.Name)
                    {
                        case "btnServoHome":
                            //if (togJog.Checked && btn.Enabled) cmd = CONTROL_COMMAND.JOG_HOME;
                            //else if (!togJog.Checked && btn.Enabled) cmd = CONTROL_COMMAND.MANUAL_TRAY_CENTER;
                            break;

                        case "btnJogSpd":
                            break;

                        case "btnMoveSpd":
                            break;

                        case "btnVelocity":
                            break;

                        case "btnMoveTimeOut":
                            break;

                        case "btnNZCntReset":
                            break;

                        case "btnServoValueP":
                            break;

                        case "btnServoValueV":
                            break;

                        case "btnVacOffsetRead":
                            break;

                        case "btnVacOffsetWrite":
                            break;
                    }
                    break;
            }

            if (cmd != CONTROL_COMMAND.NONE)
            {
                ControlCommandData ccd = new ControlCommandData();
                ccd.cmd = cmd;
                GlobalClass.Chamber[index].PLCCommand(ccd);
            }
        }

        private void btnServoLeft_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void btnServoLeft_MouseUp(object sender, MouseEventArgs e)
        {

        }

        private void btnServoRight_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void btnServoRight_MouseUp(object sender, MouseEventArgs e)
        {

        }

        private void cbSelectIO_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectIO = (SELECT_IO)cbSelectIO.SelectedIndex;
        }
    }
}
