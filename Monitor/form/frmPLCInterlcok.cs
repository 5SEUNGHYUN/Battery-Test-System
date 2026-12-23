using Monitor.userclass;
using Monitor.userclass.Chamber;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Monitor.userclass.EnumClass;
using static Monitor.userclass.PLCAddressMapClass;
namespace Monitor
{
    public partial class frmPLCInterLock : Form
    {

        public frmPLCInterLock(ChamberProcessClass chamber, FA3_INTERLOCK_NAME[] process_interlock, int bay = 0, int floor = 0)
        {
            InitializeComponent();

            this.Text = "Bay : " + bay + ", Floor : " + floor + " - InterLock Occured - " + DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fff");
            dgvInterLockList.DoubleBuffered(true);

#if flase
            var plc_interlock1 = chamber.Plc.PLC_Interlock.pre.CalibrationTrayPower;
            var plc_interlock2 = chamber.Plc.PLC_Interlock.pre.AlignSideFWD;
            var plc_interlock3 = chamber.Plc.PLC_Interlock.pre.AlignSideBWD;
            var plc_interlock4 = chamber.Plc.PLC_Interlock.pre.VacuumLane;
            var plc_interlock5 = chamber.Plc.PLC_Interlock.pre.VentLane;
            var plc_interlock6 = chamber.Plc.PLC_Interlock.pre.AlignFrontFWD;
            var plc_interlock7 = chamber.Plc.PLC_Interlock.pre.AlignFrontBWD;
            var plc_interlock8 = chamber.Plc.PLC_Interlock.pre.CalibrationTrayCylinderFWD;
            var plc_interlock9 = chamber.Plc.PLC_Interlock.pre.CalibrationTrayCylinderBWD;
            var plc_interlock10 = chamber.Plc.PLC_Interlock.pre.ShutterOpen;
            var plc_interlock11 = chamber.Plc.PLC_Interlock.pre.ShutterClose;
            var plc_interlock12 = chamber.Plc.PLC_Interlock.pre.MainVacuumOpen;
            var plc_interlock13 = chamber.Plc.PLC_Interlock.pre.MainVacuumClose;
            var plc_interlock14 = chamber.Plc.PLC_Interlock.pre.SafetyDoor;
            var plc_interlock15 = chamber.Plc.PLC_Interlock.pre.DriverUp;
            var plc_interlock16 = chamber.Plc.PLC_Interlock.pre.DriverDown;
#else 
            var last_cmd = chamber.plc_client.GetLastCmd();
            var plc_interlock1 = (last_cmd.setAddress == (ushort)PLC_WRITE_ADDRESS.C_CalibrationTrayPowerCtrl) ? chamber.Plc.PLC_Interlock.pre.CalibrationTrayPower : (ushort)0;
            var plc_interlock2 = ((last_cmd.setAddress == (ushort)PLC_WRITE_ADDRESS.C_AlignSideCtrl) && ((bool)last_cmd.data == true)) ? chamber.Plc.PLC_Interlock.pre.AlignSideFWD : (ushort)0;
            var plc_interlock3 = ((last_cmd.setAddress == (ushort)PLC_WRITE_ADDRESS.C_AlignSideCtrl) && ((bool)last_cmd.data == false)) ? chamber.Plc.PLC_Interlock.pre.AlignSideBWD : (ushort)0;
            var plc_interlock4 = (last_cmd.setAddress == (ushort)PLC_WRITE_ADDRESS.C_VacuumLane1Ctrl)||
                (last_cmd.setAddress == (ushort)PLC_WRITE_ADDRESS.C_VacuumLane2Ctrl)||
                (last_cmd.setAddress == (ushort)PLC_WRITE_ADDRESS.C_VacuumLane3Ctrl) ? chamber.Plc.PLC_Interlock.pre.VacuumLane : (ushort)0;
            var plc_interlock5 = (last_cmd.setAddress == (ushort)PLC_WRITE_ADDRESS.C_VentLane1Ctrl) ||
                (last_cmd.setAddress == (ushort)PLC_WRITE_ADDRESS.C_VentLane2Ctrl) ||
                (last_cmd.setAddress == (ushort)PLC_WRITE_ADDRESS.C_VentLane3Ctrl) ? chamber.Plc.PLC_Interlock.pre.VentLane : (ushort)0; 
            var plc_interlock6 = ((last_cmd.setAddress == (ushort)PLC_WRITE_ADDRESS.C_AlignFrontCtrl) && ((bool)last_cmd.data == true)) ? chamber.Plc.PLC_Interlock.pre.AlignFrontFWD : (ushort)0; 
            var plc_interlock7 = ((last_cmd.setAddress == (ushort)PLC_WRITE_ADDRESS.C_AlignFrontCtrl) && ((bool)last_cmd.data == false)) ? chamber.Plc.PLC_Interlock.pre.AlignFrontBWD : (ushort)0; 
            var plc_interlock8 = ((last_cmd.setAddress == (ushort)PLC_WRITE_ADDRESS.C_CalibrationTrayCylinderCtrl) && ((bool)last_cmd.data == true)) ? chamber.Plc.PLC_Interlock.pre.CalibrationTrayCylinderFWD : (ushort)0;
            var plc_interlock9 = ((last_cmd.setAddress == (ushort)PLC_WRITE_ADDRESS.C_CalibrationTrayCylinderCtrl) && ((bool)last_cmd.data == false)) ? chamber.Plc.PLC_Interlock.pre.CalibrationTrayCylinderBWD : (ushort)0; 
            var plc_interlock10 = ((last_cmd.setAddress == (ushort)PLC_WRITE_ADDRESS.C_ShutterCtrl) && ((bool)last_cmd.data == true)) ? chamber.Plc.PLC_Interlock.pre.ShutterOpen : (ushort)0; 
            var plc_interlock11 = ((last_cmd.setAddress == (ushort)PLC_WRITE_ADDRESS.C_ShutterCtrl) && ((bool)last_cmd.data == false)) ? chamber.Plc.PLC_Interlock.pre.ShutterClose : (ushort)0; 
            var plc_interlock12 = ((last_cmd.setAddress == (ushort)PLC_WRITE_ADDRESS.C_MainVacuumCtrl) && ((bool)last_cmd.data == true)) ? chamber.Plc.PLC_Interlock.pre.MainVacuumOpen : (ushort)0; 
            var plc_interlock13 = ((last_cmd.setAddress == (ushort)PLC_WRITE_ADDRESS.C_MainVacuumCtrl) && ((bool)last_cmd.data == false)) ? chamber.Plc.PLC_Interlock.pre.MainVacuumClose : (ushort)0; 
            var plc_interlock14 = ((last_cmd.setAddress == (ushort)PLC_WRITE_ADDRESS.C_DoorCenterCtrl)|| (last_cmd.setAddress == (ushort)PLC_WRITE_ADDRESS.C_DoorSideCtrl)) ? chamber.Plc.PLC_Interlock.pre.SafetyDoor : (ushort)0; 
            var plc_interlock15 = ((chamber.Plc.PLC_Motor_Drive_Value.MovePosIndex > 1) && (last_cmd.setAddress == (ushort)PLC_WRITE_ADDRESS.C_MoveOn) && ((bool)last_cmd.data == true)) ? chamber.Plc.PLC_Interlock.pre.DriverUp : (ushort)0; 
            var plc_interlock16 = ((chamber.Plc.PLC_Motor_Drive_Value.MovePosIndex==1) &&(last_cmd.setAddress == (ushort)PLC_WRITE_ADDRESS.C_MoveOn) && ((bool)last_cmd.data == true)) ? chamber.Plc.PLC_Interlock.pre.DriverDown : (ushort)0;
#endif
            var dmc_interlock1 = chamber.Plc.PLC_Interlock.dmc.AlignSideFWD_Interlock;
            var dmc_interlock2 = chamber.Plc.PLC_Interlock.dmc.AlignSideBWD_Interlock;
            var dmc_interlock3 = chamber.Plc.PLC_Interlock.dmc.VaccumLane_Interlock;
            var dmc_interlock4 = chamber.Plc.PLC_Interlock.dmc.VentLane_Interlock;
            var dmc_interlock5 = chamber.Plc.PLC_Interlock.dmc.AlignFrontFWD_Interlock;
            var dmc_interlock6 = chamber.Plc.PLC_Interlock.dmc.AlignFrontBWD_Interlock;
            var dmc_interlock7= chamber.Plc.PLC_Interlock.dmc.LeakNozzleFwd_Interlock;
            var dmc_interlock8 = chamber.Plc.PLC_Interlock.dmc.LeakNozzleBwd_Interlock;
            var dmc_interlock9 = chamber.Plc.PLC_Interlock.dmc.ShutterOpen_Interlock;
            var dmc_interlock10 = chamber.Plc.PLC_Interlock.dmc.ShutterClose_Interlock;
            var dmc_interlock11 = chamber.Plc.PLC_Interlock.dmc.MainVaccumOpen_Interlock;
            var dmc_interlock12 = chamber.Plc.PLC_Interlock.dmc.MainVaccumClose_Interlock;
            var dmc_interlock13 = chamber.Plc.PLC_Interlock.dmc.SafetyDoor_Interlock;
            var dmc_interlock14 = chamber.Plc.PLC_Interlock.dmc.DriverFwd_Interlock;
            var dmc_interlock15 = chamber.Plc.PLC_Interlock.dmc.DriverBwd_Interlock;
            var dmc_interlock16 = chamber.Plc.PLC_Interlock.dmc.ZPipeFwd_Interlock;
            var dmc_interlock17 = chamber.Plc.PLC_Interlock.dmc.ZPipeBwd_Interlock;
            var dmc_interlock18 = chamber.Plc.PLC_Interlock.dmc.SupplyFWD_Interlock;
            var dmc_interlock19 = chamber.Plc.PLC_Interlock.dmc.SupplyBWD_Interlock;
            var dmc_interlock20 = chamber.Plc.PLC_Interlock.dmc.DrainYFwd_Interlock;
            var dmc_interlock21 = chamber.Plc.PLC_Interlock.dmc.DrainYBwd_Interlock;
            var dmc_interlock22 = chamber.Plc.PLC_Interlock.dmc.TrayAutoCouplerN2ValveOpen_Interlock;
            var dmc_interlock23 = chamber.Plc.PLC_Interlock.dmc.TrayAutoCouplerN2ValveClose_Interlock;
            var dmc_interlock24 = chamber.Plc.PLC_Interlock.dmc.SupplyMainValveOpen_Interlock;
            var dmc_interlock25 = chamber.Plc.PLC_Interlock.dmc.SupplyMainValveClose_Interlock;
            var dmc_interlock26 = chamber.Plc.PLC_Interlock.dmc.SupplyVentValveOpen_Interlock;
            var dmc_interlock27 = chamber.Plc.PLC_Interlock.dmc.SupplyVentValveClose_Interlock;
            var dmc_interlock28 = chamber.Plc.PLC_Interlock.dmc.SupplyN2ValveOpen_Interlock;
            var dmc_interlock29 = chamber.Plc.PLC_Interlock.dmc.SupplyN2ValveClose_Interlock;
            var dmc_interlock30 = chamber.Plc.PLC_Interlock.dmc.SupplyTrayValveOpen_Interlock;
            var dmc_interlock31 = chamber.Plc.PLC_Interlock.dmc.SupplyTrayValveClose_Interlock;
            var dmc_interlock32 = chamber.Plc.PLC_Interlock.dmc.DrainVentValveOpen_Interlock;
            var dmc_interlock33 = chamber.Plc.PLC_Interlock.dmc.DrainVentValveClose_Interlock;
            var dmc_interlock34 = chamber.Plc.PLC_Interlock.dmc.DrainN2ValveOpen_Interlock;
            var dmc_interlock35 = chamber.Plc.PLC_Interlock.dmc.DrainN2ValveClose_Interlock;
            var dmc_interlock36 = chamber.Plc.PLC_Interlock.dmc.DrainOutValveOpen_Interlock;
            var dmc_interlock37 = chamber.Plc.PLC_Interlock.dmc.DrainOutValveClose_Interlock;

            var manu_interlock1 = chamber.Plc.PLC_Interlock.manu.AlignSideFWD;
            var manu_interlock2 = chamber.Plc.PLC_Interlock.manu.AlignSideBWD;
            var manu_interlock3 = chamber.Plc.PLC_Interlock.manu.AlignFrontFWD;
            var manu_interlock4 = chamber.Plc.PLC_Interlock.manu.AlignFrontBWD;
            var manu_interlock5 = chamber.Plc.PLC_Interlock.manu.TrayShiftFWD;
            var manu_interlock6 = chamber.Plc.PLC_Interlock.manu.TrayShiftBWD;
            var manu_interlock7 = chamber.Plc.PLC_Interlock.manu.ShutterOpen;
            var manu_interlock8 = chamber.Plc.PLC_Interlock.manu.ShutterClose;
            var manu_interlock9 = chamber.Plc.PLC_Interlock.manu.SafetyDoor;

            int CellIndex = 0;

            dgvInterLockList.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvInterLockList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvInterLockList.RowHeadersWidth = 50; // 행 헤더 셀 넓이 조정
            switch(chamber.station)
            {
                case STATION.Formation:
#region PLC InterLock
                    if ((plc_interlock1 > 0) || (plc_interlock2 > 0) || (plc_interlock3 > 0) || (plc_interlock4 > 0) || (plc_interlock5 > 0) || (plc_interlock6 > 0) ||
                        (plc_interlock7 > 0) || (plc_interlock8 > 0) || (plc_interlock9 > 0) || (plc_interlock10 > 0) || (plc_interlock11 > 0) || (plc_interlock12 > 0) ||
                        (plc_interlock13 > 0) || (plc_interlock14 > 0) || (plc_interlock15 > 0) || (plc_interlock16 > 0))
                    {
                        for (int i = 0; i < 16; i++)
                        {
                            if ((plc_interlock1 & (0x0001 << i)) > 0)
                            {

                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (!chamber.Plc.PLC_Input.pre.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.pre.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.pre.EmsSw_Jig || !chamber.Plc.PLC_Input.pre.EmsSw_Power) check = true;
                                        break;
                                    case 2:
                                        //Smoke Alarm
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "Calibration_Tray_Power_Interlock";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_CalibrationTrayPowerInterlock[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((plc_interlock2 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.pre.ForkDetect) check = true;
                                        break;
                                    case 1:
                                        if (chamber.Plc.PLC_Input.pre.TrayDetectIn || chamber.Plc.PLC_Input.pre.TrayDetectOut || chamber.Plc.PLC_Input.pre.TrayDetectWrong1 || chamber.Plc.PLC_Input.pre.TrayDetectWrong2)
                                            check = true;
                                        break;
                                    case 2:
                                        if (!chamber.Plc.PLC_Input.pre.ShutterDown || chamber.Plc.PLC_Input.pre.ShutterUp)
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.pre.AutoCalCylFwd || !chamber.Plc.PLC_Input.pre.AutoCalCylBwd)
                                            check = true;
                                        break;
                                    case 5:
                                        if (!chamber.Plc.PLC_Input.pre.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.pre.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 6:
                                        if (!chamber.Plc.PLC_Input.pre.EmsSw_Jig || !chamber.Plc.PLC_Input.pre.EmsSw_Power) check = true;
                                        break;
                                    case 7:
                                        if (!chamber.Plc.PLC_Input.pre.MainCdaPressure) check = true;
                                        break;
                                    case 8:
                                        if (!chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill) check = true;
                                        break;
                                    case 9:
                                        if ((int)Math.Truncate(chamber.Plc.PLC_Motor_Drive_Read_Value.ActualPosition) > 0)
                                            check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "AlignSideFWD_Interlock";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_AlignSideFWD_Interlock[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((plc_interlock3 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (!chamber.Plc.PLC_Input.pre.ShutterDown || chamber.Plc.PLC_Input.pre.ShutterUp)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.pre.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.pre.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if (!chamber.Plc.PLC_Input.pre.EmsSw_Jig || !chamber.Plc.PLC_Input.pre.EmsSw_Power) check = true;
                                        break;
                                    case 3:
                                        if (!chamber.Plc.PLC_Input.pre.MainCdaPressure) check = true;
                                        break;
                                    case 4:
                                        if (!chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill) check = true;
                                        break;
                                    case 5:
                                        if ((int)Math.Truncate(chamber.Plc.PLC_Motor_Drive_Read_Value.ActualPosition) > 0)
                                            check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "AlignSideBWD_Interlock";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_AlignSideBWD_Interlock[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((plc_interlock4 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (!chamber.Plc.PLC_Input.pre.EmsSw_Jig || !chamber.Plc.PLC_Input.pre.EmsSw_Power) check = true;
                                        break;
                                    case 1:
                                        //Smoke alarm
                                        break;
                                    case 2:
                                        if (!chamber.Plc.PLC_Input.pre.MainCdaPressure) check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "VacuumLane_Interlock";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_VacuumLane_Interlock[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((plc_interlock5 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (!chamber.Plc.PLC_Input.pre.EmsSw_Jig || !chamber.Plc.PLC_Input.pre.EmsSw_Power) check = true;
                                        break;
                                    case 1:
                                        //Smoke alarm
                                        break;
                                    case 2:
                                        if (!chamber.Plc.PLC_Input.pre.MainCdaPressure) check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "VentLane_Interlock";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_VentLane_Interlock[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((plc_interlock6 & (0x0001 << i)) > 0) // AlignFrontFWD_Interlock
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.pre.ForkDetect) check = true;
                                        break;
                                    case 1:
                                        if (chamber.Plc.PLC_Input.pre.TrayDetectIn || chamber.Plc.PLC_Input.pre.TrayDetectOut || chamber.Plc.PLC_Input.pre.TrayDetectWrong1 || chamber.Plc.PLC_Input.pre.TrayDetectWrong2)
                                            check = true;
                                        break;
                                    case 2:
                                        if (!chamber.Plc.PLC_Input.pre.ShutterDown || chamber.Plc.PLC_Input.pre.ShutterUp)
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.pre.AutoCalCylFwd || !chamber.Plc.PLC_Input.pre.AutoCalCylBwd)
                                            check = true;
                                        break;
                                    case 5:
                                        if (!chamber.Plc.PLC_Input.pre.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.pre.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 6:
                                        if (!chamber.Plc.PLC_Input.pre.EmsSw_Jig || !chamber.Plc.PLC_Input.pre.EmsSw_Power) check = true;
                                        break;
                                    case 7:
                                        if (!chamber.Plc.PLC_Input.pre.MainCdaPressure) check = true;
                                        break;
                                    case 8:
                                        if (!chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill) check = true;
                                        break;
                                    case 9:
                                        if ((int)Math.Truncate(chamber.Plc.PLC_Motor_Drive_Read_Value.ActualPosition) > 0)
                                            check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "AlignFrontFWD_Interlock";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_AlignFrontFWD_Interlock[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((plc_interlock7 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (!chamber.Plc.PLC_Input.pre.ShutterDown || chamber.Plc.PLC_Input.pre.ShutterUp)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.pre.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.pre.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if (!chamber.Plc.PLC_Input.pre.EmsSw_Jig || !chamber.Plc.PLC_Input.pre.EmsSw_Power) check = true;
                                        break;
                                    case 3:
                                        if (!chamber.Plc.PLC_Input.pre.MainCdaPressure) check = true;
                                        break;
                                    case 4:
                                        if (!chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill) check = true;
                                        break;
                                    case 5:
                                        if ((int)Math.Truncate(chamber.Plc.PLC_Motor_Drive_Read_Value.ActualPosition) > 0)
                                            check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "AlignFrontBWD_Interlock";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_AlignFrontBWD_Interlock[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((plc_interlock8 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.pre.ForkDetect) check = true;
                                        break;
                                    case 1:
                                        if (chamber.Plc.PLC_Input.pre.TrayDetectIn || chamber.Plc.PLC_Input.pre.TrayDetectOut || chamber.Plc.PLC_Input.pre.TrayDetectWrong1 || chamber.Plc.PLC_Input.pre.TrayDetectWrong2)
                                            check = true;
                                        break;
                                    case 2:
                                        if (!chamber.Plc.PLC_Input.pre.ShutterDown || chamber.Plc.PLC_Input.pre.ShutterUp)
                                            check = true;
                                        break;
                                    case 4:
                                        if (!chamber.Plc.PLC_Input.pre.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.pre.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 5:
                                        if (!chamber.Plc.PLC_Input.pre.EmsSw_Jig || !chamber.Plc.PLC_Input.pre.EmsSw_Power) check = true;
                                        break;
                                    case 6:
                                        if (!chamber.Plc.PLC_Input.pre.MainCdaPressure) check = true;
                                        break;
                                    case 7:
                                        if (!chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill) check = true;
                                        break;
                                    case 8:
                                        if ((int)Math.Truncate(chamber.Plc.PLC_Motor_Drive_Read_Value.ActualPosition) > 0)
                                            check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "CalibrationTray_CylinderFWD_Interlock";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_CalibrationTray_CylinderFWD_Interlock[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((plc_interlock9 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (!chamber.Plc.PLC_Input.pre.ShutterDown || chamber.Plc.PLC_Input.pre.ShutterUp)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.pre.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.pre.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if (!chamber.Plc.PLC_Input.pre.EmsSw_Jig || !chamber.Plc.PLC_Input.pre.EmsSw_Power) check = true;
                                        break;
                                    case 3:
                                        if (!chamber.Plc.PLC_Input.pre.MainCdaPressure) check = true;
                                        break;
                                    case 4:
                                        if (!chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill) check = true;
                                        break;
                                    case 5:
                                        if ((int)Math.Truncate(chamber.Plc.PLC_Motor_Drive_Read_Value.ActualPosition) > 0)
                                            check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "CalibrationTray_CylinderBWD_Interlock";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_CalibrationTray_CylinderBWD_Interlock[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((plc_interlock10 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (!chamber.Plc.PLC_Input.pre.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.pre.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.pre.EmsSw_Jig || !chamber.Plc.PLC_Input.pre.EmsSw_Power) check = true;
                                        break;
                                    case 2:
                                        if (!chamber.Plc.PLC_Input.pre.MainCdaPressure) check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.pre.TrayAlignCylFwd_Center1 || chamber.Plc.PLC_Input.pre.TrayAlignCylFwd_Center2 || chamber.Plc.PLC_Input.pre.TrayAlignCylFwd_Inlet1 || chamber.Plc.PLC_Input.pre.TrayAlignCylFwd_Inlet2 || chamber.Plc.PLC_Input.pre.TrayAlignCylFwd_Outlet)
                                            check = true;
                                        break;
                                    case 4:
                                        if (!chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill) check = true;
                                        break;
                                    case 5:
                                        if ((int)Math.Truncate(chamber.Plc.PLC_Motor_Drive_Read_Value.ActualPosition) > 0)
                                            check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "ShutterOpen_Interlock";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_ShutterOpen_Interlock[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((plc_interlock11 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.pre.ForkDetect) check = true;
                                        break;
                                    case 1:
                                        if (chamber.Plc.PLC_Input.pre.TrayDetectIn || chamber.Plc.PLC_Input.pre.TrayDetectOut || chamber.Plc.PLC_Input.pre.TrayDetectWrong1 || chamber.Plc.PLC_Input.pre.TrayDetectWrong2)
                                            check = true;
                                        break;
                                    case 2:
                                        if (!chamber.Plc.PLC_Input.pre.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.pre.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 3:
                                        if (!chamber.Plc.PLC_Input.pre.EmsSw_Jig || !chamber.Plc.PLC_Input.pre.EmsSw_Power) check = true;
                                        break;
                                    case 4:
                                        if (!chamber.Plc.PLC_Input.pre.MainCdaPressure) check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.pre.TrayAlignCylFwd_Center1 || chamber.Plc.PLC_Input.pre.TrayAlignCylFwd_Center2 || chamber.Plc.PLC_Input.pre.TrayAlignCylFwd_Inlet1 || chamber.Plc.PLC_Input.pre.TrayAlignCylFwd_Inlet2 || chamber.Plc.PLC_Input.pre.TrayAlignCylFwd_Outlet)
                                            check = true;
                                        break;
                                    case 6:
                                        if (!chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill) check = true;
                                        break;
                                    case 7:
                                        if ((int)Math.Truncate(chamber.Plc.PLC_Motor_Drive_Read_Value.ActualPosition) > 0)
                                            check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "ShutterClose_Interlock";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_ShutterClose_Interlock[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((plc_interlock12 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (!chamber.Plc.PLC_Input.pre.EmsSw_Jig || !chamber.Plc.PLC_Input.pre.EmsSw_Power) check = true;
                                        break;
                                    case 1:
                                        //Smoke alarm
                                        break;
                                    case 2:
                                        if (!chamber.Plc.PLC_Input.pre.MainCdaPressure) check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "MainVacuumOpen_Interlock";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_MainVacuumOpen_Interlock[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((plc_interlock13 & (0x0001 << i)) > 0)
                            {
                                dgvInterLockList.Rows.Add(1);
                                dgvInterLockList.Rows[CellIndex].Cells[0].Value = "MainVacuumClose_Interlock";
                                dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_MainVacuumClose_Interlock[i, 1];
                                dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                CellIndex++;
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((plc_interlock14 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Motor_Drive_Read_Bit.Ready) check = true;
                                        break;
                                    case 1:
                                        if ((chamber.Status.key_mode == KEY_MODE.REMOTE) || (chamber.Status.unit_mode == UNIT_MODE.PRODUCT) || (chamber.Status.unit_mode == UNIT_MODE.MANUAL))
                                            check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "SafetyDoor_Interlock";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_SafetyDoor_Interlock[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((plc_interlock15 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        //Jig Up/Down Motor (Drive) Upper Limit
                                        break;
                                    case 1:
                                        if (chamber.Plc.PLC_Input.pre.TrayAlignCylBwd_Center1 || chamber.Plc.PLC_Input.pre.TrayAlignCylBwd_Center2 || chamber.Plc.PLC_Input.pre.TrayAlignCylBwd_Inlet1 || chamber.Plc.PLC_Input.pre.TrayAlignCylBwd_Inlet2 || chamber.Plc.PLC_Input.pre.TrayAlignCylBwd_Outlet)
                                            check = true;
                                        break;
                                    case 2:
                                        if (!chamber.Plc.PLC_Input.pre.ShutterDown || chamber.Plc.PLC_Input.pre.ShutterUp)
                                            check = true;
                                        break;
                                    case 3:
                                        if (!chamber.Plc.PLC_Input.pre.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.pre.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 4:
                                        if (!chamber.Plc.PLC_Input.pre.EmsSw_Jig || !chamber.Plc.PLC_Input.pre.EmsSw_Power) check = true;
                                        break;
                                    case 5:
                                        //Smoke Alarm
                                        break;
                                    case 6:
                                        if (chamber.Plc.PLC_Motor_Drive_Read_Bit.Ready) check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "DriverUp_Interlock";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_DriverUp_Interlock[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((plc_interlock16 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        //Jig Up/Down Motor (Drive) Lower Limit 
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.pre.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.pre.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if (!chamber.Plc.PLC_Input.pre.EmsSw_Jig || !chamber.Plc.PLC_Input.pre.EmsSw_Power) check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Motor_Drive_Read_Bit.Ready) check = true;
                                        break;
                                    case 4:
                                        //Nozzle Vacuum Negative Pressure
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "DriverDown_Interlock";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_DriverDown_Interlock[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }
                    }
#endregion
                    break;
                case STATION.DMC:
#region DMC InterLock

                    if ((dmc_interlock1 > 0) || (dmc_interlock2 > 0) || (dmc_interlock3 > 0) || (dmc_interlock4 > 0) || (dmc_interlock5 > 0) || (dmc_interlock6 > 0) ||
                        (dmc_interlock7 > 0) || (dmc_interlock8 > 0) || (dmc_interlock9 > 0) || (dmc_interlock10 > 0) || (dmc_interlock11 > 0) || (dmc_interlock12 > 0) ||
                        (dmc_interlock13 > 0) || (dmc_interlock14 > 0) || (dmc_interlock15 > 0) || (dmc_interlock16 > 0) || (dmc_interlock17 > 0) || (dmc_interlock18 > 0) || (dmc_interlock19 > 0)
                        || (dmc_interlock20 > 0) || (dmc_interlock21 > 0) || (dmc_interlock22 > 0) || (dmc_interlock23 > 0) || (dmc_interlock24 > 0) || (dmc_interlock25 > 0) || (dmc_interlock26 > 0) || (dmc_interlock27 > 0)
                        || (dmc_interlock28 > 0) || (dmc_interlock29 > 0) || (dmc_interlock30 > 0) || (dmc_interlock31 > 0) || (dmc_interlock32 > 0) || (dmc_interlock33 > 0) || (dmc_interlock34 > 0) || (dmc_interlock35 > 0)
                        || (dmc_interlock36 > 0) || (dmc_interlock37 > 0))
                    {
                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock1 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.dmc.ForkDetect)
                                            check = true;
                                        break;
                                    case 1:
                                        if (chamber.Plc.PLC_Input.dmc.TrayDetectIn || chamber.Plc.PLC_Input.dmc.TrayDetectOut || chamber.Plc.PLC_Input.dmc.TrayDetectWrong1 || chamber.Plc.PLC_Input.dmc.TrayDetectWrong2)
                                            check = true;
                                        break;
                                    case 2:
                                        if (chamber.Plc.PLC_Input.dmc.ShutterUp && !chamber.Plc.PLC_Input.dmc.ShutterDown)
                                            check = true;
                                        break;
                                    case 3:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 4:
                                        if ((!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power))
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 6:
                                        if (!chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.LeakCheckNozzle_Down && !chamber.Plc.PLC_Input.dmc.LeakCheckNozzle_Up)
                                            check = true;
                                        break;
                                    case 8:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyZCylDown && !chamber.Plc.PLC_Input.dmc.SupplyZCylUp)
                                            check = true;
                                        break;
                                    case 9:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyYCylFwd && !chamber.Plc.PLC_Input.dmc.SupplyYCylBwd)
                                            check = true;
                                        break;
                                    case 10:
                                        if (chamber.Plc.PLC_Input.dmc.DrainYCylFwd && !chamber.Plc.PLC_Input.dmc.DrainYCylBwd)
                                            check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "AlignSideFWD_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_AlignSideFWD_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock2 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (!chamber.Plc.PLC_Input.dmc.ShutterDown || chamber.Plc.PLC_Input.dmc.ShutterUp)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if (!chamber.Plc.PLC_Input.dmc.ShutterDown || chamber.Plc.PLC_Input.dmc.ShutterUp)
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 4:
                                        if (!chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.LeakCheckNozzle_Down && !chamber.Plc.PLC_Input.dmc.LeakCheckNozzle_Up)
                                            check = true;
                                        break;
                                    case 6:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyZCylDown && !chamber.Plc.PLC_Input.dmc.SupplyZCylUp)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyYCylFwd && !chamber.Plc.PLC_Input.dmc.SupplyYCylBwd)
                                            check = true;
                                        break;
                                    case 8:
                                        if (chamber.Plc.PLC_Input.dmc.DrainYCylFwd && !chamber.Plc.PLC_Input.dmc.DrainYCylBwd)
                                            check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "AlignSideBWD_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_AlignSideBWD_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock3 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power)
                                            check = true;
                                        break;
                                    case 1:
                                        //if (chamber.Plc.PLC_Input.dmc.SmokeAlarm) 240903 Smoke 알람 아직 없음
                                        check = true;
                                        break;
                                    case 2:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 3:
                                        if (!chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill)
                                            check = true;
                                        break;
                                    case 4:
                                        if (chamber.Plc.PLC_Input.dmc.LeakCheckNozzle_Up && !chamber.Plc.PLC_Input.dmc.LeakCheckNozzle_Down)
                                            check = true;
                                        break;
                                }

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "VaccumLane_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_VaccumLane_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock4 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power)
                                            check = true;
                                        break;
                                    case 1:
                                        //if (chamber.Plc.PLC_Input.dmc.SmokeAlarm) 240903 Smoke 알람 아직 없음
                                        check = true;
                                        break;
                                    case 2:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 3:
                                        if (!chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill)
                                            check = true;
                                        break;
                                    case 4:
                                        if (chamber.Plc.PLC_Input.dmc.LeakCheckNozzle_Up && !chamber.Plc.PLC_Input.dmc.LeakCheckNozzle_Down)
                                            check = true;
                                        break;
                                }

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "VentLane_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_VentLane_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock5 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.dmc.ForkDetect)
                                            check = true;
                                        break;
                                    case 1:
                                        if (chamber.Plc.PLC_Input.dmc.TrayDetectIn || chamber.Plc.PLC_Input.dmc.TrayDetectOut || chamber.Plc.PLC_Input.dmc.TrayDetectWrong1 || chamber.Plc.PLC_Input.dmc.TrayDetectWrong2)
                                            check = true;
                                        break;
                                    case 2:
                                        if (chamber.Plc.PLC_Input.dmc.ShutterUp && !chamber.Plc.PLC_Input.dmc.ShutterDown)
                                            check = true;
                                        break;
                                    case 3:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 4:
                                        if (!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 6:
                                        if (!chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.LeakCheckNozzle_Down && !chamber.Plc.PLC_Input.dmc.LeakCheckNozzle_Up)
                                            check = true;
                                        break;
                                    case 8:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyZCylDown && !chamber.Plc.PLC_Input.dmc.SupplyZCylUp)
                                            check = true;
                                        break;
                                    case 9:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyYCylFwd && !chamber.Plc.PLC_Input.dmc.SupplyYCylBwd)
                                            check = true;
                                        break;
                                    case 10:
                                        if (chamber.Plc.PLC_Input.dmc.DrainYCylFwd && !chamber.Plc.PLC_Input.dmc.DrainYCylBwd)
                                            check = true;
                                        break;
                                }

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "AlignFrontFWD_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_AlignFrontFWD_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock6 & (0x0001 << i)) > 0) // AlignFrontFWD_Interlock
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.dmc.ShutterUp && !chamber.Plc.PLC_Input.dmc.ShutterDown)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if (!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power)
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 4:
                                        if (!chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.LeakCheckNozzle_Down && !chamber.Plc.PLC_Input.dmc.LeakCheckNozzle_Up)
                                            check = true;
                                        break;
                                    case 6:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyZCylDown && !chamber.Plc.PLC_Input.dmc.SupplyZCylUp)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyYCylFwd && !chamber.Plc.PLC_Input.dmc.SupplyYCylBwd)
                                            check = true;
                                        break;
                                    case 8:
                                        if (chamber.Plc.PLC_Input.dmc.DrainYCylFwd && !chamber.Plc.PLC_Input.dmc.DrainYCylBwd)
                                            check = true;
                                        break;
                                }


                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "AlignFrontBWD_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_AlignFrontBWD_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock7 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.dmc.ForkDetect)
                                            check = true;
                                        break;
                                    case 1:
                                        if (chamber.Plc.PLC_Input.dmc.TrayDetectIn || chamber.Plc.PLC_Input.dmc.TrayDetectOut || chamber.Plc.PLC_Input.dmc.TrayDetectWrong1 || chamber.Plc.PLC_Input.dmc.TrayDetectWrong2)
                                            check = true;
                                        break;
                                    case 2:
                                        if (chamber.Plc.PLC_Input.dmc.ShutterUp && !chamber.Plc.PLC_Input.dmc.ShutterDown)
                                            check = true;
                                        break;
                                    case 3:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 4:
                                        if (!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 6:
                                        if (!chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyZCylDown && !chamber.Plc.PLC_Input.dmc.SupplyZCylUp)
                                            check = true;
                                        break;
                                    case 8:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyYCylFwd && !chamber.Plc.PLC_Input.dmc.SupplyYCylBwd)
                                            check = true;
                                        break;
                                    case 9:
                                        if (chamber.Plc.PLC_Input.dmc.DrainYCylFwd && !chamber.Plc.PLC_Input.dmc.DrainYCylBwd)
                                            check = true;
                                        break;
                                }

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "LeakNozzleFwd_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_LeakNozzleFwd_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock8 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.dmc.ShutterUp && !chamber.Plc.PLC_Input.dmc.ShutterDown)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if (!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power)
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 4:
                                        if (!chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyZCylDown && !chamber.Plc.PLC_Input.dmc.SupplyZCylUp)
                                            check = true;
                                        break;
                                    case 6:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyYCylFwd && !chamber.Plc.PLC_Input.dmc.SupplyYCylBwd)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.DrainYCylFwd && !chamber.Plc.PLC_Input.dmc.DrainYCylBwd)
                                            check = true;
                                        break;
                                }

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "LeakNozzleBwd_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_LeakNozzleBwd_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock9 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power)
                                            check = true;
                                        break;
                                    case 2:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.dmc.TrayAlignCylFwd_Center1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylFwd_Center2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylFwd_Inlet1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylFwd_Inlet2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylFwd_Outlet)
                                            check = true;
                                        break;
                                    case 4:
                                        if (!chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.ServoTrayXaxisHome)
                                            check = true;
                                        break;
                                    case 6:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyZCylDown && !chamber.Plc.PLC_Input.dmc.SupplyZCylUp)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyYCylFwd && !chamber.Plc.PLC_Input.dmc.SupplyYCylBwd)
                                            check = true;
                                        break;
                                    case 8:
                                        if (chamber.Plc.PLC_Input.dmc.DrainYCylFwd && !chamber.Plc.PLC_Input.dmc.DrainYCylBwd)
                                            check = true;
                                        break;
                                }

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "ShutterOpen_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_ShutterOpen_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock10 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.dmc.ForkDetect)
                                            check = true;
                                        break;
                                    case 1:
                                        if (chamber.Plc.PLC_Input.dmc.TrayDetectIn || chamber.Plc.PLC_Input.dmc.TrayDetectOut || chamber.Plc.PLC_Input.dmc.TrayDetectWrong1 || chamber.Plc.PLC_Input.dmc.TrayDetectWrong2)
                                            check = true;
                                        break;
                                    case 2:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 3:
                                        if (!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power)
                                            check = true;
                                        break;
                                    case 4:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.TrayAlignCylFwd_Center1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylFwd_Center2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylFwd_Inlet1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylFwd_Inlet2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylFwd_Outlet)
                                            check = true;
                                        break;
                                    case 6:
                                        if (!chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.ServoTrayXaxisHome && chamber.Plc.PLC_Input.dmc.ServoTrayXaxisFls && chamber.Plc.PLC_Input.dmc.ServoTrayXaxisRls)
                                            check = true;
                                        break;
                                    case 8:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyZCylDown && !chamber.Plc.PLC_Input.dmc.SupplyZCylUp)
                                            check = true;
                                        break;
                                    case 9:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyYCylFwd && !chamber.Plc.PLC_Input.dmc.SupplyYCylBwd)
                                            check = true;
                                        break;
                                    case 10:
                                        if (chamber.Plc.PLC_Input.dmc.DrainYCylFwd && !chamber.Plc.PLC_Input.dmc.DrainYCylBwd)
                                            check = true;
                                        break;
                                }

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "ShutterClose_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_ShutterClose_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock11 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.dmc.ForkDetect)
                                            check = true;
                                        break;
                                    case 1:
                                        if (chamber.Plc.PLC_Input.dmc.TrayDetectIn || chamber.Plc.PLC_Input.dmc.TrayDetectOut || chamber.Plc.PLC_Input.dmc.TrayDetectWrong1 || chamber.Plc.PLC_Input.dmc.TrayDetectWrong2)
                                            check = true;
                                        break;
                                    case 2:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 3:
                                        if (!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power)
                                            check = true;
                                        break;
                                    case 4:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.TrayAlignCylFwd_Center1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylFwd_Center2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylFwd_Inlet1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylFwd_Inlet2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylFwd_Outlet)
                                            check = true;
                                        break;
                                    case 6:
                                        if (!chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.LeakCheckNozzle_Down && !chamber.Plc.PLC_Input.dmc.LeakCheckNozzle_Up)
                                            check = true;
                                        break;
                                }

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "MainVaccumOpen_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_MainVaccumOpen_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock12 & (0x0001 << i)) > 0)
                            {
                                bool check = false;

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "MainVaccumClose_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_MainVaccumClose_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock13 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Motor_Drive_Read_Bit.Ready)
                                            check = true;
                                        break;
                                    case 1:
                                        if ((chamber.Status.key_mode == KEY_MODE.REMOTE) || (chamber.Status.unit_mode == UNIT_MODE.PRODUCT) || (chamber.Status.unit_mode == UNIT_MODE.MANUAL))
                                            check = true;
                                        break;
                                }
                                dgvInterLockList.Rows.Add(1);
                                dgvInterLockList.Rows[CellIndex].Cells[0].Value = "SafetyDoor_Interlock_DMC";
                                dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_SafetyDoor_Interlock_DMC[i, 1];
                                dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                CellIndex++;
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock14 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (!chamber.Plc.PLC_Input.dmc.ServoTrayXaxisFls)
                                            check = true;
                                        break;
                                    case 1:
                                        if (chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Outlet)
                                            check = true;
                                        break;
                                    case 2:
                                        if (chamber.Plc.PLC_Input.dmc.ShutterUp && !chamber.Plc.PLC_Input.dmc.ShutterDown)
                                            check = true;
                                        break;
                                    case 3:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 4:
                                        if (!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power)
                                            check = true;
                                        break;
                                    case 5:
                                        //if (chamber.Plc.PLC_Input.dmc.SmokeAlarm) 240903 Smoke 알람 아직 없음
                                        break;
                                    case 6:
                                        if (chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.LeakCheckNozzle_Up && !chamber.Plc.PLC_Input.dmc.LeakCheckNozzle_Down)
                                            check = true;
                                        break;
                                    case 8:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyZCylDown && !chamber.Plc.PLC_Input.dmc.SupplyZCylUp)
                                            check = true;
                                        break;
                                    case 9:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyYCylFwd && !chamber.Plc.PLC_Input.dmc.SupplyYCylBwd)
                                            check = true;
                                        break;
                                    case 10:
                                        if (chamber.Plc.PLC_Input.dmc.DrainYCylFwd && !chamber.Plc.PLC_Input.dmc.DrainYCylBwd)
                                            check = true;
                                        break;
                                }

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "DriverFwd_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_DriverFwd_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock15 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (!chamber.Plc.PLC_Input.dmc.ServoTrayXaxisRls)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if (!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power)
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill)
                                            check = true;
                                        break;
                                    case 4:
                                        if (chamber.Plc.DMC_Feedback_Data.VacuumLane1_Feedback >= 1)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.LeakCheckNozzle_Up && !chamber.Plc.PLC_Input.dmc.LeakCheckNozzle_Down)
                                            check = true;
                                        break;
                                    case 6:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyZCylDown && !chamber.Plc.PLC_Input.dmc.SupplyZCylUp)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyYCylFwd && !chamber.Plc.PLC_Input.dmc.SupplyYCylBwd)
                                            check = true;
                                        break;
                                    case 8:
                                        if (chamber.Plc.PLC_Input.dmc.DrainYCylFwd && !chamber.Plc.PLC_Input.dmc.DrainYCylBwd)
                                            check = true;
                                        break;
                                }

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "DriverBwd_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_DriverBwd_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock16 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.dmc.ShutterUp && !chamber.Plc.PLC_Input.dmc.ShutterDown)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if (!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power)
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 4:
                                        if (chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Outlet)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.ServoTrayXaxisHome)
                                            check = true;
                                        break;
                                    case 6:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyYCylFwd && !chamber.Plc.PLC_Input.dmc.SupplyYCylBwd)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.DrainYCylFwd && !chamber.Plc.PLC_Input.dmc.DrainYCylBwd)
                                            check = true;
                                        break;
                                }

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "ZPipeFwd_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_ZPipeFwd_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock17 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.dmc.ShutterUp && !chamber.Plc.PLC_Input.dmc.ShutterDown)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if ((!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power))
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 4:
                                        if (chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Outlet)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.ServoTrayXaxisHome)
                                            check = true;
                                        break;
                                    case 6:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyYCylFwd && !chamber.Plc.PLC_Input.dmc.SupplyYCylBwd)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.DrainYCylFwd && !chamber.Plc.PLC_Input.dmc.DrainYCylBwd)
                                            check = true;
                                        break;
                                }

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "ZPipeBwd_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_ZPipeBwd_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock18 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.dmc.ShutterUp && !chamber.Plc.PLC_Input.dmc.ShutterDown)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if ((!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power))
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 4:
                                        if (chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Outlet)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.ServoTrayXaxisHome)
                                            check = true;
                                        break;
                                    case 6:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyYCylBwd && !chamber.Plc.PLC_Input.dmc.SupplyYCylFwd)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.DrainYCylFwd && !chamber.Plc.PLC_Input.dmc.DrainYCylBwd)
                                            check = true;
                                        break;
                                    case 8:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyMainValve_Open && !chamber.Plc.PLC_Input.dmc.SupplyMainValve_Close)
                                            check = true;
                                        break;
                                    case 9:
                                        if (chamber.Plc.PLC_Input.dmc.DrainN2Valve_Open && chamber.Plc.PLC_Input.dmc.DrainVentValve_Open && !chamber.Plc.PLC_Input.dmc.DrainN2Valve_Close && !chamber.Plc.PLC_Input.dmc.DrainVentValve_Close)
                                            check = true;
                                        break;
                                }

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "SupplyFWD_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_SupplyFWD_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock19 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.dmc.ShutterUp && !chamber.Plc.PLC_Input.dmc.ShutterDown)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if ((!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power))
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 4:
                                        if (chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Outlet)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.ServoTrayXaxisHome)
                                            check = true;
                                        break;
                                    case 6:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyZCylDown && !chamber.Plc.PLC_Input.dmc.SupplyZCylUp)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.DrainYCylFwd && !chamber.Plc.PLC_Input.dmc.DrainYCylBwd)
                                            check = true;
                                        break;
                                    case 8:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyMainValve_Open && !chamber.Plc.PLC_Input.dmc.SupplyMainValve_Close)
                                            check = true;
                                        break;
                                    case 9:
                                        if (chamber.Plc.PLC_Input.dmc.DrainN2Valve_Open && chamber.Plc.PLC_Input.dmc.DrainVentValve_Open && !chamber.Plc.PLC_Input.dmc.DrainN2Valve_Close && !chamber.Plc.PLC_Input.dmc.DrainVentValve_Close)
                                            check = true;
                                        break;
                                }

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "SupplyBWD_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_SupplyBWD_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock20 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.dmc.ShutterUp && !chamber.Plc.PLC_Input.dmc.ShutterDown)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if ((!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power))
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 4:
                                        if (chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Outlet)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.ServoTrayXaxisHome)
                                            check = true;
                                        break;
                                    case 6:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyZCylUp && !chamber.Plc.PLC_Input.dmc.SupplyZCylDown)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyYCylFwd && !chamber.Plc.PLC_Input.dmc.SupplyYCylBwd)
                                            check = true;
                                        break;
                                    case 8:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyMainValve_Open && !chamber.Plc.PLC_Input.dmc.SupplyMainValve_Close)
                                            check = true;
                                        break;
                                    case 9:
                                        if (chamber.Plc.PLC_Input.dmc.DrainN2Valve_Open && chamber.Plc.PLC_Input.dmc.DrainVentValve_Open && !chamber.Plc.PLC_Input.dmc.DrainN2Valve_Close && !chamber.Plc.PLC_Input.dmc.DrainVentValve_Close)
                                            check = true;
                                        break;
                                }

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "DrainYFwd_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_DrainYFwd_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock21 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.dmc.ShutterUp && !chamber.Plc.PLC_Input.dmc.ShutterDown)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if ((!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power))
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 4:
                                        if (chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Outlet)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.ServoTrayXaxisHome)
                                            check = true;
                                        break;
                                    case 6:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyZCylUp && !chamber.Plc.PLC_Input.dmc.SupplyZCylDown)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyYCylFwd && !chamber.Plc.PLC_Input.dmc.SupplyYCylBwd)
                                            check = true;
                                        break;
                                    case 8:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyMainValve_Open && !chamber.Plc.PLC_Input.dmc.SupplyMainValve_Close)
                                            check = true;
                                        break;
                                    case 9:
                                        if (chamber.Plc.PLC_Input.dmc.DrainN2Valve_Open && chamber.Plc.PLC_Input.dmc.DrainVentValve_Open && !chamber.Plc.PLC_Input.dmc.DrainN2Valve_Close && !chamber.Plc.PLC_Input.dmc.DrainVentValve_Close)
                                            check = true;
                                        break;
                                }

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "DrainYBwd_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_DrainYBwd_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock22 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.dmc.ShutterUp && !chamber.Plc.PLC_Input.dmc.ShutterDown)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if ((!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power))
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 4:
                                        if (chamber.Plc.PLC_Input.dmc.ServoTrayXaxisHome)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Outlet)
                                            check = true;
                                        break;
                                    case 6:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyYCylFwd || chamber.Plc.PLC_Input.dmc.SupplyZCylUp)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.DrainYCylBwd && !chamber.Plc.PLC_Input.dmc.DrainYCylFwd)
                                            check = true;
                                        break;
                                    case 8:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyMainValve_Open && !chamber.Plc.PLC_Input.dmc.SupplyMainValve_Close)
                                            check = true;
                                        break;
                                    case 9:
                                        if (chamber.Plc.PLC_Input.dmc.DrainVentValve_Open && !chamber.Plc.PLC_Input.dmc.DrainVentValve_Close)
                                            check = true;
                                        break;
                                    case 10:
                                        if (chamber.Plc.PLC_Input.dmc.DrainN2Valve_Open && !chamber.Plc.PLC_Input.dmc.DrainN2Valve_Close)
                                            check = true;
                                        break;
                                    case 11:
                                        if (chamber.Plc.PLC_Input.dmc.DrainOutCyl_Open && !chamber.Plc.PLC_Input.dmc.DrainOutCyl_Close)
                                            check = true;
                                        break;
                                }

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "TrayAutoCouplerN2ValveOpen_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_TrayAutoCouplerN2ValveOpen_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock23 & (0x0001 << i)) > 0)
                            {
                                bool check = false;

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "TrayAutoCouplerN2ValveClose_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_TrayAutoCouplerN2ValveClose_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock24 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.dmc.ShutterUp && !chamber.Plc.PLC_Input.dmc.ShutterDown)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if ((!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power))
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 4:
                                        if (chamber.Plc.PLC_Input.dmc.ServoTrayXaxisHome)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyZCylUp && !chamber.Plc.PLC_Input.dmc.SupplyZCylDown)
                                            check = true;
                                        break;
                                    case 6:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyYCylFwd && !chamber.Plc.PLC_Input.dmc.SupplyYCylBwd)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyN2Vent_Open && !chamber.Plc.PLC_Input.dmc.SupplyN2Vent_Close)
                                            check = true;
                                        break;
                                    case 8:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyTrayCyl_Open && !chamber.Plc.PLC_Input.dmc.SupplyTrayCyl_Close)
                                            check = true;
                                        break;
                                    case 9:
                                        if (chamber.Plc.PLC_Input.dmc.DrainN2Valve_Open || chamber.Plc.PLC_Input.dmc.DrainOutCyl_Open || chamber.Plc.PLC_Input.dmc.DrainVentValve_Open)
                                            check = true;
                                        break;
                                }

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "SupplyMainValveOpen_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_SupplyMainValveOpen_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock25 & (0x0001 << i)) > 0)
                            {
                                bool check = false;

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "SupplyMainValveClose_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_SupplyMainValveClose_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock26 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.dmc.ShutterUp && !chamber.Plc.PLC_Input.dmc.ShutterDown)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if ((!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power))
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 4:
                                        if (chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Outlet)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.ServoTrayXaxisHome)
                                            check = true;
                                        break;
                                    case 6:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyZCylUp && !chamber.Plc.PLC_Input.dmc.SupplyZCylDown)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyYCylFwd && !chamber.Plc.PLC_Input.dmc.SupplyYCylBwd)
                                            check = true;
                                        break;
                                    case 8:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyMainValve_Open && !chamber.Plc.PLC_Input.dmc.SupplyMainValve_Close)
                                            check = true;
                                        break;
                                    case 9:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyTrayCyl_Open && !chamber.Plc.PLC_Input.dmc.SupplyTrayCyl_Close)
                                            check = true;
                                        break;
                                    case 10:
                                        if (chamber.Plc.PLC_Input.dmc.DrainN2Valve_Open || chamber.Plc.PLC_Input.dmc.DrainOutCyl_Open || chamber.Plc.PLC_Input.dmc.DrainVentValve_Open)
                                            check = true;
                                        break;
                                }

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "SupplyVentValveOpen_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_SupplyVentValveOpen_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock27 & (0x0001 << i)) > 0)
                            {
                                bool check = false;

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "SupplyVentValveClose_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_SupplyVentValveClose_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock28 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.dmc.ShutterUp && !chamber.Plc.PLC_Input.dmc.ShutterDown)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if ((!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power))
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 4:
                                        if (chamber.Plc.PLC_Input.dmc.ServoTrayXaxisHome)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyMainValve_Open && !chamber.Plc.PLC_Input.dmc.SupplyMainValve_Close)
                                            check = true;
                                        break;
                                    case 6:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyN2Vent_Open || chamber.Plc.PLC_Input.dmc.SupplyMainVent_Open)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.DrainN2Valve_Open || chamber.Plc.PLC_Input.dmc.DrainOutCyl_Open || chamber.Plc.PLC_Input.dmc.DrainVentValve_Open)
                                            check = true;
                                        break;
                                }

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "SupplyN2ValveOpen_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_SupplyN2ValveOpen_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock29 & (0x0001 << i)) > 0)
                            {
                                bool check = false;

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "SupplyN2ValveClose_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_SupplyN2ValveClose_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock30 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.dmc.ShutterUp && !chamber.Plc.PLC_Input.dmc.ShutterDown)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if ((!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power))
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 4:
                                        if (chamber.Plc.PLC_Input.dmc.ServoTrayXaxisHome)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Outlet)
                                            check = true;
                                        break;
                                    case 6:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyYCylBwd || chamber.Plc.PLC_Input.dmc.SupplyZCylDown)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.DrainYCylFwd && !chamber.Plc.PLC_Input.dmc.DrainYCylBwd)
                                            check = true;
                                        break;
                                    case 8:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyMainValve_Open && !chamber.Plc.PLC_Input.dmc.SupplyMainValve_Close)
                                            check = true;
                                        break;
                                    case 9:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyMainVent_Open)
                                            check = true;
                                        break;
                                    case 10:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyN2Vent_Close)
                                            check = true;
                                        break;
                                    case 11:
                                        if (chamber.Plc.PLC_Input.dmc.DrainN2Valve_Open || chamber.Plc.PLC_Input.dmc.DrainOutCyl_Open || chamber.Plc.PLC_Input.dmc.DrainVentValve_Open)
                                            check = true;
                                        break;
                                }

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "SupplyTrayValveOpen_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_SupplyTrayValveOpen_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock31 & (0x0001 << i)) > 0)
                            {
                                bool check = false;

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "SupplyTrayValveClose_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_SupplyTrayValveClose_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock32 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.dmc.ShutterUp && !chamber.Plc.PLC_Input.dmc.ShutterDown)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if ((!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power))
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 4:
                                        if (chamber.Plc.PLC_Input.dmc.ServoTrayXaxisHome)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Outlet)
                                            check = true;
                                        break;
                                    case 6:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyYCylFwd || chamber.Plc.PLC_Input.dmc.SupplyZCylUp)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.DrainYCylBwd && !chamber.Plc.PLC_Input.dmc.DrainYCylFwd)
                                            check = true;
                                        break;
                                    case 8:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyMainValve_Open && !chamber.Plc.PLC_Input.dmc.SupplyMainValve_Close)
                                            check = true;
                                        break;
                                    case 9:
                                        if (!chamber.Plc.PLC_Input.dmc.TrayAutoCouplerN2Valve_Open)
                                            check = true;
                                        break;
                                    case 10:
                                        if (chamber.Plc.PLC_Input.dmc.DrainN2Valve_Open && !chamber.Plc.PLC_Input.dmc.DrainN2Valve_Close)
                                            check = true;
                                        break;
                                    case 11:
                                        //if (chamber.Plc.PLC_Input.dmc.DrainOutCyl_Open)       // 240903 Drain Tray Cylinder Open - ? input list에 traycyl 없음
                                        check = true;
                                        break;
                                }

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "DrainVentValveOpen_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_DrainVentValveOpen_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock33 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "DrainVentValveClose_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_DrainVentValveClose_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock34 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.dmc.ShutterUp && !chamber.Plc.PLC_Input.dmc.ShutterDown)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if ((!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power))
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 4:
                                        if (chamber.Plc.PLC_Input.dmc.ServoTrayXaxisHome)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Outlet)
                                            check = true;
                                        break;
                                    case 6:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyYCylFwd || chamber.Plc.PLC_Input.dmc.SupplyZCylUp)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.DrainYCylFwd && !chamber.Plc.PLC_Input.dmc.DrainYCylBwd)
                                            check = true;
                                        break;
                                    case 8:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyMainValve_Open && !chamber.Plc.PLC_Input.dmc.SupplyMainValve_Close)
                                            check = true;
                                        break;
                                    case 9:
                                        if (!chamber.Plc.PLC_Input.dmc.DrainVentValve_Open)
                                            check = true;
                                        break;
                                    case 10:
                                        if (chamber.Plc.PLC_Input.dmc.DrainOutCyl_Open && !chamber.Plc.PLC_Input.dmc.DrainOutCyl_Close)
                                            check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "DrainN2ValveOpen_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_DrainN2ValveOpen_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock35 & (0x0001 << i)) > 0)
                            {
                                bool check = false;

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "DrainN2ValveClose_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_DrainN2ValveClose_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock36 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (1)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.dmc.ShutterUp && !chamber.Plc.PLC_Input.dmc.ShutterDown)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.dmc.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.dmc.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if ((!chamber.Plc.PLC_Input.dmc.EmsSw_Jig || !chamber.Plc.PLC_Input.dmc.EmsSw_Power))
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.dmc.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 4:
                                        if (chamber.Plc.PLC_Input.dmc.ServoTrayXaxisHome)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Center2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet1 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Inlet2 || chamber.Plc.PLC_Input.dmc.TrayAlignCylBwd_Outlet)
                                            check = true;
                                        break;
                                    case 6:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyYCylFwd || chamber.Plc.PLC_Input.dmc.SupplyZCylUp)
                                            check = true;
                                        break;
                                    case 7:
                                        if (chamber.Plc.PLC_Input.dmc.DrainYCylFwd && !chamber.Plc.PLC_Input.dmc.DrainYCylBwd)
                                            check = true;
                                        break;
                                    case 8:
                                        if (chamber.Plc.PLC_Input.dmc.SupplyMainValve_Open && !chamber.Plc.PLC_Input.dmc.SupplyMainValve_Close)
                                            check = true;
                                        break;
                                    case 9:
                                        if (chamber.Plc.PLC_Input.dmc.TrayAutoCouplerN2Valve_Open && !chamber.Plc.PLC_Input.dmc.TrayAutoCouplerN2Valve_Close)
                                            check = true;
                                        break;
                                    case 10:
                                        if (chamber.Plc.PLC_Input.dmc.DrainVentValve_Open && !chamber.Plc.PLC_Input.dmc.DrainVentValve_Close)
                                            check = true;
                                        break;
                                    case 11:
                                        if (!chamber.Plc.PLC_Input.dmc.DrainN2Valve_Open)
                                            check = true;
                                        break;
                                }

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "DrainOutValveOpen_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_DrainOutValveOpen_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock37 & (0x0001 << i)) > 0)
                            {
                                bool check = false;

                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "DrainOutValveClose_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_DrainOutValveClose_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }
                    }
#endregion
                    break;
                case STATION.Manual:
#region Manual_Port InterLock
                    if ((manu_interlock1 > 0) || (manu_interlock2 > 0) || (manu_interlock3 > 0) || (manu_interlock4 > 0) || (manu_interlock5 > 0) || (manu_interlock6 > 0) ||
                        (manu_interlock7 > 0) || (manu_interlock8 > 0) || (manu_interlock9 > 0))
                    {
                        for (int i = 0; i < 16; i++)
                        {
                            if ((manu_interlock1 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.manu.ForkDetect)
                                            check = true;
                                        break;
                                    case 1:
                                        if (chamber.Plc.PLC_Input.manu.TrayDetectIn || chamber.Plc.PLC_Input.manu.TrayDetectOut || chamber.Plc.PLC_Input.manu.TrayDetectWrong1 || chamber.Plc.PLC_Input.manu.TrayDetectWrong2)
                                            check = true;
                                        break;
                                    case 2:
                                        if (chamber.Plc.PLC_Input.manu.ShutterUp && !chamber.Plc.PLC_Input.manu.ShutterDown)
                                            check = true;
                                        break;
                                    case 3:
                                        if (!chamber.Plc.PLC_Input.manu.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.manu.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 4:
                                        if ((!chamber.Plc.PLC_Input.manu.EmsSw_Jig || !chamber.Plc.PLC_Input.manu.EmsSw_Power))
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.manu.MainCdaPressure)
                                            check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "AlignSideFWD_Interlock_Manu";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_AlignSideFWD_Manu[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((manu_interlock2 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.manu.ShutterUp && !chamber.Plc.PLC_Input.manu.ShutterDown)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.manu.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.manu.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if ((!chamber.Plc.PLC_Input.manu.EmsSw_Jig || !chamber.Plc.PLC_Input.manu.EmsSw_Power))
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.manu.MainCdaPressure)
                                            check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "AlignSideBWD_Interlock_Manu";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_AlignSideBWD_Manu[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((manu_interlock3 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.manu.ForkDetect)
                                            check = true;
                                        break;
                                    case 1:
                                        if (chamber.Plc.PLC_Input.manu.TrayDetectIn || chamber.Plc.PLC_Input.manu.TrayDetectOut || chamber.Plc.PLC_Input.manu.TrayDetectWrong1 || chamber.Plc.PLC_Input.manu.TrayDetectWrong2)
                                            check = true;
                                        break;
                                    case 2:
                                        if (chamber.Plc.PLC_Input.manu.ShutterUp && !chamber.Plc.PLC_Input.manu.ShutterDown)
                                            check = true;
                                        break;
                                    case 3:
                                        if (!chamber.Plc.PLC_Input.manu.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.manu.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 4:
                                        if ((!chamber.Plc.PLC_Input.manu.EmsSw_Jig || !chamber.Plc.PLC_Input.manu.EmsSw_Power))
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.manu.MainCdaPressure)
                                            check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "AlignFrontFWD_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_AlignFrontFWD_Manu[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((manu_interlock4 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.manu.ShutterUp && !chamber.Plc.PLC_Input.manu.ShutterDown)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.manu.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.manu.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if ((!chamber.Plc.PLC_Input.manu.EmsSw_Jig || !chamber.Plc.PLC_Input.manu.EmsSw_Power))
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.manu.MainCdaPressure)
                                            check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "AlignFrontBWD_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_AlignFrontBWD_Manu[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((manu_interlock5 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.manu.ForkDetect)
                                            check = true;
                                        break;
                                    case 1:
                                        if (chamber.Plc.PLC_Input.manu.TrayDetectIn || chamber.Plc.PLC_Input.manu.TrayDetectOut || chamber.Plc.PLC_Input.manu.TrayDetectWrong1 || chamber.Plc.PLC_Input.manu.TrayDetectWrong2)
                                            check = true;
                                        break;
                                    case 2:
                                        if (chamber.Plc.PLC_Input.manu.ShutterUp && !chamber.Plc.PLC_Input.manu.ShutterDown)
                                            check = true;
                                        break;
                                    case 3:
                                        if (!chamber.Plc.PLC_Input.manu.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.manu.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 4:
                                        if ((!chamber.Plc.PLC_Input.manu.EmsSw_Jig || !chamber.Plc.PLC_Input.manu.EmsSw_Power))
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.manu.MainCdaPressure)
                                            check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "TrayShiftFWD_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_TrayShiftFWD_Manu[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((manu_interlock6 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.manu.ShutterUp && !chamber.Plc.PLC_Input.manu.ShutterDown)
                                            check = true;
                                        break;
                                    case 1:
                                        if (!chamber.Plc.PLC_Input.manu.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.manu.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 2:
                                        if ((!chamber.Plc.PLC_Input.manu.EmsSw_Jig || !chamber.Plc.PLC_Input.manu.EmsSw_Power))
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.manu.MainCdaPressure)
                                            check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "TrayShiftBWD_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_TrayShiftBWD_Manu[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((manu_interlock7 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (!chamber.Plc.PLC_Input.manu.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.manu.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 1:
                                        if ((!chamber.Plc.PLC_Input.manu.EmsSw_Jig || !chamber.Plc.PLC_Input.manu.EmsSw_Power))
                                            check = true;
                                        break;
                                    case 2:
                                        if (chamber.Plc.PLC_Input.manu.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 3:
                                        if (chamber.Plc.PLC_Input.manu.TrayAlignCylFwd_Center1 || chamber.Plc.PLC_Input.manu.TrayAlignCylFwd_Center2 || chamber.Plc.PLC_Input.manu.TrayAlignCylFwd_Inlet1 || chamber.Plc.PLC_Input.manu.TrayAlignCylFwd_Inlet2 || chamber.Plc.PLC_Input.manu.TrayAlignCylFwd_Outlet)
                                            check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "ShutterOpen_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_ShutterOpen_Manu[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((manu_interlock8 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.manu.ForkDetect)
                                            check = true;
                                        break;
                                    case 1:
                                        if (chamber.Plc.PLC_Input.manu.TrayDetectIn || chamber.Plc.PLC_Input.manu.TrayDetectOut || chamber.Plc.PLC_Input.manu.TrayDetectWrong1 || chamber.Plc.PLC_Input.manu.TrayDetectWrong2)
                                            check = true;
                                        break;
                                    case 2:
                                        if (!chamber.Plc.PLC_Input.manu.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.manu.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 3:
                                        if ((!chamber.Plc.PLC_Input.manu.EmsSw_Jig || !chamber.Plc.PLC_Input.manu.EmsSw_Power))
                                            check = true;
                                        break;
                                    case 4:
                                        if (chamber.Plc.PLC_Input.manu.MainCdaPressure)
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.manu.TrayAlignCylFwd_Center1 || chamber.Plc.PLC_Input.manu.TrayAlignCylFwd_Center2 || chamber.Plc.PLC_Input.manu.TrayAlignCylFwd_Inlet1 || chamber.Plc.PLC_Input.manu.TrayAlignCylFwd_Inlet2 || chamber.Plc.PLC_Input.manu.TrayAlignCylFwd_Outlet)
                                            check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "ShutterClose_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_ShutterClose_Manu[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((manu_interlock9 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if ((chamber.Status.key_mode == KEY_MODE.REMOTE) || (chamber.Status.unit_mode == UNIT_MODE.PRODUCT) || (chamber.Status.unit_mode == UNIT_MODE.MANUAL))
                                            check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "SafetyDoor_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_SafetyDoor_Manu[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }

                        for (int i = 0; i < 16; i++)
                        {
                            if ((dmc_interlock37 & (0x0001 << i)) > 0)
                            {
                                bool check = false;
                                switch (i)
                                {
                                    case 0:
                                        if (chamber.Plc.PLC_Input.manu.ForkDetect)
                                            check = true;
                                        break;
                                    case 1:
                                        if (chamber.Plc.PLC_Input.manu.TrayDetectIn || chamber.Plc.PLC_Input.manu.TrayDetectOut || chamber.Plc.PLC_Input.manu.TrayDetectWrong1 || chamber.Plc.PLC_Input.manu.TrayDetectWrong2)
                                            check = true;
                                        break;
                                    case 2:
                                        if (chamber.Plc.PLC_Input.manu.ShutterUp && !chamber.Plc.PLC_Input.manu.ShutterDown)
                                            check = true;
                                        break;
                                    case 3:
                                        if (!chamber.Plc.PLC_Input.manu.SafetyDoorLockCenter || !chamber.Plc.PLC_Input.manu.SafetyDoorLockSide)
                                            check = true;
                                        break;
                                    case 4:
                                        if ((!chamber.Plc.PLC_Input.manu.EmsSw_Jig || !chamber.Plc.PLC_Input.manu.EmsSw_Power))
                                            check = true;
                                        break;
                                    case 5:
                                        if (chamber.Plc.PLC_Input.manu.MainCdaPressure)
                                            check = true;
                                        break;
                                }
                                if (check)
                                {
                                    dgvInterLockList.Rows.Add(1);
                                    dgvInterLockList.Rows[CellIndex].Cells[0].Value = "DrainOutValveClose_Interlock_DMC";
                                    dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PLC";
                                    dgvInterLockList.Rows[CellIndex].Cells[2].Value = PLC_INTERLOCK_DrainOutValveClose_Interlock_DMC[i, 1];
                                    dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                                    CellIndex++;
                                }
                            }
                        }
                    }

#endregion
                    break;

            }
#region PCS InterLock

                for (int j = 0; j < process_interlock.Length; j++)
            {
                GlobalClass.INTERLOCK_PACK_PCS.TryGetValue((int)process_interlock[j], out (string des, string trou) unit);
                dgvInterLockList.Rows.Add(1);
                dgvInterLockList.Rows[CellIndex].Cells[0].Value = (FA3_INTERLOCK_NAME)Enum.ToObject(typeof(FA3_INTERLOCK_NAME), (int)process_interlock[j]);
                dgvInterLockList.Rows[CellIndex].Cells[1].Value = "PCS";
                dgvInterLockList.Rows[CellIndex].Cells[2].Value = unit.des;
                dgvInterLockList.Rows[CellIndex].Cells[3].Value = unit.trou;
                dgvInterLockList.Rows[CellIndex].HeaderCell.Value = (CellIndex + 1).ToString();
                CellIndex++;
            }
            #endregion

            UpdateControlTexts(this.Controls, SettingInfoClass.LANG);
        }

        private void UpdateControlTexts(Control.ControlCollection controls, string culture)
        {
            foreach (Control control in controls)
            {
                if (control is Button || control is Label || control is CheckBox || control is RadioButton || control is BCCustomControls.BCControls.BCToggleButton)
                {
                    if (control is BCCustomControls.BCControls.BCToggleButton)
                    {
                        string key1 = control.Name + "On";
                        string key2 = control.Name + "Off";
                        //control.Text = ResourceManagerHelper.GetString(key, culture);
                        string text1 = ResourceManagerHelper.GetString(key1, culture);
                        string text2 = ResourceManagerHelper.GetString(key2, culture);
                        if (text1 != null) ((BCCustomControls.BCControls.BCToggleButton)control).OnText = text1;
                        if (text2 != null) ((BCCustomControls.BCControls.BCToggleButton)control).OffText = text2;
                    }
                    else
                    {
                        string key = control.Name;
                        //control.Text = ResourceManagerHelper.GetString(key, culture);
                        string text = ResourceManagerHelper.GetString(key, culture);
                        if (text != null) control.Text = text;
                    }
                }

                if (control.Controls.Count > 0)
                {
                    UpdateControlTexts(control.Controls, culture);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            Close();
        }


        private void frmPLCInterLock_Load(object sender, EventArgs e)
        {
            dgvInterLockList.CellPainting += dgvInterLockList_CellPainting;     // 셀 그릴 때
            dgvInterLockList.CellFormatting += dgvInterLockList_CellFormatting; // text 쓸 때
        }

        private void dgvInterLockList_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            e.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.None;
            if (e.RowIndex < 1 || e.ColumnIndex < 0)
            {
                e.AdvancedBorderStyle.Top = dgvInterLockList.AdvancedCellBorderStyle.Top;
                return;
            }

            if (!IsDrawTopBorder(e.ColumnIndex, e.RowIndex))
            {
                e.AdvancedBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
            }
            else
            {
                e.AdvancedBorderStyle.Top = dgvInterLockList.AdvancedCellBorderStyle.Top;
            }
        }

        private void dgvInterLockList_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex >= 1) 
                return;
            if (!IsDrawTopBorder(e.ColumnIndex, e.RowIndex))
            {
                e.Value = "";
                e.FormattingApplied = true;
            }
        }
        // 그리드 위쪽 선을 그릴지?
        // 현재 칸이 null이거나 위쪽 셀과 같으면 그리지 않는다.
        private bool IsDrawTopBorder(int column, int row)
        {
            // 첫번째 row는 무조건 그린다.
            if (row == 0)
                return true;

            // 원래는 두번째 column 까지만 체크(나머진 모두 그린다)
            if (column >= 1)    // 세번째로만 바꿈 20240719
                return true;


            // 사용자 추가 허용인 경우 마지막줄은 추가용 빈킨다.
            if (dgvInterLockList.AllowUserToAddRows)
            {
                if (row == dgvInterLockList.Rows.Count - 1)
                    return true;
            }

            // 현재 column만 비교하지 않고 이전 column까지 비교해서
            // 모두 같으면 안그린다.

            // 상위 한가지라도 다르면 그린다.
            for (int col = 0; col <= column; ++col)
            {
                // 현재셀
                DataGridViewCell cell1 = dgvInterLockList[col, row];

                // 위쪽셀
                DataGridViewCell cell2 = dgvInterLockList[col, row - 1];
                if (cell1.Value == null || cell2.Value == null)
                {
                    return false;
                }

                string str1 = cell1.Value.ToString();
                string str2 = cell2.Value.ToString();

                // 현재셀이 null ("") 이면 이전셀과 같은 것으로 판단
                if (str1 == null || str1 == "")
                    continue;

                // 이전셀과 비교해서 다르면 찍어야함
                if (str1 != str2)
                    return true;

            }

            return false;
        }
    }
}
