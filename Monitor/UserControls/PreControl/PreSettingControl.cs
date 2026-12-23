using Monitor;
using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Monitor.userclass.EquipmentClass;
using static Monitor.userclass.IniClass;

namespace EnsisFormation.Controls
{
    public partial class SettingControl : UserControl
    {

        public SettingControl()
        {
            InitializeComponent();

            GlobalFunctionClass.DoubleBuffered(dgvAxisList, true);

            LoadAxisList();
            tbServoDelay.Text= AutoMotion.ServoDelayTime;
            tbAlignCynliderDelay.Text= AutoMotion.AlignCynliderDelayTime;
            tbTrayDetectDelay.Text= AutoMotion.TrayDetectDelayTime;
            tbShutterDelay.Text= AutoMotion.ShutterDelayTime;
            cbPeriod.Text = GlobalClass.logPeriod.ToString();
            cbEmptyLimitSensor.Checked= AutoMotion.EmptyLimitSensor;
            tbHomePos.Text=AutoMotion.LimitHome.ToString();
        }

        private void LoadAxisList()
        {
            dgvAxisList.Rows.Clear();
            for (int i = 0; i < GlobalClass.AxisList.GetLength(0); i++)
            {
                dgvAxisList.Rows.Add(i + 1, GlobalClass.AxisList[i]);
            }

            SetAxisList();
        }
        private void SetAxisList()
        {
            int item_index = 0;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].name;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].uDriverType;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].nAxisNo;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].dUnit;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].dPulse;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].nServo_Logic;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].nHome_Logic;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].nEL_Logic;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].nAL_Logic;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].nZPhase_Logic;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].nMotorInMode;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].nMotorInModeReverse;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].nMotorOutMode;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].nHomeMode;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].dHomeOffSet;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].nHomeDir;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].nHomeZPhase;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].dHomeVel;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].dHomeAcc;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].dHomeDec;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].dHomeReversVel;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].dHomeEscapeDistance;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].dRunMoveVel;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].dRunMoveAcc;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].dRunMoveDec;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].nSWInterlock;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].dMaxPos;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].dMinPos;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].dMaxVel;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].dMinVel;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].dMaxAcc;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].dMinAcc;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].dMaxDec;
            dgvAxisList["Value", item_index++].Value = Motion.cfgMotion[0].dMinDec;
        }

        private static string GetFile(string file)
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, file + ".ini");
        }

        public static void SaveINI()
        {
            string strSection;
            
            for (int i = 0; i < (int)AXIS.AXIS_MAX; i++)
            {
                strSection = string.Format("AXIS{0}", i);
                IniClass.SetIniValue(strSection, "AXIS_NAME", Motion.cfgMotion[i].name, (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "DRIVER_TYPE", Convert.ToString(Motion.cfgMotion[i].uDriverType), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "AXIS_NO", Convert.ToString(Motion.cfgMotion[i].nAxisNo), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "1CYCLE_COUNT", Convert.ToString(Motion.cfgMotion[i].dUnit), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "PULSE", Convert.ToString(Motion.cfgMotion[i].dPulse), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "SERVO_LOGIC", Convert.ToString(Motion.cfgMotion[i].nServo_Logic), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "HOME_LOGIC", Convert.ToString(Motion.cfgMotion[i].nHome_Logic), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "EL_LOGIC", Convert.ToString(Motion.cfgMotion[i].nEL_Logic), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "AL_LOGIC", Convert.ToString(Motion.cfgMotion[i].nAL_Logic), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "ZPHASE_LOGIC", Convert.ToString(Motion.cfgMotion[i].nZPhase_Logic), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "MOTOR_IN_MODE", Convert.ToString(Motion.cfgMotion[i].nMotorInMode), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "MOTOR_IN_MODE_REVERSE", Convert.ToString(Motion.cfgMotion[i].nMotorInModeReverse), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "MOTOR_OUT_MODE", Convert.ToString(Motion.cfgMotion[i].nMotorOutMode), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "HOME_MODE", Convert.ToString(Motion.cfgMotion[i].nHomeMode), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "HOME_OFFSET", Convert.ToString(Motion.cfgMotion[i].dHomeOffSet), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "HOME_DIR", Convert.ToString(Motion.cfgMotion[i].nHomeDir), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "HOME_Z_PHASE", Convert.ToString(Motion.cfgMotion[i].nHomeZPhase), GetFile(SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "HOME_VEL", Convert.ToString(Motion.cfgMotion[i].dHomeVel), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "HOME_ACC", Convert.ToString(Motion.cfgMotion[i].dHomeAcc), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "HOME_DEC", Convert.ToString(Motion.cfgMotion[i].dHomeDec), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "HOME_REVERS", Convert.ToString(Motion.cfgMotion[i].dHomeReversVel), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "HOME_ESCAPE_DISTANCE", Convert.ToString(Motion.cfgMotion[i].dHomeEscapeDistance), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "RUN_MOVE_VEL", Convert.ToString(Motion.cfgMotion[i].dRunMoveVel), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "RUN_MOVE_ACC", Convert.ToString(Motion.cfgMotion[i].dRunMoveAcc), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "RUN_MOVE_DEC", Convert.ToString(Motion.cfgMotion[i].dRunMoveDec), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "SW_INTERLOCK", Convert.ToString(Motion.cfgMotion[i].nSWInterlock), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "POS_MAX", Convert.ToString(Motion.cfgMotion[i].dMaxPos), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "MIN_POS", Convert.ToString(Motion.cfgMotion[i].dMinPos), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "MAX_VEL", Convert.ToString(Motion.cfgMotion[i].dMaxVel), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "MIN_VEL", Convert.ToString(Motion.cfgMotion[i].dMinVel), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "MAX_ACC", Convert.ToString(Motion.cfgMotion[i].dMaxAcc), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "MIN_ACC", Convert.ToString(Motion.cfgMotion[i].dMinAcc), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "MAX_DEC", Convert.ToString(Motion.cfgMotion[i].dMaxDec), (SettingInfoClass.IniPath));
                IniClass.SetIniValue(strSection, "MIN_DEC", Convert.ToString(Motion.cfgMotion[i].dMinDec), (SettingInfoClass.IniPath));
            }
            strSection = "SEQ";
            IniClass.SetIniValue(strSection, "MotionDelay", AutoMotion.ServoDelayTime, (SettingInfoClass.IniPath));
            IniClass.SetIniValue(strSection, "AlignCylinderDelay", AutoMotion.AlignCynliderDelayTime, (SettingInfoClass.IniPath));
            IniClass.SetIniValue(strSection, "TrayDetectDelay", AutoMotion.TrayDetectDelayTime, (SettingInfoClass.IniPath));
            IniClass.SetIniValue(strSection, "ShutterDelay", AutoMotion.ShutterDelayTime, (SettingInfoClass.IniPath));
            
            strSection = "LogPeriod";
            IniClass.SetIniValue(strSection, "Period", GlobalClass.logPeriod.ToString(), (SettingInfoClass.IniPath));

            strSection = "Limit";
            IniClass.SetIniValue(strSection, "EmptySensor", AutoMotion.EmptyLimitSensor?"1":"0", (SettingInfoClass.IniPath));
            IniClass.SetIniValue(SettingInfoClass.IniPath, strSection, "Home", AutoMotion.LimitHome);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            LogClass.LogAdd("System Setting Saved by {ID : " + SettingInfoClass.User_ID + ", Grade : " + SettingInfoClass.User_Grade + "}", EnumClass.HISTORY_LEVEL.HIGH);

            AutoMotion.ServoDelayTime = tbServoDelay.Text;
            AutoMotion.AlignCynliderDelayTime = tbAlignCynliderDelay.Text;
            AutoMotion.TrayDetectDelayTime = tbTrayDetectDelay.Text;
            AutoMotion.ShutterDelayTime = tbShutterDelay.Text;
            AutoMotion.EmptyLimitSensor = cbEmptyLimitSensor.Checked;
            AutoMotion.LimitHome = double.Parse(tbHomePos.Text);
            SettingInfoClass.HistoryLogLevelValue = (EnumClass.HISTORY_LEVEL)cbHistoryLogLevel.SelectedIndex;
            IniClass.SetIniValue("INFO", "HISTORY_LOG_LEVEL", ((int)SettingInfoClass.HistoryLogLevelValue).ToString(), SettingInfoClass.IniPath);

            int item_index = 0;
            Motion.cfgMotion[0].name = Convert.ToString(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].uDriverType = Convert.ToInt32(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].nAxisNo = Convert.ToInt32(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].dUnit = Convert.ToDouble(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].dPulse = Convert.ToDouble(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].nServo_Logic = Convert.ToInt32(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].nHome_Logic = Convert.ToInt32(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].nEL_Logic = Convert.ToInt32(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].nAL_Logic = Convert.ToInt32(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].nZPhase_Logic = Convert.ToInt32(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].nMotorInMode = Convert.ToInt32(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].nMotorInModeReverse = Convert.ToInt32(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].nMotorOutMode = Convert.ToInt32(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].nHomeMode = Convert.ToInt32(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].dHomeOffSet = Convert.ToDouble(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].nHomeDir = Convert.ToInt32(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].nHomeZPhase = Convert.ToInt32(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].dHomeVel = Convert.ToDouble(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].dHomeAcc = Convert.ToDouble(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].dHomeDec = Convert.ToDouble(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].dHomeReversVel = Convert.ToDouble(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].dHomeEscapeDistance = Convert.ToDouble(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].dRunMoveVel = Convert.ToDouble(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].dRunMoveAcc = Convert.ToDouble(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].dRunMoveDec = Convert.ToDouble(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].nSWInterlock = Convert.ToInt32(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].dMaxPos = Convert.ToDouble(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].dMinPos = Convert.ToDouble(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].dMaxVel = Convert.ToDouble(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].dMinVel = Convert.ToDouble(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].dMaxAcc = Convert.ToDouble(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].dMinAcc = Convert.ToDouble(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].dMaxDec = Convert.ToDouble(dgvAxisList["Value", item_index++].Value);
            Motion.cfgMotion[0].dMinDec = Convert.ToDouble(dgvAxisList["Value", item_index++].Value);

            Enum.TryParse<LogPeriod>(cbPeriod.SelectedItem.ToString(), out LogPeriod selectedLogPeriod);
            GlobalClass.logPeriod = selectedLogPeriod;

            SaveINI();

        }

        private void cbEmptyLimitSensor_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void SettingControl_Load(object sender, EventArgs e)
        {
            cbHistoryLogLevel.SelectedIndex = (int)SettingInfoClass.HistoryLogLevelValue;
        }
    }
}
