// icons by icon8

using System;
using System.Windows.Forms;
using Monitor.userclass;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Monitor.userclass.EnumClass;
using Monitor.userclass.Chamber;
using Monitor.form;

namespace Monitor.UserControls.subcontrol
{
    public partial class PlcControl : UserControl
    {
        public const int SMC_ROW = 5;
        public const int SMC_COL = 3;

        // Enumerator
        public enum ePRODUCTMODE : int
        {
            MANUAL,
            MAINTENANCE,
            PRODUCTION
        }

        // Event Handler
        public delegate void ClickHandler(object sender, EventArgs e);
        //public event ClickHandler ControlClick;
        public delegate void ClickUpDwHandler(object sender, MouseEventArgs e);
        public event ClickUpDwHandler ControlUpDwClick;

        public double[,] SmcOffset = new double[SMC_ROW, SMC_COL];

        private static PLCInfoClass plc = new PLCInfoClass();

        #region 피드백이 필요한 신호를 정의하고 상태에 따라 배경색 지정
        // Sensor Set-back 
        private bool fbEquipmentInit = false;
        private bool fbEmergencyStop = false;
        private bool fbAlignSideBwd = false;
        private bool fbAlignSideFwd = false;
        private bool fbAlignFrontBwd = false;
        private bool fbAlignFrontFwd = false;
        private bool fbAlignCalBwd = false;
        private bool fbAlignCalFwd = false;
        private bool fbCalPowerBwd = false;
        private bool fbCalPowerFwd = false;
        private bool fbHvOnBwd = false;
        private bool fbHvOnFwd = false;
        private bool fbHomePosition = false;
        private bool fbVacuumMainClose = false;
        private bool fbVacuumMainOpen = false;
        private bool fbVacuumLane1Close = false;
        private bool fbVacuumLane1Open = false;
        private bool fbVacuumLane2Close = false;
        private bool fbVacuumLane2Open = false;
        private bool fbVacuumLane3Close = false;
        private bool fbVacuumLane3Open = false;
        private bool fbVentLane1Close = false;
        private bool fbVentLane1Open = false;
        private bool fbVentLane2Close = false;
        private bool fbVentLane2Open = false;
        private bool fbVentLane3Close = false;
        private bool fbVentLane3Open = false;
        private bool fbDoorCenter1Unlock = false;
        private bool fbDoorCenter1Lock = false;
        private bool fbDoorCenter2Unlock = false;
        private bool fbDoorCenter2Lock = false;        
        private bool fbDoorInletUnlock = false;
        private bool fbDoorInletLock = false;
        private bool fbDoorOutletUnlock = false;
        private bool fbDoorOutletLock = false;
        private bool fbShutterClose = false;
        private bool fbShutterOpen = false;
        private bool fbDamperClose = false;
        private bool fbDamperOpen = false;
        private bool fbAutoStart = false;
        private bool fbModeResere = false;
        private bool fbInterlock = false;
        private bool fbAlarmCheck = false;
        // toggle 만 수행
        private int cntAlignSideBwd = 0;
        private int cntAlignSideFwd = 0;
        private int cntAlignFrontBwd = 0;
        private int cntAlignFrontFwd = 0;
        private int cntAlignCalBwd = 0;
        private int cntAlignCalFwd = 0;
        private int cntCalPowerBwd = 0;
        private int cntCalPowerFwd = 0;
        private int cntHvOnBwd = 0;
        private int cntHvOnFwd = 0;
        private int cntVacuumMainClose = 0;
        private int cntVacuumMainOpen = 0;
        private int cntVacuumLane1Close = 0;
        private int cntVacuumLane1Open = 0;
        private int cntVacuumLane2Close = 0;
        private int cntVacuumLane2Open = 0;
        private int cntVacuumLane3Close = 0;
        private int cntVacuumLane3Open = 0;
        private int cntVentLane1Close = 0;
        private int cntVentLane1Open = 0;
        private int cntVentLane2Close = 0;
        private int cntVentLane2Open = 0;
        private int cntVentLane3Close = 0;
        private int cntVentLane3Open = 0;
        private int cntDoorCenter1Unlock = 0;
        private int cntDoorCenter1Lock = 0;
        private int cntDoorCenter2Unlock = 0;
        private int cntDoorCenter2Lock = 0;
        private int cntDoorInletUnlock = 0;
        private int cntDoorInletLock = 0;
        private int cntDoorOutletUnlock = 0;
        private int cntDoorOutletLock = 0;
        private int cntShutterClose = 0;
        private int cntShutterOpen = 0;
        private int cntDamperClose = 0;
        private int cntDamperOpen = 0;
        private int timeout = 30; // 30 -> 3sec (100ms timer)

        public bool FbAlarmCheck
        {
            get => fbAlarmCheck;
            set
            {
                fbAlarmCheck = value;
                btnAlarmReset.BackgroundColor = fbAlarmCheck ?  Color.Red: Color.Silver;
            }
        }

        public bool FbModeResere
        {
            get => fbModeResere;
            set
            {
                fbModeResere = value;
                //if (fbModeResere) btnModeResere.BackColor = Color.Lime;
                //else btnModeResere.BackColor = Color.Silver;
            }
        }

        public bool FbAutoStart
        {
            get => fbAutoStart;
            set
            {
                fbAutoStart = value;
                if (fbAutoStart)
                {
                    btnAutoStart.BackColor = Color.Lime;
                    btnAutoStop.BackColor = Color.Silver;
                }
                else
                {
                    btnAutoStart.BackColor = Color.Silver;
                    btnAutoStop.BackColor = Color.Lime;
                }
            }
        }

        public bool FbInterlock
        {
            get => fbInterlock;
            set
            {
                fbInterlock = value;
                if (fbInterlock)
                {
                    btnInterlockBypass.BackColor = Color.Lime;
                    btnInterlockStop.BackColor = Color.Silver;
                }
                else
                {
                    btnInterlockBypass.BackColor = Color.Silver;
                    btnInterlockStop.BackColor = Color.Lime;
                }
            }
        }

        public bool FbEmergencyStop 
        { 
            get => fbEmergencyStop;
            set
            {
                fbEmergencyStop = value;
                if (fbEmergencyStop)
                {
                    btnEmergency.ImageIndex = imgEmgChecks.Images.IndexOfKey("estop_on.png");                    
                }
                else
                {
                    btnEmergency.ImageIndex = imgEmgChecks.Images.IndexOfKey("estop_off.png");
                }
            }
        }
        public int CntAlignSideBwd { set { cntAlignSideBwd = value; } }
        public bool FbAlignSideBwd
        { 
            get => fbAlignSideBwd;
            set
            {
                fbAlignSideBwd = value;
                togSideAlign.OffBackColor = fbAlignSideBwd ? togSideAlign.FbOnColor : togSideAlign.FbOffColor;
                if (fbAlignSideBwd)
                {
                    if (togSideAlign.Checked && cntAlignSideBwd > timeout)
                    {
                        cntAlignSideBwd = 0;
                        togSideAlign.Checked = false;
                    }
                    else if (cntAlignSideBwd > timeout)
                    {
                        cntAlignSideBwd = 0;
                    }
                    else cntAlignSideBwd++;
                }
            }
        }
        public int CntAlignSideFwd { set { cntAlignSideFwd = value; } }
        public bool FbAlignSideFwd 
        { 
            get => fbAlignSideFwd;
            set
            {
                fbAlignSideFwd = value;
                togSideAlign.OnBackColor = fbAlignSideFwd ? togSideAlign.FbOnColor : togSideAlign.FbOffColor;
                if (fbAlignSideFwd)
                {
                    if (!togSideAlign.Checked && cntAlignSideFwd > timeout)
                    {
                        cntAlignSideFwd = 0;
                        togSideAlign.Checked = true;
                    }
                    else if (cntAlignSideFwd > timeout)
                    {
                        cntAlignSideFwd = 0;
                    }
                    else cntAlignSideFwd++;
                }
            }
        }
        public int CntAlignFrontBwd { set { cntAlignFrontBwd = value; } }
        public bool FbAlignFrontBwd 
        { 
            get => fbAlignFrontBwd;
            set
            {
                fbAlignFrontBwd = value;
                togFrontAlign.OffBackColor = fbAlignFrontBwd ? togFrontAlign.FbOnColor : togFrontAlign.FbOffColor;
                if (fbAlignFrontBwd)
                {
                    if (togFrontAlign.Checked && cntAlignFrontBwd > timeout)
                    {
                        cntAlignFrontBwd = 0;
                        togFrontAlign.Checked = false;
                    }
                    else if (cntAlignFrontBwd > timeout)
                    {
                        cntAlignFrontBwd = 0;
                    }
                    else cntAlignFrontBwd++;
                }
            }
        }
        public int CntAlignFrontFwd { set { cntAlignFrontFwd = value; } }
        public bool FbAlignFrontFwd 
        { 
            get => fbAlignFrontFwd;
            set
            {
                fbAlignFrontFwd = value;
                togFrontAlign.OnBackColor = fbAlignFrontFwd ? togFrontAlign.FbOnColor : togFrontAlign.FbOffColor;
                if (fbAlignFrontFwd)
                {
                    if (!togFrontAlign.Checked && cntAlignFrontFwd > timeout)
                    {
                        cntAlignFrontFwd = 0;
                        togFrontAlign.Checked = true;
                    }
                    else if (cntAlignFrontFwd > timeout)
                    {
                        cntAlignFrontFwd = 0;
                    }
                    else cntAlignFrontFwd++;
                }
            }
        }
        public int CntCalPowerBwd { set { cntCalPowerBwd = value; } }
        public bool FbCalPowerBwd
        {
            get => fbCalPowerBwd;
            set
            {
                fbCalPowerBwd = value;
                togCalPower.OffBackColor = fbCalPowerBwd ? togCalPower.FbOnColor : togCalPower.FbOffColor;
                if (fbCalPowerBwd)
                {
                    if (togCalPower.Checked && cntCalPowerBwd > timeout)
                    {
                        cntCalPowerBwd = 0;
                        togCalPower.Checked = false;
                    }
                    else if (cntCalPowerBwd > timeout)
                    {
                        cntCalPowerBwd = 0;
                    }
                    else cntCalPowerBwd++;
                }
            }
        }
        public int CntCalPowerFwd { set { cntCalPowerFwd = value; } }
        public bool FbCalPowerFwd
        {
            get => fbCalPowerFwd;
            set
            {
                fbCalPowerFwd = value;
                togCalPower.OnBackColor = fbCalPowerFwd ? togCalPower.FbOnColor : togCalPower.FbOffColor;
                if (fbCalPowerFwd)
                {
                    if (!togCalPower.Checked && cntCalPowerFwd > timeout)
                    {
                        cntCalPowerFwd = 0;
                        togCalPower.Checked = true;
                    }
                    else if (cntCalPowerFwd > timeout)
                    {
                        cntCalPowerFwd = 0;
                    }
                    else cntCalPowerFwd++;
                }
            }
        }
        public int CntAlignCalBwd { set { cntAlignCalBwd = value; } }
        public bool FbAlignCalBwd 
        { 
            get => fbAlignCalBwd;
            set
            {
                fbAlignCalBwd = value;
                togCalCylinder.OffBackColor = fbAlignCalBwd ? togCalCylinder.FbOnColor : togCalCylinder.FbOffColor;
                if (fbAlignCalBwd)
                {
                    if (togCalCylinder.Checked && cntAlignCalBwd > timeout)
                    {
                        cntAlignCalBwd = 0;
                        togCalCylinder.Checked = false;
                    }
                    else if (cntAlignCalBwd > timeout)
                    {
                        cntAlignCalBwd = 0;
                    }
                    else cntAlignCalBwd++;
                }
            }
        }
        public int CntAlignCalFwd { set { cntAlignCalFwd = value; } }
        public bool FbAlignCalFwd 
        { 
            get => fbAlignCalFwd;
            set
            {
                fbAlignCalFwd = value;
                togCalCylinder.OnBackColor = fbAlignCalFwd ? togCalCylinder.FbOnColor : togCalCylinder.FbOffColor;
                if (fbAlignCalFwd)
                {
                    if (!togCalCylinder.Checked && cntAlignCalFwd > timeout)
                    {
                        cntAlignCalFwd = 0;
                        togCalCylinder.Checked = true;
                    }
                    else if (cntAlignCalFwd > timeout)
                    {
                        cntAlignCalFwd = 0;
                    }
                    else cntAlignCalFwd++;
                }
            }
        }
        public int CntHvOnBwd { set { cntHvOnBwd = value; } }
        public bool FbHvOnBwd 
        { 
            get => fbHvOnBwd;
            set
            {
                fbHvOnBwd = value;
                togHvPower.OffBackColor = fbHvOnBwd ? togHvPower.FbOnColor : togHvPower.FbOffColor;
                if (fbHvOnBwd)
                {
                    if (togHvPower.Checked && cntHvOnBwd > timeout)
                    {
                        cntHvOnBwd = 0;
                        togHvPower.Checked = false;
                    }
                    else if (cntHvOnBwd > timeout)
                    {
                        cntHvOnBwd = 0;
                    }
                    else cntHvOnBwd++;
                }
            }
        }
        public int CntHvOnFwd { set { cntHvOnFwd = value; } }
        public bool FbHvOnFwd 
        { 
            get => fbHvOnFwd;
            set
            {
                fbHvOnFwd = value;
                togHvPower.OnBackColor = fbHvOnFwd ? togHvPower.FbOnColor : togHvPower.FbOffColor;
                if (fbHvOnFwd)
                {
                    if (!togHvPower.Checked && cntHvOnFwd > timeout)
                    {
                        cntHvOnFwd = 0;
                        togHvPower.Checked = true;
                    }
                    else if (cntHvOnFwd > timeout)
                    {
                        cntHvOnFwd = 0;
                    }
                    else cntHvOnFwd++;
                }
            }
        }
        public bool FbEquipmentInit
        {
            get => fbEquipmentInit;
            set
            {
                fbEquipmentInit = value;
                btnEquipmentInit.BackgroundColor = fbEquipmentInit ? btnEquipmentInit.FbOnColor : btnEquipmentInit.FbOffColor;
            }
        }
        public bool FbHomePosition 
        { 
            get => fbHomePosition;
            set
            {
                fbHomePosition = value;
                btnJogHome.BackgroundColor = fbHomePosition ? btnJogHome.FbOnColor : btnJogHome.FbOffColor;
            }
        }
        public int CntVacuumMainClose { set { cntVacuumMainClose = value; } }
        public bool FbVacuumMainClose 
        { 
            get => fbVacuumMainClose;
            set
            {
                fbVacuumMainClose = value;
                togMainVacuum.OffBackColor = fbVacuumMainClose ? togMainVacuum.FbOnColor : togMainVacuum.FbOffColor;
                if (fbVacuumMainClose)
                {
                    if (togMainVacuum.Checked && cntVacuumMainClose > timeout)
                    {
                        cntVacuumMainClose = 0;
                        togMainVacuum.Checked = false;
                    }
                    else if (cntVacuumMainClose > timeout)
                    {
                        cntVacuumMainClose = 0;
                    }
                    else cntVacuumMainClose++;
                }
            }
        }
        public int CntVacuumMainOpen { set { cntVacuumMainOpen = value; } }
        public bool FbVacuumMainOpen 
        { 
            get => fbVacuumMainOpen;
            set
            {
                fbVacuumMainOpen = value;
                togMainVacuum.OnBackColor = fbVacuumMainOpen ? togMainVacuum.FbOnColor : togMainVacuum.FbOffColor;
                if (fbVacuumMainOpen)
                {
                    if (!togMainVacuum.Checked && cntVacuumMainOpen > timeout)
                    {
                        cntVacuumMainOpen = 0;
                        togMainVacuum.Checked = true;
                    }
                    else if (cntVacuumMainOpen > timeout)
                    {
                        cntVacuumMainOpen = 0;
                    }
                    else cntVacuumMainOpen++;
                }
            }
        }
        public int CntVacuumLane1Close { set { cntVacuumLane1Close = value; } }
        public bool FbVacuumLane1Close 
        { 
            get => fbVacuumLane1Close;
            set
            {
                fbVacuumLane1Close = value;
                togVacuumLane1.OffBackColor = fbVacuumLane1Close ? togVacuumLane1.FbOnColor : togVacuumLane1.FbOffColor;
                if (fbVacuumLane1Close)
                {
                    if (togVacuumLane1.Checked && cntVacuumLane1Close > timeout)
                    {
                        cntVacuumLane1Close = 0;
                        togVacuumLane1.Checked = false;
                    }
                    else if (cntVacuumLane1Close > timeout)
                    {
                        cntVacuumLane1Close = 0;
                    }
                    else cntVacuumLane1Close++;
                }
            }
        }
        public int CntVacuumLane1Open { set { cntVacuumLane1Open = value; } }
        public bool FbVacuumLane1Open 
        { 
            get => fbVacuumLane1Open;
            set
            {
                fbVacuumLane1Open = value;
                togVacuumLane1.OnBackColor = fbVacuumLane1Open ? togVacuumLane1.FbOnColor : togVacuumLane1.FbOffColor;
                if (fbVacuumLane1Open)
                {
                    if (!togVacuumLane1.Checked && cntVacuumLane1Open > timeout)
                    {
                        cntVacuumLane1Open = 0;
                        togVacuumLane1.Checked = true;
                    }
                    else if (cntVacuumLane1Open > timeout)
                    {
                        cntVacuumLane1Open = 0;
                    }
                    else cntVacuumLane1Open++;
                }
            }
        }
        public int CntVacuumLane2Close { set { cntVacuumLane2Close = value; } }
        public bool FbVacuumLane2Close
        {
            get => fbVacuumLane2Close;
            set
            {
                fbVacuumLane2Close = value;
                togVacuumLane2.OffBackColor = fbVacuumLane2Close ? togVacuumLane2.FbOnColor : togVacuumLane2.FbOffColor;
                if (fbVacuumLane2Close)
                {
                    if (togVacuumLane2.Checked && cntVacuumLane2Close > timeout)
                    {
                        cntVacuumLane2Close = 0;
                        togVacuumLane2.Checked = false;
                    }
                    else if (cntVacuumLane2Close > timeout)
                    {
                        cntVacuumLane2Close = 0;
                    }
                    else cntVacuumLane2Close++;
                }
            }
        }
        public int CntVacuumLane2Open { set { cntVacuumLane2Open = value; } }
        public bool FbVacuumLane2Open
        {
            get => fbVacuumLane2Open;
            set
            {
                fbVacuumLane2Open = value;
                togVacuumLane2.OnBackColor = fbVacuumLane2Open ? togVacuumLane2.FbOnColor : togVacuumLane2.FbOffColor;
                if (fbVacuumLane2Open)
                {
                    if (!togVacuumLane2.Checked && cntVacuumLane2Open > timeout)
                    {
                        cntVacuumLane2Open = 0;
                        togVacuumLane2.Checked = true;
                    }
                    else if (cntVacuumLane2Open > timeout)
                    {
                        cntVacuumLane2Open = 0;
                    }
                    else cntVacuumLane2Open++;
                }
            }
        }
        public int CntVacuumLane3Close { set { cntVacuumLane3Close = value; } }
        public bool FbVacuumLane3Close
        {
            get => fbVacuumLane3Close;
            set
            {
                fbVacuumLane3Close = value;
                togVacuumLane3.OffBackColor = fbVacuumLane3Close ? togVacuumLane3.FbOnColor : togVacuumLane3.FbOffColor;
                if (fbVacuumLane3Close)
                {
                    if (togVacuumLane3.Checked && cntVacuumLane3Close > timeout)
                    {
                        cntVacuumLane3Close = 0;
                        togVacuumLane3.Checked = false;
                    }
                    else if (cntVacuumLane3Close > timeout)
                    {
                        cntVacuumLane3Close = 0;
                    }
                    else cntVacuumLane3Close++;
                }
            }
        }
        public int CntVacuumLane3Open { set { cntVacuumLane3Open = value; } }
        public bool FbVacuumLane3Open
        {
            get => fbVacuumLane3Open;
            set
            {
                fbVacuumLane3Open = value;
                togVacuumLane3.OnBackColor = fbVacuumLane3Open ? togVacuumLane3.FbOnColor : togVacuumLane3.FbOffColor;
                if (fbVacuumLane3Open)
                {
                    if (!togVacuumLane3.Checked && cntVacuumLane3Open > timeout)
                    {
                        cntVacuumLane3Open = 0;
                        togVacuumLane3.Checked = true;
                    }
                    else if (cntVacuumLane3Open > timeout)
                    {
                        cntVacuumLane3Open = 0;
                    }
                    else cntVacuumLane3Open++;
                }
            }
        }
        public int CntVentLane1Close { set { cntVentLane1Close = value; } }
        public bool FbVentLane1Close 
        { 
            get => fbVentLane1Close;
            set
            {
                fbVentLane1Close = value;
                togVentLane1.OffBackColor = fbVentLane1Close ? togVentLane1.FbOnColor : togVentLane1.FbOffColor;
                if (fbVentLane1Close)
                {
                    if (togVentLane1.Checked && cntVentLane1Close > timeout)
                    {
                        cntVentLane1Close = 0;
                        togVentLane1.Checked = false;
                    }
                    else if (cntVentLane1Close > timeout)
                    {
                        cntVentLane1Close = 0;
                    }
                    else cntVentLane1Close++;
                }
            }
        }
        public int CntVentLane1Open { set { cntVentLane1Open = value; } }
        public bool FbVentLane1Open 
        { 
            get => fbVentLane1Open;
            set
            {
                fbVentLane1Open = value;
                togVentLane1.OnBackColor = fbVentLane1Open ? togVentLane1.FbOnColor : togVentLane1.FbOffColor;
                if (fbVentLane1Open)
                {
                    if (!togVentLane1.Checked && cntVentLane1Open > timeout)
                    {
                        cntVentLane1Open = 0;
                        togVentLane1.Checked = true;
                    }
                    else if (cntVentLane1Open > timeout)
                    {
                        cntVentLane1Open = 0;
                    }
                    else cntVentLane1Open++;
                }
            }
        }
        public int CntVentLane2Close { set { cntVentLane2Close = value; } }
        public bool FbVentLane2Close
        {
            get => fbVentLane2Close;
            set
            {
                fbVentLane2Close = value;
                togVentLane2.OffBackColor = fbVentLane2Close ? togVentLane2.FbOnColor : togVentLane2.FbOffColor;
                if (fbVentLane2Close)
                {
                    if (togVentLane2.Checked && cntVentLane2Close > timeout)
                    {
                        cntVentLane2Close = 0;
                        togVentLane2.Checked = false;
                    }
                    else if (cntVentLane2Close > timeout)
                    {
                        cntVentLane2Close = 0;
                    }
                    else cntVentLane2Close++;
                }
            }
        }
        public int CntVentLane2Open { set { cntVentLane2Open = value; } }
        public bool FbVentLane2Open
        {
            get => fbVentLane2Open;
            set
            {
                fbVentLane2Open = value;
                togVentLane2.OnBackColor = fbVentLane2Open ? togVentLane2.FbOnColor : togVentLane2.FbOffColor;
                if (fbVentLane2Open)
                {
                    if (!togVentLane2.Checked && cntVentLane2Open > timeout)
                    {
                        cntVentLane2Open = 0;
                        togVentLane2.Checked = true;
                    }
                    else if (cntVentLane2Open > timeout)
                    {
                        cntVentLane2Open = 0;
                    }
                    else cntVentLane2Open++;
                }
            }
        }
        public int CntVentLane3Close { set { cntVentLane3Close = value; } }
        public bool FbVentLane3Close
        {
            get => fbVentLane3Close;
            set
            {
                fbVentLane3Close = value;
                togVentLane3.OffBackColor = fbVentLane3Close ? togVentLane3.FbOnColor : togVentLane3.FbOffColor;
                if (fbVentLane3Close)
                {
                    if (togVentLane3.Checked && cntVentLane3Close > timeout)
                    {
                        cntVentLane3Close = 0;
                        togVentLane3.Checked = false;
                    }
                    else if (cntVentLane3Close > timeout)
                    {
                        cntVentLane3Close = 0;
                    }
                    else cntVentLane3Close++;
                }
            }
        }
        public int CntVentLane3Open { set { cntVentLane3Open = value; } }
        public bool FbVentLane3Open
        {
            get => fbVentLane3Open;
            set
            {
                fbVentLane3Open = value;
                togVentLane3.OnBackColor = fbVentLane3Open ? togVentLane3.FbOnColor : togVentLane3.FbOffColor;
                if (fbVentLane3Open)
                {
                    if (!togVentLane3.Checked && cntVentLane3Open > timeout)
                    {
                        cntVentLane3Open = 0;
                        togVentLane3.Checked = true;
                    }
                    else if (cntVentLane3Open > timeout)
                    {
                        cntVentLane3Open = 0;
                    }
                    else cntVentLane3Open++;
                }
            }
        }
        public int CntDoorCenter1Unlock { set { cntDoorCenter1Unlock = value; } }
        public bool FbDoorCenter1Unlock 
        { 
            get => fbDoorCenter1Unlock;
            set
            {
                fbDoorCenter1Unlock = value;
                togDoorCenter1.OffBackColor = fbDoorCenter1Unlock ? togDoorCenter1.FbOnColor : togDoorCenter1.FbOffColor;
                if (fbDoorCenter1Unlock)
                {
                    if (togDoorCenter1.Checked && cntDoorCenter1Unlock > timeout)
                    {
                        cntDoorCenter1Unlock = 0;
                        togDoorCenter1.Checked = false;
                    }
                    else if (cntDoorCenter1Unlock > timeout)
                    {
                        cntDoorCenter1Unlock = 0;
                    }
                    else cntDoorCenter1Unlock++;
                }
            }
        }
        public int CntDoorCenter1Lock { set { cntDoorCenter1Lock = value; } }
        public bool FbDoorCenter1Lock 
        { 
            get => fbDoorCenter1Lock;
            set
            {
                fbDoorCenter1Lock = value;
                togDoorCenter1.OnBackColor = fbDoorCenter1Lock ? togDoorCenter1.FbOnColor : togDoorCenter1.FbOffColor;
                if (fbDoorCenter1Lock)
                {
                    if (!togDoorCenter1.Checked && cntDoorCenter1Lock > timeout)
                    {
                        cntDoorCenter1Lock = 0;
                        togDoorCenter1.Checked = true;
                    }
                    else if (cntDoorCenter1Lock > timeout)
                    {
                        cntDoorCenter1Lock = 0;
                    }
                    else cntDoorCenter1Lock++;
                }
            }
        }
        public int CntDoorCenter2Unlock { set { cntDoorCenter2Unlock = value; } }
        public bool FbDoorCenter2Unlock 
        { 
            get => fbDoorCenter2Unlock;
            set
            {
                fbDoorCenter2Unlock = value;
                togDoorCenter2.OffBackColor = fbDoorCenter2Unlock ? togDoorCenter2.FbOnColor : togDoorCenter2.FbOffColor;
                if (fbDoorCenter2Unlock)
                {
                    if (togDoorCenter2.Checked && cntDoorCenter2Unlock > timeout)
                    {
                        cntDoorCenter2Unlock = 0;
                        togDoorCenter1.Checked = false;
                    }
                    else if (cntDoorCenter2Unlock > timeout)
                    {
                        cntDoorCenter2Unlock = 0;
                    }
                    else cntDoorCenter2Unlock++;
                }
            }
        }
        public int CntDoorCenter2Lock { set { cntDoorCenter2Lock = value; } }
        public bool FbDoorCenter2Lock 
        { 
            get => fbDoorCenter2Lock;
            set
            {
                fbDoorCenter2Lock = value;
                togDoorCenter2.OnBackColor = fbDoorCenter2Lock ? togDoorCenter2.FbOnColor : togDoorCenter2.FbOffColor;
                if (fbDoorCenter2Lock)
                {
                    if (!togDoorCenter2.Checked && cntDoorCenter2Lock > timeout)
                    {
                        cntDoorCenter2Lock = 0;
                        togDoorCenter2.Checked = true;
                    }
                    else if (cntDoorCenter2Lock > timeout)
                    {
                        cntDoorCenter2Lock = 0;
                    }
                    else cntDoorCenter2Lock++;
                }
            }
        }
        public int CntDoorInletUnlock { set { cntDoorInletUnlock = value; } }
        public bool FbDoorInletUnlock 
        { 
            get => fbDoorInletUnlock;
            set
            {
                fbDoorInletUnlock = value;
                togDoorInlet.OffBackColor = fbDoorInletUnlock ? togDoorInlet.FbOnColor : togDoorInlet.FbOffColor;
                if (fbDoorInletUnlock)
                {
                    if (togDoorInlet.Checked && cntDoorInletUnlock > timeout)
                    {
                        cntDoorInletUnlock = 0;
                        togDoorInlet.Checked = false;
                    }
                    else if (cntDoorInletUnlock > timeout)
                    {
                        cntDoorInletUnlock = 0;
                    }
                    else cntDoorInletUnlock++;
                }
            }
        }
        public int CntDoorInletLock { set { cntDoorInletLock = value; } }
        public bool FbDoorInletLock 
        { 
            get => fbDoorInletLock;
            set
            {
                fbDoorInletLock = value;
                togDoorInlet.OnBackColor = fbDoorInletLock ? togDoorInlet.FbOnColor : togDoorInlet.FbOffColor;
                if (fbDoorInletLock)
                {
                    if (!togDoorInlet.Checked && cntDoorInletLock > timeout)
                    {
                        cntDoorInletLock = 0;
                        togDoorInlet.Checked = true;
                    }
                    else if (cntDoorInletLock > timeout)
                    {
                        cntDoorInletLock = 0;
                    }
                    else cntDoorInletLock++;
                }
            }
        }
        public int CntDoorOutletUnlock { set { cntDoorOutletUnlock = value; } }
        public bool FbDoorOutletUnlock 
        { 
            get => fbDoorOutletUnlock;
            set
            {
                fbDoorOutletUnlock = value;
                togDoorOutlet.OffBackColor = fbDoorOutletUnlock ? togDoorOutlet.FbOnColor : togDoorOutlet.FbOffColor;
                if (fbDoorOutletUnlock)
                {
                    if (togDoorOutlet.Checked && cntDoorOutletUnlock > timeout)
                    {
                        cntDoorOutletUnlock = 0;
                        togDoorOutlet.Checked = false;
                    }
                    else if (cntDoorOutletUnlock > timeout)
                    {
                        cntDoorOutletUnlock = 0;
                    }
                    else cntDoorOutletUnlock++;
                }
            }
        }
        public int CntDoorOutletLock { set { cntDoorOutletLock = value; } }
        public bool FbDoorOutletLock 
        { 
            get => fbDoorOutletLock;
            set
            {
                fbDoorOutletLock = value;
                togDoorOutlet.OnBackColor = fbDoorOutletLock ? togDoorOutlet.FbOnColor : togDoorOutlet.FbOffColor;
                if (fbDoorOutletLock)
                {
                    if (!togDoorOutlet.Checked && cntDoorOutletLock > timeout)
                    {
                        cntDoorOutletLock = 0;
                        togDoorOutlet.Checked = true;
                    }
                    else if (cntDoorOutletLock > timeout)
                    {
                        cntDoorOutletLock = 0;
                    }
                    else cntDoorOutletLock++;
                }
            }
        }
        public int CntShutterClose { set { cntShutterClose = value; } }
        public bool FbShutterClose 
        { 
            get => fbShutterClose;
            set
            {
                fbShutterClose = value;
                togShutter.OffBackColor = fbShutterClose ? togShutter.FbOnColor : togShutter.FbOffColor;
                if (fbShutterClose)
                {
                    if (togShutter.Checked && cntShutterClose > timeout)
                    {
                        cntShutterClose = 0;
                        togShutter.Checked = false;
                    }
                    else if (cntShutterClose > timeout)
                    {
                        cntShutterClose = 0;
                    }
                    else cntShutterClose++;
                }
            }
        }
        public int CntShutterOpen { set { cntShutterOpen = value; } }
        public bool FbShutterOpen 
        { 
            get => fbShutterOpen;
            set
            {
                fbShutterOpen = value;
                togShutter.OnBackColor = fbShutterOpen ? togShutter.FbOnColor : togShutter.FbOffColor;
                if (fbShutterOpen)
                {
                    if (!togShutter.Checked && cntShutterOpen > timeout)
                    {
                        cntShutterOpen = 0;
                        togShutter.Checked = true;
                    }
                    else if (cntShutterOpen > timeout)
                    {
                        cntShutterOpen = 0;
                    }
                    else cntShutterOpen++;
                }
            }
        }
        public int CntDamperClose { set { cntDamperClose = value; } }
        public bool FbDamperClose 
        { 
            get => fbDamperClose;
            set
            {
                fbDamperClose = value;
                togDamper.OffBackColor = fbDamperClose ? togDamper.FbOnColor : togDamper.FbOffColor;
                if (fbDamperClose)
                {
                    if (togDamper.Checked && cntDamperClose > timeout)
                    {
                        cntDamperClose = 0;
                        togDamper.Checked = false;
                    }
                    else if (cntDamperClose > timeout)
                    {
                        cntDamperClose = 0;
                    }
                    else cntDamperClose++;
                }
            }
        }
        public int CntDamperOpen { set { cntDamperOpen = value; } }
        public bool FbDamperOpen 
        { 
            get => fbDamperOpen;
            set
            {
                fbDamperOpen = value;
                togDamper.OnBackColor = fbDamperOpen ? togDamper.FbOnColor : togDamper.FbOffColor;
                if (fbDamperOpen)
                {
                    if (!togDamper.Checked && cntDamperOpen > timeout)
                    {
                        cntDamperOpen = 0;
                        togDamper.Checked = true;
                    }
                    else if (cntDamperOpen > timeout)
                    {
                        cntDamperOpen = 0;
                    }
                    else cntDamperOpen++;
                }
            }
        }
        #endregion

        public PlcControl()
        {
            InitializeComponent();

            //cbJobControl.SelectedIndex = 0;
            
            dgvVacOffset.DoubleBuffered(true);
            dgvVacOffset.Rows.Clear();
            for (int i = 0; i < SmcOffset.GetLength(0); i++)
            {
                dgvVacOffset.Rows.Add($"{20 * i + 1} - {20 * (i + 1)}");
                for (int j = 0; j < SmcOffset.GetLength(1); j++)
                {                    
                    SmcOffset[i, j] = 0.0;
                    dgvVacOffset.Rows[i].Cells[j + 2].Value = SmcOffset[i, j].ToString("F1");
                }
                dgvVacOffset.Rows[i].Cells[1].Value = "0.0"; // svr
            }

            if (SettingInfoClass.InterlockTest)
            {
                btnInterlockBypass.Visible = true;
                btnInterlockStop.Visible = true;
                btnEndHoldTime.Visible = true;
                bcLabel15.Visible = true;
                txtInterlockIgnoreTime.Visible = true;
            }
            else
            {
                btnInterlockBypass.Visible = false;
                btnInterlockStop.Visible = false;
                btnEndHoldTime.Visible = false;
                bcLabel15.Visible = false;
                txtInterlockIgnoreTime.Visible = false;
            }
        }

        public void SetSmcOffset()
        {
            for (int i = 0; i < SmcOffset.GetLength(0); i++)
            {
                for (int j = 0; j < SmcOffset.GetLength(1); j++)
                {   
                    dgvVacOffset.Rows[i].Cells[j + 1].Value = SmcOffset[i, j].ToString("F1");
                }
            }
        }

        public void GetSmcOffset()
        {
            for (int i = 0; i < SmcOffset.GetLength(0); i++)
            {
                for (int j = 0; j < SmcOffset.GetLength(1); j++)
                {
                    SmcOffset[i, j] = Convert.ToDouble(dgvVacOffset.Rows[i].Cells[j + 1].Value);
                }
            }
        }

        // Production Mode 설정
        public void SetProductionMode(ePRODUCTMODE mode)
        {
            switch (mode)
            {
                case ePRODUCTMODE.MANUAL:
                    radManual.Checked = true;
                    break;
                case ePRODUCTMODE.MAINTENANCE:
                    radMaint.Checked = true;
                    break;
                case ePRODUCTMODE.PRODUCTION:
                    radProduct.Checked = true;
                    break;
            }
        }

        public void SettingEnableMode(bool Enable)
        {
            bool enable = false;
            if (!FbInterlock) enable = Enable;
            else enable = true;

            if (radManual.Enabled != enable) radManual.Enabled = enable;
            if (radMaint.Enabled != enable) radMaint.Enabled = enable;
            if (radProduct.Enabled != enable) radProduct.Enabled = enable;
        }

        // 공정 중, production 모드 시 세팅 비활성화 - 추 후 추가
        public void SettingEnable(bool Enable)
        {
            bool enable = false;
            if (!FbInterlock) enable = Enable;
            else enable = true;

            if (btnTrayDownPos.Enabled != enable) btnTrayDownPos.Enabled = enable;
            if (btnTrayUpPos.Enabled != enable) btnTrayUpPos.Enabled = enable;
            if (btnCylSpdProd.Enabled != enable) btnCylSpdProd.Enabled = enable;
            if (btnCylSpdProd.Enabled != enable) btnCylSpdProd.Enabled = enable;
            //if (btnJobControl.Enabled != enable) btnJobControl.Enabled = enable;
            if (btnCleanTrayPos.Enabled != enable) btnCleanTrayPos.Enabled = enable;
            if (btnUpHoldTime.Enabled != enable) btnUpHoldTime.Enabled = enable;
            if (btnDownHoldTime.Enabled != enable) btnDownHoldTime.Enabled = enable;
            if (btnUpDownCnt.Enabled != enable) btnUpDownCnt.Enabled = enable;
            if (btnUpDownTime.Enabled != enable) btnUpDownTime.Enabled = enable;
            if (btnResetCleanCnt.Enabled != enable) btnResetCleanCnt.Enabled = enable;
        }
        public void SettingVacuumEnable(bool Enable)
        {
            bool enable = false;
            if (!FbInterlock) enable = Enable;
            else enable = true;

            if (btnVacOffsetWrite.Enabled != enable) btnVacOffsetWrite.Enabled = enable;
            if (btnServoValueP.Enabled != enable) btnServoValueP.Enabled = enable;
            if (btnServoValueV.Enabled != enable) btnServoValueV.Enabled = enable;
            //if (txtServoValueP.Enabled != enable) txtServoValueP.Enabled = enable;
            //if (txtServoValueV.Enabled != enable) txtServoValueV.Enabled = enable;
            if (dgvVacOffset.Enabled != enable) dgvVacOffset.Enabled = enable;
        }

        private void togJogEnable_CheckedChanged(object sender, EventArgs e)
        {
            ControlCommandData ccd = new ControlCommandData();
            int index = GlobalClass.GetChamberIndex();

            if (togJogEnable.Enabled == true)
            {
                btnTrayUp.ImageIndex = imgPlcControl.Images.IndexOfKey("up.png"); //9;
                btnTrayDown.ImageIndex = imgPlcControl.Images.IndexOfKey("down.png"); //2;

                ccd.cmd = CONTROL_COMMAND.JOG_CONTROL_ENABLE;
                GlobalClass.Chamber[index].PLCCommand(ccd);
            }
            else
            {
                btnTrayUp.ImageIndex = imgPlcControl.Images.IndexOfKey("upload.png");//11;
                btnTrayDown.ImageIndex = imgPlcControl.Images.IndexOfKey("download.png");  //3;

                ccd.cmd = CONTROL_COMMAND.JOG_CONTORL_DISABLE;
                GlobalClass.Chamber[index].PLCCommand(ccd);
            }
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

            switch (site_sel)
            {
                case SITE_SELECT.FA3:

                    switch (btn.Name)
                    {
                        case "btnModeSet":
                            GlobalClass.current_mode = UNIT_MODE.NONE;
                            if (radManual.Checked) GlobalClass.current_mode = UNIT_MODE.MANUAL;
                            else if (radMaint.Checked) GlobalClass.current_mode = UNIT_MODE.MAINT;
                            else if (radProduct.Checked) GlobalClass.current_mode = UNIT_MODE.PRODUCT;
                            frmMessage fm = new frmMessage(index.ToString());
                            fm.StartPosition = FormStartPosition.CenterScreen;
                            fm.ShowDialog();
                            fm.Dispose();
                            fm = null;
                            GlobalClass.Chamber[index].UnitModeChange(GlobalClass.current_mode);
                            break;

                        case "btnEmergency":
                            if (btn.Enabled) cmd = CONTROL_COMMAND.EMS_ON;
                            else cmd = CONTROL_COMMAND.EMS_OFF;
                            break;
                            
                        case "btnAlarmReset":
                            if (btn.Enabled) cmd = CONTROL_COMMAND.ALARM_RESET;
                            break;
                        /*
                        case "btnAutoStart":
                            if (btn.Enabled) cmd = CONTROL_COMMAND.AUTO_START;
                            break;

                        case "btnAutoStop":
                            if (btn.Enabled) cmd = CONTROL_COMMAND.AUTO_STOP;
                            break;

                        case "btnInterlockBypass":
                            if (btn.Enabled) cmd = CONTROL_COMMAND.INTERLOCK_BYPASS; //ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ사용안함
                            break;

                        case "btnInterlockStop":
                            if (btn.Enabled) cmd = CONTROL_COMMAND.INTERLOCK_BYPASS_STOP;
                            break;

                        case "btnEquipmentInit":
                            if (btn.Enabled) cmd = CONTROL_COMMAND.EQUIPMENT_INIT;
                            break;
                        */
                        case "btnJogHome":
                            if (btn.Enabled) cmd = CONTROL_COMMAND.JOG_HOME;
                            break;

                        case "btnServoValueP":
                            if (btn.Enabled)
                            {
                                if (float.TryParse(txtServoValueP.Texts, out fdat))
                                    GlobalClass.Chamber[index].sbc_client.ServoValveWrite(fdat.ToString());
                                //0~10000 까지 입력할수있게 메세지띄우기
                            }
                            break;

                        case "btnServoValueV":
                            if (btn.Enabled)
                            {
                                if (float.TryParse(txtServoValueV.Texts, out fdat))
                                    GlobalClass.Chamber[index].sbc_client.ServoValveWrite((fdat * -100).ToString());
                                //0~-100 까지 입력할수있게 메세지띄우기
                            }
                            break;

                        case "btnVacOffsetWrite":
                            if (btn.Enabled)
                            {
                                fval = float.Parse(dgvVacOffset.Rows[1].Cells[2].Value.ToString());
                                GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeDword, Convert.ToUInt16(plc.PLC_Setting_Value.VacuumOffset1_0_20_Set), fval);
                                fval = float.Parse(dgvVacOffset.Rows[2].Cells[2].Value.ToString());
                                GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeDword, Convert.ToUInt16(plc.PLC_Setting_Value.VacuumOffset1_21_40_Set), fval);
                                fval = float.Parse(dgvVacOffset.Rows[3].Cells[2].Value.ToString());
                                GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeDword, Convert.ToUInt16(plc.PLC_Setting_Value.VacuumOffset1_41_60_Set), fval);
                                fval = float.Parse(dgvVacOffset.Rows[4].Cells[2].Value.ToString());
                                GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeDword, Convert.ToUInt16(plc.PLC_Setting_Value.VacuumOffset1_61_80_Set), fval);
                                fval = float.Parse(dgvVacOffset.Rows[5].Cells[2].Value.ToString());
                                GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeDword, Convert.ToUInt16(plc.PLC_Setting_Value.VacuumOffset1_81_100_Set), fval);

                                fval = float.Parse(dgvVacOffset.Rows[1].Cells[3].Value.ToString());
                                GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeDword, Convert.ToUInt16(plc.PLC_Setting_Value.VacuumOffset2_0_20_Set), fval);
                                fval = float.Parse(dgvVacOffset.Rows[2].Cells[3].Value.ToString());
                                GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeDword, Convert.ToUInt16(plc.PLC_Setting_Value.VacuumOffset2_21_40_Set), fval);
                                fval = float.Parse(dgvVacOffset.Rows[3].Cells[3].Value.ToString());
                                GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeDword, Convert.ToUInt16(plc.PLC_Setting_Value.VacuumOffset2_41_60_Set), fval);
                                fval = float.Parse(dgvVacOffset.Rows[4].Cells[3].Value.ToString());
                                GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeDword, Convert.ToUInt16(plc.PLC_Setting_Value.VacuumOffset2_61_80_Set), fval);
                                fval = float.Parse(dgvVacOffset.Rows[5].Cells[3].Value.ToString());
                                GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeDword, Convert.ToUInt16(plc.PLC_Setting_Value.VacuumOffset2_81_100_Set), fval);

                                fval = float.Parse(dgvVacOffset.Rows[1].Cells[4].Value.ToString());
                                GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeDword, Convert.ToUInt16(plc.PLC_Setting_Value.VacuumOffset3_0_20_Set), fval);
                                fval = float.Parse(dgvVacOffset.Rows[2].Cells[4].Value.ToString());
                                GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeDword, Convert.ToUInt16(plc.PLC_Setting_Value.VacuumOffset3_21_40_Set), fval);
                                fval = float.Parse(dgvVacOffset.Rows[3].Cells[4].Value.ToString());
                                GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeDword, Convert.ToUInt16(plc.PLC_Setting_Value.VacuumOffset3_41_60_Set), fval);
                                fval = float.Parse(dgvVacOffset.Rows[4].Cells[4].Value.ToString());
                                GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeDword, Convert.ToUInt16(plc.PLC_Setting_Value.VacuumOffset3_61_80_Set), fval);
                                fval = float.Parse(dgvVacOffset.Rows[5].Cells[4].Value.ToString());
                                GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeDword, Convert.ToUInt16(plc.PLC_Setting_Value.VacuumOffset3_81_100_Set), fval);
                            }
                            break;

                        case "btnTrayDownPos":
                            if (btn.Enabled)
                            {
                                if (float.TryParse(txtTrayDownPos.Texts, out fdat))
                                    GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeDword, Convert.ToUInt16(plc.PLC_Motor_Drive_Value.MovePosIndex), fdat);
                            }
                            break;

                        case "btnTrayUpPos":
                            if (btn.Enabled)
                            {
                                if (float.TryParse(txtTrayUpPos.Texts, out fdat))
                                    GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeDword, Convert.ToUInt16(plc.PLC_Motor_Drive_Value.MovePosIndex), fdat);
                            }
                            break;

                        case "btnCylSpdProd":
                            if (btn.Enabled)
                            {
                                if (float.TryParse(txtCylSpdProd.Texts, out fdat))
                                    GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeWord, Convert.ToUInt16(plc.PLC_Motor_Drive_Value.MoveAccel), fdat);
                            }
                            break;

                        case "btnCylSpdMan":
                            if (btn.Enabled)
                            {
                                if (float.TryParse(txtCylSpdMan.Texts, out fdat))
                                    GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeWord, Convert.ToUInt16(plc.PLC_Motor_Drive_Value.MoveDaccel), fdat);
                            }
                            break;
                            /*
                        case "btnForceStop":
                            if (btn.Enabled)
                            {
                                GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_JobJobDelete, true);
                                GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_JobJobDelete, false); //ㅡㅡㅡㅡㅡ확인필요
                            }
                            break;

                        case "btnCleanTrayPos":
                            if (btn.Enabled)
                            {
                                if (float.TryParse(txtCleanTrayPos.Texts, out fdat))
                                    GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)GlobalClass.PLC_Write_Index.DW_SettingPos3, fdat);
                            }
                            break;


                        case "btnUpHoldTime":
                            if (btn.Enabled)
                            {
                                if (float.TryParse(txtUpHoldTime.Texts, out fdat))
                                    GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeWord, (ushort)GlobalClass.PLC_Write_Index.W_UPHolding_Time, fdat);
                            }
                            break;

                        case "btnDownHoldTime":
                            if (btn.Enabled)
                            {
                                if (float.TryParse(txtDownHoldTime.Texts, out fdat))
                                    GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeWord, (ushort)GlobalClass.PLC_Write_Index.W_DownHolding_Time, fdat);
                            }
                            break;

                        case "btnUpDownCnt":
                            if (btn.Enabled)
                            {
                                if (float.TryParse(txtUpDownCnt.Texts, out fdat))
                                    GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeWord, (ushort)GlobalClass.PLC_Write_Index.W_UpDown_Count, fdat);
                            }
                            break;

                        case "btnUpDownTime":
                            if (btn.Enabled)
                            {
                                if (float.TryParse(txtUpDownTime.Texts, out fdat))
                                    GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeWord, (ushort)GlobalClass.PLC_Write_Index.W_UpDown_Time, fdat);
                            }
                            break;

                        case "btnResetCleanCnt":
                            if (btn.Enabled)
                            {
                                GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_NozzleCount_Reset, true);
                            }
                            break;

                        case "btnEndHoldTime":
                            if (btn.Enabled)
                            {

                                if (float.TryParse(txtInterlockIgnoreTime.Texts, out fdat))
                                    GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeWord, (ushort)GlobalClass.PLC_Write_Index.W_Interlock_Ignole_Time, fdat);
                            }
                            break;*/
                    }

                    break;
            }

            if (cmd != CONTROL_COMMAND.NONE)
            {
                ControlCommandData ccd = new ControlCommandData();
                ccd.cmd = CONTROL_COMMAND.NONE;
                GlobalClass.Chamber[index].PLCCommand(ccd);
            }

            /*
            System.Windows.Forms.Control ctrl = sender as System.Windows.Forms.Control;
            switch (ctrl.Name)
            {
                case nameof(togSideAlign):
                    togSideAlign.OnBackColor = togSideAlign.FbOffColor;
                    togSideAlign.OffBackColor = togSideAlign.FbOffColor;
                    break;

                case nameof(togFrontAlign):
                    togFrontAlign.OnBackColor = togFrontAlign.FbOffColor;
                    togFrontAlign.OffBackColor = togFrontAlign.FbOffColor;
                    break;

                case nameof(togCalCylinder):
                    togCalCylinder.OnBackColor = togCalCylinder.FbOffColor;
                    togCalCylinder.OffBackColor = togCalCylinder.FbOffColor;
                    break;

                case nameof(togHvPower):
                    togHvPower.OnBackColor = togHvPower.FbOffColor;
                    togHvPower.OffBackColor = togHvPower.FbOffColor;
                    break;

                case nameof(togCalPower):
                    togCalPower.OnBackColor = togCalPower.FbOffColor;
                    togCalPower.OffBackColor = togCalPower.FbOffColor;
                    break;

                case nameof(btnJogHome):
                    btnJogHome.BackgroundColor = btnJogHome.FbOffColor;
                    break;

                case nameof(togMainVacuum):
                    togMainVacuum.OnBackColor = togMainVacuum.FbOffColor;
                    togMainVacuum.OffBackColor = togMainVacuum.FbOffColor;
                    break;

                case nameof(togVacuumLane1):
                    togVacuumLane1.OnBackColor = togVacuumLane1.FbOffColor;
                    togVacuumLane1.OffBackColor = togVacuumLane1.FbOffColor;
                    break;

                case nameof(togVacuumLane2):
                    togVacuumLane2.OnBackColor = togVacuumLane2.FbOffColor;
                    togVacuumLane2.OffBackColor = togVacuumLane2.FbOffColor;
                    break;

                case nameof(togVacuumLane3):
                    togVacuumLane3.OnBackColor = togVacuumLane3.FbOffColor;
                    togVacuumLane3.OffBackColor = togVacuumLane3.FbOffColor;
                    break;

                case nameof(togVentLane1):
                    togVentLane1.OnBackColor = togVentLane1.FbOffColor;
                    togVentLane1.OffBackColor = togVentLane1.FbOffColor;
                    break;

                case nameof(togVentLane2):
                    togVentLane2.OnBackColor = togVentLane2.FbOffColor;
                    togVentLane2.OffBackColor = togVentLane2.FbOffColor;
                    break;

                case nameof(togVentLane3):
                    togVentLane3.OnBackColor = togVentLane3.FbOffColor;
                    togVentLane3.OffBackColor = togVentLane3.FbOffColor;
                    break;

                case nameof(togDoorCenter1):
                    togDoorCenter1.OnBackColor = togDoorCenter1.FbOffColor;
                    togDoorCenter1.OffBackColor = togDoorCenter1.FbOffColor;
                    break;

                case nameof(togDoorCenter2):
                    togDoorCenter2.OnBackColor = togDoorCenter2.FbOffColor;
                    togDoorCenter2.OffBackColor = togDoorCenter2.FbOffColor;
                    break;

                case nameof(togDoorInlet):
                    togDoorInlet.OnBackColor = togDoorInlet.FbOffColor;
                    togDoorInlet.OffBackColor = togDoorInlet.FbOffColor;
                    break;

                case nameof(togDoorOutlet):
                    togDoorOutlet.OnBackColor = togDoorOutlet.FbOffColor;
                    togDoorOutlet.OffBackColor = togDoorOutlet.FbOffColor;
                    break;

                case nameof(togShutter):
                    togShutter.OnBackColor = togShutter.FbOffColor;
                    togShutter.OffBackColor = togShutter.FbOffColor;
                    break;

                case nameof(togDamper):
                    togDamper.OnBackColor = togDamper.FbOffColor;
                    togDamper.OffBackColor = togDamper.FbOffColor;
                    break;

                default:
                    break;
            }
            ControlClick?.Invoke(sender, e);*/
        }

        private void btnTrayAlign_MouseUpDown(object sender, MouseEventArgs e)
        {
            ControlUpDwClick?.Invoke(sender, e);
        }

        private void txtInterlockIgnoreTime_Validating(object sender, CancelEventArgs e)
        {
            int max = 100;
            if (int.TryParse(txtInterlockIgnoreTime.Texts, out int value))
            {
                if (value > max) txtInterlockIgnoreTime.Texts = "100";
                else if (value < 0) txtInterlockIgnoreTime.Texts = "0";
            }
            else txtInterlockIgnoreTime.Texts = "0";
        }

        private void btnTrayUpDown_MouseUpDown(object sender, MouseEventArgs e)
        {
            CheckBox cb = sender as CheckBox;
            Button btn = sender as Button;
            CONTROL_COMMAND cmd = CONTROL_COMMAND.NONE;
            SITE_SELECT site_sel = SettingInfoClass.SiteSelect;

            switch (site_sel)
            {
                case SITE_SELECT.FA3:

                    if (togJogEnable.Checked)
                    {
                        cmd = CONTROL_COMMAND.JOG_CONTROL_ENABLE;

                        switch (btn.Name)
                        {
                            case "btnTrayUp":
                                if (btn.Enabled) cmd = CONTROL_COMMAND.JOG_TRAY_UP;
                                break;

                            case "btnTrayDown":
                                if (btn.Enabled) cmd = CONTROL_COMMAND.JOG_TRAY_DN;
                                break;
                        }
                    }

                    else if (!togJogEnable.Checked)
                    {
                        cmd = CONTROL_COMMAND.JOG_CONTORL_DISABLE;

                        switch (btn.Name)
                        {
                            case "btnTrayUp":
                                if (btn.Enabled) cmd = CONTROL_COMMAND.MANUAL_TRAY_UP;
                                break;

                            case "btnTrayDown":
                                if (btn.Enabled) cmd = CONTROL_COMMAND.MANUAL_TRAY_DN;
                                break;
                        }
                    }

                    break;
            }

            if (cmd != CONTROL_COMMAND.NONE)
            {
                ControlCommandData ccd = new ControlCommandData();
                ccd.cmd = CONTROL_COMMAND.NONE;
                GlobalClass.Chamber[GlobalClass.GetChamberIndex()].PLCCommand(ccd);
            }
        }

        private void Control_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox cb = sender as CheckBox;
            CONTROL_COMMAND cmd = CONTROL_COMMAND.NONE;
            float fdata = 0f;
            SITE_SELECT site_sel = SettingInfoClass.SiteSelect;

            switch (site_sel)
            {
                case SITE_SELECT.FA3:

                    switch (cb.Name)
                    {
                        case "togDriveEnable":
                            if (cb.Checked) cmd = CONTROL_COMMAND.DRIVE_USE;
                            else cmd = CONTROL_COMMAND.DRIVE_UNUSED;
                            break;

                        case "togSideAlign":
                            if (cb.Checked) cmd = CONTROL_COMMAND.SIDE_ALIGN_FWD;
                            else cmd = CONTROL_COMMAND.SIDE_ALIGN_BWD;
                            break;

                        case "togFrontAlign":
                            if (cb.Checked) cmd = CONTROL_COMMAND.CENTER_ALIGN_FWD;
                            else cmd = CONTROL_COMMAND.CENTER_ALIGN_BWD;
                            break;

                        case "togCalCylinder":
                            if (cb.Checked) cmd = CONTROL_COMMAND.CAl_CYLINDER_FWD;
                            else cmd = CONTROL_COMMAND.CAl_CYLINDER_BWD;
                            break;

                        case "togHvPower":
                            if (cb.Checked) cmd = CONTROL_COMMAND.HV_POWER_ON;
                            else cmd = CONTROL_COMMAND.HV_POWER_OFF;
                            break;

                        case "togCalPower":
                            if (cb.Checked) cmd = CONTROL_COMMAND.CAL_POWER_ON;
                            else cmd = CONTROL_COMMAND.CAL_POWER_OFF;
                            break;

                        case "togMainVacuum":
                            if (cb.Checked) cmd = CONTROL_COMMAND.MAIN_VACUUM_OPEN;
                            else cmd = CONTROL_COMMAND.MAIN_VACUUM_CLOSE;
                            break;

                        case "togVacuumLane1":
                            if (cb.Checked) cmd = CONTROL_COMMAND.VACUUM_LANE1_OPEN;
                            else cmd = CONTROL_COMMAND.VACUUM_LANE1_CLOSE;
                            break;

                        case "togVacuumLane2":
                            if (cb.Checked) cmd = CONTROL_COMMAND.VACUUM_LANE2_OPEN;
                            else cmd = CONTROL_COMMAND.VACUUM_LANE2_CLOSE;
                            break;

                        case "togVacuumLane3":
                            if (cb.Checked) cmd = CONTROL_COMMAND.VACUUM_LANE3_OPEN;
                            else cmd = CONTROL_COMMAND.VACUUM_LANE3_CLOSE;
                            break;

                        case "togVentLane1":
                            if (cb.Checked) cmd = CONTROL_COMMAND.VENT_LANE1_OPEN;
                            else cmd = CONTROL_COMMAND.VENT_LANE1_CLOSE;
                            break;

                        case "togVentLane2":
                            if (cb.Checked) cmd = CONTROL_COMMAND.VENT_LANE2_OPEN;
                            else cmd = CONTROL_COMMAND.VENT_LANE2_CLOSE;
                            break;

                        case "togVentLane3":
                            if (cb.Checked) cmd = CONTROL_COMMAND.VENT_LANE3_OPEN;
                            else cmd = CONTROL_COMMAND.VENT_LANE3_CLOSE;
                            break;
                            /*
                        case "togDoorCenter1":
                            if (cb.Checked) cmd = CONTROL_COMMAND.CENTER_DOOR1_CLOSE;
                            else cmd = CONTROL_COMMAND.CENTER_DOOR1_OPEN;
                            break;

                        case "togDoorCenter2":
                            if (cb.Checked) cmd = CONTROL_COMMAND.CENTER_DOOR2_CLOSE;
                            else cmd = CONTROL_COMMAND.CENTER_DOOR2_OPEN;
                            break;

                        case "togDoorInlet":
                            if (cb.Checked) cmd = CONTROL_COMMAND.INLET_DOOR_CLOSE;
                            else cmd = CONTROL_COMMAND.INLET_DOOR_OPEN;
                            break;

                        case "togDoorOutlet":
                            if (cb.Checked) cmd = CONTROL_COMMAND.OUTLET_DOOR_CLOSE;
                            else cmd = CONTROL_COMMAND.OUTLET_DOOR_OPEN;
                            break;
                            */
                        case "togShutter":
                            if (cb.Checked) cmd = CONTROL_COMMAND.SHUTTER_CLOSE;
                            else cmd = CONTROL_COMMAND.SHUTTER_OPEN;
                            break;

                        case "togDamper":
                            if (cb.Checked) cmd = CONTROL_COMMAND.DAMPER_CLOSE;
                            else cmd = CONTROL_COMMAND.DAMPER_OPEN;
                            break;
                    }

                    break;
            }

            if (cmd != CONTROL_COMMAND.NONE)
            {
                ControlCommandData ccd = new ControlCommandData();
                ccd.cmd = cmd; 
                ccd.data = fdata;
                GlobalClass.Chamber[GlobalClass.GetChamberIndex()].PLCCommand(ccd);
            }
        }
    }
}
