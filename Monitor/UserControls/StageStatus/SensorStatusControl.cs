using Monitor.form;
using Monitor.userclass;
using Monitor.userclass.Chamber;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using static Monitor.userclass.CommunicationDefineClass;
using static Monitor.userclass.EnumClass;
using static Monitor.userclass.Chamber.ChamberProcessClass;
using static Monitor.userclass.EquipmentClass;
using Monitor.UserControls.StageStatus;
using EnsisFormation.Controls;
// test code
#if false // 23.11.09 PLC OPCUA
#else //23.11.09 PLC Modbus
#endif

namespace Monitor.UserControls
{
    public partial class SensorStatusControl : UserControl
    {
        RealTimeChannelControl RealCtl = new RealTimeChannelControl();
        MaintenanceControl MaintCtl = new MaintenanceControl();
        EquipmentOperationControl EqpCtl = new EquipmentOperationControl();
        PackMLControl PackMLCtl = new PackMLControl();
        ManualPortControl ManualMaintCtl = new ManualPortControl();
        PreMaintControl PreMaintCtl = new PreMaintControl();
        PreProductControl PreEqpCtl = new PreProductControl();
        DMCControl DMCCtl = new DMCControl();
        ChamberStatusControl chamberStatusControl1;
        subcontrol.BoxSelectControl boxSelectControl1;
        StageStatus.SubControl.BoxDrawControl BoxControls = new StageStatus.SubControl.BoxDrawControl();
        MainControl MainCtl = new MainControl();

        frmMain frm = null;

        public SensorStatusControl()
        {
            InitializeComponent();

            chamberStatusControl1 = new ChamberStatusControl();
            chamberStatusControl1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(chamberStatusControl1, 0, 1);
            chamberStatusControl1.Location = new Point(227, 27);
            chamberStatusControl1.Size = new Size(1278, 116);
            chamberStatusControl1.TabIndex = 1;
            chamberStatusControl1.VisibleChanged += new EventHandler(chamberStatusControl1_VisibleChanged);

            boxSelectControl1 = new subcontrol.BoxSelectControl();
            boxSelectControl1.SuspendLayout();
            boxSelectControl1.Dock = DockStyle.Fill;
            boxSelectControl1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            boxSelectControl1.TabIndex = 2;
            boxSelectControl1.Location = new Point(4, 33);
            boxSelectControl1.Margin = new Padding(4, 6, 4, 6);
            tableLayoutPanel1.Controls.Add(boxSelectControl1, 0, 1);
            boxSelectControl1.ResumeLayout();

            RealCtl.Visible = false;
            MaintCtl.Visible = false;
            EqpCtl.Visible = false;
            PackMLCtl.Visible = false;
            ManualMaintCtl.Visible = false;
            PreMaintCtl.Visible = false;
            PreEqpCtl.Visible = false;
            DMCCtl.Visible = false;
            MainCtl.Visible = false;


            RealCtl.Dock = DockStyle.Fill;
            MaintCtl.Dock = DockStyle.Fill;
            EqpCtl.Dock = DockStyle.Fill;
            PackMLCtl.Dock = DockStyle.Fill;
            ManualMaintCtl.Dock = DockStyle.Fill;
            PreMaintCtl.Dock = DockStyle.Fill;
            PreEqpCtl.Dock = DockStyle.Fill;
            DMCCtl.Dock = DockStyle.Fill;
            MainCtl.Dock = DockStyle.Fill;

            tableLayoutPanel1.Controls.Add(RealCtl, 0, 2);
            //tableLayoutPanel1.Controls.Add(MaintCtl, 0, 2);
            tableLayoutPanel1.Controls.Add(MaintCtl, 1, 1);
            tableLayoutPanel1.Controls.Add(EqpCtl, 0, 2);
            tableLayoutPanel1.Controls.Add(PackMLCtl, 1,1);
            tableLayoutPanel1.Controls.Add(DMCCtl, 1, 1);
            tableLayoutPanel1.Controls.Add(MainCtl, 0, 1);

            tableLayoutPanel1.Controls.Add(ManualMaintCtl, 1, 1);
            tableLayoutPanel1.Controls.Add(PreMaintCtl, 0, 1);
            tableLayoutPanel1.Controls.Add(PreEqpCtl, 0, 1);

            tableLayoutPanel1.SetColumnSpan(RealCtl, 2);
            //tableLayoutPanel1.SetColumnSpan(MaintCtl, 2);
            tableLayoutPanel1.SetRowSpan(MaintCtl, 2);
            tableLayoutPanel1.SetColumnSpan(EqpCtl, 2);
            tableLayoutPanel1.SetRowSpan(PackMLCtl, 2);
            //tableLayoutPanel1.SetColumnSpan(ManualMaintCtl, 2);
            tableLayoutPanel1.SetRowSpan(ManualMaintCtl, 2);
            tableLayoutPanel1.SetColumnSpan(PreMaintCtl, 2);
            tableLayoutPanel1.SetRowSpan(PreMaintCtl, 2);
            tableLayoutPanel1.SetColumnSpan(PreEqpCtl, 2);
            tableLayoutPanel1.SetRowSpan(PreEqpCtl, 2);
            tableLayoutPanel1.SetRowSpan(DMCCtl, 2);
            tableLayoutPanel1.SetRowSpan(MainCtl, 2);
            tableLayoutPanel1.SetColumnSpan(MainCtl, 2);
            tableLayoutPanel1.SetColumnSpan(chamberStatusControl1, 2);
            boxSelectControl1.ControlClick += BoxSelectControl1_ControlClick;
            boxSelectControl1.SelectChange += BoxSelectControl1_SelectChange;

            timerRealData.Enabled = true;
        }

        private void BoxSelectControl1_SelectChange(int index)
        {
            if ((index >= 0) && (ViewStatus == SENSOR_STATUS.MAINTENANCE))
            {
                chamberStatusControl1.SuspendLayout();
                var chamber = GlobalClass.Chamber[index];
                switch (chamber.station)
                {
                    case STATION.Formation:
                        DMCCtl.Visible = false;
                        ManualMaintCtl.Visible = false;
                        MaintCtl.Visible = true;
                        break;
                    case STATION.DMC:
                        ManualMaintCtl.Visible = false;
                        MaintCtl.Visible = false;
                        DMCCtl.Visible = true;
                        break;
                    case STATION.Manual:
                        DMCCtl.Visible = false;
                        MaintCtl.Visible = false;
                        ManualMaintCtl.Visible = true;
                        break;
                }
                chamberStatusControl1.ResumeLayout();
            }
        }

        private void BoxSelectControl1_ControlClick(object sender, EventArgs e)
        {
         
        }

        private void SensorStatusControl_Load(object sender, EventArgs e)
        {
            // 250421 선행기용, 후에 양산시작하면 한박스 모드 지우고 전체박스 나오게 원복해야함
            //Select(SENSOR_STATUS.MAIN);
            Select(SENSOR_STATUS.MAIN);

        }

        private SENSOR_STATUS ViewStatus = SENSOR_STATUS.REALTIME_CHANNEL;
        public void Select(SENSOR_STATUS ss)
        {
            this.SuspendLayout();
            chamberStatusControl1.SetStage(ss);
            ViewStatus = ss;
            switch (ss)
            {
                case SENSOR_STATUS.MAIN:
                    chamberStatusControl1.Visible = false;
                    boxSelectControl1.Visible = false;
                    btnRealtimeChannel.ForeColor = Color.Black;
                    btnMaintenance.ForeColor = Color.Black;
                    btnOperateEquipment.ForeColor = Color.Black;
                    btnPackML.ForeColor = Color.Black;
                    btnDMC.ForeColor = Color.Black;
                    btnManual.ForeColor = Color.Black;
                    btnMain.ForeColor = Color.LightSeaGreen;
                    RealCtl.Visible = false;
                    EqpCtl.Visible = false;
                    PreEqpCtl.Visible = false;
                    PreMaintCtl.Visible = false;
                    MaintCtl.Visible = false;
                    PackMLCtl.Visible = false;
                    DMCCtl.Visible = false;
                    ManualMaintCtl.Visible = false;
                    MainCtl.Visible = true;
                    break;
                case SENSOR_STATUS.REALTIME_CHANNEL:
                    boxSelectControl1.Visible = false;
                    btnRealtimeChannel.ForeColor = Color.LightSeaGreen;
                    btnMaintenance.ForeColor = Color.Black;
                    btnOperateEquipment.ForeColor = Color.Black; 
                    btnPackML.ForeColor = Color.Black;
                    btnDMC.ForeColor = Color.Black;
                    btnManual.ForeColor = Color.Black;
                    btnMain.ForeColor = Color.Black;
                    MaintCtl.Visible = false;
                    EqpCtl.Visible = false;
                    PackMLCtl.Visible = false;
                    PreMaintCtl.Visible = false;
                    PreEqpCtl.Visible = false;
                    RealCtl.Visible = true;
                    chamberStatusControl1.Visible = true;
                    DMCCtl.Visible = false;
                    ManualMaintCtl.Visible = false;
                    MainCtl.Visible = false;
                    break;
                case SENSOR_STATUS.MAINTENANCE:
                    boxSelectControl1.Visible = true;
                    btnRealtimeChannel.ForeColor = Color.Black;
                    btnMaintenance.ForeColor = Color.LightSeaGreen;
                    btnOperateEquipment.ForeColor = Color.Black;
                    btnPackML.ForeColor = Color.Black;
                    btnDMC.ForeColor = Color.Black;
                    btnManual.ForeColor = Color.Black;
                    btnMain.ForeColor = Color.Black;
                    MainCtl.Visible = false;

                    if (SettingInfoClass.SiteSelect == SITE_SELECT.PRE_FA3)
                    {

                        boxSelectControl1.Visible = false;
                        RealCtl.Visible = false;
                        MaintCtl.Visible = false;
                        EqpCtl.Visible = false;
                        PackMLCtl.Visible = false;
                        PreEqpCtl.Visible = false;
                        PreMaintCtl.Visible = true;
                        chamberStatusControl1.Visible = false;
                        DMCCtl.Visible = false;
                        ManualMaintCtl.Visible = false;
                    }
                    else
                    {
                        RealCtl.Visible = false;
                        EqpCtl.Visible = false;
                        PackMLCtl.Visible = false;
                        PreEqpCtl.Visible = false;
                        PreMaintCtl.Visible = false;
                        ManualMaintCtl.Visible = false;
                        DMCCtl.Visible = false;
                        chamberStatusControl1.Visible = true;
                        //MaintCtl.Visible = true;

                        int sel = GlobalClass.GetChamberIndex();
                        if (sel >= 0) BoxSelectControl1_SelectChange(sel);
                    }
                    break;
                case SENSOR_STATUS.OPERATE_EQUIPMENT:
                    boxSelectControl1.Visible = true;
                    btnRealtimeChannel.ForeColor = Color.Black;
                    btnMaintenance.ForeColor = Color.Black;
                    btnOperateEquipment.ForeColor = Color.LightSeaGreen;
                    btnPackML.ForeColor = Color.Black;
                    btnDMC.ForeColor = Color.Black;
                    btnManual.ForeColor = Color.Black;
                    btnMain.ForeColor = Color.Black;
                    MainCtl.Visible = false;

                    if (SettingInfoClass.SiteSelect== SITE_SELECT.PRE_FA3)
                    {
                        RealCtl.Visible = false;
                        MaintCtl.Visible = false;
                        EqpCtl.Visible = false;
                        PackMLCtl.Visible = false;
                        ManualMaintCtl.Visible = false;
                        PreMaintCtl.Visible = false;
                        PreEqpCtl.Visible = true;
                        boxSelectControl1.Visible = false;
                        chamberStatusControl1.Visible = false;
                        DMCCtl.Visible = false;
                    }
                    else
                    {
                        RealCtl.Visible = false;
                        PackMLCtl.Visible = false;
                        PreEqpCtl.Visible = false;
                        PreMaintCtl.Visible = false;
                        MaintCtl.Visible = false;
                        EqpCtl.Visible = true;
                        chamberStatusControl1.Visible = true;
                        DMCCtl.Visible = false;
                        ManualMaintCtl.Visible = false;
                    }
                    break;
                case SENSOR_STATUS.PACKML:
                    chamberStatusControl1.Visible = true;
                    boxSelectControl1.Visible = true;
                    btnRealtimeChannel.ForeColor = Color.Black;
                    btnMaintenance.ForeColor = Color.Black;
                    btnOperateEquipment.ForeColor = Color.Black;
                    btnPackML.ForeColor = Color.LightSeaGreen;
                    btnDMC.ForeColor = Color.Black;
                    btnManual.ForeColor = Color.Black;
                    btnMain.ForeColor = Color.Black;
                    RealCtl.Visible = false;
                    EqpCtl.Visible = false;
                    PreEqpCtl.Visible = false;
                    PreMaintCtl.Visible = false;
                    MaintCtl.Visible = false;
                    PackMLCtl.Visible = true;
                    DMCCtl.Visible = false;
                    ManualMaintCtl.Visible = false;
                    MainCtl.Visible = false;
                    break;
                case SENSOR_STATUS.DMC:
                    chamberStatusControl1.Visible = true;
                    boxSelectControl1.Visible = true;
                    btnRealtimeChannel.ForeColor = Color.Black;
                    btnMaintenance.ForeColor = Color.Black;
                    btnOperateEquipment.ForeColor = Color.Black;
                    btnPackML.ForeColor = Color.Black;
                    btnDMC.ForeColor = Color.LightSeaGreen;
                    btnManual.ForeColor = Color.Black;
                    btnMain.ForeColor = Color.Black;
                    RealCtl.Visible = false;
                    EqpCtl.Visible = false;
                    PreEqpCtl.Visible = false;
                    PreMaintCtl.Visible = false;
                    MaintCtl.Visible = false;
                    PackMLCtl.Visible = false;
                    DMCCtl.Visible = true;
                    ManualMaintCtl.Visible = false;
                    MainCtl.Visible = false;
                    break;
                case SENSOR_STATUS.MANUAL_PORT:
                    chamberStatusControl1.Visible = true;
                    boxSelectControl1.Visible = true;
                    btnRealtimeChannel.ForeColor = Color.Black;
                    btnMaintenance.ForeColor = Color.Black;
                    btnOperateEquipment.ForeColor = Color.Black;
                    btnPackML.ForeColor = Color.Black;
                    btnDMC.ForeColor = Color.Black;
                    btnManual.ForeColor = Color.LightSeaGreen;
                    btnMain.ForeColor = Color.Black;
                    RealCtl.Visible = false;
                    EqpCtl.Visible = false;
                    PreEqpCtl.Visible = false;
                    PreMaintCtl.Visible = false;
                    MaintCtl.Visible = false;
                    PackMLCtl.Visible = false;
                    DMCCtl.Visible = false;
                    ManualMaintCtl.Visible = true;
                    MainCtl.Visible = false;
                    break;
            }
            this.ResumeLayout();
        }
         
        private void btnSelect1_Click(object sender, EventArgs e)
        {
            var b = sender as Label;
            switch(b.Name)
            {
                case "btnMain":
                    Select(SENSOR_STATUS.MAIN); //250425 내부 싸이클 테스트용으로 주석처리해놓음
                    break;
                case "btnRealtimeChannel":
                    Select(SENSOR_STATUS.REALTIME_CHANNEL);
                    break;
                case "btnMaintenance":
                    Select(SENSOR_STATUS.MAINTENANCE);
                    break;
                case "btnOperateEquipment":
                    Select(SENSOR_STATUS.OPERATE_EQUIPMENT);
                    break;
                case "btnPackML":
                    Select(SENSOR_STATUS.PACKML);
                    break;
                case "btnDMC":
                    Select(SENSOR_STATUS.DMC);
                    break;
                case "btnManual":
                    Select(SENSOR_STATUS.MANUAL_PORT);
                    break;
            }
        }

        private void chamberStatusControl1_VisibleChanged(object sender, EventArgs e)
        {
            int sel = GlobalClass.GetChamberIndex();
            if ((chamberStatusControl1.Visible)&& (sel>=0))
            {
                BoxSelectControl1_SelectChange(sel);

            }
        }

        private void timerRealData_Tick(object sender, EventArgs e)
        {
            // 250421 선행기용, 후에 양산시작하면 한박스 모드 지우고 전체박스 나오게 원복해야함
            timerRealData.Enabled = false;
            string longestString = string.Empty;
            var sel_box = new BoxInfo();
            int index = GlobalClass.GetChamberIndex();

            if ((GlobalClass.Chamber[0].bay > 0) && (GlobalClass.Chamber[0].floor > 0))
            {
                GlobalClass.SetChamberIndex(0);
                QueueClass.ChamberSelectQueue.Clear();
                QueueClass.ChamberSelectQueue.Enqueue(0);
            }
            else
            {
                timerRealData.Enabled = true;
                return;
            }
            
            if (index < 0)
            {
                timerRealData.Enabled = true;
                return;
            }
            else
            {
                this.SuspendLayout();
                //for (int i = 0; i < GlobalClass.BAY_COUNT * GlobalClass.FLOOR_COUNT; i++)
                {
                    var chamber = GlobalClass.Chamber[index];

                    if (chamber.enable)
                    {
                        sel_box.station = chamber.station;
                        sel_box.name = chamber.bay.ToString() + "-" + chamber.floor.ToString();
                        sel_box.status1 = (int)chamber.Status.current_state;
                        if (chamber.Status.key_mode == KEY_MODE.REMOTE)
                            sel_box.status3 = (int)chamber.Status.unit_mode;
                        else
                        {
                            sel_box.status3 = 0;
                        }
                        sel_box.PLCconnectstate = chamber.plc_connected;
                        sel_box.SBCconnectstate = chamber.sbc_connected;
                        sel_box.interlock = chamber.InterlockOccur;
                        sel_box.alarm = chamber.CurrentAlarmsList().Count > 0;
                        sel_box.tray_detect = (!chamber.Plc.PLC_Input.pre.TrayDetectIn) && (!chamber.Plc.PLC_Input.pre.TrayDetectOut);
                        sel_box.tray_engage = false;
                        sel_box.tray_type = chamber.Status.tray_type;
                        if (chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill)
                        {
                            float error_range = 1;
                            int pos_index = chamber.Plc.PLC_Motor_Drive_Value.MovePosIndex;
                            float act_pos = chamber.Plc.PLC_Motor_Drive_Read_Value.ActualPosition;
                            if (pos_index == 0)
                            {
                                float cmd_pos = chamber.Plc.PLC_Motor_Drive_Read_Value.Position_1_Feed;
                                if ((act_pos <= (cmd_pos + error_range)) && (act_pos >= (cmd_pos - error_range))) sel_box.tray_engage = true;
                            }
                        }

                        double avg = 0;
                        int enable_sensor_count = 0;
                        bool sensor_not_connected = false;
                        for (int k = 0; k < GlobalClass.MAX_CHANNEL; k++)
                        {
                            if (chamber.Box.mnt.batttemperature[k] < 200)
                            {
                                avg += chamber.Box.mnt.batttemperature[k];
                                enable_sensor_count++;
                            }
                            else sensor_not_connected = true;
                        }
                        sel_box.battemp = (avg / enable_sensor_count);

                        if (this.frm != null)
                        {
                            if (sensor_not_connected)
                                sel_box.info1 = sel_box.battemp.ToString("F1") + "℃(not connected)";
                            else sel_box.info1 = sel_box.battemp.ToString("F1") + "℃"; // battemp
                            sel_box.info2 = chamber.tray_id; // tray id
                            sel_box.info3 = "STEP " + chamber.Box.mnt.ch[0].step_num.ToString(); // step
                        }
                        else
                        {

                            var cal_time = GlobalFunctionClass.time_t2DateTime(chamber.Box.mnt.cal_time.time);
                            sel_box.info1 = "PRE : " + cal_time.ToString("yyyy-MM-dd HH:mm:ss");
                            sel_box.info2 = "NEXT : " + cal_time.AddMonths(SettingInfoClass.CalibrationSchedule).ToString("yyyy-MM-dd HH:mm:ss");

                            sel_box.info3 = "VER : " + (chamber.Box.mnt.ch_ver[0] / 10.0f).ToString("F1");
                        }
                        sel_box.bay = chamber.bay;
                        sel_box.floor = chamber.floor;
                        sel_box.duplication_check = false;
                    }
                    else
                    {
                        sel_box.name = "0-0";
                        sel_box.status1 = 0;
                        sel_box.status3 = 0;
                        sel_box.PLCconnectstate = false;
                        sel_box.SBCconnectstate = false;
                        sel_box.info1 = "-"; // battemp
                        sel_box.info2 = "-"; // tray id
                        sel_box.info3 = "-"; // step
                        sel_box.bay = 0;
                        sel_box.floor = 0;
                        sel_box.battemp = 0;
                        sel_box.duplication_check = false;
                    }
                    var str = GlobalFunctionClass.FindLongestString(sel_box.info1, sel_box.info2, sel_box.info3);
                    if (longestString.Length < str.Length) longestString = str;

                    if ((chamber.bay > 0) && (chamber.floor > 0))
                    {
                        BoxControls.box_refresh(sel_box);
                    }
                }
                this.ResumeLayout();
            }
            timerRealData.Enabled = true;
        }
    }
}
