using Monitor.form;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using static Monitor.userclass.EnumClass;

namespace Monitor.userclass
{
    public class EquipmentClass
    {
        public enum POS : uint
        {
            POS_READY,
            POS_UP,
            POS_DOWN,
            POS_SPARE,
            POS_MAX
        }

        public enum AXIS : uint
        {
            AXIS_0,
            AXIS_MAX
        }
        public enum STEP_SLAVE : uint
        {
            SLAVE_0,
            SLAVE_1,
            SLAVE_2,
            SLAVE_MAX
        }
        public enum IO_COUNT : uint
        {
            IN_MAX = 32,
            OUT_MAX = 32,
            INOUT1_MAX = 32,
            INOUT2_MAX = 32,
        }
        //ykjeon-temp2
        public enum INPUT : uint
        {
            /*
            //SFA 선행기
            IN_EMG_STOP = 0,
            IN_POWER_ON,
            IN_SERVO_POWER,
            IN_LEAK_SENSOR,
            IN_TRAY_ALIGN_SIDE1_CYLINDER_BW,
            IN_TRAY_ALIGN_SIDE1_CYLINDER_FW,
            IN_TRAY_ALIGN_CENTER1_CYLINDER_BW,
            IN_TRAY_ALIGN_CENTER1_CYLINDER_FW,
            IN_TRAY_ALIGN_SIDE2_CYLINDER_BW,
            IN_TRAY_ALIGN_SIDE2_CYLINDER_FW,
            IN_TRAY_ALIGN_CENTER2_CYLINDER_BW,
            IN_TRAY_ALIGN_CENTER2_CYLINDER_FW,
            IN_TRAY_ALIGN_SIDE_OUTLET_CYLINDER_BW,
            IN_TRAY_ALIGN_SIDE_OUTLET_CYLINDER_FW,
            IN_CALIBRATION_CYLINDER_BW,
            IN_CALIBRATION_CYLINDER_FW,
            IN_TRAY_LOADING_SHUTTER_CLOSE1,
            IN_TRAY_LOADING_SHUTTER_OPEN1,
            IN_TRAY_LOADING_SHUTTER_CLOSE2,
            IN_TRAY_LOADING_SHUTTER_OPEN2,
            IN_FORK_DETECTION,
            IN_TRAY_UP_LIMIT,
            IN_TRAY_DOWN_LIMIT,
            IN_TRAY_HOME,
            IN_TRAY_DETECTION_IN,
            IN_TRAY_DETECTION_OUT,
            IN_TRAY_DETECTION_ERROR_IN,
            IN_TRAY_DETECTION_ERROR_OUT,
            IN_RESET,
            IN_POWER_OFF,
            IN_MODE_MANUAL,
            IN_MODE_PRODUCT,
            */


            //제이스텍
            IN_FAN1_LEFT,
            IN_FAN2_LEFT,
            IN_FAN3_LEFT,
            IN_FAN4_LEFT,
            IN_FAN5_LEFT,
            IN_FAN6_LEFT,
            IN_SPARE_00,
            IN_SPARE_01,
            IN_SPARE_02,
            IN_SPARE_03,
            IN_SPARE_04,
            IN_SPARE_05,
            IN_SPARE_06,
            IN_SPARE_07,
            IN_SPARE_08,
            IN_SPARE_09,
            IN_SPARE_10,
            IN_Z_AXIS_FLS2_B,           //B접인지 확인필요 IO리스트 문서 수신 250609
            IN_DOORLOCK1_CONTACT1,
            IN_DOORLOCK1_CONTACT2,
            IN_DOORLOCK2_CONTACT1,
            IN_DOORLOCK2_CONTACT2,
            IN_EMS_CONTACT1,
            IN_AIR_PRESSURE_CHECK,
            IN_C_BOX_TEMP_40_ALARM_B,     // A접
            IN_C_BOX_SMOKE_DET_ERROR_B,   // A접
            IN_Z_AXIS_FLS_B,              // B접
            IN_Z_AXIS_HOME,             // HOME만 A접 A접 A접 A접 !!
            IN_Z_AXIS_RLS_B,              // B접
            IN_Z_ACIS_PULSE_CHECK2, // 25.05.22 Pulse Check 123에서 213으로 순서 변경
            IN_Z_AXIS_CONTACT, // 1 Tick = 0.16mm 상승/하강, 틱 횟수로 제어, ui 표시 mm는 참고용
            IN_Z_ACIS_PULSE_CHECK3, // 펄스체크 2번, 3번 => 반달 모양 (모터 도는지 체크용)
        }

        public enum OUTPUT : uint
        {
            /*
            //SFA 선행기
            OUT_SERVO_POWER = 0,
            OUT_FAN_ON,
            OUT_LAMP_RED,
            OUT_LAMP_YELLOW,
            OUT_LAMP_GREEN,
            OUT_LAMP_BLUE,
            OUT_LAMP_WHITE,
            OUT_BUZZER,
            OUT_TRAY_LOADING_SHUTTER_CLOSE,
            OUT_TRAY_LOADING_SHUTTER_OPEN,
            OUT_SPARE_00,
            OUT_SPARE_01,
            OUT_TRAY_ALIGN_SIDE_CYLINDER_BW,
            OUT_TRAY_ALIGN_SIDE_CYLINDER_FW,
            OUT_TRAY_ALIGN_CENTER_CYLINDER_BW,
            OUT_TRAY_ALIGN_CENTER_CYLINDER_FW,
            OUT_SPARE_02,
            OUT_SPARE_03,
            OUT_SPARE_04,
            OUT_HV_ON,
            OUT_WATER_COOLING1_ON,
            OUT_WATER_COOLING2_ON,
            OUT_SPARE_05,
            OUT_SPARE_06,
            OUT_SPARE_07,
            OUT_SPARE_08,
            OUT_SPARE_09,
            OUT_SPARE_10,
            OUT_LAMP_RESET,
            OUT_LAMP_SYSTEM,
            OUT_LAMP_ERROR,
            */


            //제이스텍
            OUT_TOWERLAMP_RED,
            OUT_TOWERLAMP_YELLOW,
            OUT_TOWERLAMP_GREEN,
            OUT_BUZZER1,
            OUT_BUZZER2,
            OUT_BUZZER3,
            OUT_BUZZER4,
            OUT_SPARE_00,
            OUT_SPARE_01,
            OUT_SPARE_02,
            OUT_TRAY_SIDE_GUIDE1_2_FWD,
            OUT_TRAY_SIDE_GUIDE1_2_BWD,
            OUT_TRAY_GUIDE_UP,
            OUT_TRAY_GUIDE_DOWN,
            OUT_TRAY_PUSH_FWD,
            OUT_TRAY_PUSH_BWD,
            OUT_SPARE_03,
            OUT_SPARE_04,
            OUT_Z_AXIS_UP_MC_ON,
            OUT_Z_AXIS_DOWN_MC_ON,
            OUT_CHARGE_MODULE_MC_ON,
            OUT_RESET_SW_LAMP_ON,
            OUT_SPARE_05,
            OUT_SPARE_06,
            OUT_SPARE_07,
            OUT_SPARE_08,
            OUT_SPARE_09,
            OUT_SPARE_10,
            OUT_SPARE_11,
            OUT_SPARE_12,
            OUT_SPARE_13,
            OUT_SPARE_14,
        }

        public enum INPUT2 : uint
        {
            INOUT1_LOCAL_TEMP_40_ALARM_B,
            INOUT1_LOCAL_SMOKE_DET_ERROR_B,
            INOUT1_RESET_SW,
            INOUT1_Z_AXIS_UP_MC_ON,
            INOUT1_Z_AXIS_DOWN_MC_ON,
            INOUT1_CHARGE_MODULE_MC_ON,
            INOUT1_Z_AXIS_EOCR_OVERLOAD,
            INOUT1_SPARE_00,
            INOUT1_SPARE_01,
            INOUT1_SPARE_02,
            INOUT1_TEACH_MODE_SW,
            INOUT1_AUTO_MODE_SW,
            INOUT1_SPARE_03,
            INOUT1_SPARE_04,
            INOUT1_SPARE_05,
            INOUT1_SPARE_06,
            INOUT1_TRAY_SIDE_GUIDE1_FWD,
            INOUT1_TRAY_SIDE_GUIDE1_BWD,
            INOUT1_TRAY_SIDE_GUIDE2_FWD,
            INOUT1_TRAY_SIDE_GUIDE2_BWD,
            INOUT1_TRAY_GUIDE_UP,
            INOUT1_TRAY_GUIDE_DOWN,
            INOUT1_TRAY_PUSH_FWD,
            INOUT1_TRAY_PUSH_BWD,
            INOUT1_SPARE_07,
            INOUT1_SPARE_08,
            INOUT1_TRAY_DETECT_CHECK,
            INOUT1_TRAY_DIRECTION_CHECK,
            INOUT1_SPARE_09,
            INOUT1_SPARE_10,
            INOUT1_SPARE_11,
            INOUT1_SPARE_12,
        }

        public enum INPUT_FAN : uint
        {
            INOUT2_FAN7_RIGHT,
            INOUT2_FAN8_RIGHT,
            INOUT2_FAN9_RIGHT,
            INOUT2_FAN10_RIGHT,
            INOUT2_FAN11_RIGHT,
            INOUT2_FAN12_RIGHT,
            INOUT2_FAN13_MIDDLE,
            INOUT2_FAN14_MIDDLE,
            INOUT2_FAN15_MIDDLE,
            INOUT2_FAN16_MIDDLE,
            INOUT2_FAN17_MIDDLE,
            INOUT2_FAN18_MIDDLE,
            INOUT2_FAN19_MIDDLE,
            INOUT2_FAN20_MIDDLE,
            INOUT2_FAN21_MIDDLE,
            INOUT2_FAN22_MIDDLE,
            INOUT2_FAN23_MIDDLE,
            INOUT2_FAN24_MIDDLE,
            INOUT2_FAN25_MIDDLE,
            INOUT2_FAN26_MIDDLE,
            INOUT2_FAN27_MIDDLE,
            INOUT2_FAN28_MIDDLE,
            INOUT2_FAN29_MIDDLE,
            INOUT2_FAN30_MIDDLE,
            INOUT2_FAN31_MIDDLE,
            INOUT2_FAN32_MIDDLE,
            INOUT2_SPARE_00,
            INOUT2_SPARE_01,
            INOUT2_SPARE_02,
            INOUT2_SPARE_03,
            INOUT2_SPARE_04,
            INOUT2_SPARE_05,
        }

        public enum MODE : uint
        {
            MAINT = 0,
            MANUAL,
            PRODUCT,

            NULL = 9999
        }

        public enum SITE : uint
        {
            FA1 = 0,
            FA2,
            FA3,
            PREFA3,   // 선행기
            NULL = 9999
        }

        public enum LAMPCOLOR : uint
        {
            RED = 0,
            YELLOW,
            BLUE,
            GREEN,
            WHITE
        }
        public struct MOTION_STATUS
        {
            public string name;
            public bool bMotorOn;
            public bool bServoOn;
            public bool bInPos;
            public bool bAlarm;
            public bool bHomeSenser;
            public bool bPLimitSenser;
            public bool bMLimitSenser;
            public bool bStop;
            public double dCmdPositon;
            public double dActualPos;
            public double dVelocity;
        }
        public struct STEP_MOTION_STATUS
        {
            public int iPos;
            public int iVel;
            public int iWarn;
            public int iAlarm;
        }
        public struct IO_STATUS
        {
            public string name;
            public bool on;
        }
        public struct MOTION_POS
        {
            public double dReady;
            public double dUp;
            public double dDown;
            public double dSpare;
        }
        public struct STEP_MOTION_POS
        {
            public int iPos1;
            public int iPos2;
            public int iPos3;
            public int iPos4;
        }
        public struct MOTION_CONFIG
        {
            public string name;
            public int uDriverType;
            public int nAxisNo;
            public double dUnit;
            public double dPulse;
            public int nServo_Logic;
            public int nHome_Logic;
            public int nEL_Logic;
            public int nAL_Logic;
            public int nZPhase_Logic;

            public int nMotorEncoderUse;
            public int nMotorInMode;
            public int nMotorInModeReverse;
            public int nMotorOutMode;

            public int nHomeMode;
            public double dHomeOffSet;
            public int nHomeDir;
            public int nHomeZPhase;

            public double dHomeVel;
            public double dHomeAcc;
            public double dHomeDec;
            public double dHomeReversVel;
            public double dHomeEscapeDistance;


            public double dRunMoveVel;
            public double dRunMoveAcc;
            public double dRunMoveDec;

            public int nSWInterlock;

            public double dMaxPos;
            public double dMinPos;

            public double dMaxVel;
            public double dMinVel;

            public double dMaxAcc;
            public double dMinAcc;

            public double dMaxDec;
            public double dMinDec;
        }
        public struct ReadHoldingRequest
        {
            public ushort TransactionID;//2
            public ushort ProtocolID;//2
            public ushort Length;//2
            public byte UnitID;//1
            public byte FunctionCode;//1
            public ushort StartAddr;//2
            public ushort QuantityReg;//2
        }
        public struct ReadHoldingResponse
        {
            public ushort TransactionID;
            public ushort ProtocolID;
            public ushort Length;
            public byte UnitID;
            public byte FunctionCode;
            public byte ByteCount;
        }
        public struct ReadHoldingError
        {
            public ushort TransactionID;
            public ushort ProtocolID;
            public ushort Length;
            public byte UnitID;
            public byte ErrorCode;
            public byte ExceptionCode;
        }

        public class Motion
        {
            //public static double m_uppValue = 5600;        // unit(1mm) per pulse

            public static double m_uppValue = 7680.7;        // unit(1mm) per pulse
            //ykjeon-temp
            //public static double m_uppValue = 1;
            public static int m_axisNo = 0;
            public static double m_homeVel1;
            public static double m_homeVel2;
            public static double m_homeVel3;
            public static bool m_bPosErr;
            public static uint m_uHomeResult;
            public static MOTION_CONFIG[] cfgMotion = new MOTION_CONFIG[(uint)AXIS.AXIS_MAX];
            public static MOTION_STATUS[] stsMotion = new MOTION_STATUS[(uint)AXIS.AXIS_MAX];
            public static IO_STATUS[] stsIn = new IO_STATUS[(uint)IO_COUNT.IN_MAX];
            public static IO_STATUS[] stsOut = new IO_STATUS[(uint)IO_COUNT.OUT_MAX];
            public static IO_STATUS[] stsIn2 = new IO_STATUS[(uint)IO_COUNT.INOUT1_MAX];
            public static IO_STATUS[] stsIn_Fan = new IO_STATUS[(uint)IO_COUNT.INOUT2_MAX]; // Fan 
            public static bool m_bConnect;
            public static bool m_bConnectIO;
            public static bool m_bConnectAIO;
            private static System.Timers.Timer m_MotionTimer;
            public static bool m_bHomeMode = false;

            public static double Tray_Up_Tick_Limit_Count = 0;
            public static double Tray_Down_Tick_Limit_Count = 0;

            public static DateTime m_TimeStart;
            public static DateTime m_TimeCur;
            public static TimeSpan m_TimeDiff;
            public Motion()
            {
            }

            public static bool Initialize()
            {
                //IPAddress p = IPAddress.Loopback;
                for (int i = 0; i < (uint)IO_COUNT.IN_MAX; i++)
                    stsIn[i].on = false;
                for (int i = 0; i < (uint)IO_COUNT.OUT_MAX; i++)
                    stsOut[i].on = false;
                for (int i = 0; i < (uint)IO_COUNT.INOUT1_MAX; i++)
                    stsIn2[i].on = false;
                for (int i = 0; i < (uint)IO_COUNT.INOUT2_MAX; i++)
                    stsIn_Fan[i].on = false;

                for (int i = 0; i < (uint)AXIS.AXIS_MAX; i++)
                {
                    stsMotion[i].name = cfgMotion[i].name;
                }

                //ConnectIOMoter(2, 1);//SFA - IO 2개(In/Out) 1축 모션카드
                ConnectIOMoter(4, 0);//제이스텍 - IO 4개

                return true;
            }
            public static bool StartCheck()
            {
                m_MotionTimer = new System.Timers.Timer();
                m_MotionTimer.Interval = 100;
                m_MotionTimer.Elapsed += Timer_Motion;
                m_MotionTimer.Start();
                return true;
            }

            private static void Timer_Motion(object sender, ElapsedEventArgs e)
            {
                ReadMotion();
                ReadIn1();
                ReadIn2();
                ReadOut();
                ReadIn3();
            }


            /*
                    [DllImport("kernel32")] private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);
                    [DllImport("kernel32")] private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

                    public static void WriteConfig(string file, string section, string key, string val)
                    {
                        WritePrivateProfileString(section, key, val, GetFile(file));
                    }
                    public static string ReadConfig(string file, string section, string key, string def)
                    {
                        // C#에서는 포인터를 명시적으로 표현할 수 없기 때문 StringBuilder로 가져옵니다.
                        StringBuilder temp = new StringBuilder(255);
                        int ret = GetPrivateProfileString(section, key, def, temp, 255, GetFile(file));
                        return temp.ToString();
                    }
                    private static string GetFile(string file)
                    {
                        return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, file + ".ini");
                    }*/

            public static bool ConnectIOMoter(int lIOCount, int lMotorCount)
            {
                //24.05.07 추가 - FA3 모드 시에는 선행기 메세지박스 안뜨도록 수정

                if (SettingInfoClass.SiteSelect == SITE_SELECT.FA3)
                {
                    return true;
                }
                else if (SettingInfoClass.SiteSelect == SITE_SELECT.PRE_FA3)   // 선행기
                {

                    // ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ

                    uint nReturn = 0;
                    try
                    {
                        //nReturn = CAXL.AxlOpen(7);
                        int retBdCnt = -1;
                        String strTemp = "";
                        CAXL.AxlOpen(7);
                        nReturn = CAXL.AxlGetBoardCount(ref retBdCnt);
                        if (nReturn != 0 || retBdCnt < 1)
                        {
                            // reset
                            nReturn = CAXL.AxlOpen(7);
                            if (nReturn != 0)
                            {
                                CAXL.AxlClose();
                                if (CAXL.AxlOpen(7) != 0)
                                {
                                    strTemp = String.Format("Axd API Return Failed Cause(Open Fail), 0x{0:x}", nReturn);
                                    MessageBox.Show(strTemp);
                                    return false;
                                }
                            }
                        }
                        uint boardA = CAXL.AxlGetModuleNodeStatus(0, 0);
                        uint boardB = CAXL.AxlGetModuleNodeStatus(0, 1);
                        uint boardC = CAXL.AxlGetModuleNodeStatus(0, 2);
                        uint boardD = CAXL.AxlGetModuleNodeStatus(0, 3);

                        if ((boardA + boardB + boardC + boardD) != 0)
                        {
                            // rescan
                            _SCAN_RESULT t = new _SCAN_RESULT();
                            CAXL.AxlScanStartSIIIH(ref t);
                            boardA = CAXL.AxlGetModuleNodeStatus(0, 0);
                            boardB = CAXL.AxlGetModuleNodeStatus(0, 1);
                            boardC = CAXL.AxlGetModuleNodeStatus(0, 2);
                            boardD = CAXL.AxlGetModuleNodeStatus(0, 3);

                            if ((boardA + boardB + boardC + boardD) != 0)
                            {
                                strTemp = String.Format("Axd API Return Failed Cause(Module status check fail), Bd1:0x{0:x}, Bd2:0x{0:x}, Bd3:0x{0:x}, Bd4:0x{0:x}", boardA, boardB, boardC, boardD);
                                MessageBox.Show(strTemp);
                                return false;
                            }
                        }

                        try
                        {

                            nReturn = (uint)CAXL.AxlIsOpened();//0:비초기화  1:초기화
                            if (nReturn == 0)
                            {
                                nReturn = CAXL.AxlOpenNoReset(7);
                                if (nReturn != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                                {
                                    m_bConnect = false;
                                    m_bConnectIO = false;

                                    strTemp = String.Format("Axd API Return Failed Cause, 0x{0:x}", nReturn);
                                    MessageBox.Show(strTemp);
                                    return false;
                                }
                            }
                        }
                        catch
                        {
                            nReturn = (uint)CAXL.AxlOpen(1);//0:비초기화  1:초기화
                            if (nReturn > 0)
                            {
                                nReturn = CAXL.AxlOpenNoReset(7);
                                if (nReturn != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                                {
                                    m_bConnect = false;
                                    m_bConnectIO = false;

                                    strTemp = String.Format("Axd API Return Failed Cause, 0x{0:x}", nReturn);
                                    MessageBox.Show(strTemp);
                                    return false;
                                }
                            }
                        }


                        uint nStatus = 0;
                        nReturn = CAXD.AxdInfoIsDIOModule(ref nStatus);
                        if (nReturn != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                        {
                            m_bConnectIO = false;
                            strTemp = String.Format("Axd API Return Failed Cause, 0x{0:x}", nReturn);
                            frmMessage fm = new frmMessage(strTemp);
                            fm.StartPosition = FormStartPosition.CenterScreen;
                            fm.ShowDialog();
                            fm.Dispose();
                            fm = null;
                            return false;
                        }

                        if (nStatus != (uint)AXT_EXISTENCE.STATUS_EXIST)
                        {
                            m_bConnectIO = false;
                            strTemp = "Can't Read I/O";
                            frmMessage fm = new frmMessage(strTemp);
                            fm.StartPosition = FormStartPosition.CenterScreen;
                            fm.ShowDialog();
                            fm.Dispose();
                            fm = null;
                            return false;
                        }
                        int lModuleCounts = 0;
                        nReturn = CAXD.AxdInfoGetModuleCount(ref lModuleCounts);

                        if (nReturn != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                        {
                            m_bConnectIO = false;

                            strTemp = String.Format("Axd API Return Failed Cause, 0x{0:x}", nReturn);
                            frmMessage fm = new frmMessage(strTemp);
                            fm.StartPosition = FormStartPosition.CenterScreen;
                            fm.ShowDialog();
                            fm.Dispose();
                            fm = null;
                            return false;
                        }
                        if (lIOCount != lModuleCounts)
                        {
                            m_bConnectIO = false;
                            strTemp = String.Format("I/O Register Count {0:d}, Read Count {1:d}", nReturn);
                            frmMessage fm = new frmMessage(strTemp);
                            fm.StartPosition = FormStartPosition.CenterScreen;
                            fm.ShowDialog();
                            fm.Dispose();
                            fm = null;
                            return false;
                        }

                        m_bConnectIO = true;

                        int lAxisCount = 0;
                        nReturn = CAXM.AxmInfoGetAxisCount(ref lAxisCount);
                        //if (nReturn != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS) //여긴 축 관련이라 제거 250522
                        //{
                        //    m_bConnect = false;
                        //    strTemp = String.Format("Axd API Return Failed Cause, 0x{0:x}", nReturn);
                        //    frmMessage fm = new frmMessage(strTemp);
                        //    fm.StartPosition = FormStartPosition.CenterScreen;
                        //    fm.ShowDialog();
                        //    fm.Dispose();
                        //    fm = null;
                        //    return false;
                        //}

                        if (lMotorCount != lAxisCount)
                        {
                            m_bConnect = false;
                            strTemp = String.Format("Motor Register Count {0:d}, Read Count {1:d}", lMotorCount, lAxisCount);
                            frmMessage fm = new frmMessage(strTemp);
                            fm.StartPosition = FormStartPosition.CenterScreen;
                            fm.ShowDialog();
                            fm.Dispose();
                            fm = null;
                            return false;
                        }

                        m_bConnect = true;

                        //fnIO_One_Set(AXL_DIO_NUM::DO_CUTOFF_DRIVER_RESET, false);
                        //fnIO_One_Set(AXL_DIO_NUM::DO_WAVE_SELECTOR_DRIVER_RESET, false);
                        //fnIO_One_Set(AXL_DIO_NUM::DO_SLIT_TH_X_DRIVER_RESET, false);
                        //fnIO_One_Set(AXL_DIO_NUM::DO_SLIT_TH_Y_DRIVER_RESET, false);
                        for (int i = 0; i < (int)AXIS.AXIS_MAX; i++)
                        {
                            if (Apply(i) == false)
                            {
                                String strBuff;
                                strBuff = String.Format("Ajin {0:s}", cfgMotion[i].name);
                                frmMessage fm = new frmMessage(strBuff);
                                fm.StartPosition = FormStartPosition.CenterScreen;
                                fm.ShowDialog();
                                fm.Dispose();
                                fm = null;
                                return false;
                            }
                            ServoOn(i, true);
                        }

                        //int lAIOModuleCounts = 0;
                        //if (lAIOCount > 0)
                        //{
                        //    nReturn = CAXA.AxaInfoIsAIOModule(ref nStatus);
                        //    if (nReturn != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                        //    {
                        //        m_bConnectAIO = false;
                        //        strTemp = String.Format("Axd API Return Failed Cause, 0x{0:x}", nReturn);
                        //        MessageBox.Show(strTemp);
                        //        return false;
                        //    }
                        //    nReturn = CAXA.AxaInfoGetModuleCount(ref lAIOModuleCounts);
                        //    if (lAIOCount != lAIOModuleCounts)
                        //    {
                        //        m_bConnectAIO = false;
                        //        strTemp = String.Format("AI/O Register Count {0:d}, Read Count {1:d}", lAIOCount, lAIOModuleCounts);
                        //        MessageBox.Show(strTemp);
                        //        return false;
                        //    }

                        //    m_bConnectAIO = true;
                        //}
                    }
                    catch
                    {
                        frmMessage fm = new frmMessage("IO/Motor 카드 및 드라이버가 필요합니다.");
                        fm.StartPosition = FormStartPosition.CenterScreen;
                        fm.ShowDialog();
                        fm.Dispose();
                        fm = null;
                    }
                }
                return true;
            }

            public static bool Apply(int nAxis)
            {
                if (!m_bConnect)
                    return false;

                CAXM.AxmCrcSetMaskLevel(cfgMotion[nAxis].nAxisNo, 0, (uint)AXT_MOTION_LEVEL_MODE.UNUSED);
                CAXM.AxmSignalSetStop(cfgMotion[nAxis].nAxisNo, 0, (uint)AXT_MOTION_LEVEL_MODE.UNUSED);

                //AxmSignalSetInpos(cfgMotion[nAxis].nAxisNo,HIGH);


                //+ Home Sensor의 Level을 설정 합니다.
                // ( 0 / LOW) : B접 센서, Normal Close Type.
                // ( 1 / HIGH) : A접 센서, Normal Open Type.
                CAXM.AxmHomeSetSignalLevel((int)cfgMotion[nAxis].nAxisNo, (uint)cfgMotion[nAxis].nHome_Logic);

                //+ Home Mode를 설정 합니다
                // AxmHomeSetMethod(long lAxisNo, long lHmDir, DWORD uHomeSignal, DWORD uZphas, double dHomeClrTime, double dHomeOffset);
                // lHmDir : 원점 구동의 최초 방향에 대한 설정
                // ( 0 / DIR_CCW) : DIR_CCW
                // ( 1 / DIR_CW) : DIR_CW
                // uHomeSignal : Home Sensor로 사용할 대상 센서를 설정 합니다
                // ( 0x0 / PosEndLimit) : + End Limit Sensor
                // ( 0x1 / NegEndLimit) : - End Limit Snesor
                // ( 0x4 / HomeSensor) : Home Sensor
                // uZphas : Last Step에서 Z상 검출 유무
                // ( 0x0 ) : 사용하지 않음.
                // ( 0x1 ) : + 방향으로 Z상 검출.
                // ( 0x2 ) : - 방향으로 Z상 검출.
                // dHomeClrTime : 원점 검색 이 후 서보 Motor 안정화 대기 시간 ( 단위 : ms )
                // dHomeOffset : 원점 검색 이 후 Ready Position으로의 이동 위치 값 ( 해당 위치 이동 완료 후 좌표계 '0' reset
                CAXM.AxmHomeSetMethod(cfgMotion[nAxis].nAxisNo,
                                cfgMotion[nAxis].nHomeDir,
                                (uint)cfgMotion[nAxis].nHomeMode,
                                0,
                                1000,
                                cfgMotion[nAxis].dHomeOffSet);

                //+ End Limit Sensor의 Level을 설정 합니다.
                // AxmSignalSetLimit(long lAxisNo, DWORD uStopMode, DWORD uPositiveLevel, DWORD uNegativeLevel);
                // uStopMode : Limit Sensor 검출 후 정지 방법.
                // ( 0x0 / EMERGENCY_STOP) : 급 정지 모드
                // ( 0x1 / SLOWDOWN_STOP) : 감속 정지 모드
                // uPositiveLevel : + End Limit Sensor Level
                // uNegativeLevel : - End Limit Sensor Level
                // ( 0 / LOW) : B 접점.
                // ( 1 / HIGH) : A 접점.
                // ( 2 / UNUSED) : 사용하지 않음.
                CAXM.AxmSignalSetLimit(cfgMotion[nAxis].nAxisNo, (uint)AXT_MOTION_STOPMODE.EMERGENCY_STOP, (uint)cfgMotion[nAxis].nEL_Logic, (uint)cfgMotion[nAxis].nEL_Logic);

                //+ Alarm Sensor의 Level을 설정 합니다
                // AxmSignalSetServoAlarm(long lAxisNo, DWORD uUse);
                // uUse : Alarm Sensor의 Level.
                // ( 0 / LOW) : B 접점.
                // ( 1 / HIGH) : A 접점.
                // ( 2 / UNUSED) : 사용하지 않음.
                CAXM.AxmSignalSetServoAlarm(cfgMotion[nAxis].nAxisNo, (uint)cfgMotion[nAxis].nAL_Logic);

                //+ Alarm Sensor의 Level을 설정 합니다
                // AxmSignalSetServoOnLevel(long lAxisNo, DWORD uLevel);
                // uUse : Alarm Sensor의 Level.
                // ( 0 / LOW) : B 접점.
                // ( 1 / HIGH) : A 접점.
                // ( 2 / UNUSED) : 사용하지 않음.
                CAXM.AxmSignalSetServoOnLevel(cfgMotion[nAxis].nAxisNo, (uint)cfgMotion[nAxis].nServo_Logic);

                //+ Encoder 입력 방법을 설정 합니다.
                // AxmMotSetEncInputMethod(long lAxisNo, DWORD uMethod);
                // uMethod : Encoder 입력 방법
                // ( 0x0 / ObverseUpDownMode )	: 정방향 Up/Down
                // ( 0x1 / ObverseSqr1Mode )	: 정방향 1체배
                // ( 0x2 / ObverseSqr2Mode )	: 정방향 2체배
                // ( 0x3 / ObverseSqr4Mode )	: 정방향 4체배
                // ( 0x4 / ReverseUpDownMode )	: 역방향 Up/Down
                // ( 0x5 / ReverseSqr1Mode )	: 역방향 1체배
                // ( 0x6 / ReverseSqr2Mode )	: 역방향 2체배
                // ( 0x7 / ReverseSqr4Mode )	: 역방향 4체배
                CAXM.AxmMotSetEncInputMethod(cfgMotion[nAxis].nAxisNo, (uint)cfgMotion[nAxis].nMotorInMode);

                //0: Pulse & Dir 0
                //1: Pulse & Dir 1
                //2: Pulse & Dir 2
                //3: Pulse & Dir 3
                //4: CW & CCW 0 
                //5: CW & CCW 1
                //cfgRet[8] = cmmCfgSetMioProperty(m_pComizoaFile[nAxis].nAxisNo, cemMPID_OUT_MODE, m_pComizoaFile[nAxis].nMotorOutMode);
                //cfgRet[9] = cmmCfgSetOutMode(m_pComizoaFile[nAxis].nAxisNo, m_pComizoaFile[nAxis].nMotorOutMode);	

                //+ Pulse 출력 방식을 설정 합니다
                // AxmMotSetPulseOutMethod(long lAxisNo, DWORD uMethod);
                // uMethod : Pulse 출력 방식
                // ( 0x0 / OneHighLowHigh )	: 1펄스 방식, PULSE(Active High), 정방향(DIR=Low)  / 역방향(DIR=High)
                // ( 0x1 / OneHighHighLow ) : 1펄스 방식, PULSE(Active High), 정방향(DIR=High) / 역방향(DIR=Low)
                // ( 0x2 / OneLowLowHigh )	: 1펄스 방식, PULSE(Active Low),  정방향(DIR=Low)  / 역방향(DIR=High)
                // ( 0x3 / OneLowHighLow )	: 1펄스 방식, PULSE(Active Low),  정방향(DIR=High) / 역방향(DIR=Low)
                // ( 0x4 / TwoCcwCwHigh )	: 2펄스 방식, PULSE(CCW:역방향),  DIR(CW:정방향),  Active High     
                // ( 0x5 / TwoCcwCwLow )	: 2펄스 방식, PULSE(CCW:역방향),  DIR(CW:정방향),  Active Low     
                // ( 0x6 / TwoCwCcwHigh )	: 2펄스 방식, PULSE(CW:정방향),   DIR(CCW:역방향), Active High
                // ( 0x7 / TwoCwCcwLow )	: 2펄스 방식, PULSE(CW:정방향),   DIR(CCW:역방향), Active Low
                // ( 0x8 / TwoPhase )		: 2상(90' 위상차),  PULSE lead DIR(CW: 정방향), PULSE lag DIR(CCW:역방향)
                // ( 0x9 / TwoPhaseReverse ): 2상(90' 위상차),  PULSE lead DIR(CCW: 정방향), PULSE lag DIR(CW:역방향)
                CAXM.AxmMotSetPulseOutMethod(cfgMotion[nAxis].nAxisNo, (uint)cfgMotion[nAxis].nMotorOutMode);

                //+ 중요 Parameter ======================================================================
                //+ Motor의 거리 및 Pulse 정보를 입력 합니다
                // AxmMotSetMoveUnitPerPulse(long lAxisNo, double dUnit, long lPulse);
                // double dUnit : Motor 1 Turn 이송 거리 또는 각도
                // long lPulse : Motor 1 Turn에 필요한 Encoder Pulse 수 (전자기어비 적용 후)
                CAXM.AxmMotSetMoveUnitPerPulse(cfgMotion[nAxis].nAxisNo, cfgMotion[nAxis].dUnit, (int)cfgMotion[nAxis].dPulse);

                //+ Motor의 Max Speed를 설정 합니다.
                CAXM.AxmMotSetMinVel(cfgMotion[nAxis].nAxisNo, cfgMotion[nAxis].dMinVel);
                CAXM.AxmMotSetMaxVel(cfgMotion[nAxis].nAxisNo, cfgMotion[nAxis].dMaxVel);

                //+ S/W Limit 를 설정 합니다
                // AxmSignalSetSoftLimit(long lAxisNo, DWORD uUse, DWORD uStopMode, DWORD uSelection, double dPositivePos, double dNegativePos);
                // DWORD uUse : 사용 유무 설정 
                // ( 0 / DISABLE ) : 사용하지 않음.
                // ( 1 / ENABLE ) : 사용 함
                // DWORD uStopMode : S/W Limit 검출 시 Motor의 정지 방법
                // ( 0x0 / EMERGENCY_STOP) : 급 정지 모드
                // ( 0x1 / SLOWDOWN_STOP) : 감속 정지 모드
                // DWORD uSelection : S/W Limit 검출 좌표계 기준
                // ( 0x0 / COMMAND ) : 지령 좌표계 기준
                // ( 0x1 / ACTUAL ) : 모터 엔코더 좌표계 기준
                // double dPositivePos : + S/W Limit 위치
                // double dNegativePos : -  S/W Limit 위치
                // 단, dNegativePos < dPositivePos 조건이 항상 만족해야만 API가 정상적으로 설정 되며, dNegativePos >= dPositivePos 조건일 경우 설정 되지 않습니다
                // S/W Limit 설정이 허가되면 원점 검색에도 영향을 발생할 수 있으므로, 원점 검출 시에는 반드시 유의하여 사용하시기 바랍니다

                CAXM.AxmSignalSetSoftLimit(cfgMotion[nAxis].nAxisNo,
                    (uint)cfgMotion[nAxis].nSWInterlock,
                    (uint)AXT_MOTION_STOPMODE.EMERGENCY_STOP,
                    /*ACTUAL*/(uint)AXT_MOTION_SELECTION.COMMAND,
                    cfgMotion[nAxis].dMaxPos,
                    cfgMotion[nAxis].dMinPos);

                CAXM.AxmMotSetAccelUnit(cfgMotion[nAxis].nAxisNo, 0);
                CAXM.AxmMotSetProfileMode(cfgMotion[nAxis].nAxisNo, (uint)AXT_MOTION_PROFILE_MODE.SYM_S_CURVE_MODE);

                return true;
            }

            public static bool Apply()
            {
                for (int nAxis = 0; nAxis < (int)AXIS.AXIS_MAX; nAxis++)
                {
                    Apply(nAxis);
                }
                return true;
            }

            // m_Model = "Model\\Default";
            // m_ModelTitle = "Default";


            public static MOTION_CONFIG[] GetMotionCfg()
            {
                return cfgMotion;
            }

            public static bool IsIn(INPUT i)
            {
                return Motion.stsIn[(uint)i].on;
            }

            public static bool IsOut(INPUT o)
            {
                return Motion.stsIn[(uint)o].on;
            }

            public static bool SetDO(OUTPUT iOffset, uint iVal)
            {
                return SetDO((int)iOffset, iVal);
            }

            public static bool SetDO(int iOffset, uint iVal) //iModule - 디지인풋-0, 디지인풋1-1, 디지아웃풋-2, 디지인풋２-3
            {
                if (!m_bConnectIO)
                {
                    return false;
                }

                int iModule = 2; //아웃풋 사용은 조립되어있는 순서대로 사용해야함 (인-인-아웃-인)
                uint nRet = CAXD.AxdoWriteOutportBit(iModule, iOffset, iVal);
                if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                {
                    return false;
                }

                return true;
            }

            public static bool ReadIn1()
            {
                if (!m_bConnectIO)
                    return false;

                uint iVal = 0;
                int iModule = 0;
                uint nRet = CAXD.AxdiReadInportDword(iModule, 0, ref iVal);
                if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                    return false;

                for (int i = 0; i < (uint)IO_COUNT.IN_MAX; i++)
                {
                    bool bOn;
                    if (((iVal >> i) & 0x01) > 0)
                        bOn = true;
                    else
                        bOn = false;

                    Motion.stsIn[i].on = bOn;
                }

                return true;
            }

            public static bool ReadIn2()
            {
                if (!m_bConnectIO)
                    return false;

                uint iVal = 0;
                int iModule = 1;
                uint nRet = CAXD.AxdiReadInportDword(iModule, 0, ref iVal);
                if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                    return false;

                for (int i = 0; i < (uint)IO_COUNT.IN_MAX; i++)
                {
                    bool bOn;
                    if (((iVal >> i) & 0x01) > 0)
                        bOn = true;
                    else
                        bOn = false;

                    Motion.stsIn2[i].on = bOn;
                }

                return true;
            }

            public static bool ReadOut()
            {
                if (!m_bConnectIO)
                    return false;

                uint iVal = 0;
                int iModule = 2;

                uint nRet = CAXD.AxdoReadOutportDword(iModule, 0, ref iVal);
                if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                    return false;

                for (int i = 0; i < (uint)IO_COUNT.OUT_MAX; i++)
                {
                    bool bOn;
                    if (((iVal >> i) & 0x01) > 0)
                        bOn = true;
                    else
                        bOn = false;

                    Motion.stsOut[i].on = bOn;
                }

                return true;
            }

            public static bool ReadIn3()
            {
                if (!m_bConnectIO)
                    return false;

                uint iVal = 0;
                int iModule = 3;
                uint nRet = CAXD.AxdiReadInportDword(iModule, 0, ref iVal);
                if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                    return false;

                for (int i = 0; i < (uint)IO_COUNT.IN_MAX; i++)
                {
                    bool bOn;
                    if (((iVal >> i) & 0x01) > 0)
                        bOn = true;
                    else
                        bOn = false;

                    Motion.stsIn_Fan[i].on = bOn;
                }

                return true;
            }

            public static bool Home(int nAxis)
            {
                if (!m_bConnect)
                    return false;
                if (stsMotion[nAxis].bHomeSenser)
                    return false;
                Stop(nAxis);
                if (AutoMotion.EmptyLimitSensor)
                {
                    Motion.AbsMove(nAxis, AutoMotion.LimitHome);
                    return true;
                }
                //m_bHomeMode = true;
                uint nRet = 0;
                double d1stVel = cfgMotion[nAxis].dHomeVel;
                double d2ndVel = cfgMotion[nAxis].dHomeVel / 2;
                double d3rdVel = cfgMotion[nAxis].dHomeVel / 5;
                double dLastVel = cfgMotion[nAxis].dHomeReversVel;
                double d1stAcc = cfgMotion[nAxis].dHomeAcc;
                double d2ndAcc = cfgMotion[nAxis].dHomeDec;

                CAXM.AxmHomeSetVel(nAxis, d1stVel, d2ndVel, d3rdVel, dLastVel, d1stAcc, d2ndAcc);
                nRet = CAXM.AxmHomeSetStart(nAxis);
                if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                    return false;

                return true;
            }
            public static bool Stop(int nAxis)
            {
                if (!m_bConnect)
                    return false;

                m_bHomeMode = false;
                uint nRet = 0;
                nRet = CAXM.AxmMoveSStop(nAxis);
                if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                    return false;

                return true;
            }
            public static bool EStop(int nAxis)
            {
                if (!m_bConnect)
                    return false;

                m_bHomeMode = false;
                uint nRet = 0;
                nRet = CAXM.AxmMoveEStop(nAxis);
                if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                    return false;

                return true;
            }
            public static bool AlarmReset(int nAxis)
            {
                if (!m_bConnect)
                    return false;

                uint nRet = 0;

                nRet = CAXM.AxmSignalServoAlarmReset(nAxis, 1);
                if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                    return false;

                nRet = CAXM.AxmSignalServoAlarmReset(nAxis, 1);
                if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                    return false;

                return true;
            }

            public static bool XXX(int nAxis)
            {
                if (!m_bConnect)
                    return false;

                uint nRet = 0;

                if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                    return false;

                return true;
            }

            public static void ReadMotion()
            {
                for (int i = 0; i < (uint)AXIS.AXIS_MAX; i++)
                {
                    ReadMotion(i);
                }
            }

            public static bool ReadMotion(int nAxis)
            {
                if (!m_bConnect)
                {
                    stsMotion[nAxis].bServoOn = true;
                    stsMotion[nAxis].bAlarm = false;
                    stsMotion[nAxis].bHomeSenser = false;
                    stsMotion[nAxis].bPLimitSenser = false;
                    stsMotion[nAxis].bMLimitSenser = false;
                    stsMotion[nAxis].bStop = true;
                    stsMotion[nAxis].bInPos = true;

                    return false;
                }

                //+ Limit Sensor Active/Inactive Read
                uint wPState = 0;
                uint wNState = 0;
                uint wStopMode = 0;
                uint wPLevel = 0;
                uint WNLevel = 0;
                double dComm_Position = 0;
                double dFeed_Position = 0;
                uint wState = 0;
                CAXM.AxmSignalReadLimit(nAxis, ref wPState, ref wNState);
                stsMotion[nAxis].bPLimitSenser = ((wPState == 1) ? true : false);
                stsMotion[nAxis].bMLimitSenser = ((wNState == 1) ? true : false);

                CAXM.AxmSignalGetLimit(nAxis, ref wStopMode, ref wPLevel, ref WNLevel);

                if (wPLevel == 2)
                    stsMotion[nAxis].bPLimitSenser = false;

                if (WNLevel == 2)
                    stsMotion[nAxis].bMLimitSenser = false;

                //+ Servo Alarm Sensor Active/Inactive Read
                CAXM.AxmSignalReadServoAlarm(nAxis, ref wState);
                stsMotion[nAxis].bAlarm = ((wState == 1) ? true : false);

                //+ Home Sensor Active/Inactive Read
                CAXM.AxmHomeReadSignal(nAxis, ref wState);
                stsMotion[nAxis].bHomeSenser = ((wState == 1) ? true : false);

                if (m_bHomeMode && stsMotion[nAxis].bHomeSenser)
                {
                    Stop(nAxis);
                    m_bHomeMode = false;
                }

                //+ In-Position Sensor Active/Inactive Read
                CAXM.AxmSignalReadInpos(nAxis, ref wState);
                stsMotion[nAxis].bInPos = ((wState == 1) ? true : false);

                // Servo
                CAXM.AxmSignalIsServoOn(nAxis, ref wState);
                stsMotion[nAxis].bServoOn = ((wState == 1) ? true : false);

                // Stop
                CAXM.AxmStatusReadInMotion(nAxis, ref wState);
                stsMotion[nAxis].bStop = ((wState == 0) ? true : false);

                // Position 	
                CAXM.AxmStatusGetCmdPos(nAxis, ref dComm_Position);
                CAXM.AxmStatusGetActPos(nAxis, ref dFeed_Position);

                stsMotion[nAxis].dCmdPositon = dComm_Position;
                stsMotion[nAxis].dActualPos = dFeed_Position;

                return true;
            }
            public static bool AbsMove(int nAxis, double Position)
            {
                if (!m_bConnect)
                    return false;

                Stop(nAxis);

                m_bHomeMode = false;
                Position = Position * m_uppValue;
                uint nRet = 0;
                CAXM.AxmMotSetAbsRelMode(nAxis, (uint)AXT_MOTION_ABSREL.POS_ABS_MODE);
                nRet = CAXM.AxmMoveStartPos(nAxis, Position, cfgMotion[nAxis].dRunMoveVel, cfgMotion[nAxis].dRunMoveAcc, cfgMotion[nAxis].dRunMoveDec);

                if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                    return false;

                return true;
            }

            public static bool RelMove(int nAxis, double Position)
            {
                if (!m_bConnect)
                    return false;

                Stop(nAxis);

                m_bHomeMode = false;
                Position = Position * m_uppValue;
                uint nRet = 0;
                CAXM.AxmMotSetAbsRelMode(nAxis, (uint)AXT_MOTION_ABSREL.POS_REL_MODE);
                nRet = CAXM.AxmMoveStartPos(nAxis, Position, cfgMotion[nAxis].dRunMoveVel, cfgMotion[nAxis].dRunMoveAcc, cfgMotion[nAxis].dRunMoveDec);

                if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                    return false;

                return true;
            }

            public static bool IsStop(int nAxis, int iDelay)
            {
                if (!m_bConnect)
                    return false;

                return true;
            }

            public static void JogMove(int nAxis, bool bDir, double vel)
            {
                m_bHomeMode = false;


                CAXM.AxmMoveVel(nAxis, vel * (bDir ? 1 : -1), cfgMotion[nAxis].dRunMoveAcc, cfgMotion[nAxis].dRunMoveDec);
            }


            // dVel           : 구동 속도 설정, 양수이면 CW, 음수이면 CCW.
            // dAccel         : 구동 가속도 설정
            // dDecel         : 구동 감속도 설정, 일반적으로 dAccel의 50배로 설정함.
            public static void JogMove(int nAxis, JOG_DIR dir, double vel)
            {
                m_bHomeMode = false;

                CAXM.AxmMoveVel(nAxis, vel * (dir == JOG_DIR.JOG_UP ? 1 : -1), cfgMotion[nAxis].dRunMoveAcc, cfgMotion[nAxis].dRunMoveDec);
            }

            public static bool ServoOn(int nAxis, bool bOn)
            {
                if (!m_bConnect)
                    return false;

                uint nReturn = CAXM.AxmSignalServoOn(nAxis, bOn ? (uint)1 : (uint)0);
                if (nReturn != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                    return false;

                return true;
            }
        }

        public const string AJIN_DLL = @"INA_CRK_DLL.dll";
        public class StepMotion
        {
            // -- COMMUNICATION
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_INITIALIZE(ref int nIndex, int nPort, int nBaudrate = 115200, int nDatabit = 8, int nParitybit = 2, int nStopbit = 0); //-- SERIAL INITIALIZE 함수
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_UNINITIALIZE(int nIndex);  //-- SERIAL UNINITIALIZE 함수
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_WRITE(int nIndex, ref byte[] pBuff, int nSize);                          //-- SERIAL WRITE 함수
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_READ(int nIndex, ref byte[] pBuff, ref uint ulSize);               //-- SERIAL READ 함수
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_CRC16(int nIndex, ref byte[] pBuff, int nSize, ref byte byCRC1, ref byte byCRC2); //-- CRC 16값을 얻기 위한 함수
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_DELAY(int nIndex, int nDelay);                                  // -- 내부 Delay default 35m/s  					

            // -- 명령(0x001E)
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_START(int nIndex, int nSlaveNo, int nDataNo);               // -- START - Toggle 방식
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_HOME(int nIndex, int nSlaveNo);                             // -- HOME - Toggle 방식
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_STOP(int nIndex, int nSlaveNo);                             // -- STOP - Toggle 방식
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_MOTOR_C_ONOFF(int nIndex, int nSlaveNo, int nOnOff);        // -- MOTOR - C-On: 0, C-Off: 1
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_FWD(int nIndex, int nSlaveNo, int nDataNo, int nOnOff);        // -- FORWARD ON/OFF

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_RVS(int nIndex, int nSlaveNo, int nDataNo, int nOnOff);        // -- REVERSE ON/OFF
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_M0(int nIndex, int nSlaveNo, int nOnOff);                   // -- M0
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_M1(int nIndex, int nSlaveNo, int nOnOff);                   // -- M1
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_M2(int nIndex, int nSlaveNo, int nOnOff);                   // -- M2
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_M3(int nIndex, int nSlaveNo, int nOnOff);                   // -- M3
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_M4(int nIndex, int nSlaveNo, int nOnOff);                   // -- M4
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_M5(int nIndex, int nSlaveNo, int nOnOff);                   // -- M5	
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_CLEAR(int nIndex, int nSlaveNo);                            // -- 0x001E

            // -- MAINTENANCE COMMAND 
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_ALARM_RESET(int nIndex, int nSlaveNo);                      // -- 0x0040		
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_NVMEMORY_WRITE(int nIndex, int nSlaveNo);                   // -- 0x0045		
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_P_PRESET(int nIndex, int nSlaveNo);                         // -- 0x0048		
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_ENCODER_PRESET(int nIndex, int nSlaveNo);                   // -- 0x004A		

            //-- MONOTORING COMMAND
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_CURRENT_ALARM(int nIndex, int nSlaveNo);                    // -- 0x0100				
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_CURRENT_WARNING(int nIndex, int nSlaveNo);                  // -- 0x010B				
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_CURRENT_POSITION(int nIndex, int nSlaveNo);             // -- 0x0118
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_CURRENT_VELOCITY(int nIndex, int nSlaveNo);             // -- 0x011C	
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_CURRENT_ENCODER(int nIndex, int nSlaveNo);                  // -- 0x011E	

            //-- GROUP TRANSFER
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_GROUP_TRANSFER(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_GROUP_TRANSFER(int nIndex, int nSlaveNo);

            //////////////////////////////////////////////////////////////////////////////////////////////////////////						
            // -- 명령1(0x001E)
            // ## Slave의 동작을 명령합니다.
            //-------------------------------------------------------------------------------------------------------------------------------------------------//
            // ## Bit15	: -		|| Bit14	: -		|| Bit13	: C-ON	|| Bit12	: STOP	|| Bit11	: HOME	|| Bit10	: RVS	|| Bit9	: FWD	|| Bit8	: START	## //
            // ## Bit7	: - 	|| Bit6		: -		|| Bit5		: M5	|| Bit4		: M4	|| Bit3	: M3		|| Bit2		: M2	|| Bit1	: M1	|| Bit0	: M0		## //
            //-------------------------------------------------------------------------------------------------------------------------------------------------//
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_CURRENT_DRIVER_INPUT_HIGH(int nIndex, int nSlaveNo, int nBitNo, int nOnOff); // -- 0x001E	(nBitNo : 0 ~ 15 , nOnOff : 0(OFF) , 1(0N)) 
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_CURRENT_DRIVER_INPUT_HIGH(int nIndex, int nSlaveNo);

            //////////////////////////////////////////////////////////////////////////////////////////////////////////						
            //////////////////////////////////////////////////////////////////////////////////////////////////////////						
            // -- 명령2(0x001F)
            // ## Slave의 동작을 명령합니다.
            //-------------------------------------------------------------------------------------------------------------------------------------------------//
            // ## Bit15	: -		|| Bit14	: -		|| Bit13	: -		|| Bit12	: -		|| Bit11	:	-		|| Bit10	: -			|| Bit9	: -		|| Bit8	: -		## //
            // ## Bit7	: -		|| Bit6		: -		|| Bit5		: -		|| Bit4		: -		|| Bit3		: R-OUT4		|| Bit2		: R-OUT3		|| Bit1	:R-OUT2	|| Bit0	: R-OUT1	## //
            //-------------------------------------------------------------------------------------------------------------------------------------------------//
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_CURRENT_DRIVER_INPUT_LOW(int nIndex, int nSlaveNo, int nBitNo, int nOnOff);     // -- 0x001F						
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_CURRENT_DRIVER_INPUT_LOW(int nIndex, int nSlaveNo);                                 // -- 0x001F	
                                                                                                                                     //////////////////////////////////////////////////////////////////////////////////////////////////////////						

            //////////////////////////////////////////////////////////////////////////////////////////////////////////						
            // -- 상태1(0x0020)
            // ## Slave의 상태를 나타냅니다.
            //------------------------------------------------------------------------------------------------------------------------------------------------------------------//
            // ## Bit15	: AREA	|| Bit14	: -			|| Bit13	: READY	|| Bit12	: -			|| Bit11	: HOME-P	|| Bit10	: MOVE	|| Bit9	: STEPOUT	|| Bit8	: START_R	## //
            // ## Bit7	: ALM	|| Bit6		: WNG		|| Bit5		: M5_R	|| Bit4		: M4_R		|| Bit3		: M3_R		|| Bit2		: M2_R	|| Bit1	: M1_R		|| Bit0	: M0_R	## //
            //------------------------------------------------------------------------------------------------------------------------------------------------------------------//
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_CURRENT_DRIVER_OUTPUT_HIGH(int nIndex, int nSlaveNo);           // -- 0x0020	
                                                                                                                 //////////////////////////////////////////////////////////////////////////////////////////////////////////						

            //////////////////////////////////////////////////////////////////////////////////////////////////////////						
            // -- 상태2(0x0021)
            // ## Slave의 상태를 나타냅니다.
            //------------------------------------------------------------------------------------------------------------------------------------------------------------------//
            // ## Bit15	: -		|| Bit14	: -		|| Bit13	: -		|| Bit12	: -		|| Bit11	:	-		|| Bit10	: -			|| Bit9	: -		|| Bit8	: -		## //
            // ## Bit7	: - 	|| Bit6		: -		|| Bit5		: -		|| Bit4		: ZSG	|| Bit3		: TIM		|| Bit2		: O.H.		|| Bit1	:ENABLE	|| Bit0	: S-BSY		## //
            //------------------------------------------------------------------------------------------------------------------------------------------------------------------//
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_CURRENT_DRIVER_OUTPUT_LOW(int nIndex, int nSlaveNo);            // -- 0x0021	
                                                                                                                 //////////////////////////////////////////////////////////////////////////////////////////////////////////						

            //////////////////////////////////////////////////////////////////////////////////////////////////////////						
            // ## Driver의 입출력 신호(CN2)의 상태를 나타냅니다.  [제품 취급 설명서 CRK위치결정내장타입(FLEX)01-04MK '83P' 참조]
            //----------------------------------------------------------------------------------------------------------------------------------------------//
            //																							 ||--	상위	--||																						  
            // ## Bit15	: -		|| Bit14	: -		|| Bit13	: OUT4	|| Bit12	: OUT3	|| Bit11	: OUT2	|| Bit10	: OUT1		|| Bit9	: ALM	|| Bit8	: MOVE	## //
            // ## Bit7	: -		|| Bit6		: -		|| Bit5		:-		|| Bit4		: -		|| Bit3		: SLIT	|| Bit2		: HOMES		|| Bit1	: -LS	|| Bit0	: +LS	## //
            //----------------------------------------------------------------------------------------------------------------------------------------------//
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_CURRENT_DIRECT_IO_HIGH(int nIndex, int nSlaveNo);               // -- 0x0133	
                                                                                                                 //---------------------------------------------------------------------------------------------------------------------------------------------------------------------//
                                                                                                                 //																										||--	하위	--||																											  
                                                                                                                 // ## Bit15 : -		|| Bit14	: RVS	|| Bit13	: FWD	|| Bit12	: HOME/P-PRESET		|| Bit11	: STOP	|| Bit10	: AWO	|| Bit9	: ALM-RST		|| Bit8	: START	## //
                                                                                                                 // ## Bit7	: -		|| Bit6		: -		|| Bit5		: M5	|| Bit4		: M4				|| Bit3		: M3	|| Bit2		: M2	|| Bit1	: M1			|| Bit0	: M0	## //
                                                                                                                 //-------------------------------------------------------------------------------------------------------------------------------------------------------------------- //
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_CURRENT_DIRECT_IO_LOW(int nIndex, int nSlaveNo);                // -- 0x0134	
                                                                                                                 //////////////////////////////////////////////////////////////////////////////////////////////////////////		

            // -- R/W COMMAND
            // -- 0402 ~
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_DATA_POSITION(int nIndex, int nSlaveNo, int nDataNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_DATA_POSITION(int nIndex, int nSlaveNo, int nDataNo);
            // -- 0502 ~
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_DATA_VELOCITY(int nIndex, int nSlaveNo, int nDataNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_DATA_VELOCITY(int nIndex, int nSlaveNo, int nDataNo);
            // -- 0601 ~ (0: INC, 1: ABS)
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_DATA_POSITION_MODE(int nIndex, int nSlaveNo, int nDataNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_DATA_POSITION_MODE(int nIndex, int nSlaveNo, int nDataNo);
            // -- 0701 ~ (0: 단독, 1: 연결, 2: 연결2)
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_DATA_OPERATING_MODE(int nIndex, int nSlaveNo, int nDataNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_DATA_OPERATING_MODE(int nIndex, int nSlaveNo, int nDataNo);
            // -- 0801 ~ (0: 무효, 1: 유효)
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_DATA_SEQUENTIAL_POSITION(int nIndex, int nSlaveNo, int nDataNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_DATA_SEQUENTIAL_POSITION(int nIndex, int nSlaveNo, int nDataNo);
            // -- 0902 ~
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_DATA_ACC_TIME(int nIndex, int nSlaveNo, int nDataNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_DATA_ACC_TIME(int nIndex, int nSlaveNo, int nDataNo);
            // -- 0A02 ~
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_DATA_DEC_TIME(int nIndex, int nSlaveNo, int nDataNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_DATA_DEC_TIME(int nIndex, int nSlaveNo, int nDataNo);
            // -- 0C01 ~
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_DATA_DWELL_TIME(int nIndex, int nSlaveNo, int nDataNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_DATA_DWELL_TIME(int nIndex, int nSlaveNo, int nDataNo);

            //## Parameter Application I/O
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_START_INPUT_MODE(int nIndex, int nSlaveNo, int nValue);// 0: RS-485통신 , 1: I/O 
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_START_INPUT_MODE(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_IO_STOP_INPUT(int nIndex, int nSlaveNo, int nValue);//0: 무효 , 1: 유효
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_IO_STOP_INPUT(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_STOP_ACTION(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_STOP_ACTION(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_STOP_CONTACT_CONFIGURATION(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_STOP_CONTACT_CONFIGURATION(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_C_ON_LOGIC_CONFIGURATION(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_C_ON_LOGIC_CONFIGURATION(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_OUT_SIGNAL_MODE_SELECTION(int nIndex, int nSlaveNo, int nNumber, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_OUT_SIGNAL_MODE_SELECTION(int nIndex, int nSlaveNo, int nNumber);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_HOME_P_PRESET_INPUT_SWITCHING(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_HOME_P_PRESET_INPUT_SWITCHING(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_MOTOR_EXCITATION_MODE(int nIndex, int nSlaveNo, int nValue);//0: RS-485통신 , 1: I/O
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_MOTOR_EXCITATION_MODE(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_HOME_FWD_RVS_INPUT_MODE(int nIndex, int nSlaveNo, int nValue);// 0: RS-485통신 , 1: I/O
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_HOME_FWD_RVS_INPUT_MODE(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_DATA_NO_INPUT_MODE(int nIndex, int nSlaveNo, int nValue);//: 0: RS-485통신 , 1: I/O
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_DATA_NO_INPUT_MODE(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_AWO_CONTACT_CONFIGURATION(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_AWO_CONTACT_CONFIGURATION(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_HARDWARE_OVERTRAVEL_DETECTION(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_HARDWARE_OVERTRAVEL_DETECTION(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_LS_CONTACT_CONFIGURATION(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_LS_CONTACT_CONFIGURATION(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_HOMES_CONTRACT_CONFIGURATION(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_HOMES_CONTRACT_CONFIGURATION(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_SLIT_CONTRACT_CONFIGURATION(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_SLIT_CONTRACT_CONFIGURATION(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_OVERTRAVEL_ACTION(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_OVERTRAVEL_ACTION(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_PRESET_POSITION(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_PRESET_POSITION(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_AREA1(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_AREA1(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_AREA2(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_AREA2(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_ENCODER_COUNTER_PRESET_VALUE(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_ENCODER_COUNTER_PRESET_VALUE(int nIndex, int nSlaveNo);

            //## Parameter Application Motor
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_OPERATING_CURRENT(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_OPERATING_CURRENT(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_STANDSTILL_CURRENT(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_STANDSTILL_CURRENT(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_COMMON_ACCELERATION_RATE(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_COMMON_ACCELERATION_RATE(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_COMMON_DECELERATION_RATE(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_COMMON_DECELERATION_RATE(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_STARTING_SPEED(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_STARTING_SPEED(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_JOG_OPERATING_SPPED(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_JOG_OPERATING_SPPED(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_JOG_ACC_DEC_RATE(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_JOG_ACC_DEC_RATE(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_JOG_STARTING_SPEED(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_JOG_STARTING_SPEED(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_ACC_DEC_RATE_TYPE(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_ACC_DEC_RATE_TYPE(int nIndex, int nSlaveNo);

            //## Parameter Application Home operation
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_HOME_SEEKING_MODE(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_HOME_SEEKING_MODE(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_OPERATING_SPPED_OF_HOME_SEEKING(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_OPERATING_SPPED_OF_HOME_SEEKING(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_ACC_DEC_RATE_OF_HOME_SEEKING(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_ACC_DEC_RATE_OF_HOME_SEEKING(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_STARTING_SPEED_OF_HOME_SEEKING(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_STARTING_SPEED_OF_HOME_SEEKING(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_POSITION_OFFSET_OF_HOME_SEEKING(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_POSITION_OFFSET_OF_HOME_SEEKING(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_STARTING_DIRECTION_OF_HOME_SEEKING(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_STARTING_DIRECTION_OF_HOME_SEEKING(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_SLIT_DETECTION_WITH_HOME_SEEKING(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_SLIT_DETECTION_WITH_HOME_SEEKING(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_TIM_SIGNAL_DETECTION_WITH_HOME_SEEKING(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_TIM_SIGNAL_DETECTION_WITH_HOME_SEEKING(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_BACKWARD_STEP_IN_2SENSOR_MODE_HOME_SEEKING(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_BACKWARD_STEP_IN_2SENSOR_MODE_HOME_SEEKING(int nIndex, int nSlaveNo);

            //## Parameter Application Alarm / Warning
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_STEPOUT_DETECTION_BAND(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_STEPOUT_DETECTION_BAND(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_OVERVOLTAGE_WARNING(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_OVERVOLTAGE_WARNING(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_OVERHEAR_WARNING(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_OVERHEAR_WARNING(int nIndex, int nSlaveNo);

            //## Parameter Application Common
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_SOFTWARE_OVERTRAVEL(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_SOFTWARE_OVERTRAVEL(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_POSITIVE_SOFTWARE_LIMIT(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_POSITIVE_SOFTWARE_LIMIT(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_NEGATIVE_SOFTWARE_LIMIT(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_NEGATIVE_SOFTWARE_LIMIT(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_DISPLAY_MODE_OF_THE_DATA_SETTER_SPEED(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_DISPLAY_MODE_OF_THE_DATA_SETTER_SPEED(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_THE_DATA_SETTER_EDITING_MODE(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_THE_DATA_SETTER_EDITING_MODE(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_COMMUNICATION_TIMEOUT_ACTION(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_COMMUNICATION_TIMEOUT_ACTION(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_STEPOUT_DETECTION_ACTION(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_STEPOUT_DETECTION_ACTION(int nIndex, int nSlaveNo);

            //## Parameter System Operation
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_MOTOR_ROTATION_DIRECTION(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_MOTOR_ROTATION_DIRECTION(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_STEPOUT_DETECTION(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_STEPOUT_DETECTION(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_MOTOR_STEP_ANGLE(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_MOTOR_STEP_ANGLE(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_ENCODER_ELECTRONIC_GEAR_A(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_ENCODER_ELECTRONIC_GEAR_A(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_ENCODER_ELECTRONIC_GEAR_B(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_ENCODER_ELECTRONIC_GEAR_B(int nIndex, int nSlaveNo);

            //## Parameter System Communication
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_COMMUNICATION_AXIS_NUMBER(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_COMMUNICATION_AXIS_NUMBER(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_COMMUNICATION_PARITY(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_COMMUNICATION_PARITY(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_COMMUNICATION_STOP_BIT(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_COMMUNICATION_STOP_BIT(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_TRANSMISSION_WAITING_TIME(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_TRANSMISSION_WAITING_TIME(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_COMMUNICATION_TIMEOUT(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_COMMUNICATION_TIMEOUT(int nIndex, int nSlaveNo);

            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_SET_COMMUNICATION_ERROR_ALARM(int nIndex, int nSlaveNo, int nValue);
            [DllImport(AJIN_DLL)]
            public static extern int INA_CRK_GET_COMMUNICATION_ERROR_ALARM(int nIndex, int nSlaveNo);
            /*
            */

            public void StepMotor()
            {

            }
            public static bool m_bConnect = false;
            public static int m_nSerialIndex = -1;
            public static int m_nSerialPort = 8;
            public static int m_nMemory = 7;
            public static STEP_MOTION_POS[] posStepMotion;
            public static STEP_MOTION_STATUS[] stsStepMotion;
            public static IO_STATUS[,] stsIn;
            public static byte[] nDirect_IO;
            public static bool[,] nDirect_IOBit;
            //ykjeon-temp2
            public static bool m_bSame = false;
            public static int m_iSameAxis1 = 0;
            public static int m_iSameAxis2 = 1;


            public static bool Initialize()
            {
                posStepMotion = new STEP_MOTION_POS[(uint)STEP_SLAVE.SLAVE_MAX];
                stsStepMotion = new STEP_MOTION_STATUS[(uint)STEP_SLAVE.SLAVE_MAX];
                stsIn = new IO_STATUS[(uint)STEP_SLAVE.SLAVE_MAX, (uint)INPUT.IN_Z_ACIS_PULSE_CHECK3];
                nDirect_IO = new byte[4];
                nDirect_IOBit = new bool[4, 8];


                if (StepMotion.INA_CRK_INITIALIZE(ref StepMotion.m_nSerialIndex, StepMotion.m_nSerialPort, 115200, 8, 2, 0) == 1)
                {
                    for (int i = 0; i < (int)STEP_SLAVE.SLAVE_MAX; i++)
                    {
                        StepMotion.INA_CRK_SET_ALARM_RESET(StepMotion.m_nSerialIndex, i + 1);
                        StepMotion.INA_CRK_SET_START_INPUT_MODE(StepMotion.m_nSerialIndex, i + 1, 0);//
                        StepMotion.INA_CRK_SET_IO_STOP_INPUT(StepMotion.m_nSerialIndex, i + 1, 0);
                        StepMotion.INA_CRK_SET_MOTOR_EXCITATION_MODE(StepMotion.m_nSerialIndex, i + 1, 0);
                        StepMotion.INA_CRK_SET_HOME_FWD_RVS_INPUT_MODE(StepMotion.m_nSerialIndex, i + 1, 0);
                        StepMotion.INA_CRK_SET_DATA_NO_INPUT_MODE(StepMotion.m_nSerialIndex, i + 1, 0);
                    }
                    StepMotion.m_bConnect = true;
                }
                else
                {
                    StepMotion.INA_CRK_UNINITIALIZE(StepMotion.m_nSerialIndex);
                    StepMotion.m_bConnect = false;
                }

                return true;
            }

            public static bool ReadStepMotion()
            {
                if (!m_bConnect)
                    return false;

                for (int i = 0; i < (uint)STEP_SLAVE.SLAVE_MAX; i++)
                    ReadStepMotion(i);
                return true;
            }

            public static bool StepDelay(int nDelay)
            {
                if (!m_bConnect)
                    return false;
                StepMotion.INA_CRK_SET_DELAY(StepMotion.m_nSerialIndex, nDelay);

                return true;
            }

            //ykjeon-temp2 시작
            public static bool ReadStepIn(int iSlave)
            {
                if (!m_bConnect)
                    return false;
                //ykjeon-temp3
                //if (m_bSame)
                //{
                //    if (iSlave == m_iSameAxis1 || iSlave == m_iSameAxis2)
                //    {
                //        ReadStepInSub(m_iSameAxis1);
                //        ReadStepInSub(m_iSameAxis2);
                //    }
                //    else
                //        ReadStepInSub(iSlave);
                //}
                //else
                ReadStepInSub(iSlave);

                return true;
            }

            public static bool IsStepIn(int iSlave, INPUT i)
            {
                if (!m_bConnect)
                    return false;

                if (m_bSame)
                {
                    if (iSlave == m_iSameAxis1 || iSlave == m_iSameAxis2)
                    {
                        return (IsStepInSub(m_iSameAxis1, i) && IsStepInSub(m_iSameAxis2, i));
                    }
                    else
                        return IsStepInSub(iSlave, i);
                }
                else
                    return IsStepInSub(iSlave, i);
            }

            public static bool ReadStepMotion(int nSlave)
            {
                if (!m_bConnect)
                    return false;

                if (m_bSame)
                {
                    if (nSlave == m_iSameAxis1 || nSlave == m_iSameAxis2)
                    {
                        ReadStepMotionSub(m_iSameAxis1);
                        ReadStepMotionSub(m_iSameAxis2);
                    }
                    else
                        ReadStepMotionSub(nSlave);
                }
                else
                    ReadStepMotionSub(nSlave);

                return true;
            }
            public static bool StepMove(int nSlave, int nPos)
            {
                if (!m_bConnect)
                    return false;

                if (m_bSame)
                {
                    if (nSlave == m_iSameAxis1 || nSlave == m_iSameAxis2)
                    {
                        StepMoveSub(m_iSameAxis1, nPos);
                        StepMoveSub(m_iSameAxis2, nPos);
                    }
                    else
                        StepMoveSub(nSlave, nPos);
                }
                else
                    StepMoveSub(nSlave, nPos);

                return true;
            }
            public static bool StepMoveDone(int nSlave, int nPos)
            {
                if (!m_bConnect)
                    return false;

                if (m_bSame)
                {
                    if (nSlave == m_iSameAxis1 || nSlave == m_iSameAxis2)
                    {
                        StepMoveDoneSub(m_iSameAxis1, nPos);
                        StepMoveDoneSub(m_iSameAxis2, nPos);
                    }
                    else
                        StepMoveDoneSub(nSlave, nPos);
                }
                else
                    StepMoveDoneSub(nSlave, nPos);

                return true;
            }
            public static bool StepStop(int nSlave)
            {
                if (!m_bConnect)
                    return false;

                if (m_bSame)
                {
                    if (nSlave == m_iSameAxis1 || nSlave == m_iSameAxis2)
                    {
                        StepStopSub(m_iSameAxis1);
                        StepStopSub(m_iSameAxis2);
                    }
                    else
                        StepStopSub(nSlave);
                }
                else
                    StepStopSub(nSlave);

                return true;
            }
            public static bool StepHome(int nSlave)
            {
                if (!m_bConnect)
                    return false;

                if (m_bSame)
                {
                    if (nSlave == m_iSameAxis1 || nSlave == m_iSameAxis2)
                    {
                        StepHomeSub(m_iSameAxis1);
                        StepHomeSub(m_iSameAxis2);
                    }
                    else
                        StepHomeSub(nSlave);
                }
                else
                    StepHomeSub(nSlave);

                return true;
            }
            public static bool StepAlarmReset(int nSlave)
            {
                if (!m_bConnect)
                    return false;

                if (m_bSame)
                {
                    if (nSlave == m_iSameAxis1 || nSlave == m_iSameAxis2)
                    {
                        StepAlarmResetSub(m_iSameAxis1);
                        StepAlarmResetSub(m_iSameAxis2);
                    }
                    else
                        StepAlarmResetSub(nSlave);
                }
                else
                    StepAlarmResetSub(nSlave);

                return true;
            }
            public static bool StepPosReset(int nSlave)
            {
                if (!m_bConnect)
                    return false;

                if (m_bSame)
                {
                    if (nSlave == m_iSameAxis1 || nSlave == m_iSameAxis2)
                    {
                        StepPosResetSub(m_iSameAxis1);
                        StepPosResetSub(m_iSameAxis2);
                    }
                    else
                        StepPosResetSub(nSlave);
                }
                else
                    StepPosResetSub(nSlave);

                return true;
            }
            public static bool StepFreeOff(int nSlave, bool b)
            {
                if (!m_bConnect)
                    return false;

                if (m_bSame)
                {
                    if (nSlave == m_iSameAxis1 || nSlave == m_iSameAxis2)
                    {
                        StepFreeOffSub(m_iSameAxis1, b);
                        StepFreeOffSub(m_iSameAxis2, b);
                    }
                    else
                        StepFreeOffSub(nSlave, b);
                }
                else
                    StepFreeOffSub(nSlave, b);

                return true;
            }
            public static bool StepSetVel(int nSlave, int nVel)
            {
                if (!m_bConnect)
                    return false;

                if (m_bSame)
                {
                    if (nSlave == m_iSameAxis1 || nSlave == m_iSameAxis2)
                    {
                        StepSetVelSub(m_iSameAxis1, nVel);
                        StepSetVelSub(m_iSameAxis2, nVel);
                    }
                    else
                        StepSetVelSub(nSlave, nVel);
                }
                else
                    StepSetVelSub(nSlave, nVel);

                return true;
            }
            public static bool StepReverse(int nSlave, bool b)
            {
                if (!m_bConnect)
                    return false;

                if (m_bSame)
                {
                    if (nSlave == m_iSameAxis1 || nSlave == m_iSameAxis2)
                    {
                        StepReverseSub(m_iSameAxis1, b);
                        StepReverseSub(m_iSameAxis2, b);
                    }
                    else
                        StepReverseSub(nSlave, b);
                }
                else
                    StepReverseSub(nSlave, b);

                return true;
            }
            public static bool StepForward(int nSlave, bool b)
            {
                if (!m_bConnect)
                    return false;

                if (m_bSame)
                {
                    if (nSlave == m_iSameAxis1 || nSlave == m_iSameAxis2)
                    {
                        StepForwardSub(m_iSameAxis1, b);
                        StepForwardSub(m_iSameAxis2, b);
                    }
                    else
                        StepForwardSub(nSlave, b);
                }
                else
                    StepForwardSub(nSlave, b);

                return true;
            }

            public static bool ReadStepMotionSub()
            {
                for (int i = 0; i < (uint)STEP_SLAVE.SLAVE_MAX; i++)
                    ReadStepMotion(i);
                return true;
            }

            public static bool ReadStepInSub(int iSlave)
            {
                iSlave = iSlave + 1;

                int iVal = 0;
                iVal = INA_CRK_GET_CURRENT_DRIVER_OUTPUT_HIGH(m_nSerialIndex, iSlave);

                for (int i = 0; i < (uint)INPUT.IN_Z_ACIS_PULSE_CHECK3; i++)
                {
                    bool bOn;
                    if (((iVal >> i) & 0x01) > 0)
                        bOn = true;
                    else
                        bOn = false;

                    StepMotion.stsIn[iSlave - 1, i].on = bOn;
                }

                int nData_H = 0;
                int nData_L = 0;

                nData_H = INA_CRK_GET_CURRENT_DIRECT_IO_HIGH(m_nSerialIndex, iSlave);
                nData_L = INA_CRK_GET_CURRENT_DIRECT_IO_LOW(m_nSerialIndex, iSlave);

                byte[] bybuf = new byte[4];

                bybuf[0] = (byte)(nData_L & 0xff);
                bybuf[1] = (byte)(nData_L >> 8 & 0xff);

                bybuf[2] = (byte)(nData_H & 0xff);
                bybuf[3] = (byte)(nData_H >> 8 & 0xff);

                for (int i = 0; i < 4; i++)
                {
                    nDirect_IO[i] = bybuf[i];

                    for (int nBitIndex = 0; nBitIndex < 8; nBitIndex++) // -- 2진수로 변환
                    {
                        if (nDirect_IO[i] > 1)
                        {
                            if ((nDirect_IO[i] % 2) > 0)
                                nDirect_IOBit[i, nBitIndex] = true;
                            else
                                nDirect_IOBit[i, nBitIndex] = false;
                        }
                        else
                        {
                            if ((nDirect_IO[i] % 2) > 0)
                                nDirect_IOBit[i, nBitIndex] = true;
                            else
                                nDirect_IOBit[i, nBitIndex] = false;
                        }
                        nDirect_IO[i] /= 2;
                    }

                    //for (int nBit = 0; nBit < 8; nBit++)
                    //{
                    //    if (nDirect_IOBit[i][nBit] == 1)
                    //    {
                    //        m_sen_DirectIO[i][nBit].EnableWindow(TRUE);
                    //    }
                    //    else if (nDirect_IOBit[i][nBit] == 0)
                    //    {
                    //        m_sen_DirectIO[i][nBit].EnableWindow(FALSE);
                    //    }
                    //}
                }


                return true;
            }

            public static bool IsStepInSub(int iSlave, INPUT i)
            {
                return StepMotion.stsIn[iSlave, (uint)i].on;
            }

            public static bool ReadStepMotionSub(int nSlave)
            {
                nSlave = nSlave + 1;
                // Position
                stsStepMotion[nSlave - 1].iPos = INA_CRK_GET_CURRENT_POSITION(m_nSerialIndex, nSlave);
                // Velocity
                stsStepMotion[nSlave - 1].iVel = INA_CRK_GET_CURRENT_VELOCITY(m_nSerialIndex, nSlave);
                // Warning
                stsStepMotion[nSlave - 1].iWarn = INA_CRK_GET_CURRENT_WARNING(m_nSerialIndex, nSlave);
                // Alarm
                stsStepMotion[nSlave - 1].iAlarm = INA_CRK_GET_CURRENT_ALARM(m_nSerialIndex, nSlave);

                return true;
            }
            public static bool StepMoveSub(int nSlave, int nPos)
            {
                nSlave = nSlave + 1;
                //Pos
                StepMotion.INA_CRK_SET_DATA_POSITION(StepMotion.m_nSerialIndex, nSlave, StepMotion.m_nMemory, nPos);

                //Move
                StepMotion.INA_CRK_SET_START(StepMotion.m_nSerialIndex, nSlave, StepMotion.m_nMemory);

                return true;
            }
            public static bool StepMoveDoneSub(int nSlave, int nPos)
            {
                StepMove(nSlave, nPos);
                ReadStepIn(nSlave);

                if (IsStepIn(nSlave, INPUT.IN_Z_AXIS_HOME))//임시로 홈 지정해놓음, 확인필요
                {
                    frmMessage fm = new frmMessage("ok");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                }
                return true;
            }
            public static bool StepStopSub(int nSlave)
            {
                nSlave = nSlave + 1;
                StepMotion.INA_CRK_SET_STOP(StepMotion.m_nSerialIndex, nSlave);

                return true;
            }
            public static bool StepHomeSub(int nSlave)
            {
                nSlave = nSlave + 1;
                StepMotion.INA_CRK_SET_HOME(StepMotion.m_nSerialIndex, nSlave);

                return true;
            }
            public static bool StepAlarmResetSub(int nSlave)
            {
                nSlave = nSlave + 1;
                StepMotion.INA_CRK_SET_ALARM_RESET(StepMotion.m_nSerialIndex, nSlave);

                return true;
            }
            public static bool StepPosResetSub(int nSlave)
            {
                nSlave = nSlave + 1;
                StepMotion.INA_CRK_SET_P_PRESET(StepMotion.m_nSerialIndex, nSlave);

                return true;
            }
            public static bool StepDelaySub(int nDelay)
            {
                StepMotion.INA_CRK_SET_DELAY(StepMotion.m_nSerialIndex, nDelay);

                return true;
            }
            public static bool StepFreeOffSub(int nSlave, bool b)
            {
                nSlave = nSlave + 1;
                StepMotion.INA_CRK_SET_MOTOR_C_ONOFF(StepMotion.m_nSerialIndex, nSlave, Convert.ToInt32(b));

                return true;
            }
            public static bool StepSetVelSub(int nSlave, int nVel)
            {
                nSlave = nSlave + 1;
                StepMotion.INA_CRK_SET_DATA_VELOCITY(StepMotion.m_nSerialIndex, nSlave, 1, nVel);

                return true;
            }
            public static bool StepReverseSub(int nSlave, bool b)
            {
                nSlave = nSlave + 1;
                StepMotion.INA_CRK_SET_RVS(StepMotion.m_nSerialIndex, nSlave, StepMotion.m_nMemory, Convert.ToInt32(b));

                return true;
            }
            public static bool StepForwardSub(int nSlave, bool b)
            {
                nSlave = nSlave + 1;
                StepMotion.INA_CRK_SET_FWD(StepMotion.m_nSerialIndex, nSlave, StepMotion.m_nMemory, Convert.ToInt32(b));

                return true;
            }
            //ykjeon-temp2 끝
        }
    }
}
