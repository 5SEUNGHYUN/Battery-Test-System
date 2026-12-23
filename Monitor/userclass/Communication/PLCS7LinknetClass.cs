using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using S7.Net;
using static Monitor.userclass.EnumClass;

namespace Monitor.userclass
{
    public class PLCS7LinknetClass
    {
        #region Private Fields

        private string ip = string.Empty;
        public string GetIp
        {
            get { return ip; }
        }

        private short rack = 0;
        private short slot = 0;

        private Plc device;

        private Thread ReadTh;
        private bool m_checkConnect = false;
        private bool m_reConnect = false;

        private bool m_initConnect = false;

        public Queue<int>[] PLCAlarmMsgQueue = new Queue<int>[GlobalClass.MAX_FLOOR_CNT];


        System.Timers.Timer PLC_Heartbeat = null;
        System.Timers.Timer PLC_Heartbeat_Read = null;
        private System.Timers.Timer connect_retry = null;
        private System.Timers.Timer PublishVariableTimer = null;

        private PLCWriteData LastCmd = new PLCWriteData();

        public PLCWriteData GetLastCmd()
        {
            return LastCmd;
        }

        private UInt32[] heartbeat_cnt = new UInt32[GlobalClass.MAX_BOX_CNT];
        #endregion

        public PLCS7LinknetClass(string ip, short rack, short slot)
        {
            this.ip = ip;
            this.rack = rack;
            this.slot = slot;

            m_reConnect = true;

            for (int i = 0; i < GlobalClass.MAX_FLOOR_CNT; i++)
            {
                PLCAlarmMsgQueue[i] = new Queue<int>();
                PLCAlarmMsgQueue[i].Clear();
            }


            if (connect_retry == null)
            {
                m_initConnect = true;
                connect_retry = new System.Timers.Timer();
                connect_retry.Interval = 1000;
                connect_retry.Elapsed += new ElapsedEventHandler(Connect_Retry);
                connect_retry.Enabled = true;
            }

            if (PLC_Heartbeat == null)
            {
                PLC_Heartbeat = new System.Timers.Timer();
                PLC_Heartbeat.Interval = 1000;
                PLC_Heartbeat.Elapsed += new ElapsedEventHandler(HeartBeat_Write);
                PLC_Heartbeat.Enabled = true;
            }

            Array.Clear(heartbeat_cnt, 0, heartbeat_cnt.Length);

            if (PLC_Heartbeat_Read == null)
            {
                PLC_Heartbeat_Read = new System.Timers.Timer();
                PLC_Heartbeat_Read.Interval = 5000;
                PLC_Heartbeat_Read.Elapsed += new ElapsedEventHandler(Heartbeat_Read);
                if (SettingInfoClass.PLCAliveCheck) PLC_Heartbeat_Read.Enabled = true; // test 시 풀기
            }

            if (ReadTh == null)
            {
                ReadTh = new Thread(new ThreadStart(ReadCheckThread));
                ReadTh.IsBackground = true;
                ReadTh.Start();
            }

        }


        public void Disconnect()
        {
            if (PLC_Heartbeat != null)
            {
                PLC_Heartbeat.Stop();
                PLC_Heartbeat.Dispose();
                PLC_Heartbeat.Close();
                PLC_Heartbeat = null;
            }

            if (PLC_Heartbeat_Read != null)
            {
                PLC_Heartbeat_Read.Stop();
                PLC_Heartbeat_Read.Dispose();
                PLC_Heartbeat_Read.Close();
                PLC_Heartbeat_Read = null;
            }

            if (connect_retry != null)
            {
                connect_retry.Stop();
                connect_retry.Close();
                connect_retry = null;
            }

            if (ReadTh != null)
            {
                ReadTh.Abort();
                ReadTh = null;
            }

            if (PublishVariableTimer != null)
            {
                PublishVariableTimer.Stop();
                PublishVariableTimer.Close();
                PublishVariableTimer = null;
            }

            if (device != null)
            {
                device.Close();
            }

            m_checkConnect = false;
        }

        private bool Connect(string ip, short rack, short slot)
        {
            bool ret = false;
            // 추 후 try catch 풀기
            try
            {
                if (device == null)
                {
                    device = new Plc(CpuType.S71500, ip, rack, slot);

                    device.Open();
                    //device = new SimaticDevice(ip, SimaticDeviceType.S71500 , rack, slot); // rack slot 필요한지?
                    //connection = device.CreateConnection();
                    //// 연결 확인 부분 다듬기 필요 일단 예외로 빠졌을때 retry 하도록 변경
                    //connection.Open();

                    m_reConnect = false;
                    Trace.WriteLine("S7 최초 접속 성공");
                    /*for (int i = 0; i < GlobalClass.Chamber.Length; i++)
                    {
                        if (GlobalClass.Chamber[i].ip_plc.CompareTo(ip) == 0)
                        {
                            GlobalClass.Chamber[i].plc_client = this;
                        }
                    }*/
                }
                ret = true;
            }
            catch (Exception ex)
            {
                ret = false;
                Trace.WriteLine($"S7 Connect Exception(ex: {ex.Message})");
                //if (connect_retry != null) connect_retry.Enabled = true;
            }
            return ret;
        }

        private void Connect_Retry(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (connect_retry != null) connect_retry.Enabled = false;
            bool ret = false;
            if (m_initConnect)
            {
                m_initConnect = false;
                ret = Connect(ip, rack, slot);
            }
            else
            {
                Trace.WriteLine("S7 Connrect Retry Timer 진입:" + DateTime.Now.ToString("HH:mm:ss:fff"));
                try
                {
                    if (device != null)
                    {
                        device.Close();
                        device = null;
                    }
                    ret = Connect(ip, rack, slot);
                    Trace.WriteLine("S7 Connrect Retry Success");
                }
                catch
                {
                    Trace.WriteLine("S7 Connrect Retry Exception");
                    ret = false;
                }
            }

            if (ret)
            {
                m_reConnect = false;
                Trace.WriteLine("S7 Connrect Retry Success");
            }
            else
            {
                Trace.WriteLine("S7 Connrect Retry Exception");
                if (connect_retry != null) connect_retry.Enabled = true;
            }
        }

        private UInt32 heartbeat = 0;
        private void HeartBeat_Write(object sender, System.Timers.ElapsedEventArgs e)
        {
            //PLC_Heartbeat.Enabled = false;
            if (m_checkConnect && !m_reConnect) // 연결시에만 수행
            {
                SITE_SELECT site_sel = SettingInfoClass.SiteSelect;
                switch (site_sel)
                {
                    case SITE_SELECT.FA3:
                        for (int i = 0; i < GlobalClass.Chamber.Length; i++)
                        {
                            var chamber = GlobalClass.Chamber[i];
                            if (chamber.enable && (chamber.ip_plc.CompareTo(ip) == 0))
                            {
                                WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, 0, heartbeat);
                            }
                        }
                        heartbeat++;
                        if (heartbeat >= 2147483647) heartbeat = 0;
                        break;
                }
            }
            //PLC_Heartbeat.Enabled = true;
        }

        private void Heartbeat_Read(object sender, ElapsedEventArgs e)
        {
            PLC_Heartbeat_Read.Enabled = false;
            if (m_checkConnect && !m_reConnect) // 연결시에만 수행
            {
                SITE_SELECT site_sel = SettingInfoClass.SiteSelect;
                switch (site_sel)
                {
                    case SITE_SELECT.FA3:
                        for (int i = 0; i < GlobalClass.Chamber.Length; i++)
                        {
                            var chamber = GlobalClass.Chamber[i];
                            if (chamber.enable && (chamber.ip_plc.CompareTo(ip) == 0))
                            {
                                if(heartbeat_cnt[i] ==chamber.Plc.PLC_Connect.PLC_Heartbeat)
                                {
                                    if (SettingInfoClass.PLCAlarmUse)
                                    {
                                        PLCAlarmMsgQueue[i].Enqueue(GlobalClass.PLC_HEARTBEAT_ALARM_INDEX);
                                    }

                                    m_checkConnect = false;
                                    m_reConnect = true;
                                    PublishVariableTimer.Enabled = false;
                                    if (connect_retry != null) connect_retry.Enabled = true; // true 아닌지?
                                    break;
                                }
                            }
                        }
                        break;
                }
            }
            PLC_Heartbeat_Read.Enabled = true;
        }

        private void ReadCheckThread()
        {
            while (true)
            {
                try
                {
                    if ((device != null) && (!m_reConnect))
                    {
                        m_checkConnect = true;
                        // 시간 측정 필요
                        //Trace.WriteLine($"Read {selFloor} : {DateTime.Now.ToString("HH.mm:ss.fff")}");


                        //Trace.WriteLine($"Read End {selFloor} : {DateTime.Now.ToString("HH.mm:ss.fff")}");
                        if (!ReadRegisters())
                        {
                            Trace.WriteLine($"S7 Read Result False Reconnect Start");
                            m_checkConnect = false;
                            m_reConnect = true;
                            if (connect_retry != null) connect_retry.Enabled = true;
                        }
                    }
                    else
                    {
                        m_checkConnect = false;
                    }
                }
                catch (Exception ex)
                {
                    Trace.WriteLine($"S7 exception : {ex.Message}");
                    m_checkConnect = false;
                    m_reConnect = true;
                    if (PublishVariableTimer != null) PublishVariableTimer.Enabled = false;
                    if (connect_retry != null) connect_retry.Enabled = true; // true 아닌지?
                }
                Application.DoEvents();
                Thread.Sleep(20);
            }
        }

        private static void ConvertEndian(ref int pint32Value)
        {
            byte[] temp = BitConverter.GetBytes(pint32Value);
            Array.Reverse(temp);
            pint32Value = BitConverter.ToInt32(temp, 0);
        }

        private static void ConvertEndian(ref float pfloatValue)
        {
            byte[] temp = BitConverter.GetBytes(pfloatValue);
            Array.Reverse(temp);
            pfloatValue = BitConverter.ToSingle(temp, 0);
        }

        private static void ConvertEndian(ref ushort pshortValue)
        {
            byte[] temp = BitConverter.GetBytes(pshortValue);
            Array.Reverse(temp);
            pshortValue = BitConverter.ToUInt16(temp, 0);
        }

        private void DefSectorToIndex(PLC_ADDRESS_SEC sec, STATION st, out int index,out int count)
        {
            index = GlobalClass.PLC_S7_Address_Section[(int)sec,(int)st];
            count = GlobalClass.PLC_S7_Section_Length[(int)sec, (int)st];
        }

        // 24.10.23 ToList -> Array.Copy 변경 Load 최소화 - yth
        private byte[] ArrayBlockCopy(byte[] srcArr, int index, int length)
        {
            byte[] destArr = new byte[length];
            Array.Copy(srcArr, index, destArr, 0, length);
            return destArr;
        }

        private bool ReadRegisters()
        {
            bool ret = false; 
            int index = 0;
            int count = 0;
            SITE_SELECT site_sel = SettingInfoClass.SiteSelect;
            try
            {
                for (int i = 0; i < GlobalClass.Chamber.Length; i++)
                {
                    var chamber = GlobalClass.Chamber[i];
                    if (chamber.enable && (chamber.ip_plc.CompareTo(ip) == 0) && (chamber.floor > 0))
                    {
                        switch (site_sel)
                        {
                            case SITE_SELECT.FA3:
                                {
                                    DefSectorToIndex(PLC_ADDRESS_SEC.ALARM_DATA, chamber.station, out index, out count);
                                    var plc_read = device.ReadBytes(DataType.DataBlock, SettingInfoClass.S7DB_Num + chamber.floor, 0, index);

                                    DefSectorToIndex(PLC_ADDRESS_SEC.CONNECT, chamber.station, out index, out count);
                                    //PLCAddressMapClass.RegConnect connect = (PLCAddressMapClass.RegConnect)GlobalFunctionClass.ByteToStructure(plc_read.ToList().GetRange(index, count).ToArray(), typeof(PLCAddressMapClass.RegConnect));
                                    PLCAddressMapClass.RegConnect connect = (PLCAddressMapClass.RegConnect)GlobalFunctionClass.ByteToStructure(ArrayBlockCopy(plc_read, index, count), typeof(PLCAddressMapClass.RegConnect));
                                    ConvertEndian(ref connect.PCS_Heartbeat);
                                    ConvertEndian(ref connect.SBC_Heartbeat);
                                    ConvertEndian(ref connect.PLC_Heartbeat);
                                    GlobalClass.Chamber[i].Plc.PLC_Connect = connect;

                                    switch (chamber.station)
                                    {
                                        case STATION.Formation:
                                            {
                                                DefSectorToIndex(PLC_ADDRESS_SEC.INPUT, chamber.station, out index, out count);
                                                GlobalClass.Chamber[i].Plc.PLC_Input.pre = ConvertToPLCPREInput(ArrayBlockCopy(plc_read, index, count));

                                                DefSectorToIndex(PLC_ADDRESS_SEC.OUTPUT, chamber.station, out index, out count);
                                                GlobalClass.Chamber[i].Plc.PLC_Output.pre = ConvertToPLCPREOutput(ArrayBlockCopy(plc_read, index, count));

                                                DefSectorToIndex(PLC_ADDRESS_SEC.INTERLOCK, chamber.station, out index, out count);
                                                PLCAddressMapClass.RegPREInterlock pre_interlock = (PLCAddressMapClass.RegPREInterlock)GlobalFunctionClass.ByteToStructure(ArrayBlockCopy(plc_read, index, count), typeof(PLCAddressMapClass.RegPREInterlock));
                                                ConvertEndian(ref pre_interlock.CalibrationTrayPower);
                                                ConvertEndian(ref pre_interlock.AlignSideFWD);
                                                ConvertEndian(ref pre_interlock.AlignSideBWD);
                                                ConvertEndian(ref pre_interlock.VacuumLane);
                                                ConvertEndian(ref pre_interlock.VentLane);
                                                ConvertEndian(ref pre_interlock.AlignFrontFWD);
                                                ConvertEndian(ref pre_interlock.AlignFrontBWD);
                                                ConvertEndian(ref pre_interlock.CalibrationTrayCylinderFWD);
                                                ConvertEndian(ref pre_interlock.CalibrationTrayCylinderBWD);
                                                ConvertEndian(ref pre_interlock.ShutterOpen);
                                                ConvertEndian(ref pre_interlock.ShutterClose);
                                                ConvertEndian(ref pre_interlock.MainVacuumOpen);
                                                ConvertEndian(ref pre_interlock.MainVacuumClose);
                                                ConvertEndian(ref pre_interlock.SafetyDoor);
                                                ConvertEndian(ref pre_interlock.DriverUp);
                                                ConvertEndian(ref pre_interlock.DriverDown);
                                                GlobalClass.Chamber[i].Plc.PLC_Interlock.pre = pre_interlock;

                                                DefSectorToIndex(PLC_ADDRESS_SEC.FEEDBACK_DATA, chamber.station, out index, out count);
                                                PLCAddressMapClass.RegFeedbackData fbd = (PLCAddressMapClass.RegFeedbackData)GlobalFunctionClass.ByteToStructure(ArrayBlockCopy(plc_read, index, count), typeof(PLCAddressMapClass.RegFeedbackData));
                                                ConvertEndian(ref fbd.VacuumLane1);
                                                ConvertEndian(ref fbd.VacuumLane2);
                                                ConvertEndian(ref fbd.VacuumLane3);
                                                ConvertEndian(ref fbd.ServoValve);
                                                ConvertEndian(ref fbd.VacuumOffset1_0_20_Feed);
                                                ConvertEndian(ref fbd.VacuumOffset1_21_40_Feed);
                                                ConvertEndian(ref fbd.VacuumOffset1_41_60_Feed);
                                                ConvertEndian(ref fbd.VacuumOffset1_61_80_Feed);
                                                ConvertEndian(ref fbd.VacuumOffset1_81_100_Feed);
                                                ConvertEndian(ref fbd.VacuumOffset2_0_20_Feed);
                                                ConvertEndian(ref fbd.VacuumOffset2_21_40_Feed);
                                                ConvertEndian(ref fbd.VacuumOffset2_41_60_Feed);
                                                ConvertEndian(ref fbd.VacuumOffset2_61_80_Feed);
                                                ConvertEndian(ref fbd.VacuumOffset2_81_100_Feed);
                                                ConvertEndian(ref fbd.VacuumOffset3_0_20_Feed);
                                                ConvertEndian(ref fbd.VacuumOffset3_21_40_Feed);
                                                ConvertEndian(ref fbd.VacuumOffset3_41_60_Feed);
                                                ConvertEndian(ref fbd.VacuumOffset3_61_80_Feed);
                                                ConvertEndian(ref fbd.VacuumOffset3_81_100_Feed);
                                                ConvertEndian(ref fbd.ServoValveOffset1_0_20_Feed);
                                                ConvertEndian(ref fbd.ServoValveOffset1_21_40_Feed);
                                                ConvertEndian(ref fbd.ServoValveOffset1_41_60_Feed);
                                                ConvertEndian(ref fbd.ServoValveOffset1_61_80_Feed);
                                                ConvertEndian(ref fbd.ServoValveOffset1_81_100_Feed);
                                                GlobalClass.Chamber[i].Plc.PLC_Feedback_Data = fbd;

                                                DefSectorToIndex(PLC_ADDRESS_SEC.SETTING_real, chamber.station, out index, out count);
                                                PLCAddressMapClass.RegSetting_Value sv = (PLCAddressMapClass.RegSetting_Value)GlobalFunctionClass.ByteToStructure(ArrayBlockCopy(plc_read, index, count), typeof(PLCAddressMapClass.RegSetting_Value));
                                                ConvertEndian(ref sv.NozzleCount); // 24.09.10 Nozzle Count 추가 - yth
                                                ConvertEndian(ref sv.StateCurrent);
                                                ConvertEndian(ref sv.UnitModeCurent);
                                                ConvertEndian(ref sv.JogSpeed);
                                                ConvertEndian(ref sv.MoveSpeed);
                                                ConvertEndian(ref sv.VacuumOffset1_0_20_Set);
                                                ConvertEndian(ref sv.VacuumOffset1_21_40_Set);
                                                ConvertEndian(ref sv.VacuumOffset1_41_60_Set);
                                                ConvertEndian(ref sv.VacuumOffset1_61_80_Set);
                                                ConvertEndian(ref sv.VacuumOffset1_81_100_Set);
                                                ConvertEndian(ref sv.VacuumOffset2_0_20_Set);
                                                ConvertEndian(ref sv.VacuumOffset2_21_40_Set);
                                                ConvertEndian(ref sv.VacuumOffset2_41_60_Set);
                                                ConvertEndian(ref sv.VacuumOffset2_61_80_Set);
                                                ConvertEndian(ref sv.VacuumOffset2_81_100_Set);
                                                ConvertEndian(ref sv.VacuumOffset3_0_20_Set);
                                                ConvertEndian(ref sv.VacuumOffset3_21_40_Set);
                                                ConvertEndian(ref sv.VacuumOffset3_41_60_Set);
                                                ConvertEndian(ref sv.VacuumOffset3_61_80_Set);
                                                ConvertEndian(ref sv.VacuumOffset3_81_100_Set);
                                                ConvertEndian(ref sv.ServoValveOffset1_0_20_Set);
                                                ConvertEndian(ref sv.ServoValveOffset1_21_40_Set);
                                                ConvertEndian(ref sv.ServoValveOffset1_41_60_Set);
                                                ConvertEndian(ref sv.ServoValveOffset1_61_80_Set);
                                                ConvertEndian(ref sv.ServoValveOffset1_81_100_Set);
                                                GlobalClass.Chamber[i].Plc.PLC_Setting_Value = sv;

                                                DefSectorToIndex(PLC_ADDRESS_SEC.MOTOR_DRIVE_bit, chamber.station, out index, out count);
                                                GlobalClass.Chamber[i].Plc.PLC_Motor_Drive_Bit = ConvertToPLCMotorDrive(ArrayBlockCopy(plc_read, index, count));

                                                DefSectorToIndex(PLC_ADDRESS_SEC.MOTOR_DRIVE_real, chamber.station, out index, out count);
                                                PLCAddressMapClass.RegPREMotorDrive_Value mdv = (PLCAddressMapClass.RegPREMotorDrive_Value)GlobalFunctionClass.ByteToStructure(ArrayBlockCopy(plc_read, index, count), typeof(PLCAddressMapClass.RegPREMotorDrive_Value));
                                                ConvertEndian(ref mdv.JogAccel);
                                                ConvertEndian(ref mdv.JogDaccel);
                                                ConvertEndian(ref mdv.MovePosIndex);
                                                ConvertEndian(ref mdv.MoveAccel);
                                                ConvertEndian(ref mdv.MoveDaccel);
                                                ConvertEndian(ref mdv.Position_1);
                                                ConvertEndian(ref mdv.Position_2);
                                                ConvertEndian(ref mdv.Position_3);
                                                ConvertEndian(ref mdv.Position_4);
                                                ConvertEndian(ref mdv.Position_5);
                                                ConvertEndian(ref mdv.Position_6);
                                                GlobalClass.Chamber[i].Plc.PLC_Motor_Drive_Value = mdv;

                                                bool standstill = chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill;
                                                DefSectorToIndex(PLC_ADDRESS_SEC.MOTOR_DRIVE_READ_bit, chamber.station, out index, out count);
                                                GlobalClass.Chamber[i].Plc.PLC_Motor_Drive_Read_Bit = ConvertToPLCMotorDriveRead(ArrayBlockCopy(plc_read, index, count));

                                                if (!standstill && GlobalClass.Chamber[i].Plc.PLC_Motor_Drive_Read_Bit.StandStill)
                                                {
                                                    if (GlobalClass.Chamber[i].plc_client != null)
                                                    {
                                                        GlobalClass.Chamber[i].plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOn, false);
                                                        GlobalClass.Chamber[i].plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOff, true);
                                                    }
                                                }

                                                DefSectorToIndex(PLC_ADDRESS_SEC.MOTOR_DRIVE_READ_real, chamber.station, out index, out count);
                                                PLCAddressMapClass.RegMotorDriveRead_Value mdrv = (PLCAddressMapClass.RegMotorDriveRead_Value)GlobalFunctionClass.ByteToStructure(ArrayBlockCopy(plc_read, index, count), typeof(PLCAddressMapClass.RegMotorDriveRead_Value));
                                                ConvertEndian(ref mdrv.LagDistance);
                                                ConvertEndian(ref mdrv.CmdPosition);
                                                ConvertEndian(ref mdrv.ActualPosition);
                                                ConvertEndian(ref mdrv.ActualVelocity);
                                                ConvertEndian(ref mdrv.ActualTorque);
                                                ConvertEndian(ref mdrv.Position_1_Feed);
                                                ConvertEndian(ref mdrv.Position_2_Feed);
                                                ConvertEndian(ref mdrv.Position_3_Feed);
                                                ConvertEndian(ref mdrv.Position_4_Feed);
                                                ConvertEndian(ref mdrv.Position_5_Feed);
                                                ConvertEndian(ref mdrv.Position_6_Feed);
                                                GlobalClass.Chamber[i].Plc.PLC_Motor_Drive_Read_Value = mdrv;
                                            }
                                            break;

                                        case STATION.DMC:
                                            {
                                                DefSectorToIndex(PLC_ADDRESS_SEC.INPUT, chamber.station, out index, out count);
                                                GlobalClass.Chamber[i].Plc.PLC_Input.dmc = ConvertToPLCDMCInput(ArrayBlockCopy(plc_read, index, count));

                                                DefSectorToIndex(PLC_ADDRESS_SEC.OUTPUT, chamber.station, out index, out count);
                                                GlobalClass.Chamber[i].Plc.PLC_Output.dmc = ConvertToPLCDMCOutput(ArrayBlockCopy(plc_read, index, count));

                                                DefSectorToIndex(PLC_ADDRESS_SEC.INTERLOCK, chamber.station, out index, out count);
                                                PLCAddressMapClass.RegDMCInterlock dmc_interlock = (PLCAddressMapClass.RegDMCInterlock)GlobalFunctionClass.ByteToStructure(ArrayBlockCopy(plc_read, index, count), typeof(PLCAddressMapClass.RegDMCInterlock));
                                                ConvertEndian(ref dmc_interlock.AlignSideFWD_Interlock);
                                                ConvertEndian(ref dmc_interlock.AlignSideBWD_Interlock);
                                                ConvertEndian(ref dmc_interlock.VaccumLane_Interlock);
                                                ConvertEndian(ref dmc_interlock.VentLane_Interlock);
                                                ConvertEndian(ref dmc_interlock.AlignFrontFWD_Interlock);
                                                ConvertEndian(ref dmc_interlock.AlignFrontBWD_Interlock);
                                                ConvertEndian(ref dmc_interlock.LeakNozzleFwd_Interlock);
                                                ConvertEndian(ref dmc_interlock.LeakNozzleBwd_Interlock);
                                                ConvertEndian(ref dmc_interlock.ShutterOpen_Interlock);
                                                ConvertEndian(ref dmc_interlock.ShutterClose_Interlock);
                                                ConvertEndian(ref dmc_interlock.MainVaccumOpen_Interlock);
                                                ConvertEndian(ref dmc_interlock.MainVaccumClose_Interlock);
                                                ConvertEndian(ref dmc_interlock.SafetyDoor_Interlock);
                                                ConvertEndian(ref dmc_interlock.DriverFwd_Interlock);
                                                ConvertEndian(ref dmc_interlock.DriverBwd_Interlock);
                                                ConvertEndian(ref dmc_interlock.ZPipeFwd_Interlock);
                                                ConvertEndian(ref dmc_interlock.ZPipeBwd_Interlock);
                                                ConvertEndian(ref dmc_interlock.SupplyFWD_Interlock);
                                                ConvertEndian(ref dmc_interlock.SupplyBWD_Interlock);
                                                ConvertEndian(ref dmc_interlock.SupplyYFwd_Interlock);
                                                ConvertEndian(ref dmc_interlock.SupplyYBwd_Interlock);
                                                ConvertEndian(ref dmc_interlock.DrainYFwd_Interlock);
                                                ConvertEndian(ref dmc_interlock.DrainYBwd_Interlock);
                                                ConvertEndian(ref dmc_interlock.TrayAutoCouplerN2ValveOpen_Interlock);
                                                ConvertEndian(ref dmc_interlock.TrayAutoCouplerN2ValveClose_Interlock);
                                                ConvertEndian(ref dmc_interlock.SupplyMainValveOpen_Interlock);
                                                ConvertEndian(ref dmc_interlock.SupplyMainValveClose_Interlock);
                                                ConvertEndian(ref dmc_interlock.SupplyVentValveOpen_Interlock);
                                                ConvertEndian(ref dmc_interlock.SupplyVentValveClose_Interlock);
                                                ConvertEndian(ref dmc_interlock.SupplyN2ValveOpen_Interlock);
                                                ConvertEndian(ref dmc_interlock.SupplyN2ValveClose_Interlock);
                                                ConvertEndian(ref dmc_interlock.SupplyTrayValveOpen_Interlock);
                                                ConvertEndian(ref dmc_interlock.SupplyTrayValveClose_Interlock);
                                                ConvertEndian(ref dmc_interlock.DrainVentValveOpen_Interlock);
                                                ConvertEndian(ref dmc_interlock.DrainVentValveClose_Interlock);
                                                ConvertEndian(ref dmc_interlock.DrainN2ValveOpen_Interlock);
                                                ConvertEndian(ref dmc_interlock.DrainN2ValveClose_Interlock);
                                                ConvertEndian(ref dmc_interlock.DrainOutValveOpen_Interlock);
                                                ConvertEndian(ref dmc_interlock.DrainOutValveClose_Interlock);
                                                GlobalClass.Chamber[i].Plc.PLC_Interlock.dmc = dmc_interlock;

                                                DefSectorToIndex(PLC_ADDRESS_SEC.FEEDBACK_DATA, chamber.station, out index, out count);
                                                PLCAddressMapClass.RegDMCFeedbackData dmc_fbd = (PLCAddressMapClass.RegDMCFeedbackData)GlobalFunctionClass.ByteToStructure(ArrayBlockCopy(plc_read, index, count), typeof(PLCAddressMapClass.RegDMCFeedbackData));
                                                ConvertEndian(ref dmc_fbd.VacuumLane1_Feedback);
                                                ConvertEndian(ref dmc_fbd.ServoValve_Feedback);
                                                ConvertEndian(ref dmc_fbd.VacuumOffset1_0_20_Feed);
                                                ConvertEndian(ref dmc_fbd.VacuumOffset1_21_40_Feed);
                                                ConvertEndian(ref dmc_fbd.VacuumOffset1_41_60_Feed);
                                                ConvertEndian(ref dmc_fbd.VacuumOffset1_61_80_Feed);
                                                ConvertEndian(ref dmc_fbd.VacuumOffset1_81_100_Feed);
                                                ConvertEndian(ref dmc_fbd.ServoValveOffset1_0_20_Feed);
                                                ConvertEndian(ref dmc_fbd.ServoValveOffset1_21_40_Feed);
                                                ConvertEndian(ref dmc_fbd.ServoValveOffset1_41_60_Feed);
                                                ConvertEndian(ref dmc_fbd.ServoValveOffset1_61_80_Feed);
                                                ConvertEndian(ref dmc_fbd.ServoValveOffset1_81_100_Feed);
                                                GlobalClass.Chamber[i].Plc.DMC_Feedback_Data = dmc_fbd;

                                                DefSectorToIndex(PLC_ADDRESS_SEC.SETTING_real, chamber.station, out index, out count);
                                                PLCAddressMapClass.RegDMCSetting_Value dmc_sv = (PLCAddressMapClass.RegDMCSetting_Value)GlobalFunctionClass.ByteToStructure(ArrayBlockCopy(plc_read, index, count), typeof(PLCAddressMapClass.RegDMCSetting_Value));
                                                ConvertEndian(ref dmc_sv.JogSpeed);
                                                ConvertEndian(ref dmc_sv.MoveSpeed);
                                                ConvertEndian(ref dmc_sv.VacuumOffset1_0_20_Set);
                                                ConvertEndian(ref dmc_sv.VacuumOffset1_21_40_Set);
                                                ConvertEndian(ref dmc_sv.VacuumOffset1_41_60_Set);
                                                ConvertEndian(ref dmc_sv.VacuumOffset1_61_80_Set);
                                                ConvertEndian(ref dmc_sv.VacuumOffset1_81_100_Set);
                                                ConvertEndian(ref dmc_sv.ServoValveOffset1_0_20_Set);
                                                ConvertEndian(ref dmc_sv.ServoValveOffset1_21_40_Set);
                                                ConvertEndian(ref dmc_sv.ServoValveOffset1_41_60_Set);
                                                ConvertEndian(ref dmc_sv.ServoValveOffset1_61_80_Set);
                                                ConvertEndian(ref dmc_sv.ServoValveOffset1_81_100_Set);
                                                ConvertEndian(ref dmc_sv.UnitModeCurent);
                                                ConvertEndian(ref dmc_sv.StateCurrent);
                                                ConvertEndian(ref dmc_sv.StateRequested);
                                                GlobalClass.Chamber[i].Plc.DMC_Setting_Value = dmc_sv;

                                                DefSectorToIndex(PLC_ADDRESS_SEC.MOTOR_DRIVE_bit, chamber.station, out index, out count);
                                                GlobalClass.Chamber[i].Plc.PLC_Motor_Drive_Bit = ConvertToPLCMotorDrive(ArrayBlockCopy(plc_read, index, count));

                                                DefSectorToIndex(PLC_ADDRESS_SEC.MOTOR_DRIVE_real, chamber.station, out index, out count);
                                                PLCAddressMapClass.RegPREMotorDrive_Value mdv = (PLCAddressMapClass.RegPREMotorDrive_Value)GlobalFunctionClass.ByteToStructure(ArrayBlockCopy(plc_read, index, count), typeof(PLCAddressMapClass.RegPREMotorDrive_Value));
                                                ConvertEndian(ref mdv.JogAccel);
                                                ConvertEndian(ref mdv.JogDaccel);
                                                ConvertEndian(ref mdv.MovePosIndex);
                                                ConvertEndian(ref mdv.MoveAccel);
                                                ConvertEndian(ref mdv.MoveDaccel);
                                                ConvertEndian(ref mdv.Position_1);
                                                ConvertEndian(ref mdv.Position_2);
                                                ConvertEndian(ref mdv.Position_3);
                                                ConvertEndian(ref mdv.Position_4);
                                                ConvertEndian(ref mdv.Position_5);
                                                ConvertEndian(ref mdv.Position_6);
                                                GlobalClass.Chamber[i].Plc.PLC_Motor_Drive_Value = mdv;

                                                bool standstill = chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill;
                                                DefSectorToIndex(PLC_ADDRESS_SEC.MOTOR_DRIVE_READ_bit, chamber.station, out index, out count);
                                                GlobalClass.Chamber[i].Plc.PLC_Motor_Drive_Read_Bit = ConvertToPLCMotorDriveRead(ArrayBlockCopy(plc_read, index, count));

                                                if (!standstill && GlobalClass.Chamber[i].Plc.PLC_Motor_Drive_Read_Bit.StandStill)
                                                {
                                                    /*
                                                    var active_pos = GlobalClass.Chamber[i].Plc.PLC_Motor_Drive_Read_Value.ActualPosition;
                                                    var pos = GlobalClass.Chamber[i].Plc.PLC_Motor_Drive_Value.Position_2;
                                                    if ((active_pos >= (pos - 1)) && (active_pos <= (pos + 1))) GlobalClass.Chamber[i]._NozzleCount = GlobalClass.Chamber[i]._NozzleCount + 1;
                                                    */
                                                    GlobalClass.Chamber[i].plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOn, false);
                                                    GlobalClass.Chamber[i].plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOff, true);
                                                }

                                                DefSectorToIndex(PLC_ADDRESS_SEC.MOTOR_DRIVE_READ_real, chamber.station, out index, out count);
                                                PLCAddressMapClass.RegMotorDriveRead_Value mdrv = (PLCAddressMapClass.RegMotorDriveRead_Value)GlobalFunctionClass.ByteToStructure(ArrayBlockCopy(plc_read, index, count), typeof(PLCAddressMapClass.RegMotorDriveRead_Value));
                                                ConvertEndian(ref mdrv.LagDistance);
                                                ConvertEndian(ref mdrv.CmdPosition);
                                                ConvertEndian(ref mdrv.ActualPosition);
                                                ConvertEndian(ref mdrv.ActualVelocity);
                                                ConvertEndian(ref mdrv.ActualTorque);
                                                ConvertEndian(ref mdrv.Position_1_Feed);
                                                ConvertEndian(ref mdrv.Position_2_Feed);
                                                ConvertEndian(ref mdrv.Position_3_Feed);
                                                ConvertEndian(ref mdrv.Position_4_Feed);
                                                ConvertEndian(ref mdrv.Position_5_Feed);
                                                ConvertEndian(ref mdrv.Position_6_Feed);
                                                GlobalClass.Chamber[i].Plc.PLC_Motor_Drive_Read_Value = mdrv;
                                            }
                                            break;

                                        case STATION.Manual:
                                            {
                                                DefSectorToIndex(PLC_ADDRESS_SEC.INPUT, chamber.station, out index, out count);
                                                GlobalClass.Chamber[i].Plc.PLC_Input.manu = ConvertToPLCMANUALInput(ArrayBlockCopy(plc_read, index, count));

                                                DefSectorToIndex(PLC_ADDRESS_SEC.OUTPUT, chamber.station, out index, out count);
                                                GlobalClass.Chamber[i].Plc.PLC_Output.manu = ConvertToPLCMANUALOutput(ArrayBlockCopy(plc_read, index, count));

                                                DefSectorToIndex(PLC_ADDRESS_SEC.INTERLOCK, chamber.station, out index, out count);
                                                PLCAddressMapClass.RegMANUALInterlock manu_interlock = (PLCAddressMapClass.RegMANUALInterlock)GlobalFunctionClass.ByteToStructure(ArrayBlockCopy(plc_read, index, count), typeof(PLCAddressMapClass.RegMANUALInterlock));
                                                ConvertEndian(ref manu_interlock.AlignSideFWD);
                                                ConvertEndian(ref manu_interlock.AlignSideBWD);
                                                ConvertEndian(ref manu_interlock.AlignFrontFWD);
                                                ConvertEndian(ref manu_interlock.AlignFrontBWD);
                                                ConvertEndian(ref manu_interlock.TrayShiftFWD);
                                                ConvertEndian(ref manu_interlock.TrayShiftBWD);
                                                ConvertEndian(ref manu_interlock.ShutterOpen);
                                                ConvertEndian(ref manu_interlock.ShutterClose);
                                                ConvertEndian(ref manu_interlock.SafetyDoor);
                                                GlobalClass.Chamber[i].Plc.PLC_Interlock.manu = manu_interlock;

                                                DefSectorToIndex(PLC_ADDRESS_SEC.SETTING_real, chamber.station, out index, out count);
                                                PLCAddressMapClass.RegMANUALSetting_Value manu_sv = (PLCAddressMapClass.RegMANUALSetting_Value)GlobalFunctionClass.ByteToStructure(ArrayBlockCopy(plc_read, index, count), typeof(PLCAddressMapClass.RegMANUALSetting_Value));
                                                ConvertEndian(ref manu_sv.UnitModeCurrent);
                                                ConvertEndian(ref manu_sv.StateCurrent);
                                                ConvertEndian(ref manu_sv.StateRequested);
                                                GlobalClass.Chamber[i].Plc.MANUAL_Setting_Value = manu_sv;

                                                DefSectorToIndex(PLC_ADDRESS_SEC.CELL_STATUS_PCS, chamber.station, out index, out count);
                                                GlobalClass.Chamber[i].Plc.MANUAL_CellStatusPCS = ConvertToPLCMANUALCellstatus(ArrayBlockCopy(plc_read, index, count));

                                                DefSectorToIndex(PLC_ADDRESS_SEC.CELL_STATUS_PLC, chamber.station, out index, out count);
                                                GlobalClass.Chamber[i].Plc.MANUAL_CellStatusPLC = ConvertToPLCMANUALCellstatus(ArrayBlockCopy(plc_read, index, count));
                                            }
                                            break;
                                    }

                                    DefSectorToIndex(PLC_ADDRESS_SEC.SERVO_VALVE_bit, chamber.station, out index, out count);
                                    GlobalClass.Chamber[i].Plc.PLC_Servo_Valve_Bit = ConvertToPLCServoValve(ArrayBlockCopy(plc_read, index, count));

                                    DefSectorToIndex(PLC_ADDRESS_SEC.SERVO_VALVE_dword, chamber.station, out index, out count);
                                    PLCAddressMapClass.RegServoValve_Value svv = (PLCAddressMapClass.RegServoValve_Value)GlobalFunctionClass.ByteToStructure(ArrayBlockCopy(plc_read, index, count), typeof(PLCAddressMapClass.RegServoValve_Value));
                                    ConvertEndian(ref svv.ServoValveKpa);
                                    GlobalClass.Chamber[i].Plc.PLC_Servo_Valve_Value = svv;

                                    DefSectorToIndex(PLC_ADDRESS_SEC.WATER_COOLING, chamber.station, out index, out count);
                                    PLCAddressMapClass.RegWaterCooling wc = (PLCAddressMapClass.RegWaterCooling)GlobalFunctionClass.ByteToStructure(ArrayBlockCopy(plc_read, index, count), typeof(PLCAddressMapClass.RegWaterCooling));
                                    ConvertEndian(ref wc.Valve);
                                    GlobalClass.Chamber[i].Plc.PLC_WaterCooling = wc;


                                    DefSectorToIndex(PLC_ADDRESS_SEC.SETTING_bit, chamber.station, out index, out count);
                                    GlobalClass.Chamber[i].Plc.PLC_Setting_Bit = ConvertToPLCSetting(ArrayBlockCopy(plc_read, index, count));

                                    DefSectorToIndex(PLC_ADDRESS_SEC.IP_STATUS, chamber.station, out index, out count);
                                    PLCAddressMapClass.RegIP_Status ip_status = (PLCAddressMapClass.RegIP_Status)GlobalFunctionClass.ByteToStructure(ArrayBlockCopy(plc_read, index, count), typeof(PLCAddressMapClass.RegIP_Status));
                                    ConvertEndian(ref ip_status.PLC_CPU_X2_IP_1);
                                    ConvertEndian(ref ip_status.PLC_CPU_X2_IP_2);
                                    ConvertEndian(ref ip_status.PLC_CPU_X2_IP_3);
                                    ConvertEndian(ref ip_status.PLC_CPU_X2_IP_4);
                                    ConvertEndian(ref ip_status.PLC_CM1_IP_1);
                                    ConvertEndian(ref ip_status.PLC_CM1_IP_2);
                                    ConvertEndian(ref ip_status.PLC_CM1_IP_3);
                                    ConvertEndian(ref ip_status.PLC_CM1_IP_4);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO1_IP_1);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO1_IP_2);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO1_IP_3);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO1_IP_4);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO2_IP_1);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO2_IP_2);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO2_IP_3);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO2_IP_4);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO3_IP_1);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO3_IP_2);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO3_IP_3);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO3_IP_4);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO4_IP_1);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO4_IP_2);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO4_IP_3);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO4_IP_4);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO5_IP_1);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO5_IP_2);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO5_IP_3);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO5_IP_4);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO6_IP_1);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO6_IP_2);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO6_IP_3);
                                    ConvertEndian(ref ip_status.PLC_CM1_IO6_IP_4);
                                    ConvertEndian(ref ip_status.PLC_CM1_HandHMI_IP_1);
                                    ConvertEndian(ref ip_status.PLC_CM1_HandHMI_IP_2);
                                    ConvertEndian(ref ip_status.PLC_CM1_HandHMI_IP_3);
                                    ConvertEndian(ref ip_status.PLC_CM1_HandHMI_IP_4);
                                    ConvertEndian(ref ip_status.PLC_CM2_IP_1);
                                    ConvertEndian(ref ip_status.PLC_CM2_IP_2);
                                    ConvertEndian(ref ip_status.PLC_CM2_IP_3);
                                    ConvertEndian(ref ip_status.PLC_CM2_IP_4);
                                    GlobalClass.Chamber[i].Plc.PLC_IP_Status = ip_status;

                                    DefSectorToIndex(PLC_ADDRESS_SEC.IP_CHANGE_bit, chamber.station, out index, out count);
                                    GlobalClass.Chamber[i].Plc.PLC_IP_Change_Bit = ConvertToPLC_IP_Change(ArrayBlockCopy(plc_read, index, count));

                                    DefSectorToIndex(PLC_ADDRESS_SEC.IP_CHANGE_word, chamber.station, out index, out count);
                                    PLCAddressMapClass.RegIPChange_Value ip_c_v = (PLCAddressMapClass.RegIPChange_Value)GlobalFunctionClass.ByteToStructure(ArrayBlockCopy(plc_read, index, count), typeof(PLCAddressMapClass.RegIPChange_Value));
                                    ConvertEndian(ref ip_c_v.SET_PLC_CPU_X2_IP_1);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CPU_X2_IP_2);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CPU_X2_IP_3);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CPU_X2_IP_4);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IP_1);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IP_2);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IP_3);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IP_4);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO1_IP_1);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO1_IP_2);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO1_IP_3);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO1_IP_4);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO2_IP_1);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO2_IP_2);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO2_IP_3);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO2_IP_4);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO3_IP_1);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO3_IP_2);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO3_IP_3);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO3_IP_4);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO4_IP_1);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO4_IP_2);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO4_IP_3);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO4_IP_4);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO5_IP_1);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO5_IP_2);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO5_IP_3);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO5_IP_4);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO6_IP_1);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO6_IP_2);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO6_IP_3);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_IO6_IP_4);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_HandHMI_IP_1);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_HandHMI_IP_2);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_HandHMI_IP_3);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM1_HandHMI_IP_4);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM2_IP_1);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM2_IP_2);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM2_IP_3);
                                    ConvertEndian(ref ip_c_v.SET_PLC_CM2_IP_4);
                                    GlobalClass.Chamber[i].Plc.PLC_IP_Change_Value = ip_c_v;

                                    DefSectorToIndex(PLC_ADDRESS_SEC.ALARM, chamber.station, out index, out count);
                                    byte[] plc_alarm_cnt = device.ReadBytes(DataType.DataBlock, SettingInfoClass.S7DB_Num + chamber.floor, index, count);
                                    Array.Reverse(plc_alarm_cnt);
                                    UInt32 alarm_count = BitConverter.ToUInt32(plc_alarm_cnt, 0);
                                    if (alarm_count > 0)
                                    {
                                        DefSectorToIndex(PLC_ADDRESS_SEC.ALARM_DATA, chamber.station, out index, out count);
                                        //20240712 alarm addr (650->652) PLC 김주형wn 요청
                                        var plc_alarm = device.ReadBytes(DataType.DataBlock, SettingInfoClass.S7DB_Num + chamber.floor, index, (int)alarm_count * 16);
                                        for (int j = 0; j < alarm_count; j++)
                                        {
                                            PLCAddressMapClass.RegAlarmData ararm_data = (PLCAddressMapClass.RegAlarmData)GlobalFunctionClass.ByteToStructure(plc_alarm.ToList().GetRange((j * 16), 16).ToArray(), typeof(PLCAddressMapClass.RegAlarmData));

                                            ConvertEndian(ref ararm_data._Index);
                                            ConvertEndian(ref ararm_data._ID);
                                            ConvertEndian(ref ararm_data._Category);
                                            ConvertEndian(ref ararm_data._Value);
                                            GlobalClass.Chamber[i].Plc.PLC_Alarm.Alarms[j]._Index = ararm_data._Index;
                                            GlobalClass.Chamber[i].Plc.PLC_Alarm.Alarms[j]._ID = ararm_data._ID;
                                            GlobalClass.Chamber[i].Plc.PLC_Alarm.Alarms[j]._Category = ararm_data._Category;
                                            GlobalClass.Chamber[i].Plc.PLC_Alarm.Alarms[j]._Value = ararm_data._Value;
                                        }

                                        var alarms = chamber.PLCArarms;
                                        for (int j = 0; j < alarm_count; j++)
                                        {
                                            bool alarm_occur = false;
                                            int alarm_index = GlobalClass.Chamber[i].Plc.PLC_Alarm.Alarms[j]._Index;
                                            //PLC error 발생시 챔버 알람 추가
                                            for (int k = 0; k < alarms.Length; k++)
                                            {
                                                if (alarms[alarm_index] == ALARM_STATE.NONE)
                                                {
                                                    GlobalClass.Chamber[i].AlarmAdd(ALARM_CODE.PLC_FAIL + alarm_index, 0, DateTime.Now);
                                                    alarm_occur = true;
                                                    break;
                                                }
                                                else if (alarms[alarm_index] == ALARM_STATE.OCCUR)
                                                {
                                                    alarm_occur = true;
                                                    break;
                                                }
                                            }
                                            if (!alarm_occur)//remove alarm
                                            {
                                                GlobalClass.Chamber[i].RemoveAlarm(ALARM_CODE.PLC_FAIL + alarm_index, 0, DateTime.Now);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        var cur_list = GlobalClass.Chamber[i].CurrentAlarmsList();
                                        List<int> remove_alarm_index = new List<int>();
                                        if (cur_list.Count > 0)
                                        {
                                            foreach (AlarmPack ap in cur_list)
                                            {
                                                if (ap.source == ALARM_SOURCE.PLC)
                                                {
                                                    remove_alarm_index.Add(ap.index);
                                                }
                                            }
                                            foreach (int aindex in remove_alarm_index)
                                            {
                                                GlobalClass.Chamber[i].RemoveAlarm((ALARM_CODE)aindex, 0, DateTime.Now);
                                            }
                                        }
                                    }
                                    GlobalClass.Chamber[i].Plc.PLC_Alarm.AlarmCount = (int)alarm_count;
                                    if (GlobalClass.Chamber[i].Plc.PLC_Motor_Drive_Bit.AlarmResetOn && (alarm_count == 0))
                                    {
                                        GlobalClass.Chamber[i].plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlarmResetOff, true);
                                        GlobalClass.Chamber[i].plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlarmResetOn, false);
                                    }

                                    GlobalClass.Chamber[i].plc_connected = device.IsConnected;
                                    GlobalClass.Chamber[i].Plc.PLC_Data_recv = true;
                                    plc_alarm_cnt = null;
                                }
                                break;
                        }
                    }
                }
                ret = true;
            }
            catch (Exception e)
            {
                Trace.WriteLine(MethodBase.GetCurrentMethod().Name + ":" + e.ToString());
                for (int i = 0; i < GlobalClass.Chamber.Length; i++)
                {
                    if (GlobalClass.Chamber[i].enable && (GlobalClass.Chamber[i].ip_plc.CompareTo(ip) == 0))
                    {
                        GlobalClass.Chamber[i].plc_connected = false;
                    }
                }
            }
            return ret;
        }

#if false //신규
        private PLCAddressMapClass.RegPREInput ConvertToPLCPREInput(byte[] plc_input)
        {
            BitArray bitArray = new BitArray(plc_input);
            PLCAddressMapClass.RegPREInput input = new PLCAddressMapClass.RegPREInput();
    
            // 각 필드에 맞는 비트 인덱스를 매핑
            FieldInfo[] fields = typeof(PLCAddressMapClass.RegPREInput).GetFields();

            for (int i = 0; i < bitArray.Length && i < fields.Length; i++)
            {
                if (fields[i].FieldType == typeof(bool))
                {
                    bool bitValue = bitArray[i];
                    Console.WriteLine($"Setting {fields[i].Name} to {bitValue}");
                    fields[i].SetValue(input, bitValue);
                }
                else
                {
                    Console.WriteLine($"Skipping field {fields[i].Name} because it's not a bool");
                }
            }

            return input;
        }
        /*
        private PLCAddressMapClass.RegPREInput ConvertToPLCPREInput(byte[] plc_input)
        {
            BitArray bitArray = new BitArray(plc_input);
            PLCAddressMapClass.RegPREInput input = new PLCAddressMapClass.RegPREInput();

            Action<bool, int> setField = (bool value, int index) =>
            {
                var fieldInfo = typeof(PLCAddressMapClass.RegPREInput).GetFields()[index];
                fieldInfo.SetValue(input, value);
            };

            for (int i = 0; i < bitArray.Length && i < typeof(PLCAddressMapClass.RegPREInput).GetFields().Length; i++)
            {
                setField(bitArray[i], i);
            }
            return input;
        }*/

        private PLCAddressMapClass.RegDMCInput_Bit ConvertToPLCDMCInput(byte[] plc_input)
        {
            BitArray bitArray = new BitArray(plc_input);
            PLCAddressMapClass.RegDMCInput_Bit input = new PLCAddressMapClass.RegDMCInput_Bit();

            Action<bool, int> setField = (bool value, int index) =>
            {
                var fieldInfo = typeof(PLCAddressMapClass.RegDMCInput_Bit).GetFields()[index];
                fieldInfo.SetValue(input, value);
            };

            for (int i = 0; i < bitArray.Length && i < typeof(PLCAddressMapClass.RegDMCInput_Bit).GetFields().Length; i++)
            {
                setField(bitArray[i], i);
            }
            return input;
        }

        private PLCAddressMapClass.RegMANUALInput ConvertToPLCMANUALInput(byte[] plc_input)
        {
            BitArray bitArray = new BitArray(plc_input);
            PLCAddressMapClass.RegMANUALInput input = new PLCAddressMapClass.RegMANUALInput();

            Action<bool, int> setField = (bool value, int index) =>
            {
                var fieldInfo = typeof(PLCAddressMapClass.RegMANUALInput).GetFields()[index];
                fieldInfo.SetValue(input, value);
            };

            for (int i = 0; i < bitArray.Length && i < typeof(PLCAddressMapClass.RegMANUALInput).GetFields().Length; i++)
            {
                setField(bitArray[i], i);
            }
            return input;
        }

        private PLCAddressMapClass.RegPREOutput ConvertToPLCPREOutput(byte[] plc_output)
        {
            BitArray bitArray = new BitArray(plc_output);
            PLCAddressMapClass.RegPREOutput output = new PLCAddressMapClass.RegPREOutput();

            Action<bool, int> setField = (bool value, int index) =>
            {
                var fieldInfo = typeof(PLCAddressMapClass.RegPREOutput).GetFields()[index];
                fieldInfo.SetValue(output, value);
            };

            for (int i = 0; i < bitArray.Length && i < typeof(PLCAddressMapClass.RegPREOutput).GetFields().Length; i++)
            {
                setField(bitArray[i], i);
            }
            return output;
        }

        private PLCAddressMapClass.RegDMCOutput ConvertToPLCDMCOutput(byte[] plc_output)
        {
            BitArray bitArray = new BitArray(plc_output);
            PLCAddressMapClass.RegDMCOutput output = new PLCAddressMapClass.RegDMCOutput();

            Action<bool, int> setField = (bool value, int index) =>
            {
                var fieldInfo = typeof(PLCAddressMapClass.RegDMCOutput).GetFields()[index];
                fieldInfo.SetValue(output, value);
            };

            for (int i = 0; i < bitArray.Length && i < typeof(PLCAddressMapClass.RegDMCOutput).GetFields().Length; i++)
            {
                setField(bitArray[i], i);
            }
            return output;
        }

        private PLCAddressMapClass.RegMANUALOutput ConvertToPLCMANUALOutput(byte[] plc_output)
        {
            BitArray bitArray = new BitArray(plc_output);
            PLCAddressMapClass.RegMANUALOutput output = new PLCAddressMapClass.RegMANUALOutput();

            Action<bool, int> setField = (bool value, int index) =>
            {
                var fieldInfo = typeof(PLCAddressMapClass.RegMANUALOutput).GetFields()[index];
                fieldInfo.SetValue(output, value);
            };

            for (int i = 0; i < bitArray.Length && i < typeof(PLCAddressMapClass.RegMANUALOutput).GetFields().Length; i++)
            {
                setField(bitArray[i], i);
            }
            return output;
        }

        private PLCAddressMapClass.RegServoValve_Bit ConvertToPLCServoValve(byte[] plc_servo_valve)
        {
            BitArray bitArray = new BitArray(plc_servo_valve);
            PLCAddressMapClass.RegServoValve_Bit servo_valve = new PLCAddressMapClass.RegServoValve_Bit();

            Action<bool, int> setField = (bool value, int index) =>
            {
                var fieldInfo = typeof(PLCAddressMapClass.RegServoValve_Bit).GetFields()[index];
                fieldInfo.SetValue(servo_valve, value);
            };

            for (int i = 0; i < bitArray.Length && i < typeof(PLCAddressMapClass.RegServoValve_Bit).GetFields().Length; i++)
            {
                setField(bitArray[i], i);
            }
            return servo_valve;
        }

        private PLCAddressMapClass.RegPREMotorDrive_Bit ConvertToPLCMotorDrive(byte[] plc_motor_drive)
        {
            BitArray bitArray = new BitArray(plc_motor_drive);
            PLCAddressMapClass.RegPREMotorDrive_Bit motor_drive = new PLCAddressMapClass.RegPREMotorDrive_Bit();

            Action<bool, int> setField = (bool value, int index) =>
            {
                var fieldInfo = typeof(PLCAddressMapClass.RegPREMotorDrive_Bit).GetFields()[index];
                fieldInfo.SetValue(motor_drive, value);
            };

            for (int i = 0; i < bitArray.Length && i < typeof(PLCAddressMapClass.RegPREMotorDrive_Bit).GetFields().Length; i++)
            {
                setField(bitArray[i], i);
            }
            return motor_drive;
        }

        private PLCAddressMapClass.RegPREMotorDriveRead_Bit ConvertToPLCMotorDriveRead(byte[] plc_motor_drive_read)
        {
            BitArray bitArray = new BitArray(plc_motor_drive_read);
            PLCAddressMapClass.RegPREMotorDriveRead_Bit motor_drive_read = new PLCAddressMapClass.RegPREMotorDriveRead_Bit();

            Action<bool, int> setField = (bool value, int index) =>
            {
                var fieldInfo = typeof(PLCAddressMapClass.RegPREMotorDriveRead_Bit).GetFields()[index];
                fieldInfo.SetValue(motor_drive_read, value);
            };

            for (int i = 0; i < bitArray.Length && i < typeof(PLCAddressMapClass.RegPREMotorDriveRead_Bit).GetFields().Length; i++)
            {
                setField(bitArray[i], i);
            }
            return motor_drive_read;
        }

        private PLCAddressMapClass.RegPRESetting_Bit ConvertToPLCSetting(byte[] plc_setting)
        {
            BitArray bitArray = new BitArray(plc_setting);
            PLCAddressMapClass.RegPRESetting_Bit setting = new PLCAddressMapClass.RegPRESetting_Bit();

            Action<bool, int> setField = (bool value, int index) =>
            {
                var fieldInfo = typeof(PLCAddressMapClass.RegPRESetting_Bit).GetFields()[index];
                fieldInfo.SetValue(setting, value);
            };

            for (int i = 0; i < bitArray.Length && i < typeof(PLCAddressMapClass.RegPRESetting_Bit).GetFields().Length; i++)
            {
                setField(bitArray[i], i);
            }
            return setting;
        }

        private PLCAddressMapClass.RegPREIPChange_Bit ConvertToPLC_IP_Change(byte[] plc_ip_change)
        {
            BitArray bitArray = new BitArray(plc_ip_change);
            PLCAddressMapClass.RegPREIPChange_Bit ip_change = new PLCAddressMapClass.RegPREIPChange_Bit();

            Action<bool, int> setField = (bool value, int index) =>
            {
                var fieldInfo = typeof(PLCAddressMapClass.RegPREIPChange_Bit).GetFields()[index];
                fieldInfo.SetValue(ip_change, value);
            };

            for (int i = 0; i < bitArray.Length && i < typeof(PLCAddressMapClass.RegPREIPChange_Bit).GetFields().Length; i++)
            {
                setField(bitArray[i], i);
            }
            return ip_change;
        }

        private PLCAddressMapClass.RegMANUALCellStatus ConvertToPLCMANUALCellStatus(byte[] plc_cell_status)
        {
            BitArray bitArray = new BitArray(plc_cell_status);
            PLCAddressMapClass.RegMANUALCellStatus cell_status = new PLCAddressMapClass.RegMANUALCellStatus();

            Action<bool, int> setField = (bool value, int index) =>
            {
                var fieldInfo = typeof(PLCAddressMapClass.RegMANUALCellStatus).GetFields()[index];
                fieldInfo.SetValue(cell_status, value);
            };

            for (int i = 0; i < bitArray.Length && i < typeof(PLCAddressMapClass.RegMANUALCellStatus).GetFields().Length; i++)
            {
                setField(bitArray[i], i);
            }
            return cell_status;
        }

#else //기존

        //PRE
        private PLCAddressMapClass.RegPREInput ConvertToPLCPREInput(byte[] plc_input)
        {
            BitArray bitArray = new BitArray(plc_input);

            PLCAddressMapClass.RegPREInput input = new PLCAddressMapClass.RegPREInput
            {
                SystemOnSw_Power = bitArray[0],
                SystemOffSw_Power = bitArray[1],
                SystemOnSw_Jig = bitArray[2],
                SystemOffSw_Jig = bitArray[3],
                MainCdaPressure = bitArray[4],
                ShutterUp = bitArray[5],
                ShutterDown = bitArray[6],
                ForkDetect = bitArray[7],
                TrayDetectIn = bitArray[8],
                TrayDetectOut = bitArray[9],
                TrayDetectWrong1 = bitArray[10],
                TrayDetectWrong2 = bitArray[11],
                TrayType1 = bitArray[12],
                TrayType2 = bitArray[13],
                TrayType3 = bitArray[14],
                TrayAlignCylBwd_Inlet1 = bitArray[15],
                TrayAlignCylFwd_Inlet1 = bitArray[16],
                TrayAlignCylBwd_Center1 = bitArray[17],
                TrayAlignCylFwd_Center1 = bitArray[18],
                TrayAlignCylBwd_Inlet2 = bitArray[19],
                TrayAlignCylFwd_Inlet2 = bitArray[20],
                TrayAlignCylBwd_Center2 = bitArray[21],
                TrayAlignCylFwd_Center2 = bitArray[22],
                TrayAlignCylBwd_Outlet = bitArray[23],
                TrayAlignCylFwd_Outlet = bitArray[24],
                AutoCalCylBwd = bitArray[25],
                AutoCalCylFwd = bitArray[26],
                MainVacValveClose = bitArray[27],
                MainVacValveOpen = bitArray[28],
                VacSensorLow_Lane1 = bitArray[29],
                VacSensorHigh_Lane1 = bitArray[30],
                VacSensorLow_Lane2 = bitArray[31],
                VacSensorHigh_Lane2 = bitArray[32],
                VacSensorLow_Lane3 = bitArray[33],
                VacSensorHigh_Lane3 = bitArray[34],
                ServoTrayZaxisFls = bitArray[35],
                ServoTrayZaxisRls = bitArray[36],
                ServoTrayZaxisHome = bitArray[37],
                VacTrapWaterlevel = bitArray[38],
                GpsMcbOnState_Power = bitArray[39],
                GpsMcbIndicatorState_Power = bitArray[40],
                GpsRcboLEDState_Power = bitArray[41],
                GpsMcbCoolingFanState_Power = bitArray[42],
                GpsMcbPowerModuleState_Power = bitArray[43],
                GpsMcbTempCtrlState_Power = bitArray[44],
                GpsMcbInterfaceBoardState_Power = bitArray[45],
                GpsMcbCoolerFanDC24VSmpsState_Power = bitArray[46],
                UpsMcbIndicatorState_Power = bitArray[47],
                UpsRcboSoketOutletState_Power = bitArray[48],
                UpsMcbInterfaceBoardState_Power = bitArray[49],
                UpsSafetyDC24VSmpsState_Power = bitArray[50],
                WaterCoolingSmpsState_Power = bitArray[51],
                SafetySmpsState_Power = bitArray[52],
                McbWaterCoolerFan24VState_Power = bitArray[53],
                McbSafetyDC24VState_Power = bitArray[54],
                McbPLCOutputDC24VState_Power = bitArray[55],
                McbServoCtrlDC24VState_Power = bitArray[56],
                McbAmbientFanDC24VState_Power = bitArray[57],
                GpsRcboLEDState_Remote = bitArray[58],
                GpsMcbCoolingFanState_Remote = bitArray[59],
                GpsMcbTempCtrlState_Remote = bitArray[60],
                GpsMcbFanBoardDC24VSmpsState_Remote = bitArray[61],
                GpsMcbCalibrationTrayState_Remote = bitArray[62],
                GPSMcbTrayZAxisServoAmpState_Remote = bitArray[63],
                McbFanBoard24VState_Remote = bitArray[64],
                UpsRcboSocketOutletState_Remote = bitArray[65],
                GpsMcbOnState_Main = bitArray[66],
                GpsMcbRcdState_Main = bitArray[67],
                GpsMcbSpdState_Main = bitArray[68],
                GpsMcbIndicatorState_Main = bitArray[69],
                GpsRcboLedState_Main = bitArray[70],
                GpsMcbCoolingFanState_Main = bitArray[71],
                GpsMcbPowerMeterState_Main = bitArray[72],
                GpsMcbPowerMeterCtrlState_Main = bitArray[73],
                GpsMcbTempCtrlState_Main = bitArray[74],
                UpsMcbRcdState_Main = bitArray[75],
                UpsMcbSpdState_Main = bitArray[76],
                UpsMcbIndicatorState_Main = bitArray[77],
                UpsMcbHub24VSmpsState_Main = bitArray[78],
                UpsMcbGw24VSmpsState_Main = bitArray[79],
                UpsRcboSoketOutletState_Main = bitArray[80],
                HubSmpsState_Main = bitArray[81],
                GwSmpsState_Main = bitArray[82],
                HubMcbDC24VState_Main = bitArray[83],
                Gw1McbDC24VState_Main = bitArray[84],
                Gw2McbDC24VState_Main = bitArray[85],
                HubState_Main = bitArray[86],
                TempState_Power = bitArray[87],
                TempState_Remote = bitArray[88],
                TempState_Main = bitArray[89],
                DoorOpenState_Power = bitArray[90],
                DoorOpenState_Remote = bitArray[91],
                DoorOpenState_Main = bitArray[92],
                WaterCoolLeak = bitArray[93],
                EmsSw_Power = bitArray[94],
                EmsSw_Jig = bitArray[95],
                ModeLocal1_Jig = bitArray[96],
                ResetSw_Power = bitArray[97],
                ModeLocal2_Jig = bitArray[98],
                ResetSw_Jig = bitArray[99],
                MainCdaPressureOpen1 = bitArray[100],
                AutoDamperOnFeedback1 = bitArray[101],
                PowerOff_Power = bitArray[102],
                MainCdaPressureOpen2 = bitArray[103],
                AutoDamperOnFeedback2 = bitArray[104],
                SafetyDoorLockCenter = bitArray[105],
                SafetyDoorLockSide = bitArray[106],
                DoorCoolFanRun1_Power = bitArray[107],
                DoorCoolFanRun2_Power = bitArray[108],
                DoorCoolFanRun1_Remote = bitArray[109],
                DoorCoolFanRun2_Remote = bitArray[110],
                DoorCoolFanRun1_Main = bitArray[111],
                DoorCoolFanRun2_Main = bitArray[112],
                WaterCoolingInletFanRunTotal = bitArray[113],
                WaterCoolingOutletFanRunTotal = bitArray[114],
                HandHMI_Connected = bitArray[115],
                ChamberAmbientFanState = bitArray[116]
            };

            return input;
        }

        private PLCAddressMapClass.RegPREOutput ConvertToPLCPREOutput(byte[] plc_output)
        {
            BitArray bitArray = new BitArray(plc_output);

            PLCAddressMapClass.RegPREOutput output = new PLCAddressMapClass.RegPREOutput
            {
                ShutterCtrl = bitArray[0],
                AlignSideCtrl = bitArray[1],
                AlignFrontCtrl = bitArray[2],
                CalibrationTrayCylinderCtrl = bitArray[3],
                CalibrationTrayPowerCtrl = bitArray[4],
                MainVacuumCtrl = bitArray[5],
                VacuumLane1Ctrl = bitArray[6],
                VacuumLane2Ctrl = bitArray[7],
                VacuumLane3Ctrl = bitArray[8],
                VentLane1Ctrl = bitArray[9],
                VentLane2Ctrl = bitArray[10],
                VentLane3Ctrl = bitArray[11],
                HVInverterCtrl = bitArray[12],
                DoorCenterCtrl = bitArray[13],
                DoorSideCtrl = bitArray[14],
                DamperCtrl = bitArray[15],
                WaterCooling1Ctrl = bitArray[16],
                WaterCooling2Ctrl = bitArray[17],
                SignalTowerLamp1_Solid = bitArray[18],
                SignalTowerLamp2_Solid = bitArray[19],
                SignalTowerLamp3_Solid = bitArray[20],
                SignalTowerLamp4_Solid = bitArray[21],
                SignalTowerLamp5_Solid = bitArray[22],
                Buzzer = bitArray[23],
                ResetSwitchLamp = bitArray[24],
                SystemOffSwitchLamp = bitArray[25],
                AlarmLamp = bitArray[26],
                E_STOP = bitArray[27],
                SignalTowerLamp1_Blink = bitArray[28],
                SignalTowerLamp2_Blink = bitArray[29],
                SignalTowerLamp3_Blink = bitArray[30],
                SignalTowerLamp4_Blink = bitArray[31],
                SignalTowerLamp5_Blink = bitArray[32],
                InterLockBypass = bitArray[33]
            };

            return output;
        }

        //공통
        private PLCAddressMapClass.RegServoValve_Bit ConvertToPLCServoValve(byte[] plc_servo_valve)
        {
            BitArray bitArray = new BitArray(plc_servo_valve);

            PLCAddressMapClass.RegServoValve_Bit servo_valve = new PLCAddressMapClass.RegServoValve_Bit
            {
                ServoValveOn = bitArray[0],
                ServoValveOff = bitArray[1]
            };

            return servo_valve;
        }

        private PLCAddressMapClass.RegPREMotorDrive_Bit ConvertToPLCMotorDrive(byte[] plc_motor_drive)
        {
            BitArray bitArray = new BitArray(plc_motor_drive);

            PLCAddressMapClass.RegPREMotorDrive_Bit motor_drive = new PLCAddressMapClass.RegPREMotorDrive_Bit
            {
                DriveCtrl = bitArray[0],
                AlarmResetOn = bitArray[1],
                AlarmResetOff = bitArray[2],
                JogOn = bitArray[3],
                JogOff = bitArray[4],
                JogDir = bitArray[5],
                MoveOn = bitArray[6],
                MoveOff = bitArray[7],
                HomeLogic = bitArray[8]
            };

            return motor_drive;
        }

        private PLCAddressMapClass.RegPREMotorDriveRead_Bit ConvertToPLCMotorDriveRead(byte[] plc_motor_drive_read)
        {
            BitArray bitArray = new BitArray(plc_motor_drive_read);

            PLCAddressMapClass.RegPREMotorDriveRead_Bit motor_drive_read = new PLCAddressMapClass.RegPREMotorDriveRead_Bit
            {
                Ready = bitArray[0],
                StandStill = bitArray[1],
                Homed = bitArray[2],
                Fault = bitArray[3],
                //Position_Apply = bitArray[4]
            };

            return motor_drive_read;
        }

        private PLCAddressMapClass.RegPRESetting_Bit ConvertToPLCSetting(byte[] plc_setting)
        {
            BitArray bitArray = new BitArray(plc_setting);

            PLCAddressMapClass.RegPRESetting_Bit setting = new PLCAddressMapClass.RegPRESetting_Bit
            {
                StateChangeInProgress = bitArray[0],
                UnitModeRequested = bitArray[1],
                UnitModeChangeInProgress = bitArray[2]
                //VacuumOffset_Apply = bitArray[3]
            };

            return setting;
        }

        private PLCAddressMapClass.RegPREIPChange_Bit ConvertToPLC_IP_Change(byte[] plc_ip_change)
        {
            BitArray bitArray = new BitArray(plc_ip_change);

            PLCAddressMapClass.RegPREIPChange_Bit ip_change = new PLCAddressMapClass.RegPREIPChange_Bit
            {
                SET_PLC_IP = bitArray[0]
            };

            return ip_change;
        }

        //DMC
        private PLCAddressMapClass.RegDMCInput_Bit ConvertToPLCDMCInput(byte[] dmc_input)
        {
            BitArray bitArray = new BitArray(dmc_input);

            PLCAddressMapClass.RegDMCInput_Bit input = new PLCAddressMapClass.RegDMCInput_Bit
            {
                SystemOnSw_Power = bitArray[0],
                SystemOffSw_Power = bitArray[1],
                SystemOnSw_Jig = bitArray[2],
                SystemOffSw_Jig = bitArray[3],
                MainCdaPressure = bitArray[4],
                ShutterUp = bitArray[5],
                ShutterDown = bitArray[6],
                ForkDetect = bitArray[7],
                TrayDetectIn = bitArray[8],
                TrayDetectOut = bitArray[9],
                TrayDetectWrong1 = bitArray[10],
                TrayDetectWrong2 = bitArray[11],
                TrayType1 = bitArray[12],
                TrayType2 = bitArray[13],
                TrayType3 = bitArray[14],
                TrayAlignCylBwd_Inlet1 = bitArray[15],
                TrayAlignCylFwd_Inlet1 = bitArray[16],
                TrayAlignCylBwd_Center1 = bitArray[17],
                TrayAlignCylFwd_Center1 = bitArray[18],
                TrayAlignCylBwd_Inlet2 = bitArray[19],
                TrayAlignCylFwd_Inlet2 = bitArray[20],
                TrayAlignCylBwd_Center2 = bitArray[21],
                TrayAlignCylFwd_Center2 = bitArray[22],
                TrayAlignCylBwd_Outlet = bitArray[23],
                TrayAlignCylFwd_Outlet = bitArray[24],
                SupplyYCylBwd = bitArray[25],
                SupplyYCylFwd = bitArray[26],
                SupplyZCylUp = bitArray[27],
                SupplyZCylDown = bitArray[28],
                DrainYCylBwd = bitArray[29],
                DrainYCylFwd = bitArray[30],
                MainVacValveClose = bitArray[31],
                MainVacValveOpen = bitArray[32],
                VacSensorLow_Lane1 = bitArray[33],
                VacSensorHigh_Lane1 = bitArray[34],
                ServoTrayXaxisFls = bitArray[35],
                ServoTrayXaxisRls = bitArray[36],
                ServoTrayXaxisHome = bitArray[37],
                GpsMcbOnState_Power = bitArray[38],
                GpsMcbIndicatorState_Power = bitArray[39],
                GpsRcboLEDState_Power = bitArray[40],
                GpsMcbCoolingFanState_Power = bitArray[41],
                GpsMcbTempCtrlState_Power = bitArray[42],
                UpsMcbIndicatorState_Power = bitArray[43],
                UpsRcboSoketOutletState_Power = bitArray[44],
                UpsSafetyDC24VSmpsState_Power = bitArray[45],
                SafetySmpsState_Power = bitArray[46],
                McbSafetyDC24VState_Power = bitArray[47],
                McbPLCOutputDC24VState_Power = bitArray[48],
                McbServoCtrlDC24VState_Power = bitArray[49],
                McbAmbientFanDC24VState_Power = bitArray[50],
                GpsRcboLEDState_Remote = bitArray[51],
                GpsMcbCoolingFanState_Remote = bitArray[52],
                GpsMcbTempCtrlState_Remote = bitArray[53],
                GpsMcbAmbientSmpsState_Remote = bitArray[54],
                GpsAmbientFanSmpsState_Remote = bitArray[55],
                GPSMcbNozzleX_AxisServoAmpState_Remote = bitArray[56],
                McbAmbientFanDC24VState_Remote = bitArray[57],
                UpsRcboSocketOutletState_Remote = bitArray[58],
                GpsMcbOnState_Main = bitArray[59],
                GpsMcbRcdState_Main = bitArray[60],
                GpsMcbSpdState_Main = bitArray[61],
                GpsMcbIndicatorState_Main = bitArray[62],
                GpsRcboLedState_Main = bitArray[63],
                GpsMcbCoolingFanState_Main = bitArray[64],
                GpsMcbPowerMeterState_Main = bitArray[65],
                GpsMcbPowerMeterCtrlState_Main = bitArray[66],
                GpsMcbTempCtrlState_Main = bitArray[67],
                UpsMcbRcdState_Main = bitArray[68],
                UpsMcbSpdState_Main = bitArray[69],
                UpsMcbIndicatorState_Main = bitArray[70],
                UpsMcbHub24VSmpsState_Main = bitArray[71],
                UpsMcbGw24VSmpsState_Main = bitArray[72],
                UpsRcboSoketOutletState_Main = bitArray[73],
                HubSmpsState_Main = bitArray[74],
                GwSmpsState_Main = bitArray[75],
                HubMcbDC24VState_Main = bitArray[76],
                Gw1McbDC24VState_Main = bitArray[77],
                Gw2McbDC24VState_Main = bitArray[78],
                HubState_Main = bitArray[79],
                TempState_Power = bitArray[80],
                TempState_Remote = bitArray[81],
                TempState_Main = bitArray[82],
                DoorOpenState_PowBox = bitArray[83],
                DoorOpenState_Remote = bitArray[84],
                DoorOpenState_Main = bitArray[85],
                EmsSw_Power = bitArray[86],
                EmsSw_Jig = bitArray[87],
                ModeLocal1_Jig = bitArray[88],
                ResetSw_Power = bitArray[89],
                ModeLocal2_Jig = bitArray[90],
                ResetSw_Jig = bitArray[91],
                MainCdaPressureOpen1 = bitArray[92],
                AutoDamperOnFeedback1 = bitArray[93],
                PowerOff_Power = bitArray[94],
                MainCdaPressureOpen2 = bitArray[95],
                AutoDamperOnFeedback2 = bitArray[96],
                SafetyDoorLockCenter = bitArray[97],
                SafetyDoorLockSide = bitArray[98],
                DoorCoolFanRun1_Power = bitArray[99],
                DoorCoolFanRun2_Power = bitArray[100],
                DoorCoolFanRun1_Remote = bitArray[101],
                DoorCoolFanRun2_Remote = bitArray[102],
                DoorCoolFanRun1_Main = bitArray[103],
                DoorCoolFanRun2_Main = bitArray[104],
                AmbientInletFan1_Chamber = bitArray[105],
                AmbientInletFan2_Chamber = bitArray[106],
                AmbientInletFan3_Chamber = bitArray[107],
                AmbientOutlentFan1_Chamber = bitArray[108],
                AmbientOutlentFan2_Chamber = bitArray[109],
                AmbientOutlentFan3_Chamber = bitArray[110],
                HandHMI_Connected = bitArray[111],
                DMCSupplyDrainLeak = bitArray[112],
                LeakCheckNozzle_Up = bitArray[113],
                LeakCheckNozzle_Down = bitArray[114],
                VacTrapLeak = bitArray[115],
                TrayAutoCouplerLeak = bitArray[116],
                MainN2Pressure1 = bitArray[117],
                MainN2Pressure2 = bitArray[118],
                SupplyLevel_Upper = bitArray[119],
                SupplyLevel_Lower = bitArray[120],
                SupplyLevel_Limit = bitArray[121],
                DrainLevel_Upper = bitArray[122],
                DrainLevel_Lower = bitArray[123],
                DrainLevel_Limit = bitArray[124],
                SupplyMainValve_Open = bitArray[125],
                SupplyMainValve_Close = bitArray[126],
                SupplyMainVent_Open = bitArray[127],
                SupplyMainVent_Close = bitArray[128],
                SupplyN2Vent_Open = bitArray[129],
                SupplyN2Vent_Close = bitArray[130],
                SupplyTrayCyl_Open = bitArray[131],
                SupplyTrayCyl_Close = bitArray[132],
                TrayAutoCouplerN2Valve_Open = bitArray[133],
                TrayAutoCouplerN2Valve_Close = bitArray[134],
                DrainVentValve_Open = bitArray[135],
                DrainVentValve_Close = bitArray[136],
                DrainN2Valve_Open = bitArray[137],
                DrainN2Valve_Close = bitArray[138],
                DrainOutCyl_Open = bitArray[139],
                DrainOutCyl_Close = bitArray[140]
            };

            return input;
        }

        private PLCAddressMapClass.RegDMCOutput ConvertToPLCDMCOutput(byte[] dmc_output)
        {
            BitArray bitArray = new BitArray(dmc_output);

            PLCAddressMapClass.RegDMCOutput output = new PLCAddressMapClass.RegDMCOutput
            {
                ShutterCtrl = bitArray[0],
                AlignSideCtrl = bitArray[1],
                AlignFrontCtrl = bitArray[2],
                DMCSupplyPipeYCtrl = bitArray[3],
                DMCDrainPipeYCtrl = bitArray[4],
                DMCPipeZCtrl = bitArray[5],
                LeakCheckNozzleCtrl = bitArray[6],
                MainVaccumCtrl = bitArray[7],
                JigTotalVent = bitArray[8],
                VaccumLane1Ctrl = bitArray[9],
                VaccumLane2Ctrl = bitArray[10],
                VaccumLane3Ctrl = bitArray[11],
                VaccumLane4Ctrl = bitArray[12],
                VaccumLane5Ctrl = bitArray[13],
                VaccumLane6Ctrl = bitArray[14],
                VaccumLane7Ctrl = bitArray[15],
                VaccumLane8Ctrl = bitArray[16],
                VaccumLane9Ctrl = bitArray[17],
                VaccumLane10Ctrl = bitArray[18],
                VaccumLane11Ctrl = bitArray[19],
                VaccumLane12Ctrl = bitArray[20],
                VaccumLane13Ctrl = bitArray[21],
                VaccumLane14Ctrl = bitArray[22],
                VaccumLane15Ctrl = bitArray[23],
                VaccumLane16Ctrl = bitArray[24],
                VaccumLane17Ctrl = bitArray[25],
                VaccumLane18Ctrl = bitArray[26],
                VaccumLane19Ctrl = bitArray[27],
                VaccumLane20Ctrl = bitArray[28],
                VaccumLane21Ctrl = bitArray[29],
                VaccumLane22Ctrl = bitArray[30],
                VaccumLane23Ctrl = bitArray[31],
                VaccumLane24Ctrl = bitArray[32],
                TrayAutoCouplerN2Valve = bitArray[33],
                SupplyMainValve = bitArray[34],
                SupplyVentValve = bitArray[35],
                SupplyN2Valve = bitArray[36],
                SupplyTrayValve = bitArray[37],
                DrainVentValve = bitArray[38],
                DrainN2Valve = bitArray[39],
                DrainOutValve = bitArray[40],
                DoorCenterCtrl = bitArray[41],
                DoorSideCtrl = bitArray[42],
                DamperCtrl = bitArray[43],
                SignalTowerLamp1_Solid = bitArray[44],
                SignalTowerLamp2_Solid = bitArray[45],
                SignalTowerLamp3_Solid = bitArray[46],
                SignalTowerLamp4_Solid = bitArray[47],
                SignalTowerLamp5_Solid = bitArray[48],
                Buzzer = bitArray[49],
                ResetSwitchLamp = bitArray[50],
                SystemOffSwitchLamp = bitArray[51],
                AlarmLamp = bitArray[52],
                E_STOP = bitArray[53],
                SignalTowerLamp1_Blink = bitArray[54],
                SignalTowerLamp2_Blink = bitArray[55],
                SignalTowerLamp3_Blink = bitArray[56],
                SignalTowerLamp4_Blink = bitArray[57],
                SignalTowerLamp5_Blink = bitArray[58],
                Interlock_Bypass = bitArray[59]
            };

            return output;
        }

        //MANUAL
        private PLCAddressMapClass.RegMANUALInput ConvertToPLCMANUALInput(byte[] manu_input)
        {
            BitArray bitArray = new BitArray(manu_input);

            PLCAddressMapClass.RegMANUALInput input = new PLCAddressMapClass.RegMANUALInput
            {
                SystemOnSw_Power = bitArray[0],
                SystemOffSw_Power = bitArray[1],
                SystemOnSw_Jig = bitArray[2],
                SystemOffSw_Jig = bitArray[3],
                MainCdaPressure = bitArray[4],
                ShutterUp = bitArray[5],
                ShutterDown = bitArray[6],
                ForkDetect = bitArray[7],
                TrayDetectIn = bitArray[8],
                TrayDetectOut = bitArray[9],
                TrayDetectWrong1 = bitArray[10],
                TrayDetectWrong2 = bitArray[11],
                TrayType1 = bitArray[12],
                TrayType2 = bitArray[13],
                TrayType3 = bitArray[14],
                TrayAlignCylBwd_Inlet1 = bitArray[15],
                TrayAlignCylFwd_Inlet1 = bitArray[16],
                TrayAlignCylBwd_Center1 = bitArray[17],
                TrayAlignCylFwd_Center1 = bitArray[18],
                TrayAlignCylBwd_Inlet2 = bitArray[19],
                TrayAlignCylFwd_Inlet2 = bitArray[20],
                TrayAlignCylBwd_Center2 = bitArray[21],
                TrayAlignCylFwd_Center2 = bitArray[22],
                TrayAlignCylBwd_Outlet = bitArray[23],
                TrayAlignCylFwd_Outlet = bitArray[24],
                TrayShiftBwd = bitArray[25],
                TrayShiftFwd = bitArray[26],
                GpsMcbOnState_Power = bitArray[27],
                GpsMcbIndicatorState_Power = bitArray[28],
                GpsRcboLEDState_Power = bitArray[29],
                GpsMcbCoolingFanState_Power = bitArray[30],
                GpsMcbTempCtrlState_Power = bitArray[31],
                UpsMcbIndicatorState_Power = bitArray[32],
                UpsRcboSocketOutletState_Power = bitArray[33],
                UpsSafetyDC24VSmpsState_Power = bitArray[34],
                SafetySmpsState_Power = bitArray[35],
                McbSafetyDC24VState_Power = bitArray[36],
                McbPLCOutputDC24VState_Power = bitArray[37],
                McbHmiDC24VState_Power = bitArray[38],
                McbAmbientFanDC24VState_Power = bitArray[39],
                GpsRcboLEDState_Remote = bitArray[40],
                GpsMcbCoolingFanState_Remote = bitArray[41],
                GpsMcbTempCtrlState_Remote = bitArray[42],
                GpsMcbAmbientSmpsState_Remote = bitArray[43],
                GpsAmbientFanSmpsState_Remote = bitArray[44],
                McbAmbientFanDC24VState_Remote = bitArray[45],
                UpsRcboSocketOutletState_Remote = bitArray[46],
                GpsMcbOnState_Main = bitArray[47],
                GpsMcbRcdState_Main = bitArray[48],
                GpsMcbSpdState_Main = bitArray[49],
                GpsMcbIndicatorState_Main = bitArray[50],
                GpsRcboLedState_Main = bitArray[51],
                GpsMcbCoolingFanState_Main = bitArray[52],
                GpsMcbPowerMeterState_Main = bitArray[53],
                GpsMcbPowerMeterCtrlState_Main = bitArray[54],
                GpsMcbTempCtrlState_Main = bitArray[55],
                UpsMcbSpdState_Main = bitArray[56],
                UpsMcbIndicatorState_Main = bitArray[57],
                UpsMcbHub24VSmpsState_Main = bitArray[58],
                UpsMcbGw24VSmpsState_Main = bitArray[59],
                UpsRcboSoketOutletState_Main = bitArray[60],
                HubSmpsState_Main = bitArray[61],
                GwSmpsState_Main = bitArray[62],
                HubMcbDC24VState_Main = bitArray[63],
                Gw1McbDC24VState_Main = bitArray[64],
                Gw2McbDC24VState_Main = bitArray[65],
                HubState_Main = bitArray[66],
                TempState_Power = bitArray[67],
                TempState_Remote = bitArray[68],
                TempState_Main = bitArray[69],
                DoorOpenState_PowBox = bitArray[70],
                DoorOpenState_Remote = bitArray[71],
                DoorOpenState_Main = bitArray[72],
                EmsSw_Power = bitArray[73],
                EmsSw_Jig = bitArray[74],
                ModeLocal1_Jig = bitArray[75],
                ResetSw_Power = bitArray[76],
                ModeLocal2_Jig = bitArray[77],
                ResetSw_Jig = bitArray[78],
                MainCdaPressureOpen1 = bitArray[79],
                AutoDamperOnFeedback1 = bitArray[80],
                PowerOff_Power = bitArray[81],
                MainCdaPressureOpen2 = bitArray[82],
                AutoDamperOnFeedback2 = bitArray[83],
                SafetyDoorLockCenter = bitArray[84],
                SafetyDoorLockSide = bitArray[85],
                DoorCoolFanRun1_Power = bitArray[86],
                DoorCoolFanRun2_Power = bitArray[87],
                DoorCoolFanRun1_Remote = bitArray[88],
                DoorCoolFanRun2_Remote = bitArray[89],
                DoorCoolFanRun1_Main = bitArray[90],
                DoorCoolFanRun2_Main = bitArray[91],
                AmbientInletFan1_Chamber = bitArray[92],
                AmbientInletFan2_Chamber = bitArray[93],
                AmbientInletFan3_Chamber = bitArray[94],
                AmbientOutlentFan1_Chamber = bitArray[95],
                AmbientOutlentFan2_Chamber = bitArray[96],
                AmbientOutlentFan3_Chamber = bitArray[97],
                HandHMI_Connected = bitArray[98]
            };

            return input;
        }

        private PLCAddressMapClass.RegMANUALOutput ConvertToPLCMANUALOutput(byte[] manu_output)
        {
            BitArray bitArray = new BitArray(manu_output);

            PLCAddressMapClass.RegMANUALOutput output = new PLCAddressMapClass.RegMANUALOutput
            {
                ShutterCtrl = bitArray[0],
                AlignSideCtrl = bitArray[1],
                AlignFrontCtrl = bitArray[2],
                TrayShiftCtrl = bitArray[3],
                DoorCenterCtrl = bitArray[4],
                DoorSideCtrl = bitArray[5],
                DamperCtrl = bitArray[6],
                SignalTowerLamp1_Solid = bitArray[7],
                SignalTowerLamp2_Solid = bitArray[8],
                SignalTowerLamp3_Solid = bitArray[9],
                SignalTowerLamp4_Solid = bitArray[10],
                SignalTowerLamp5_Solid = bitArray[11],
                Buzzer = bitArray[12],
                ResetSwitchLamp = bitArray[13],
                SystemOffSwitchLamp = bitArray[14],
                AlarmLamp = bitArray[15],
                ESTOP = bitArray[16],
                SignalTowerLamp1_Blink = bitArray[17],
                SignalTowerLamp2_Blink = bitArray[18],
                SignalTowerLamp3_Blink = bitArray[19],
                SignalTowerLamp4_Blink = bitArray[20],
                SignalTowerLamp5_Blink = bitArray[21],
                Interlock_Bypass = bitArray[22]
            };

            return output;
        }

        private PLCAddressMapClass.RegMANUALCellStatus ConvertToPLCMANUALCellstatus(byte[] manu_cell)
        {
            BitArray bitArray = new BitArray(manu_cell);

            PLCAddressMapClass.RegMANUALCellStatus cell = new PLCAddressMapClass.RegMANUALCellStatus
            {
                Cell1_Status = bitArray[0],
                Cell2_Status = bitArray[1],
                Cell3_Status = bitArray[2],
                Cell4_Status = bitArray[3],
                Cell5_Status = bitArray[4],
                Cell6_Status = bitArray[5],
                Cell7_Status = bitArray[6],
                Cell8_Status = bitArray[7],
                Cell9_Status = bitArray[8],
                Cell10_Status = bitArray[9],
                Cell11_Status = bitArray[10],
                Cell12_Status = bitArray[11],
                Cell13_Status = bitArray[12],
                Cell14_Status = bitArray[13],
                Cell15_Status = bitArray[14],
                Cell16_Status = bitArray[15],
                Cell17_Status = bitArray[16],
                Cell18_Status = bitArray[17],
                Cell19_Status = bitArray[18],
                Cell20_Status = bitArray[19],
                Cell21_Status = bitArray[20],
                Cell22_Status = bitArray[21],
                Cell23_Status = bitArray[22],
                Cell24_Status = bitArray[23],
                Cell25_Status = bitArray[24],
                Cell26_Status = bitArray[25],
                Cell27_Status = bitArray[26],
                Cell28_Status = bitArray[27],
                Cell29_Status = bitArray[28],
                Cell30_Status = bitArray[29],
                Cell31_Status = bitArray[30],
                Cell32_Status = bitArray[31],
                Cell33_Status = bitArray[32],
                Cell34_Status = bitArray[33],
                Cell35_Status = bitArray[34],
                Cell36_Status = bitArray[35],
                Cell37_Status = bitArray[36],
                Cell38_Status = bitArray[37],
                Cell39_Status = bitArray[38],
                Cell40_Status = bitArray[39],
                Cell41_Status = bitArray[40],
                Cell42_Status = bitArray[41],
                Cell43_Status = bitArray[42],
                Cell44_Status = bitArray[43],
                Cell45_Status = bitArray[44],
                Cell46_Status = bitArray[45],
                Cell47_Status = bitArray[46],
                Cell48_Status = bitArray[47],
                Cell49_Status = bitArray[48],
                Cell50_Status = bitArray[49],
                Cell51_Status = bitArray[50],
                Cell52_Status = bitArray[51],
                Cell53_Status = bitArray[52],
                Cell54_Status = bitArray[53],
                Cell55_Status = bitArray[54],
                Cell56_Status = bitArray[55],
                Cell57_Status = bitArray[56],
                Cell58_Status = bitArray[57],
                Cell59_Status = bitArray[58],
                Cell60_Status = bitArray[59],
                Cell61_Status = bitArray[60],
                Cell62_Status = bitArray[61],
                Cell63_Status = bitArray[62],
                Cell64_Status = bitArray[63],
                Cell65_Status = bitArray[64],
                Cell66_Status = bitArray[65],
                Cell67_Status = bitArray[66],
                Cell68_Status = bitArray[67],
                Cell69_Status = bitArray[68],
                Cell70_Status = bitArray[69],
                Cell71_Status = bitArray[70],
                Cell72_Status = bitArray[71]
            };

            return cell;
        }

#endif

        private object _lock = new object();
        public bool WriteRegistersAdd(int selFloor, int writeType, ushort setAddress, object data)
        {
            bool ret = false;
            lock (_lock)
            {
                var info = new PLCWriteData();
                info.type = writeType;
                info.setAddress = setAddress;
                info.data = data;
                LastCmd = info;
                ret = WriteRegisters(selFloor, info);
                info = null;
            }
            return ret;
        }

        private bool WriteRegisters(int selFloor, PLCWriteData info)
        {
            int registerAddress = 0;
            int convertBit = 0;
            bool ret = false;
            if (device == null) return ret;

            try
            {
                switch (info.type)
                {
                    case (int)MODBUS_FUNCTION_INDEX.writeCoil: // write coil
                        if (SettingInfoClass.SiteSelect == SITE_SELECT.FA3)
                        {
                            //fa3
                            registerAddress = (info.setAddress / 10); // write word 설정
                            convertBit = (int)(info.setAddress % 10); // write address 설정(몇번째 bit인지)
                            try
                            {
                                device.WriteBit(DataType.DataBlock, SettingInfoClass.S7DB_Num + selFloor, registerAddress, convertBit, (bool)info.data);
                                //Debug.WriteLine("floor=" + selFloor.ToString() + " reg = " + registerAddress.ToString() + " bit=" + convertBit.ToString() + " val=" + ((bool)info.data).ToString());

                                ret = true;
                            }
                            catch (Exception ex)
                            {
                                Trace.WriteLine($"S7 Coil Write exception : {ex.Message}");
                            }
                        }

                        break;

                    case (int)MODBUS_FUNCTION_INDEX.writeWord: // write word
                        if (SettingInfoClass.SiteSelect == SITE_SELECT.FA3) //ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ확인필요
                        {
                            int index = (int)info.setAddress / 10;
                            try
                            {
                                device.Write(DataType.DataBlock, SettingInfoClass.S7DB_Num + selFloor, index, info.data);
                                ret = true;
                            }
                            catch (Exception ex)
                            {
                                Trace.WriteLine($"S7 Word Write exception : {ex.Message}");
                            }
                        }

                        break;

                    case (int)MODBUS_FUNCTION_INDEX.writeDword: // write dword
                        if (SettingInfoClass.SiteSelect == SITE_SELECT.FA3)
                        {
                            int index = (int)info.setAddress / 10;
                            try
                            {
                                device.Write(DataType.DataBlock, SettingInfoClass.S7DB_Num + selFloor, index, info.data);
                                //Debug.WriteLine("floor=" + selFloor.ToString() + " reg = " + info.setAddress.ToString() + " val=" + (info.data).ToString());
                                ret = true;
                            }
                            catch (Exception ex)
                            {
                                Trace.WriteLine($"S7 Dword Write exception : {ex.Message}");
                            }
                        }

                        break;
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"S7 write exception ex:{ex.Message}");
            }
            return ret;
        }

    }
}
