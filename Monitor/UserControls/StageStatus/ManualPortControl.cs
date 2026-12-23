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
    public partial class ManualPortControl : UserControl
    {
        public ManualPortControl()
        {
            InitializeComponent();

            dgvIoList.DoubleBuffered(true);

            cbSelectIO.Items.Clear();
            cbSelectIO.DataSource = Enum.GetValues(typeof(SELECT_IO_FA3_MANUAL));
            dgvIoList.Rows.Add(35);
            cbSelectIO.SelectedIndex = 0;
            timerRenew.Enabled = true;
        }

        private void togJog_CheckedChanged(object sender, EventArgs e)
        {
            if (togJogEnable.Checked)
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

        private void ManualMaintenanceControl_Load(object sender, EventArgs e)
        {
            if (SettingInfoClass.SiteSelect != SITE_SELECT.PRE_FA3)
            {
                int sel_chamber = GlobalClass.GetChamberIndex();
                if (sel_chamber >= 0)
                {
                    var chamber = GlobalClass.Chamber[sel_chamber];
                    //PLC 추가
                }
            }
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
                if (chamber.station != STATION.Manual) return;
                this.SuspendLayout();
                //dgvIoList.VirtualMode = true;
                if (OldSelectIO != SelectIO)
                {
                    dgvIoList.Columns[3].Visible = false;
                    dgvIoList.Columns[2].Visible = true;
                    for (int i = 0; i < dgvIoList.Rows.Count; i++) dgvIoList.Rows[i].Visible = false;
                }
                if (chamber.station == STATION.Manual)
                {
                    int item_row = 0;
                    switch (SelectIO)
                    {
                        case (SELECT_IO)SELECT_IO_FA3_MANUAL.PowerBox:
                            IoListDataSet(item_row++, "SystemOnSw", pic.PLC_Input.manu.SystemOnSw_Power);
                            IoListDataSet(item_row++, "SystemOffSw", pic.PLC_Input.manu.SystemOffSw_Power);
                            IoListDataSet(item_row++, "GpsMcbOnState", pic.PLC_Input.manu.GpsMcbOnState_Power);
                            IoListDataSet(item_row++, "GpsMcbIndicatorState", pic.PLC_Input.manu.GpsMcbIndicatorState_Power);
                            IoListDataSet(item_row++, "GpsRcboLEDState", pic.PLC_Input.manu.GpsRcboLEDState_Power);
                            IoListDataSet(item_row++, "GpsMcbCoolingFanState", pic.PLC_Input.manu.GpsMcbCoolingFanState_Power);
                            IoListDataSet(item_row++, "GpsMcbTempCtrlState", pic.PLC_Input.manu.GpsMcbTempCtrlState_Power);
                            IoListDataSet(item_row++, "UpsMcbIndicatorState", pic.PLC_Input.manu.UpsMcbIndicatorState_Power);
                            IoListDataSet(item_row++, "UpsRcboSocketOutletState", pic.PLC_Input.manu.UpsRcboSocketOutletState_Power);
                            IoListDataSet(item_row++, "UpsSafetyDC24VSmpsState", pic.PLC_Input.manu.UpsSafetyDC24VSmpsState_Power);
                            IoListDataSet(item_row++, "SafetySmpsState", pic.PLC_Input.manu.SafetySmpsState_Power);
                            IoListDataSet(item_row++, "McbSafetyDC24VState", pic.PLC_Input.manu.McbSafetyDC24VState_Power);
                            IoListDataSet(item_row++, "McbPLCOutputDC24VState", pic.PLC_Input.manu.McbPLCOutputDC24VState_Power);
                            IoListDataSet(item_row++, "McbAmbientFanDC24VState", pic.PLC_Input.manu.McbAmbientFanDC24VState_Power);
                            IoListDataSet(item_row++, "TempState", pic.PLC_Input.manu.TempState_Power);
                            IoListDataSet(item_row++, "DoorOpenState", pic.PLC_Input.manu.DoorOpenState_PowBox);
                            IoListDataSet(item_row++, "EmsSw", pic.PLC_Input.manu.EmsSw_Power);
                            IoListDataSet(item_row++, "ResetSw_Power", pic.PLC_Input.manu.ResetSw_Power);
                            IoListDataSet(item_row++, "PowerOff", pic.PLC_Input.manu.PowerOff_Power);
                            IoListDataSet(item_row++, "DoorCoolFanRun1", pic.PLC_Input.manu.DoorCoolFanRun1_Power);
                            IoListDataSet(item_row++, "DoorCoolFanRun2", pic.PLC_Input.manu.DoorCoolFanRun2_Power);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3_MANUAL.RemoteBox:
                            IoListDataSet(item_row++, "GpsRcboLEDState", pic.PLC_Input.manu.GpsRcboLEDState_Remote);
                            IoListDataSet(item_row++, "GpsMcbCoolingFanState", pic.PLC_Input.manu.GpsMcbCoolingFanState_Remote);
                            IoListDataSet(item_row++, "GpsMcbTempCtrlState", pic.PLC_Input.manu.GpsMcbTempCtrlState_Remote);
                            IoListDataSet(item_row++, "GpsMcbAmbientSmpsState", pic.PLC_Input.manu.GpsMcbAmbientSmpsState_Remote);
                            IoListDataSet(item_row++, "GpsAmbientFanSmpsState", pic.PLC_Input.manu.GpsAmbientFanSmpsState_Remote);
                            //IoListDataSet(item_row++, "GPSMcbNozzleX_AxisServoAmpState", pic.PLC_Input.manu.GPSMcbNozzleX_AxisServoAmpState_Remote);
                            IoListDataSet(item_row++, "McbAmbientFanDC24VState", pic.PLC_Input.manu.McbAmbientFanDC24VState_Remote);
                            IoListDataSet(item_row++, "UpsRcboSocketOutletState", pic.PLC_Input.manu.UpsRcboSocketOutletState_Remote);
                            IoListDataSet(item_row++, "TempState", pic.PLC_Input.manu.TempState_Remote);
                            IoListDataSet(item_row++, "DoorOpenState", pic.PLC_Input.manu.DoorOpenState_Remote);
                            IoListDataSet(item_row++, "DoorCoolFanRun1", pic.PLC_Input.manu.DoorCoolFanRun1_Remote);
                            IoListDataSet(item_row++, "DoorCoolFanRun2", pic.PLC_Input.manu.DoorCoolFanRun2_Remote);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3_MANUAL.MainBox:
                            IoListDataSet(item_row++, "GpsMcbOnState", pic.PLC_Input.manu.GpsMcbOnState_Main);
                            IoListDataSet(item_row++, "GpsMcbRcdState", pic.PLC_Input.manu.GpsMcbRcdState_Main);
                            IoListDataSet(item_row++, "GpsMcbSpdState", pic.PLC_Input.manu.GpsMcbSpdState_Main);
                            IoListDataSet(item_row++, "GpsMcbIndicatorState", pic.PLC_Input.manu.GpsMcbIndicatorState_Main);
                            IoListDataSet(item_row++, "GpsRcboLedState", pic.PLC_Input.manu.GpsRcboLedState_Main);
                            IoListDataSet(item_row++, "GpsMcbCoolingFanState", pic.PLC_Input.manu.GpsMcbCoolingFanState_Main);
                            IoListDataSet(item_row++, "GpsMcbPowerMeterState", pic.PLC_Input.manu.GpsMcbPowerMeterState_Main);
                            IoListDataSet(item_row++, "GpsMcbPowerMeterCtrlState", pic.PLC_Input.manu.GpsMcbPowerMeterCtrlState_Main);
                            IoListDataSet(item_row++, "GpsMcbTempCtrlState", pic.PLC_Input.manu.GpsMcbTempCtrlState_Main);
                            //IoListDataSet(item_row++, "UpsMcbRcdState", pic.PLC_Input.manu.UpsMcbRcdState_Main);
                            IoListDataSet(item_row++, "UpsMcbSpdState", pic.PLC_Input.manu.UpsMcbSpdState_Main);
                            IoListDataSet(item_row++, "UpsMcbIndicatorState", pic.PLC_Input.manu.UpsMcbIndicatorState_Main);
                            IoListDataSet(item_row++, "UpsMcbHub24VSmpsState", pic.PLC_Input.manu.UpsMcbHub24VSmpsState_Main);
                            IoListDataSet(item_row++, "UpsMcbGw24VSmpsState", pic.PLC_Input.manu.UpsMcbGw24VSmpsState_Main);
                            IoListDataSet(item_row++, "UpsRcboSoketOutletState", pic.PLC_Input.manu.UpsRcboSoketOutletState_Main);
                            IoListDataSet(item_row++, "HubSmpsState", pic.PLC_Input.manu.HubSmpsState_Main);
                            IoListDataSet(item_row++, "GwSmpsState", pic.PLC_Input.manu.GwSmpsState_Main);
                            IoListDataSet(item_row++, "HubMcbDC24VState", pic.PLC_Input.manu.HubMcbDC24VState_Main);
                            IoListDataSet(item_row++, "Gw1McbDC24VState", pic.PLC_Input.manu.Gw1McbDC24VState_Main);
                            IoListDataSet(item_row++, "Gw2McbDC24VState", pic.PLC_Input.manu.Gw2McbDC24VState_Main);
                            IoListDataSet(item_row++, "HubState", pic.PLC_Input.manu.HubState_Main);
                            IoListDataSet(item_row++, "TempState", pic.PLC_Input.manu.TempState_Main);
                            IoListDataSet(item_row++, "DoorOpenState", pic.PLC_Input.manu.DoorOpenState_Main);
                            IoListDataSet(item_row++, "DoorCoolFanRun1", pic.PLC_Input.manu.DoorCoolFanRun1_Main);
                            IoListDataSet(item_row++, "DoorCoolFanRun2", pic.PLC_Input.manu.DoorCoolFanRun2_Main);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3_MANUAL.Tray:
                            IoListDataSet(item_row++, "ForkDetect", pic.PLC_Input.manu.ForkDetect);
                            IoListDataSet(item_row++, "TrayDetectIn", pic.PLC_Input.manu.TrayDetectIn);
                            IoListDataSet(item_row++, "TrayDetectOut", pic.PLC_Input.manu.TrayDetectOut);
                            IoListDataSet(item_row++, "TrayDetectWrong1", pic.PLC_Input.manu.TrayDetectWrong1);
                            IoListDataSet(item_row++, "TrayDetectWrong2", pic.PLC_Input.manu.TrayDetectWrong2);
                            IoListDataSet(item_row++, "TrayType1", pic.PLC_Input.manu.TrayType1);
                            IoListDataSet(item_row++, "TrayType2", pic.PLC_Input.manu.TrayType2);
                            IoListDataSet(item_row++, "TrayType3", pic.PLC_Input.manu.TrayType3);
                            IoListDataSet(item_row++, "TrayAlignCylBwd_Inlet1", pic.PLC_Input.manu.TrayAlignCylBwd_Inlet1);
                            IoListDataSet(item_row++, "TrayAlignCylFwd_Inlet1", pic.PLC_Input.manu.TrayAlignCylFwd_Inlet1);
                            IoListDataSet(item_row++, "TrayAlignCylBwd_Center1", pic.PLC_Input.manu.TrayAlignCylBwd_Center1);
                            IoListDataSet(item_row++, "TrayAlignCylFwd_Center1", pic.PLC_Input.manu.TrayAlignCylFwd_Center1);
                            IoListDataSet(item_row++, "TrayAlignCylBwd_Inlet2", pic.PLC_Input.manu.TrayAlignCylBwd_Inlet2);
                            IoListDataSet(item_row++, "TrayAlignCylFwd_Inlet2", pic.PLC_Input.manu.TrayAlignCylFwd_Inlet2);
                            IoListDataSet(item_row++, "TrayAlignCylBwd_Center2", pic.PLC_Input.manu.TrayAlignCylBwd_Center2);
                            IoListDataSet(item_row++, "TrayAlignCylFwd_Center2", pic.PLC_Input.manu.TrayAlignCylFwd_Center2);
                            IoListDataSet(item_row++, "TrayAlignCylBwd_Outlet", pic.PLC_Input.manu.TrayAlignCylBwd_Outlet);
                            IoListDataSet(item_row++, "TrayAlignCylFwd_Outlet", pic.PLC_Input.manu.TrayAlignCylFwd_Outlet);
                            IoListDataSet(item_row++, "TrayAlignCylFwd_Outlet", pic.PLC_Input.manu.TrayShiftBwd);
                            IoListDataSet(item_row++, "TrayAlignCylFwd_Outlet", pic.PLC_Input.manu.TrayShiftFwd);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3_MANUAL.JigUnit:
                            IoListDataSet(item_row++, "SystemOnSw", pic.PLC_Input.manu.SystemOnSw_Jig);
                            IoListDataSet(item_row++, "SystemOffSw", pic.PLC_Input.manu.SystemOffSw_Jig);
                            IoListDataSet(item_row++, "EmsSw", pic.PLC_Input.manu.EmsSw_Jig);
                            IoListDataSet(item_row++, "ModeProductSw", pic.PLC_Input.manu.ModeLocal1_Jig);
                            IoListDataSet(item_row++, "ModeMaintSw", pic.PLC_Input.manu.ModeLocal2_Jig);
                            IoListDataSet(item_row++, "ResetSw", pic.PLC_Input.manu.ResetSw_Jig);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3_MANUAL.Door:
                            IoListDataSet(item_row++, "ShutterUp", pic.PLC_Input.manu.ShutterUp);
                            IoListDataSet(item_row++, "ShutterDown", pic.PLC_Input.manu.ShutterDown);
                            IoListDataSet(item_row++, "SafetyDoorLockCenter", pic.PLC_Input.manu.SafetyDoorLockCenter);
                            IoListDataSet(item_row++, "SafetyDoorLockSide", pic.PLC_Input.manu.SafetyDoorLockSide);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3_MANUAL.Other:
                            IoListDataSet(item_row++, "MainCdaPressure", pic.PLC_Input.manu.MainCdaPressure);
                            IoListDataSet(item_row++, "MainCdaPressureOpen1", pic.PLC_Input.manu.MainCdaPressureOpen1);
                            IoListDataSet(item_row++, "MainCdaPressureOpen2", pic.PLC_Input.manu.MainCdaPressureOpen2);
                            IoListDataSet(item_row++, "AmbientInletFan1", pic.PLC_Input.manu.AmbientInletFan1_Chamber);
                            IoListDataSet(item_row++, "AmbientInletFan2", pic.PLC_Input.manu.AmbientInletFan2_Chamber);
                            IoListDataSet(item_row++, "AmbientInletFan3", pic.PLC_Input.manu.AmbientInletFan3_Chamber);
                            IoListDataSet(item_row++, "AmbientOutlentFan1", pic.PLC_Input.manu.AmbientOutlentFan1_Chamber);
                            IoListDataSet(item_row++, "AmbientOutlentFan2", pic.PLC_Input.manu.AmbientOutlentFan2_Chamber);
                            IoListDataSet(item_row++, "AmbientOutlentFan3", pic.PLC_Input.manu.AmbientOutlentFan3_Chamber);
                            IoListDataSet(item_row++, "HandHMI_Connected", pic.PLC_Input.manu.HandHMI_Connected);
                            IoListDataValueSet(item_row++, "AutoDamperOnFeedback1", pic.PLC_Input.pre.AutoDamperOnFeedback1 ? 1 : 0);
                            IoListDataValueSet(item_row++, "AutoDamperOnFeedback2", pic.PLC_Input.pre.AutoDamperOnFeedback2 ? 1 : 0);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3_MANUAL.Output:
                            dgvIoList.Columns[2].Visible = false;
                            dgvIoList.Columns[3].Visible = true;
                            IoListDataValueSet(item_row++, "ShutterCtrl", pic.PLC_Output.manu.ShutterCtrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "AlignSideCtrl", pic.PLC_Output.manu.AlignSideCtrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "AlignFrontCtrl", pic.PLC_Output.manu.AlignFrontCtrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "TrayShiftCtrl", pic.PLC_Output.manu.TrayShiftCtrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "DoorCenterCtrl", pic.PLC_Output.manu.DoorCenterCtrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "DoorSideCtrl", pic.PLC_Output.manu.DoorSideCtrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "DamperCtrl", pic.PLC_Output.manu.DamperCtrl ? 1 : 0);
                            IoListDataValueSet(item_row++, "SignalTowerLamp1_Solid", pic.PLC_Output.manu.SignalTowerLamp1_Solid ? 1 : 0);
                            IoListDataValueSet(item_row++, "SignalTowerLamp2_Solid", pic.PLC_Output.manu.SignalTowerLamp2_Solid ? 1 : 0);
                            IoListDataValueSet(item_row++, "SignalTowerLamp3_Solid", pic.PLC_Output.manu.SignalTowerLamp3_Solid ? 1 : 0);
                            IoListDataValueSet(item_row++, "SignalTowerLamp4_Solid", pic.PLC_Output.manu.SignalTowerLamp4_Solid ? 1 : 0);
                            IoListDataValueSet(item_row++, "SignalTowerLamp5_Solid", pic.PLC_Output.manu.SignalTowerLamp5_Solid ? 1 : 0);
                            IoListDataValueSet(item_row++, "Buzzer", pic.PLC_Output.manu.Buzzer ? 1 : 0);
                            IoListDataValueSet(item_row++, "ResetSwitchLamp", pic.PLC_Output.manu.ResetSwitchLamp ? 1 : 0);
                            IoListDataValueSet(item_row++, "SystemOffSwitchLamp", pic.PLC_Output.manu.SystemOffSwitchLamp ? 1 : 0);
                            IoListDataValueSet(item_row++, "AlarmLamp", pic.PLC_Output.manu.AlarmLamp ? 1 : 0);
                            IoListDataValueSet(item_row++, "E-STOP", pic.PLC_Output.manu.ESTOP ? 1 : 0);
                            IoListDataValueSet(item_row++, "SignalTowerLamp1_Blink", pic.PLC_Output.manu.SignalTowerLamp1_Blink ? 1 : 0);
                            IoListDataValueSet(item_row++, "SignalTowerLamp2_Blink", pic.PLC_Output.manu.SignalTowerLamp2_Blink ? 1 : 0);
                            IoListDataValueSet(item_row++, "SignalTowerLamp3_Blink", pic.PLC_Output.manu.SignalTowerLamp3_Blink ? 1 : 0);
                            IoListDataValueSet(item_row++, "SignalTowerLamp4_Blink", pic.PLC_Output.manu.SignalTowerLamp4_Blink ? 1 : 0);
                            IoListDataValueSet(item_row++, "SignalTowerLamp5_Blink", pic.PLC_Output.manu.SignalTowerLamp5_Blink ? 1 : 0);
                            IoListDataValueSet(item_row++, "Interlock_Bypass", pic.PLC_Output.manu.Interlock_Bypass ? 1 : 0);
                            break;
                    }

                    ToggleStateSet(togSideAlign, pic.PLC_Input.dmc.TrayAlignCylFwd_Inlet1 && pic.PLC_Input.dmc.TrayAlignCylFwd_Inlet2 && pic.PLC_Input.dmc.TrayAlignCylFwd_Outlet, pic.PLC_Input.dmc.TrayAlignCylBwd_Inlet1 && pic.PLC_Input.dmc.TrayAlignCylBwd_Inlet2 && pic.PLC_Input.dmc.TrayAlignCylBwd_Outlet);
                    ToggleStateSet(togFrontAlign, (pic.PLC_Input.dmc.TrayAlignCylFwd_Center1 && pic.PLC_Input.dmc.TrayAlignCylFwd_Center2), (pic.PLC_Input.dmc.TrayAlignCylBwd_Center1 && pic.PLC_Input.dmc.TrayAlignCylBwd_Center2));
                    ToggleStateSet(togTrayUpDown, pic.PLC_Input.dmc.SupplyZCylUp, pic.PLC_Input.dmc.SupplyZCylDown);
                    ToggleStateSet(togShutter, pic.PLC_Input.dmc.ShutterUp, pic.PLC_Input.dmc.ShutterDown);
                    ToggleStateSet(togDamper, pic.PLC_Input.dmc.AutoDamperOnFeedback1, pic.PLC_Input.dmc.AutoDamperOnFeedback2); //확인필요
                }

                if (old_sel_chamber != sel_chamber)
                {
                    old_sel_chamber = sel_chamber;
                    ManualMaintenanceControl_Load(null, null);
                }
                //dgvIoList.VirtualMode = false;
                this.ResumeLayout();
                OldSelectIO = SelectIO;
            }
            timerRenew.Enabled = true;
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
                    /*if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Product_Tray_Control)) return;
                    else
                    {
                        if (cb.Checked) cmd = CONTROL_COMMAND.SIDE_ALIGN_FWD;
                        else cmd = CONTROL_COMMAND.SIDE_ALIGN_BWD;
                    }*/
                    break;

                case "togFrontAlign":
                    /*if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Product_Tray_Control)) return;
                    else
                    {
                        if (cb.Checked) cmd = CONTROL_COMMAND.CENTER_ALIGN_FWD;
                        else cmd = CONTROL_COMMAND.CENTER_ALIGN_BWD;
                    }*/
                    break;

                case "togShutter":
                    if (cb.Checked) cmd = CONTROL_COMMAND.SHUTTER_OPEN;
                    else cmd = CONTROL_COMMAND.SHUTTER_CLOSE;
                    break;

                case "togDamper":
                    if (cb.Checked) cmd = CONTROL_COMMAND.DAMPER_CLOSE;
                    else cmd = CONTROL_COMMAND.DAMPER_OPEN;
                    break;
            }

            if (cmd != CONTROL_COMMAND.NONE)
            {
                /*ControlCommandData ccd = new ControlCommandData();
                ccd.cmd = cmd;
                ccd.data = fdata;
                if (index >= 0) GlobalClass.Chamber[index].PLCCommand(ccd);*/
            }
        }

        private void cbInterLockBypass_CheckedChanged(object sender, EventArgs e)
        {
            int index = GlobalClass.GetChamberIndex();
            if (index >= 0)
                GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, ((ushort)PLC_WRITE_ADDRESS.C_InterlockBypass), cbInterLockBypass.Checked);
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

        private void btnServoLeft_MouseUp(object sender, MouseEventArgs e)
        {

        }
        private void btnServoLeft_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void btnServoRight_MouseUp(object sender, MouseEventArgs e)
        {

        }

        private void btnServoRight_MouseDown(object sender, MouseEventArgs e)
        {

        }
        private void Control_Click(object sender, EventArgs e)
        {
            float fdat = 0f;
            float fval = 0f;
            CheckBox cb = sender as CheckBox;
            Button btn = sender as Button;
            CONTROL_COMMAND cmd = CONTROL_COMMAND.NONE;
            int index = GlobalClass.GetChamberIndex();
            SITE_SELECT site_sel = SettingInfoClass.SiteSelect;
            if (index < 0) return;
            var chamber = GlobalClass.Chamber[index];

            switch (site_sel)
            {
                case SITE_SELECT.FA3:

                    switch (btn.Name)
                    {
                        case "btnJogHome":

                            if (togJogEnable.Checked && btn.Enabled) cmd = CONTROL_COMMAND.JOG_HOME;
                            else if (!togJogEnable.Checked && btn.Enabled) cmd = CONTROL_COMMAND.MANUAL_TRAY_CENTER;
                            break;

                        case "btnEmergencyStop":
                            break;

                        case "btnCylSpdProd":

                            if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Tray_Setting)) return;
                            else
                            {
                                if (float.TryParse(txtCylSpdProd.Text, out fdat))
                                {
                                    chamber.plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, ((ushort)PLC_WRITE_ADDRESS.DW_JogSpeed), fdat);
                                    IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "CylSpdProd", fdat.ToString(), SettingInfoClass.IniPath);
                                }
                            }
                            break;

                        case "btnCylSpdMan":

                            if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Tray_Setting)) return;
                            else
                            {
                                if (float.TryParse(txtCylSpdMan.Text, out fdat))
                                {
                                    chamber.plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, ((ushort)PLC_WRITE_ADDRESS.DW_MoveSpeed), fdat);
                                    IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "CylSpdMan", fdat.ToString(), SettingInfoClass.IniPath);
                                }
                            }
                            break;

                        case "btnVelocity":
                            if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Tray_Setting)) return;
                            else
                            {
                                if (float.TryParse(txtVelocity.Text, out fdat))
                                {
                                    chamber.plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, ((ushort)PLC_WRITE_ADDRESS.DW_MoveAccel), fdat);
                                    chamber.plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, ((ushort)PLC_WRITE_ADDRESS.DW_MoveDaccel), fdat);
                                    chamber.plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, ((ushort)PLC_WRITE_ADDRESS.DW_JogAccel), fdat);
                                    chamber.plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, ((ushort)PLC_WRITE_ADDRESS.DW_JogDaccel), fdat);
                                    IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "Velocity", fdat.ToString(), SettingInfoClass.IniPath);
                                }
                            }
                            break;

                        case "btnUpHoldTime":
                            UInt32 up_timeout = UInt32.Parse(txtTrayUpTimeOut.Text) * 1000;
                            SettingInfoClass.TrayUpTimeOut = up_timeout;
                            IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "TrayUpTimeOut", up_timeout.ToString(), SettingInfoClass.IniPath);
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
    }
}
