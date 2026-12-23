using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Monitor.userclass.EquipmentClass;
using Monitor;
using static Monitor.userclass.EnumClass;
using Modbus.Device;
using System.IO.Ports;
using Monitor.form;


namespace EnsisFormation.Controls
{
    public partial class PreMaintControl : UserControl
    {
        public ushort[] usIoValue = new ushort[32]; // I/O List
        private IPC_PC.Controls.PrePlcControl prePLC_Control = new IPC_PC.Controls.PrePlcControl();
        

        IOViewState IOViewState = IOViewState.IN;
        public PreMaintControl()
        {
            InitializeComponent();
            GlobalFunctionClass.DoubleBuffered(dgvInputList,true);
            LoadIoList(IOViewState);
            Motion.StartCheck();

            if (SettingInfoClass.SiteSelect == SITE_SELECT.PRE_FA3)
            {
                timerViewer.Enabled = true;
            }

            var combinedList = new List<string>();
            combinedList.AddRange(GlobalClass.OutputList);
            //combinedList.AddRange(GlobalClass.InOutput1List);
            //combinedList.AddRange(GlobalClass.InOutput2List);


            cbOutputList.Items.Clear();
            //cbOutputList.Items.AddRange(GlobalClass.OutputList);
            cbOutputList.Items.AddRange(combinedList.ToArray());
            cbOutputList.SelectedIndex = 0;

            prePLC_Control.SuspendLayout();
            prePLC_Control.Visible = true;
            prePLC_Control.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(prePLC_Control, 2, 0);
            prePLC_Control.ResumeLayout();

            cbUnit.SelectedIndex = 0;
        }


        private void LoadIoList(IOViewState state)
        {
            dgvInputList.Rows.Clear();
            if(state== IOViewState.IN)
            {
                for (int i = 0; i < GlobalClass.InputList.GetLength(0); i++)
                {
                    dgvInputList.Rows.Add(i + 1, GlobalClass.InputList[i]);
                }
            }
            else if (state == IOViewState.OUT)
            {
                for (int i = 0; i < GlobalClass.OutputList.GetLength(0); i++)
                {
                    dgvInputList.Rows.Add(i + 1, GlobalClass.OutputList[i]);
                }
            }
            else if (state == IOViewState.IN2)
            {
                for (int i = 0; i < GlobalClass.Input2List.GetLength(0); i++)
                {
                    dgvInputList.Rows.Add(i + 1, GlobalClass.Input2List[i]);
                }
            }
            else if (state == IOViewState.IN_FAN)
            {
                for (int i = 0; i < GlobalClass.InputFanList.GetLength(0); i++)
                {
                    dgvInputList.Rows.Add(i + 1, GlobalClass.InputFanList[i]);
                }
            }
        }
        public void SetIoList()
        {
            for (int i = 0; i < dgvInputList.RowCount; i++)
            {
                if (dgvInputList.Rows[i].Cells[1].Value.ToString().CompareTo("") != 0 && dgvInputList.Rows[i].Cells[1].Value != null)
                {
                    if (i < 2)
                    {
                        if (((usIoValue[i] >> i) & 0x01) > 0)
                        {
                            dgvInputList.Rows[i].Cells[2].Value = Monitor.Properties.Resources.ok;
                        }
                        else
                        {
                            dgvInputList.Rows[i].Cells[2].Value = Monitor.Properties.Resources.ng_red;
                        }
                    }
                    else
                    {
                        if (((usIoValue[i] >> i) & 0x01) > 0)
                        {
                            dgvInputList.Rows[i].Cells[2].Value = Monitor.Properties.Resources.ok;
                        }
                        else
                        {
                            dgvInputList.Rows[i].Cells[2].Value = Monitor.Properties.Resources.ng;
                        }
                    }


                }
            }
        }

        private void timerViewer_Tick(object sender, EventArgs e)
        {
            int boxsel = GlobalClass.GetChamberIndex();
            if (boxsel < 0) return;
            var chamber = GlobalClass.Chamber[boxsel];
            int io_cnt = dgvInputList.RowCount;

            if (io_cnt > 0)
            {
                if(IOViewState == IOViewState.IN)
                {
                    for (int i = 0; i < io_cnt; i++)
                    {
                        if (Motion.stsIn[i].on) dgvInputList.Rows[i].Cells[2].Value = Monitor.Properties.Resources.ok;
                        else dgvInputList.Rows[i].Cells[2].Value = Monitor.Properties.Resources.ng;
                    }
                }
                else if(IOViewState == IOViewState.OUT)
                {
                    for (int i = 0; i < io_cnt; i++)
                    {
                        if (Motion.stsOut[i].on) dgvInputList.Rows[i].Cells[2].Value = Monitor.Properties.Resources.ok;
                        else dgvInputList.Rows[i].Cells[2].Value = Monitor.Properties.Resources.ng;
                    }
                }
                else if (IOViewState == IOViewState.IN2)
                {
                    for (int i = 0; i < io_cnt; i++)
                    {
                        if (Motion.stsIn2[i].on) dgvInputList.Rows[i].Cells[2].Value = Monitor.Properties.Resources.ok;
                        else dgvInputList.Rows[i].Cells[2].Value = Monitor.Properties.Resources.ng;
                    }
                }
                else
                {
                    for (int i = 0; i < io_cnt; i++)
                    {
                        if (Motion.stsIn_Fan[i].on) dgvInputList.Rows[i].Cells[2].Value = Monitor.Properties.Resources.ok;
                        else dgvInputList.Rows[i].Cells[2].Value = Monitor.Properties.Resources.ng;
                    }
                }
            }
            //알람임시제거 250528 센서들 배선상태 이상해보임
            ////ems발생 or 온도 40도 or 스모크센서 감지 (총5개) -> mc다운 + 알람/램프 + sbc(전채널중단) -> 문제해결
            //if (Motion.stsIn[(int)INPUT.IN_EMS_CONTACT1].on ||
            //    Motion.stsIn[(int)INPUT.IN_C_BOX_TEMP_40_ALARM_B].on ||
            //    Motion.stsIn[(int)INPUT.IN_C_BOX_SMOKE_DET_ERROR_B].on ||
            //    Motion.stsIn2[(int)INPUT2.INOUT1_LOCAL_TEMP_40_ALARM].on ||
            //    Motion.stsIn2[(int)INPUT2.INOUT1_LOCAL_SMOKE_DET_ERROR].on)
            //{
            //    Motion.SetDO(OUTPUT.OUT_Z_AXIS_UP_MC_ON, 0);
            //    Motion.SetDO(OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 0);
            //    Motion.SetDO(OUTPUT.OUT_CHARGE_MODULE_MC_ON, 0);

            //    GlobalFunctionClass.StartLampBlink(LAMPCOLOR.RED);
            //    chamber.sbc_client.Stop();

            //    if (Motion.stsIn[(int)INPUT.IN_EMS_CONTACT1].on) chamber.AlarmAdd(ALARM_CODE.EMS_DETECTION, 0, DateTime.Now);
            //    if (Motion.stsIn[(int)INPUT.IN_C_BOX_TEMP_40_ALARM_B].on) chamber.AlarmAdd(ALARM_CODE.C_BOX_TEMP_40, 0, DateTime.Now);
            //    if (Motion.stsIn[(int)INPUT.IN_C_BOX_SMOKE_DET_ERROR_B].on) chamber.AlarmAdd(ALARM_CODE.C_BOX_SMOKE_DETECTION, 0, DateTime.Now);
            //    if (Motion.stsIn2[(int)INPUT2.INOUT1_LOCAL_TEMP_40_ALARM].on) chamber.AlarmAdd(ALARM_CODE.LOCAL_TEMP_40, 0, DateTime.Now);
            //    if (Motion.stsIn2[(int)INPUT2.INOUT1_LOCAL_SMOKE_DET_ERROR].on) chamber.AlarmAdd(ALARM_CODE.LOCAL_SMOKE_DETECTION, 0, DateTime.Now);
            //}
        }

        private void rbInput_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb.Checked)
            {
                timerViewer.Enabled = false;
                IOViewState = IOViewState.IN;
                LoadIoList(IOViewState);
                timerViewer.Enabled = true;
            }
        }

        private void rbOutput_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb.Checked)
            {
                timerViewer.Enabled = false;
                //LoadIoList(IOViewState);
                IOViewState = IOViewState.OUT;
                LoadIoList(IOViewState);
                timerViewer.Enabled = true;
            }
        }

        private void btnOn_Click(object sender, EventArgs e)
        {
            //int selIndex;

            //if (cbOutputList.SelectedIndex < 32)
            Motion.SetDO(cbOutputList.SelectedIndex, 1);
            //else if ((32 <= cbOutputList.SelectedIndex) && (cbOutputList.SelectedIndex < 64))
            //{
            //    selIndex = cbOutputList.SelectedIndex - 32;
            //    Motion.SetDO2(selIndex, 1);
            //}
            //else
            //{
            //    selIndex = cbOutputList.SelectedIndex - 64;
            //    Motion.SetDO3(selIndex, 1);
            //}
        }

        private void btnOff_Click(object sender, EventArgs e)
        {
            //int selIndex;

            //if (cbOutputList.SelectedIndex < 32)
            Motion.SetDO(cbOutputList.SelectedIndex, 0);
            //else if ((32 <= cbOutputList.SelectedIndex) && (cbOutputList.SelectedIndex < 64))
            //{
            //    selIndex = cbOutputList.SelectedIndex - 32;
            //    Motion.SetDO2(selIndex, 0);
            //}
            //else
            //{
            //    selIndex = cbOutputList.SelectedIndex - 64;
            //    Motion.SetDO2(selIndex, 0);
            //}
        }

        private void btnAlarmCodeList_Click(object sender, EventArgs e)
        {
            frmAlarmCode frm = new frmAlarmCode();
            frm.TopMost = true;
            frm.Show();
        }

        private SerialPort portCom = null;
        private ModbusSerialMaster modbusRtu = null;
        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (portCom != null)
                {
                    portCom.Close();
                    portCom = null;
                }

                if (cbCom.SelectedIndex == 0)
                {
                    frmMessage fm = new frmMessage("COM port를 선택하세요!");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                    return;
                }

                portCom = new SerialPort(cbCom.Text, 9600, Parity.None, 8, StopBits.One);
                portCom.ReadTimeout = 1000;
                portCom.WriteTimeout = 1000;
                portCom.Open();

                modbusRtu = ModbusSerialMaster.CreateRtu(portCom);
                lblConnect.BackColor = Color.LimeGreen;
                btnSet.Enabled = true;
                btnGet.Enabled = true;
            }
            catch (Exception ex)
            {
                frmMessage fm = new frmMessage(ex.Message);
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
                lblConnect.BackColor = Color.Red;
            }
        }

        public const byte SLAVE_ADDR = 0x01;
        public const int MAX_VAL = 4000;
        public const double MIN_VOLT = 0.000;     // V
        public const double MAX_VOLT = 10.000;    // V
        public const double MIN_CURR = 4.000;     // mA
        public const double MAX_CURR = 20.000;    // mA

        private void btn_Click(object sender, EventArgs e)
        {
            try
            {
                if (modbusRtu == null)
                {
                    frmMessage fm = new frmMessage("연결 상태를 확인하세요!");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                    return;
                }
                else
                {
                    ushort usRegAddr = (ushort)cbCh.SelectedIndex;
                    ushort usValue = 0x0000;
                    double dValue = Convert.ToDouble(txtOutputValue.Text);
                    double getValueCh1 = 0;
                    double getValueCh2 = 0;
                    var b = sender as Button;

                    switch (b.Name)
                    {
                        case "btnSet":
                            if (cbUnit.SelectedIndex == 0)  // Voltage
                            {
                                if (dValue < MIN_VOLT || dValue > MAX_VOLT)
                                {
                                    frmMessage fm = new frmMessage($"Volate Range Over[{MIN_VOLT:F3} ~ {MAX_VOLT:F3}]");
                                    fm.StartPosition = FormStartPosition.CenterScreen;
                                    fm.ShowDialog();
                                    fm.Dispose();
                                    fm = null;
                                    return;
                                }

                                usValue = (ushort)((MAX_VAL * dValue) / MAX_VOLT);
                            }
                            else                            // Current
                            {
                                if (dValue < MIN_CURR || dValue > MAX_CURR)
                                {
                                    frmMessage fm = new frmMessage($"Current Range Over[{MIN_CURR:F3} ~ {MAX_CURR:F3}]");
                                    fm.StartPosition = FormStartPosition.CenterScreen;
                                    fm.ShowDialog();
                                    fm.Dispose();
                                    fm = null;
                                    return;
                                }

                                usValue = (ushort)((MAX_VAL * dValue) / MAX_CURR);
                            }
                            modbusRtu.WriteSingleRegister(SLAVE_ADDR, usRegAddr, usValue);
                            break;

                        case "btnGet":
                            {
                                ushort[] watercoolingInputValue_Ch1 = modbusRtu.ReadHoldingRegisters(SLAVE_ADDR, 0, 1);
                                ushort[] watercoolingInputValue_Ch2 = modbusRtu.ReadHoldingRegisters(SLAVE_ADDR, 1, 1);

                                if (cbUnit.SelectedIndex == 0) //Voltage
                                {
                                    getValueCh1 = ((double)watercoolingInputValue_Ch1[0] * MAX_VOLT) / MAX_VAL;
                                    getValueCh2 = ((double)watercoolingInputValue_Ch2[0] * MAX_VOLT) / MAX_VAL;
                                    txtInputValue.Text = ("(Ch1) " + getValueCh1 + " V / (Ch2) " + getValueCh2 + " V").ToString(); //테스트
                                }
                                else //Current
                                {
                                    getValueCh1 = ((double)watercoolingInputValue_Ch1[0] * MAX_CURR) / MAX_VAL;
                                    getValueCh2 = ((double)watercoolingInputValue_Ch2[0] * MAX_CURR) / MAX_VAL;
                                    txtInputValue.Text = ("(Ch1) " + getValueCh1 + " mA / (Ch2) " + getValueCh2 + " mA").ToString(); //테스트
                                }
                            }
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                frmMessage fm = new frmMessage("WaterCooling Control Fail! " + ex.Message);
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
        }

        private void cbUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbUnit.SelectedIndex == 0) lblUnitRange.Text = "(0.000 ~ 10.000 V)".ToString();
            else lblUnitRange.Text = "(4.000 ~ 20.000 mA)".ToString();
        }

        private void PreMaintControl_Load(object sender, EventArgs e)
        {
            if(cbCh.Items.Count > 0) cbCh.SelectedIndex = 0;
        }

        private void rbInOutput1_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb.Checked)
            {
                timerViewer.Enabled = false;
                IOViewState = IOViewState.IN2;
                LoadIoList(IOViewState);
                timerViewer.Enabled = true;
            }
        }

        private void rbInOutput2_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb.Checked)
            {
                timerViewer.Enabled = false;
                IOViewState = IOViewState.IN_FAN;
                LoadIoList(IOViewState);
                timerViewer.Enabled = true;
            }
        }
    }
}
