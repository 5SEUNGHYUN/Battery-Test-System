using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.userclass
{
    public class EnumClass
    {
        public enum OPERATION_SEQUENCE
        {
            NONE = 0,
            FMS_TRAY_INPUT_REQ,
            TRAY_IN_CHECK,
            SHUTTER_CLOSE_CHECK,
            DOOR_CLOSE_CHECK,
            VENT_OPEN,
            VENT_OPEN_CHECK,
            VACUUM_MAIN_OPEN,
            VACUUM_MAIN_OPEN_CHECK,
            VACUUM_ALL_LANE_OPEN,
            VACUUM_ALL_LANE_OPEN_CHECK,
            DETECT_WRONG_CHECK,
            ALIGN_SIDE_FW,
            ALIGN_SIDE_FW_CHECK,
            ALIGN_SIDE_BW,
            ALIGN_SIDE_BW_CHECK,
            ALIGN_CENTER_FW,
            ALIGN_CENTER_FW_CHECK,
            ALIGN_CAL_FW,
            ALIGN_CAL_FW_CHECK,
            ALIGN_CAL_POWER_ON,
            ALIGN_CENTER_BW,
            ALIGN_CENTER_BW_CHECK,
            ALIGN_CAL_BW,
            ALIGN_CAL_BW_CHECK,
            ALIGN_CAL_POWER_OFF,
            ALIGN_ALL_FW,
            ALIGN_ALL_FW_CHECK,
            TRAY_UP,
            TRAY_UP_CHECK,
            CHARGE_DISCHARGE_START,
            CHARGE_DISCHARGE_CHECK,
            CHARGE_DISCHARGE_END,
            VENT_CLOSE,
            VENT_CLOSE_CHECK,
            VACUUM_MAIN_CLOSE,
            VACUUM_MAIN_CLOSE_CHECK,
            VACUUM_ALL_LANE_CLOSE,
            VACUUM_ALL_LANE_CLOSE_CHECK,
            TRAY_DOWN,
            TRAY_DOWN_CHECK,
            ALIGN_ALL_BW,
            ALIGN_ALL_BW_CHECK,
            FMS_TRAY_OUTPUT_REQ,
            TRAY_EMPTY_CHECK,
            RESET,
            DONE,
            SHUTTER_OPEN,
            SHUTTER_OPEN_CHECK,
            FAIL,
        };

        public enum OPERATION_SEQUENCE_CHECK
        {
            NONE = 0,
            SBC_RECIPE_WRITE_SUCCESS_CHECK,
            TRAY_IN_CHECK,
            TRAY_IN_CHECK_OK,
            MES_STATE_CHECK,
            VENT_OPEN,
            VENT_OPEN_CHECK,
            VENT_OPEN_CHECK_OK,
            VENT_CLOSE,
            VENT_CLOSE_CHECK,
            VENT_CLOSE_CHECK_OK,
            MAIN_VACUUM_OPEN,
            MAIN_VACUUM_OPEN_CHECK,
            Vacuum_ALL_LANE_OPEN,
            Vacuum_ALL_LANE_OPEN_CHECK,
            Vacuum_ALL_LANE_OPEN_CHECK_OK,
            Vacuum_CLOSE,
            Vacuum_CLOSE_CHECK,
            Vacuum_CLOSE_CHECK_OK,
            Vacuum_ALL_LANE_CLOSE,
            Vacuum_ALL_LANE_CLOSE_CHECK,
            Vacuum_ALL_LANE_CLOSE_CHECK_OK,
            Vacuum_SMC_CHECK,
            BLOCKAGE_CHECK,
            ALIGN_SIDE_FW,
            ALIGN_SIDE_FW_CHECK,
            ALIGN_SIDE_FW_CHECK_OK,
            ALIGN_SIDE_BW,
            ALIGN_SIDE_BW_CHECK,
            ALIGN_SIDE_BW_CHECK_OK,
            ALIGN_CENTER_FW,
            ALIGN_CENTER_FW_CHECK,
            ALIGN_CENTER_FW_CHECK_OK,
            ALIGN_CAL_FW,
            ALIGN_CAL_FW_CHECK,
            ALIGN_CAL_POWER_ON,
            BLOCKAGE_WAIT,
            STOPPTING_CHECK,
            STOPPTING_SEND,

            ALIGN_CENTER_BW,
            ALIGN_CENTER_BW_CHECK,
            ALIGN_CENTER_BW_CHECK_OK,
            ALIGN_ALL_FW,
            ALIGN_ALL_FW_CHECK,
            ALIGN_ALL_FW_CHECK_OK,
            ALIGN_ALL_BW,
            ALIGN_ALL_BW_CHECK,
            ALIGN_ALL_BW_CHECK_OK,
            ALIGN_CAL_POWER_OFF,
            ALIGN_CAL_BW,
            ALIGN_CAL_BW_CHECK,
            ALIGN_CAL_BW_CHECK_OK,
            TRAY_UP,
            TRAY_UP_CHECK,
            TRAY_UP_CHECK_OK,
            TRAY_DOWN,
            TRAY_DOWN_CHECK,
            TRAY_DOWN_CHECK_OK,
            TRAY_EMPTY_CHECK,
            TRAY_EMPTY_CHECK_OK,
            STOPWATCH_RESET,
            SERVO_VALVE_CLOSE,
            TRAY_TYPE_CHECK,
            DONE
        };

        public enum OPERATION_COMMAND : byte
        {
            NONE = 0,
            START,
            HOLD,
            UNHOLD,
            STOP,
            RESET,
            NEXT,
            COMPLETE,
            ABORT,
            CLEARING,
            CAL_START_CALPCHECK,
            CAL_START_CAL,
            CAL_START_CHECK,

            STRESS_TEST_ALIGN,
            STRESS_TEST_CAL,
            STRESS_TEST_LIFT,
            STRESS_TEST_SHUTTER,
            STRESS_TEST_DEMPER,

            MES_HOLDER_MANUAL_TEST,
            MES_RECIPE_MANUAL_TEST,
            MES_TRACE_MANUAL_TEST

        };

        public enum KEY_MODE
        {
            LOCAL=0,// 문 OPEN 가능, LOACL 모드에서 생산 모드 변경시 FCS 경고 메세지 출력(생산모드로 진행하기 위해서는 리모트 모드로 전환해 주세요)
            REMOTE,//
            NONE,
        };

        public enum UNIT_MODE
        {
            NONE = 0,
            PRODUCT,
            MAINT,
            MANUAL,
        };


        public enum ALARM_CODE
        {
            NONE = 0,
                // Product Related
            FCS_TRAY_DETECT_CHECK_NG,
            FCS_TRAYTYPE_UNKNOWN_TRAY_NG,
            FCS_TRAYTYPE_PRODUCTION_TRAY_NG,
            FCS_TRAYTYPE_CALIBRATION_TRAY_NG,
            FCS_TRAYTYPE_SETTING_JIG_NG,
            FCS_TRAYTYPE_DMC_CLEANING_JIG_NG,
            FCS_TRAYTYPE_FIXTURE_BLOCK_TRANSPORT_NG,
            FCS_TRAYTYPE_NOZZLE_EXTRACT_JIG_NG,
            FCS_TRAYTYPE_NOZZLE_INSERT_JIG_NG,
                // Communication Error
            FCS_MES_COMMUNICATE_NG,
            FCS_FMS_COMMUNICATE_NG,
            FCS_PLC_COMMUNICATE_NG,

                //PLC Error
            PLC_MOVE_TIMEOUT = 21,
            PLC_ALIGN_TIMEOUT,
            PLC_DRIVER_FAULT,
            PLC_MAIN_VACUUM_CONTROL_ERROR,
            PLC_VACUUM_CONTROL_ERROR,
            PLC_VENT_CONTROL_ERROR,
            PLC_ALARM_CHECK_OCCUR,
            PLC_LEAK_CHECK_ERROR,
            PLC_VACUUM_SMC_CHECK_ERROR,
                // Vacuum

                // Voltage

                // Temperature

                // Resistance

                // Current

                // Capacity/Energy

                // Hardware Fault
            SBC_RECIPE_SETTING_FAIL = 77,
            SBC_FAN_CONTROL_FAIL = 82,
            SBC_WIRE_CHECK_ERROR,
            SBC_RUN_COMMAND_ERROR,
            SBC_CALIBRATION_COMMAND_ERROR,
            SBC_CALIBRATION_APPLY_ERROR,
            SBC_HV_READY_TIMEOUT,
            SBC_STATUS_FAIL,
            HV_STATUS_FAIL,
          

            //MES
            MES_HOLDERAUTHORIZED_FAIL_400 = 120,
            MES_HOLDERAUTHORIZED_FAIL_500,
            MES_HOLDERAUTHORIZED_TIMEOUT,
            MES_HOLDERAUTHORIZED_MAX_RETRY,
            MES_HOLDERAUTHORIZED_NO_CELL,
            MES_RECIPE_INFORMATION_FAIL_400,
            MES_RECIPE_INFORMATION_FAIL_500,
            MES_RECIPE_INFORMATION_TIMEOUT,
            MES_RECIPE_INFORMATION_MAX_RETRY,
            MES_RECIPE_INFORMATION_VALIDATION_FAIL,
            MES_TRACEABILITY_INFORMATION_FAIL_400,
            MES_TRACEABILITY_INFORMATION_FAIL_500,
            MES_TRACEABILITY_INFORMATION_TIMEOUT,
            MES_TRACEABILITY_INFORMATION_MAX_RETRY,

            MES_TIMEOUT = 136,
            MES_HOLDERAUTHORIZED_FAIL,
            MES_RECIPE_SETTING_FAIL,
            MES_STATUS_ERROR,
            FCS_MODE_MISS_MATCH,
            FCS_START_FAIL_FAN_FAULT,
            FCS_LOCAL_MODE_TO_PRODUCT_FAIL,
            FCS_LOCAL_MODE_TO_MAINT_FAIL,
            FCS_LEAKAGE_SVR_CHECK_NG,
            FCS_LEAKAGE_SMC_CHECK_NG,
            FCS_BLOCKAGE_SBC_SET_NG,
            FCS_BLOCKAGE_SMC_CHECK_NG,
            FCS_INTERLOCK_NG,

            LOCAL_SELECT_KEY,

            PLC_SBC_ALARM_OCCUR,
            PLC_TRAY_NOT_EMPTY,

            CANNOT_OPERATE_ERROR, 
            FATIGUE_CYLINDER_TIMEOUT,
            FATIGUE_CALCYLINDER_TIMEOUT,
            FATIGUE_UPDOWN_TIMEOUT,
            FATIGUE_SHUTTER_TIMEOUT,
            FATIGUE_DEMPER_TIMEOUT,

            //제이스텍 선행기 PCS 알람추가 250528
            EMS_DETECTION = 160,
            C_BOX_TEMP_40,
            C_BOX_SMOKE_DETECTION,
            LOCAL_TEMP_40,
            LOCAL_SMOKE_DETECTION,
            DOOR_OPEN,
            FAN_ON_ERROR,
            AIR_PRESS_ERROR,
            Z_AXIS_FLS_DETECT,
            Z_AXIS_EOCR_OVERLOAD,
            Z_AXIS_UP_DOWN_ON,
            TRAY_DIRECTION_DETECT,
            Z_AXIS_RLS_DETECT,
            TRAY_IN_DETECTION_ERROR,
            TRAY_CHECK_TIMEOUT,
            TRAY_ALIGN_SIDE_GUIDE_FWD_TIMEOUT,
            TRAY_ALIGN_SIDE_GUIDE_BWD_TIMEOUT,
            TRAY_ALIGN_GUIDE_UP_TIMEOUT,
            TRAY_ALIGN_GUIDE_DOWN_TIMEOUT,
            TRAY_ALIGN_PUSH_FWD_TIMEOUT,
            TRAY_ALIGN_PUSH_BWD_TIMEOUT,
            TRAY_ALIGN_RELEASE_TIMEOUT,
            TRAY_UP_TIMEOUT,
            TRAY_DOWN_TIMEOUT,
            TRAY_RESET_TIMEOUT,
            EMERGENCY_STOP,
            HV_ON_TIMEOUT,
            HV_OFF_TIMEOUT,
            CHARGE_MODULE_MC_ERROR,
            CHARGE_DISCHARGE_ERROR,
            IO_BOARD_CONNET_ERROR,
            SBC_COMMUNICATION_LOSS = 191, //250418 sbc 연결 끊길시 알람추가, 노승환 수석 요청

            SBC_FAIL = 1000,
            PLC_FAIL = 2000,
            END_FAIL = 3000,
            UNKNOWN = 9000
        };


        public enum MES_STATE
        {
            NONE = 0,
            REQUEST,
            RESPONSE,
            OK,
            ALARM400,
            ALARM500,
            WAIT,
            RETRY,

            FAIL
        };

        public enum MES_REQUEST_SEQ
        {
            NONE = 0,
            HOLDER_AUTHRIZED,
            RECIPE_INFORMATION,
            COMPLETE,

            FAIL
        };

        public enum RECIPE_UNIT
        {
            mV = 0,
            V
        };

        public enum SBC_CONTROL_CMD
        {
            NONE = 0,
            PAUSE_TO_START,
            PAUSE,
            NEXT,
            CALIBRATION_START,
            CALIBRATION_PAUSE_TO_START,
            CALIBRATION_PAUSE
        };

        public enum SBC_CH_COMPLETE
        {
            IDLE = 0,
            RUN,
            DONE,
            COMPLETE
        };

        public enum SBC_CH_STOP
        {
            NONE = 0,
            TIME,
            VOLT,
            CURRENT,
            CAPACITY
        };

        public enum SBC_CH_OPER
        {
            NONE = 0,
            REST,
            CC_CHARGE,
            CCCV_CHARGE,
            CC_DISCHARGE,
            CCCV_DISCHARGE,
            OCV
        };

        public enum CONTROL_COMMAND : byte
        {
            NONE = 0,
            DRIVE_USE,
            DRIVE_UNUSED,
            AUTO_START,
            AUTO_STOP,
            EMS_ON,
            EMS_OFF,
            ALARM_RESET,
            INTERLOCK_BYPASS,
            INTERLOCK_BYPASS_STOP,
            SIDE_ALIGN_FWD,
            SIDE_ALIGN_BWD,
            CENTER_ALIGN_FWD,
            CENTER_ALIGN_BWD,
            CAl_CYLINDER_FWD,
            CAl_CYLINDER_BWD,
            EQUIPMENT_INIT,
            HV_POWER_ON,
            HV_POWER_OFF,
            CAL_POWER_ON,
            CAL_POWER_OFF,
            MANUAL_TRAY_UP,
            MANUAL_TRAY_CENTER,
            MANUAL_TRAY_DN,
            JOG_CONTROL_ENABLE,
            JOG_CONTORL_DISABLE,
            JOG_TRAY_UP,
            JOG_TRAY_DN,
            MANUAL_MODE,
            MAINTENENCE_MODE,
            PRODUCTION_MODE,
            JOG_HOME,
            MAIN_VACUUM_CLOSE,
            MAIN_VACUUM_OPEN,
            VACUUM_LANE1_OPEN,
            VACUUM_LANE1_CLOSE,
            VACUUM_LANE2_OPEN,
            VACUUM_LANE2_CLOSE,
            VACUUM_LANE3_OPEN,
            VACUUM_LANE3_CLOSE,
            VENT_LANE1_OPEN,
            VENT_LANE1_CLOSE,
            VENT_LANE2_OPEN,
            VENT_LANE2_CLOSE,
            VENT_LANE3_OPEN,
            VENT_LANE3_CLOSE,
            CENTER_DOOR1_OPEN,
            CENTER_DOOR1_CLOSE,
            CENTER_DOOR2_OPEN,
            CENTER_DOOR2_CLOSE,

            CENTER_DOOR_OPEN_FA3,
            CENTER_DOOR_CLOSE_FA3,
            SIDE_DOOR_OPEN_FA3,
            SIDE_DOOR_CLOSE_FA3,

            INLET_DOOR_OPEN,
            INLET_DOOR_CLOSE,
            OUTLET_DOOR_OPEN,
            OUTLET_DOOR_CLOSE,
            SHUTTER_OPEN,
            SHUTTER_CLOSE,
            DAMPER_OPEN,
            DAMPER_CLOSE,
            WRITE_SETTING_POS,
            RESET,
            FORCE_STOP_ON,
            FORCE_STOP_OFF
        };

        #region FA3 InterLock
        public enum FA3_INTERLOCK_CASE
        {
            NONE,
            //Tray control 
            Tray_Alignment,
            Tray_Up,
            Tray_Down,
            Tray_Home,
            Calibration_Power,
            //Door control
            Door,
            Shutter,
            //Jig setting
            Tray_Setting,
            Cleaning_Setting,
            //Production mode
            Product_Tray_Control,
            Product_Vacuum_Control,
            Product_Vacuum_Setting,
            Product_Equipment_Operation,
            Product_Fan,
            Product_Calibration,
            Product_Alarm,
            //Maintenance mode
            Maint_Tray_Control,
            Maint_Vacuum_Control,
        }

        public enum FA3_INTERLOCK_NAME
        {
            NONE,
            //Tray control - Tray alignment
            TRAY_Moving = 1,
            TRAY_Up,
            TRAY_Front_Shutter_Open,
            //Tray control - Tray up
            TRAY_Not_Aligned_Up,
            TRAY_Front_Shutter_Open_Up,
            TRAY_Upper_Limit,
            //Tray control - Tray down
            TRAY_Not_Aligned_Down,
            TRAY_Front_Shutter_Open_Down,
            TRAY_Lower_Limit,
            //Tray control - Tray home
            TRAY_Not_Aligned_Home,
            TRAY_Front_Shutter_Open_Home,
            //Tray control - Calibration power
            TRAY_Not_Aligned_Calibration,
            //Door control - Door
            DOOR_Control,
            //Door control - Shutter
            DOOR_Shutter_Control_ForkDetection,
            DOOR_Shutter_Control_Tray_Moving,
            DOOR_Shutter_Control_Tray_Up,
            DOOR_Shutter_Control_Tray_Aligned,
            //Jig setting - Tray setting
            JIGSET_Tray_Moving,
            JIGSET_Tray_Up,
            JIGSET_Tray_Aligned,
            JIGSET_Front_Shutter_Closed,
            //Jig setting - Cleaning setting
            JIGSET_Tray_Moving_Cleaning,
            JIGSET_Tray_Up_Cleaning,
            JIGSET_Tray_Aligned_Cleaning,
            JIGSET_Front_Shutter_Closed_Cleaning,
            //Production mode - Tray control
            PRODUCTION_Tray_Control,
            //Production mode - Vacuum control
            PRODUCTION_Vacuum_Control,
            //Production mode - Vacuum setting
            PRODUCTION_Vacuum_Setting,
            //Production mode - Equipment operation
            PRODUCTION_Equipment_Control,
            //Production mode - Fan
            PRODUCTION_Chamber_Fan_Status,
            PRODUCTION_PM_Fan_Status,
            //Production mode - Calibration
            PRODUCTION_Channel_Board_Status,
            //Production mode - Alarm
            PRODUCTION_Alarm_Triggered,
            //Maintenance mode - Tray control
            MAINTENANCE_Tray_Control,
            //Maintenance mode - Vacuum control
            MAINTENANCE_Vacuum_Control,

            //Manual mode
        }
        #endregion

        public enum PLC_EDGE_SEQ : byte
        {
            NONE = 0,
            IN_CMD,
            HIGH,
            LOW,
            COMPLETE
        };

        public enum PROCESS_CHANGE_STATE
        {
            CHANGE_REQUEST = 0,
            CHANGING,
            CHANGED
            /*      ENUM       |      함수명      |                          (위치)
                ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ
                CHANGE_REQUEST ==> StateChangeReq (처음)
                CHANGING       ==> StateChangeing (센서 등 체크 직전) 
                CHANGED        ==> StateChanged   (체크 끝나고, 정해진 동작들을 마친 후 상태가 바뀌기 직전(마지막))
            */
        }

        public enum SENSOR_STATUS : byte
        {
            REALTIME_CHANNEL = 0,
            MAINTENANCE,
            OPERATE_EQUIPMENT,
            PACKML,
            PRE_MAINTENANCE,
            PRE_OPERATE_EQUIPMENT,
            DMC,
            MANUAL_PORT,
            MAIN

        };

        public enum FACILITY_MANAGEMENT : byte
        {
            CALIBRATION = 0,
            WIRE_CHECK,
            FAN_TEMPERATURE,
            FAN_TEMPERATURE_SETTING,
            FAN_CONTROL,
            FAN_MANUAL_CONTROL,
            TEMPERATURE_OFFSET,
            WATERCOOLING_CONTROL,
            BATTERY_FAN_CONTROL,
            AMBIENT_FAN_CONTROL
        };

        public enum SITE_SELECT : byte
        {
            FA2 = 0,
            PRE_FA3,
            FA3,
        };

        public enum SELECT_IO
        {
            ControlInterface = 0,//Cooling
            Vacuum,//Door
            Solenoid,//Power
            IO1,//Tray
            IO2,//Vacuum
            IO3,
            IO4,
            IO5,
            IO6,
            IO7,
            IO8,
            IO9,
            IO10,
            IO11,
            IO12,
            IO13,
            IO14,
            IO15,
            IO16
        }
        public enum SELECT_IO_FA3
        {
            PowerBox = 0,
            RemoteBox,
            MainBox,
            Tray,
            JigUnit,
            Vacuum,
            Motor,
            MotorSet,
            Door,
            Cooling,
            Output,
            Other
        }

        public enum SELECT_IO_FA3_DMC
        {
            PowerBox = 0,
            RemoteBox,
            MainBox,
            Tray,
            JigUnit,
            Vacuum,
            Motor,
            Door,
            Other,
            Output
        }

        public enum SELECT_IO_FA3_MANUAL
        {
            PowerBox = 0,
            RemoteBox,
            MainBox,
            Tray,
            JigUnit,
            Door,
            Other,
            Output
        }

        public enum HISTORY_LEVEL : byte
        {
            HIGH = 0,
            MIDDLE,
            LOW
        };

        #region 선행기 EnumClass
        enum LogPeriod : byte
        {
            INFINITY = 0,
            WEEK,
            AMONTH,
            ONEYEAR
        };

        public enum JOG_DIR
        {
            JOG_STOP = 0,
            JOG_UP,
            JOG_DOWN
        };

        public enum ERROR_CODE
        {
            NONE = 0,
            TRAY_IN_DETECTION_ERROR,
            TRAY_CHECK_TIMEOUT,
            TRAY_ALIGN_SIDE_GUIDE_FWD_TIMEOUT,
            TRAY_ALIGN_SIDE_GUIDE_BWD_TIMEOUT,
            TRAY_ALIGN_GUIDE_UP_TIMEOUT,
            TRAY_ALIGN_GUIDE_DOWN_TIMEOUT,
            TRAY_PUSH_FWD_TIMEOUT,
            TRAY_PUSH_BWD_TIMEOUT,
            TRAY_ALIGN_RELEASE_TIMEOUT,
            TRAY_UP_TIMEOUT,
            TRAY_DOWN_TIMEOUT,
            TRAY_RESET_TIMEOUT,
            EMERGENCY_STOP,
            HV_ON_TIMEOUT,
            HV_OFF_TIMEOUT,
            CHARGE_MODULE_MC_ERROR,
            CHARGE_DISCHARGE_ERROR,
        };
        #endregion
        public enum CALI_CHANNEL_STATE
        {
            FAIL = 0,
            SUCCESS,
            NONE
        }

        #region PLC Reg 

        public enum STATION
        {
            Formation = 0, //제이스텍 Formation, SFA PreCharge
            DMC,
            Manual,
            Storge,
        }

        public enum PLC_ADDRESS_SEC
        {
            CONNECT = 0,
            INPUT,
            OUTPUT,
            INTERLOCK,
            CELL_STATUS_PCS,
            CELL_STATUS_PLC,
            SERVO_VALVE_bit,
            SERVO_VALVE_dword,
            WATER_COOLING,
            FEEDBACK_DATA,
            MOTOR_DRIVE_bit,
            MOTOR_DRIVE_real,
            MOTOR_DRIVE_READ_bit,
            MOTOR_DRIVE_READ_real,
            SETTING_bit,
            SETTING_real,
            IP_STATUS,
            IP_CHANGE_bit,
            IP_CHANGE_word,
            ALARM,
            ALARM_DATA,
        }

        public enum PLC_WRITE_ADDRESS
        {
            //Connect
            DW_PCS_Heartbeat = 0,
            //Output
            C_ShutterCtrl = 300,
            C_AlignSideCtrl,
            C_AlignFrontCtrl,
            C_CalibrationTrayCylinderCtrl,
            C_CalibrationTrayPowerCtrl,
            C_MainVacuumCtrl,
            C_VacuumLane1Ctrl,
            C_VacuumLane2Ctrl,
            C_VacuumLane3Ctrl = 310,
            C_VentLane1Ctrl,
            C_VentLane2Ctrl,
            C_VentLane3Ctrl,
            C_HVInverterCtrl,
            C_DoorCenterCtrl,
            C_DoorSideCtrl,
            C_DamperCtrl,
            C_WaterCooling1Ctrl = 320,
            C_WaterCooling2Ctrl,
            C_SignalTowerLamp1_Solid,
            C_SignalTowerLamp2_Solid,
            C_SignalTowerLamp3_Solid,
            C_SignalTowerLamp4_Solid,
            C_SignalTowerLamp5_Solid,
            C_Buzzer,
            C_ResetSwitchLamp = 330,
            C_SystemOffSwitchLamp,
            C_AlarmLamp,
            C_E_STOP,
            C_SignalTowerLamp1_Blink,
            C_SignalTowerLamp2_Blink,
            C_SignalTowerLamp3_Blink,
            C_SignalTowerLamp4_Blink,
            C_SignalTowerLamp5_Blink = 340,
            C_InterlockBypass,
            //Servo Valve
            C_ServoValveOn = 980,
            C_ServoValveOff = 941,
            DW_ServoValveKpa = 1000,
            //WaterCooling
            DW_Valve = 1280,
            //Motor(Drive)
            C_DriveCtrl = 2720,
            C_AlarmResetOn,
            C_AlarmResetOff,
            C_JogOn,
            C_JogOff,
            C_JogDir,
            C_MoveOn,
            C_MoveOff,
            C_HomeLogic = 2730,
            DW_JogAccel = 2740,
            DW_JogDaccel = 2780,
            DW_MovePosIndex = 2820,
            DW_MoveAccel = 2860,
            DW_MoveDaccel = 2900,
            DW_Position_1 = 2940,
            DW_Position_2 = 2980,
            DW_Position_3 = 3020,
            DW_Position_4 = 3060,
            DW_Position_5 = 3100,
            DW_Position_6 = 3140,
            //Setting
            C_StateChangeInProgress = 3640,
            C_UnitModeRequested,
            C_UnitModeChangeInProgress,
            DW_JogSpeed = 3660,
            DW_MoveSpeed = 3700,
            DW_VacuumOffset1_0_20_Set = 3740,
            DW_VacuumOffset1_21_40_Set = 3780,
            DW_VacuumOffset1_41_60_Set = 3820,
            DW_VacuumOffset1_61_80_Set = 3860,
            DW_VacuumOffset1_81_100_Set = 3900,
            DW_VacuumOffset2_0_20_Set = 3940,
            DW_VacuumOffset2_21_40_Set = 3980,
            DW_VacuumOffset2_41_60_Set = 4020,
            DW_VacuumOffset2_61_80_Set = 4060,
            DW_VacuumOffset2_81_100_Set = 4100,
            DW_VacuumOffset3_0_20_Set = 4140,
            DW_VacuumOffset3_21_40_Set = 4180,
            DW_VacuumOffset3_41_60_Set = 4220,
            DW_VacuumOffset3_61_80_Set = 4260,
            DW_VacuumOffset3_81_100_Set = 4300,
            DW_ServoValveOffset1_0_20_Set = 4340,
            DW_ServoValveOffset1_21_40_Set = 4380,
            DW_ServoValveOffset1_41_60_Set = 4420,
            DW_ServoValveOffset1_61_80_Set = 4460,
            DW_ServoValveOffset1_81_100_Set = 4500,
            DW_UnitModeCurent = 4540,
            DW_StateCurrent = 4580,
            DW_StateRequested = 4620,
            DW_NozzleCount = 4660, // 24.09.10 Nozzle Count 추가 - yth
            //IP Change
            C_SET_PLC_IP = 5700,
            W_SET_PLC_CPU_X2_IP_1 = 5720,
            W_SET_PLC_CPU_X2_IP_2 = 5740,
            W_SET_PLC_CPU_X2_IP_3 = 5760,
            W_SET_PLC_CPU_X2_IP_4 = 5780,
            W_SET_PLC_CM1_IP_1 = 5800,
            W_SET_PLC_CM1_IP_2 = 5820,
            W_SET_PLC_CM1_IP_3 = 5840,
            W_SET_PLC_CM1_IP_4 = 5860,
            W_SET_PLC_CM1_IO1_IP_1 = 5880,
            W_SET_PLC_CM1_IO1_IP_2 = 5900,
            W_SET_PLC_CM1_IO1_IP_3 = 5920,
            W_SET_PLC_CM1_IO1_IP_4 = 5940,
            W_SET_PLC_CM1_IO2_IP_1 = 5960,
            W_SET_PLC_CM1_IO2_IP_2 = 5980,
            W_SET_PLC_CM1_IO2_IP_3 = 6000,
            W_SET_PLC_CM1_IO2_IP_4 = 5020,
            W_SET_PLC_CM1_IO3_IP_1 = 6040,
            W_SET_PLC_CM1_IO3_IP_2 = 6060,
            W_SET_PLC_CM1_IO3_IP_3 = 6080,
            W_SET_PLC_CM1_IO3_IP_4 = 6100,
            W_SET_PLC_CM1_IO4_IP_1 = 6120,
            W_SET_PLC_CM1_IO4_IP_2 = 6140,
            W_SET_PLC_CM1_IO4_IP_3 = 6160,
            W_SET_PLC_CM1_IO4_IP_4 = 6180,
            W_SET_PLC_CM1_IO5_IP_1 = 6200,
            W_SET_PLC_CM1_IO5_IP_2 = 6220,
            W_SET_PLC_CM1_IO5_IP_3 = 6240,
            W_SET_PLC_CM1_IO5_IP_4 = 6260,
            W_SET_PLC_CM1_IO6_IP_1 = 6280,
            W_SET_PLC_CM1_IO6_IP_2 = 6300,
            W_SET_PLC_CM1_IO6_IP_3 = 6320,
            W_SET_PLC_CM1_IO6_IP_4 = 6340,
            W_SET_PLC_CM1_HandHMI_IP_1 = 6360,
            W_SET_PLC_CM1_HandHMI_IP_2 = 6380,
            W_SET_PLC_CM1_HandHMI_IP_3 = 6400,
            W_SET_PLC_CM1_HandHMI_IP_4 = 6420,
            W_SET_PLC_CM2_IP_1 = 6440,
            W_SET_PLC_CM2_IP_2 = 6460,
            W_SET_PLC_CM2_IP_3 = 6480,
            W_SET_PLC_CM2_IP_4 = 6500
        }

        public enum PLC_READ_ADDRESS
        {
            //Connect
            DW_PLC_Heartbeat = 80,
            //Input
            C_SystemOnSw_Power = 120,
            C_SystemOffSw_Power = 121,
            C_SystemOnSw_Jig = 122,
            C_SystemOffSw_Jig = 123,
            C_MainCdaPressure = 124,
            C_ShutterUp1 = 125,
            C_ShutterDown1 = 126,
            C_ShutterUp2 = 127,
            C_ShutterDown2 = 130,
            C_ForkDetect = 131,
            C_TrayDetectIn = 132,
            C_TrayDetectOut = 133,
            C_TrayDetectWrong1 = 134,
            C_TrayDetectWrong2 = 135,
            C_TrayType1 = 136,
            C_TrayType2 = 137,
            C_TrayType3 = 140,
            C_TrayAlignCylBwd_Inlet1 = 141,
            C_TrayAlignCylFwd_Inlet1 = 142,
            C_TrayAlignCylBwd_Center1 = 143,
            C_TrayAlignCylFwd_Center1 = 144,
            C_TrayAlignCylBwd_Inlet2 = 145,
            C_TrayAlignCylFwd_Inlet2 = 146,
            C_TrayAlignCylBwd_Center2 = 147,
            C_TrayAlignCylFwd_Center2 = 150,
            C_TrayAlignCylBwd_Outlet = 151,
            C_TrayAlignCylFwd_Outlet = 152,
            C_AutoCalCylBwd = 153,
            C_AutoCalCylFwd = 154,
            C_MainVacValveClose = 155,
            C_MainVacValveOpen = 156,
            C_VacSensorLow_Lane1 = 157,
            C_VacSensorHigh_Lane1 = 160,
            C_VacSensorLow_Lane2 = 161,
            C_VacSensorHigh_Lane2 = 162,
            C_VacSensorLow_Lane3 = 163,
            C_VacSensorHigh_Lane3 = 164,
            C_ServoTrayZaxisFls = 165,
            C_ServoTrayZaxisRls = 166,
            C_ServoTrayZaxisHome = 167,
            C_VacTrapWaterlevel = 170,
            C_GpsMcbOnState_Power = 171,
            C_GpsMcbTripTotal_Power = 172,
            C_UpsMcbTripTotal_Power = 173,
            C_DcMcbTripTotal_Power = 174,
            C_TempState_Power = 175,
            C_DoorOpenState_Power = 176,
            C_WaterCoolFanSmps_Power = 177,
            C_SafetySmps_Power = 180,
            C_DoorCoolFanRun_Power = 181,
            C_WaterCoolInFanRun_Power = 182,
            C_WaterCoolOutFanRun_Power = 183,
            C_WaterCoolLeak = 184,
            C_GpsMcbTripTotal_Remote = 185,
            C_UpsMcbTripTotal_Remote = 186,
            C_DcMcbTripTotal_Remote = 187,
            C_TempState_Remote = 190,
            C_DoorOpenState_Remote = 191,
            C_WaterCoolControl_Power = 192,
            C_EmsSw_Power = 193,
            C_EmsSw_Jig = 194,
            C_ModeLocal1_Jig = 195,
            C_ResetSw_Power = 196,
            C_ModeLocal2_Jig = 197,
            C_ResetSw_Jig = 200,
            C_MainCdaPressureOpen1 = 201,
            C_AutoDamperOnFeedback1 = 202,
            C_PowerOff_Power = 203,
            C_MainCdaPressureOpen2 = 204,
            C_AutoDamperOnFeedback2 = 205,
            C_SafetyDoorLockCenter = 206,
            C_SafetyDoorLockSide = 207,
            C_GpsMcbOnState_Main = 210,
            C_GpsMcbRcdState_Main = 211,
            C_GpsMcbSpdState_Main = 212,
            C_GpsMcbTripTotal_Main = 213,
            C_UpsMcbRcdState_Main = 214,
            C_UpsMcbSpdState_Main = 215,
            C_UpsMcbTripTotal_Main = 216,
            C_DcMcbTripTotal_Main = 217,
            C_TempState_Main = 220,
            C_DoorOpenState_Main = 221,
            C_HubSmpsState_Main = 222,
            C_GwSmpsState_Main = 223,
            C_HubState_Main = 224,
            C_Gw1State_Main = 225,
            C_Gw2State_Main = 226,
            C_DoorCoolFanRun_Main = 227,
            C_HandHMI_Connected = 230,
            //Interlock
            W_CalibrationTrayPowerInterlock = 320,
            W_AlignSideFWD_Interlock = 340,
            W_AlignSideBWD_Interlock = 360,
            W_VacuumLane_Interlock = 380,
            W_VentLane_Interlock = 400,
            W_AlignFrontFWD_Interlock = 420,
            W_AlignFrontBWD_Interlock = 440,
            W_CalibrationTrayCylinderFWD_Interlock = 460,
            W_CalibrationTrayCylinderBWD_Interlock = 480,
            W_ShutterOpen_Interlock = 500,
            W_ShutterClose_Interlock = 520,
            W_MainVacuumOpen_Interlock = 540,
            W_MainVacuumClose_Interlock = 560,
            W_SafetyDoor_Interlock = 580,
            W_DriverUp_Interlock = 600,
            W_DriverDown_Interlock = 620,
            //Feedback Data
            DW_VacuumLane1_Feedback = 1520,
            DW_VacuumLane2_Feedback = 1560,
            DW_VacuumLane3_Feedback = 1600,
            DW_ServoValve_Feedback = 1640,
            DW_VacuumOffset1_0_20_Feed = 1680,
            DW_VacuumOffset1_21_40_Feed = 1720,
            DW_VacuumOffset1_41_60_Feed = 1760,
            DW_VacuumOffset1_61_80_Feed = 1800,
            DW_VacuumOffset1_81_100_Feed = 1840,
            DW_VacuumOffset2_0_20_Feed = 1880,
            DW_VacuumOffset2_21_40_Feed = 1920,
            DW_VacuumOffset2_41_60_Feed = 1960,
            DW_VacuumOffset2_61_80_Feed = 2000,
            DW_VacuumOffset2_81_100_Feed = 2040,
            DW_VacuumOffset3_0_20_Feed = 2080,
            DW_VacuumOffset3_21_40_Feed = 2120,
            DW_VacuumOffset3_41_60_Feed = 2160,
            DW_VacuumOffset3_61_80_Feed = 2200,
            DW_VacuumOffset3_81_100_Feed = 2240,
            DW_ServoValveOffset1_0_20_Feed = 2280,
            DW_ServoValveOffset1_21_40_Feed = 2320,
            DW_ServoValveOffset1_41_60_Feed = 2360,
            DW_ServoValveOffset1_61_80_Feed = 2400,
            DW_ServoValveOffset1_81_100_Feed = 2440,
            //Motor(Drive) Read
            C_Ready = 3140,
            C_StandStill = 3141,
            C_Homed = 3142,
            C_Fault = 3143,
            C_Position_Apply = 3144,
            DW_LagDistance = 3160,
            DW_CmdPosition = 3200,
            DW_ActualPosition = 3240,
            DW_ActualVelocity = 3280,
            DW_ActualTorque = 3320,
            //Setting
            C_VacuumOffset_Apply = 3603,
            //IP Status
            W_PLC_CPU_X2_IP_1 = 4860,
            W_PLC_CPU_X2_IP_2 = 4880,
            W_PLC_CPU_X2_IP_3 = 4900,
            W_PLC_CPU_X2_IP_4 = 4920,
            W_PLC_CM1_IP_1 = 4940,
            W_PLC_CM1_IP_2 = 4960,
            W_PLC_CM1_IP_3 = 4980,
            W_PLC_CM1_IP_4 = 5000,
            W_PLC_CM1_IO1_IP_1 = 5020,
            W_PLC_CM1_IO1_IP_2 = 5040,
            W_PLC_CM1_IO1_IP_3 = 5060,
            W_PLC_CM1_IO1_IP_4 = 5080,
            W_PLC_CM1_IO2_IP_1 = 5100,
            W_PLC_CM1_IO2_IP_2 = 5120,
            W_PLC_CM1_IO2_IP_3 = 5140,
            W_PLC_CM1_IO2_IP_4 = 5160,
            W_PLC_CM1_IO3_IP_1 = 5180,
            W_PLC_CM1_IO3_IP_2 = 5200,
            W_PLC_CM1_IO3_IP_3 = 5220,
            W_PLC_CM1_IO3_IP_4 = 5240,
            W_PLC_CM1_IO4_IP_1 = 5260,
            W_PLC_CM1_IO4_IP_2 = 5280,
            W_PLC_CM1_IO4_IP_3 = 5300,
            W_PLC_CM1_IO4_IP_4 = 5320,
            W_PLC_CM1_IO5_IP_1 = 5340,
            W_PLC_CM1_IO5_IP_2 = 5360,
            W_PLC_CM1_IO5_IP_3 = 5380,
            W_PLC_CM1_IO5_IP_4 = 5400,
            W_PLC_CM1_IO6_IP_1 = 5420,
            W_PLC_CM1_IO6_IP_2 = 5440,
            W_PLC_CM1_IO6_IP_3 = 5460,
            W_PLC_CM1_IO6_IP_4 = 5480,
            W_PLC_CM1_HandHMI_IP_1 = 5500,
            W_PLC_CM1_HandHMI_IP_2 = 5520,
            W_PLC_CM1_HandHMI_IP_3 = 5540,
            W_PLC_CM1_HandHMI_IP_4 = 5560,
            W_PLC_CM2_IP_1 = 5580,
            W_PLC_CM2_IP_2 = 5600,
            W_PLC_CM2_IP_3 = 5620,
            W_PLC_CM2_IP_4 = 5640,
            //Alarm
            DW_AlarmCount = 6480,
            //Alarm = 6500,
            DW_ID = 7100,
            DW_Category = 7140,
            DW_Value = 7180,
        }
        #endregion

        public enum TRAY_TYPE
        {
            NONE,
            TRAY_DOWN,
            TRAY_TYPE_1,
            TRAY_TYPE_2,
            TRAY_TYPE_3,
            TRAY_TYPE_4,
            TRAY_TYPE_5,
            TRAY_HOME
        }

        public enum SENSOR_CHECK_TRAY_TYPE
        {
            /*
            트레이 타입 이름에 따른 위치 확인 필요
            센서1,센서2,센서3
            ooo-7 Formation Tray
            oox-6 Calibration Tray
            oxo-5 Setting Jig
            oxx-4 Nozzle Extract Jig
            xoo-3 DMC Cleaning Jig
            없음-2
            xxo-1 Fixture Block Transport Tool
            xxx-0 Nozzle Insert Jig
            */
            Nozzle_Insert_Jig = 0,
            Fixture_Block_Transport_Tool = 1,
            DMC_Cleaning_Jig = 3,
            Nozzle_Extract_Jig = 4,
            Setting_Jig = 5,
            Calibration_Tray = 6,
            Production_Tray = 7,
        }

        public enum LEAKAGE_CHECK_SEQ
        {
            NONE,
            START_SVR_VALUE_SET,
            START_SVR_CHECK,
            START_SMC_OPEN,
            START_SMC_CHECK,
            START_SMC_CLOSE,
            SMC_LEAKCHECK,
            END_SMC_OPEN,
            END_SVR_VALUE_SET,
            END_SMC_CHECK,
            END_SMC_CLOSE,
            COMPLETE,
            FAIL
        }

        public enum BLOCKAGE_CHECK_SEQ
        {
            NONE,
            START,
            SVR_SMC_OPEN,
            START_SVR_VALUE_SET,
            START_SMC_CHECK,
            PASS_SMC_CHECK,
            PASS_SVR_VALUE_SET_END,
            SVR_SMC_CLOSE,
            COMPLETE,
            FAIL
        }

        public enum LAMP_COLOR
        {
            NONE = 0,
            RED_SOLID = 1,
            RED_BLINK = 2,
            YELLOW_SOLID = 4,
            YELLOW_BLINK = 8,
            GREEN_SOLID = 16,
            GREEN_BLINK = 32,
            BLUE_SOLID = 64,
            BLUE_BLINK = 128,
            WHITE_SOLID = 256,
            WHITE_BLINK = 512
        }

        public enum BAY_CONNECT_STATE
        {
            DISCONNECT = 0,
            CONNECT,
            CONNECTED
        }

        public enum SEQ_STATE
        {
            Stopped = 0,
            TrayIn,
            ReportTrayID,
            WaitingForReceiveRecipeAndCellInfo,
            WaitingForJigClose,
            BlockageCheck,
            TrayUp,
            LeakageCheck,
            ProcessRun,
            ProcessEnd,
            WaitingforResponseToResultReport,
            WaitingforJigOpen,
            WaitingForResponseToCompleteReport,
            WaitingForTrayOut
        }

        public enum BOX_VIEW_MODE
        {
            SMALL = 0,
            VIEW1 = 1,
            VIEW2 = 2,
            VIEW3 = 4
        }
        public enum ALARM_SOURCE
        {
            NONE = 0,
            PCS,
            PCS_CHAMBER,
            PCS_INTERLOCK,
            SBC,
            PLC,
            CHAMBER,
        }

        public enum SHUTTER_STATE
        {
            NONE = 0,
            OPEN,
            CLOSE,
            MOVE,
            ERROR
        }

        public enum TRAY_STATE
        {
            NONE = 0,
            OUT,
            TOIN,
            IN,
            ERROR
        }

        public enum MOTOR_STATE
        {
            NONE = 0,
            UP,
            DOWN,
            STOP,
            HOME,
            //OVERLOAD
        }

        public enum HOME_SEQ_STATE
        {
            NONE = 0,
            UP,
            DOWN,
            STOP,
        }

        public enum PRODUCT_STATE
        {
            NONE = 0,
            START,
            HOLD,
            UNHOLD,
            STOP,
            RESET,
            NEXT,
            COMPLETE,
            ABORT,
            CLEARING
        }

        public enum MAINT_STATE
        {
            NONE = 0,
            START,
            HOLD,
            UNHOLD,
            STOP,
        }

        public enum MAINT_CALI_STATE
        {
            NONE = 0,
            CAL_CHECK = 4,
            CAL = 5,
            CHECK = 6
        }

        public enum SEARCH_DATA_TYPE
        {
            RESULT = 0,
            CONTACT
        }

        #region PLC Interlock
        public enum PLC_INTERLOCK_CalibrationTrayPower
        {
            SafetyDoorOpen = 0,
            EmergencyAlarm,
            SmokeAlarm
        }
        public enum PLC_INTERLOCK_AlignSideFWD
        {
            ForkDetection = 0,
            TrayDetectionAlarm_TrayErrorDetection,
            ShutterDoorOpen,
            CalibrationTrayCylinderFWD,
            SafetyDoorOpen = 4,
            EmergencyAlarm,
            PneumaticDistributionSystemFlowSafetyControlValveClose,
            JigUpDownMotorBusy,
            JigUpDownMotor_UpPosition
        }
        /*
        public enum PLC_INTERLOCK_AlignSideBWD
        {
            ForkDetection = 0,
            TrayDetectionAlarm_TrayErrorDetection,
            ShutterDoorOpen,
            CalibrationTrayCylinderFWD,
            SafetyDoorOpen = 4,
            EmergencyAlarm,
            PneumaticDistributionSystemFlowSafetyControlValveClose,
            JigUpDownMotorBusy,
            JigUpDownMotor_UpPosi0tion
        }*/

        public static string[,] PLC_INTERLOCK_CalibrationTrayPowerInterlock =
        {
            { "0", "Safety Door Open" },
            { "1", "Emergency Alarm" },
            { "2", "Smoke Alarm"}
        };
        public static string[,] PLC_INTERLOCK_AlignSideFWD_Interlock =
       {
           { "0" , "Fork Detection" },
           { "1", "Tray Detection Alarm (Inc. Tray Error Detection)" },
           { "2", "Shutter Door Open" },
           { "3", "Calibration Tray Cylinder FWD" },
           { "4", "" },
           { "5", "Safety Door Open" },
           { "6", "Emergency Alarm " },
           { "7", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
           { "8", "Jig Up/Down Motor (Drive) Busy" },
           { "9", "Jig Up/Down Motor (Drive) is up position" }
       };
        public static string[,] PLC_INTERLOCK_AlignSideBWD_Interlock =
        {
            { "0", "Shutter Door Open" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "4", "Jig Up/Down Motor (Drive) Busy" },
            { "5", "Jig Up/Down Motor (Drive) is up position" },
       };
        public static string[,] PLC_INTERLOCK_VacuumLane_Interlock =
       {
            { "0", "Emergency Alarm" },
            { "1", "Smoke Alarm" },
            { "2", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
       };
        public static string[,] PLC_INTERLOCK_VentLane_Interlock =
        {
            { "0", "Emergency Alarm" },
            { "1", "Smoke Alarm" },
            { "2", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },

       };
        public static string[,] PLC_INTERLOCK_AlignFrontFWD_Interlock =
        {
            { "0", "Fork Detection" },
            { "1", "Tray Detection Alarm (Inc. Tray Error Detection)" },
            { "2", "Shutter Door Open" },
            { "3", "Calibration Tray Cylinder FWD" },
            { "4", "" },
            { "5", "Safety Door Open" },
            { "6", "Emergency Alarm" },
            { "7", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "8", "Jig Up/Down Motor (Drive) Busy" },
            { "9", "Jig Up/Down Motor (Drive) is up position" },

       };
        public static string[,] PLC_INTERLOCK_AlignFrontBWD_Interlock =
        {
            { "0", "Shutter Door Open" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "4", "Jig Up/Down Motor (Drive) Busy" },
            { "5", "Jig Up/Down Motor (Drive) is up position" },

       };
        public static string[,] PLC_INTERLOCK_CalibrationTray_CylinderFWD_Interlock =

        {
            { "0", "Fork Detection" },
            { "1", "Tray Detection Alarm (Inc. Tray Error Detection)" },
            { "2", "Shutter Door Open" },
            { "3", "" },
            { "4", "Safety Door Open" },
            { "5", "Emergency Alarm" },
            { "6", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "7", "Jig Up/Down Motor (Drive) Busy" },
            { "8", "Jig Up/Down Motor (Drive) is up position" },

       };
        public static string[,] PLC_INTERLOCK_CalibrationTray_CylinderBWD_Interlock =
        {
            { "0", "Shutter Door Open" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "4", "Jig Up/Down Motor (Drive) Busy" },
            { "5", "Jig Up/Down Motor (Drive) is up position" },

       };
        public static string[,] PLC_INTERLOCK_ShutterOpen_Interlock =
        {
            { "0", "Safety Door Open" },
            { "1", "Emergency Alarm" },
            { "2", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "3", "Align FWD" },
            { "4", "Jig Up/Down Motor (Drive) Busy" },
            { "5", "Jig Up/Down Motor (Drive) is up position" },

       };
        public static string[,] PLC_INTERLOCK_ShutterClose_Interlock =
        {
            { "0", "Fork Detection" },
            { "1", "Tray Detection Alarm (Inc. Tray Error Detection)" },
            { "2", "Safety Door Open" },
            { "3", "Emergency Alarm" },
            { "4", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "5", "Align FWD" },
            { "6", "Jig Up/Down Motor (Drive) Busy" },
            { "7", "Jig Up/Down Motor (Drive) is up position" }
       };
        public static string[,] PLC_INTERLOCK_MainVacuumOpen_Interlock =
        {
            { "0", "Emergency Alarm" },
            { "1", "Smoke Alarm" },
            { "2", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" }
       };
        public static string[,] PLC_INTERLOCK_MainVacuumClose_Interlock =
        {

       };
        public static string[,] PLC_INTERLOCK_SafetyDoor_Interlock =
        {
            { "0", "Jig Up/Down Motor (Drive) is activated (STO Deactive)" },
            { "1", "Remote / Production mode / Manual mode" },
       };
        public static string[,] PLC_INTERLOCK_DriverUp_Interlock =
        {
            { "0", "Jig Up/Down Motor (Drive) Upper Limit" },
            { "1", "Align BWD" },
            { "2", "Shutter Door Open" },
            { "3", "Safety Door Open" },
            { "4", "Emergency Alarm" },
            { "5", "Smoke Alarm" },
            { "6", "Jig Up/Down Motor (Drive) STO active" },
       };
        public static string[,] PLC_INTERLOCK_DriverDown_Interlock =
         {
            { "0", "Jig Up/Down Motor (Drive) Lower Limit" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Jig Up/Down Motor (Drive) STO active" },
            { "4", "Nozzle Vacuum Negative Pressure" },
        };
        #endregion

        #region DMC Interlock
        public static string[,] PLC_INTERLOCK_AlignSideFWD_Interlock_DMC =
        {
            { "0" , "Fork Detection" },
            { "1", "Tray Detection Alarm (Inc. Tray Error Detection)" },
            { "2", "Shutter Door Open" },
            { "3", "Safety Door Open" },
            { "4", "Emergency Alarm " },
            { "5", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "6", "Tray X-Axis (Drive) Busy" },
            { "7", "Leak Check Nozzle_Down" },
            { "8", "DMC Supply Z Cylinder Down" },
            { "9", "DMC Supply Y Cylinder FWD" },
            { "10", "DMC Drain Y Cylinder FWD" }
        };
        public static string[,] PLC_INTERLOCK_AlignSideBWD_Interlock_DMC =
        {
            { "0", "Shutter Door Open" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "4", "Tray X-Axis (Drive) Busy" },
            { "5", "Leak Check Nozzle_Down" },
            { "6", "DMC Supply Z Cylinder Down" },
            { "7", "DMC Supply Y Cylinder FWD" },
            { "8", "DMC Drain Y Cylinder FWD" },
       };
        public static string[,] PLC_INTERLOCK_VaccumLane_Interlock_DMC =
        {
            { "0", "Emergency Alarm " },
            { "1", "Smoke Alarm" },
            { "2", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "3", "Tray X-Axis (Drive) Busy" },
            { "4", "Leak Check Nozzle_Up" },
        };
        public static string[,] PLC_INTERLOCK_VentLane_Interlock_DMC =
        {
            { "0", "Emergency Alarm" },
            { "1", "Smoke Alarm" },
            { "2", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "3", "Tray X-Axis (Drive) Busy" },
            { "4", "Leak Check Nozzle_Up" },
        };

        public static string[,] PLC_INTERLOCK_AlignFrontFWD_Interlock_DMC =
        {
            { "0" , "Fork Detection" },
            { "1", "Tray Detection Alarm (Inc. Tray Error Detection)" },
            { "2", "Shutter Door Open" },
            { "3", "Safety Door Open" },
            { "4", "Emergency Alarm" },
            { "5", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "6", "Tray X-Axis (Drive) Busy" },
            { "7", "Leak Check Nozzle_Down" },
            { "8", "DMC Supply Z Cylinder Down" },
            { "9", "DMC Supply Y Cylinder FWD" },
            { "10", "DMC Drain Y Cylinder FWD" }
        };

        public static string[,] PLC_INTERLOCK_AlignFrontBWD_Interlock_DMC =
        {
            { "0", "Shutter Door Open" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "4", "Tray X-Axis (Drive) Busy" },
            { "5", "Leak Check Nozzle_Down" },
            { "6", "DMC Supply Z Cylinder Down" },
            { "7", "DMC Supply Y Cylinder FWD" },
            { "8", "DMC Drain Y Cylinder FWD" }
        };
        public static string[,] PLC_INTERLOCK_LeakNozzleFwd_Interlock_DMC =
        {
            { "0", "Fork Detection" },
            { "1", "Tray Detection Alarm (Inc. Tray Error Detection)" },
            { "2", "Shutter Door Open" },
            { "3", "Safety Door Open" },
            { "4", "Emergency Alarm" },
            { "5", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "6", "Tray X-Axis (Drive) Busy" },
            { "7", "DMC Supply Z Cylinder Down" },
            { "8", "DMC Supply Y Cylinder FWD" },
            { "9", "DMC Drain Y Cylinder FWD" }
        };
        public static string[,] PLC_INTERLOCK_LeakNozzleBwd_Interlock_DMC =
        {
            { "0", "Shutter Door Open" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "4", "Tray X-Axis (Drive) Busy" },
            { "5", "DMC Supply Z Cylinder Down" },
            { "6", "DMC Supply Y Cylinder FWD" },
            { "7", "DMC Drain Y Cylinder FWD" }
        };

        public static string[,] PLC_INTERLOCK_ShutterOpen_Interlock_DMC =
        {
            { "0", "Safety Door Open" },
            { "1", "Emergency Alarm" },
            { "2", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "3", "Align FWD" },
            { "4", "Tray X-Axis (Drive) Busy" },
            { "5", "Tray X-Axis Home" },
            { "6", "DMC Supply Z Cylinder Down" },
            { "7", "DMC Supply Y Cylinder FWD" },
            { "8", "DMC Drain Y Cylinder FWD" }
        };

        public static string[,] PLC_INTERLOCK_ShutterClose_Interlock_DMC =
        {
            { "0", "Fork Detection" },
            { "1", "Tray Detection Alarm (Inc. Tray Error Detection)" },
            { "2", "Safety Door Open" },
            { "3", "Emergency Alarm" },
            { "4", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "5", "Align FWD" },
            { "6", "Tray X-Axis (Drive) Busy" },
            { "7", "Tray X-Axis Home" },
            { "8", "DMC Supply Z Cylinder Down" },
            { "9", "DMC Supply Y Cylinder FWD" },
            { "10", "DMC Drain Y Cylinder FWD" }
        };

        public static string[,] PLC_INTERLOCK_MainVaccumOpen_Interlock_DMC =
        {
            { "0", "Fork Detection" },
            { "1", "Tray Detection Alarm (Inc. Tray Error Detection)" },
            { "2", "Safety Door Open" },
            { "3", "Emergency Alarm" },
            { "4", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "5", "Align FWD" },
            { "6", "Tray X-Axis (Drive) Busy" },
            { "7", "Leak Check Nozzle BWD" }
        };

        public static string[,] PLC_INTERLOCK_MainVaccumClose_Interlock_DMC =
        {
            // PLC_AddressMap_20240829 기준 공란
        };

        public static string[,] PLC_INTERLOCK_SafetyDoor_Interlock_DMC =
        {
            { "0", "Tray X-Axis (Drive) is activated (STO Deactive)" },
            { "1", "Remote / Production mode / Manual mode" },
        };

        public static string[,] PLC_INTERLOCK_DriverFwd_Interlock_DMC =
        {
            { "0", "Tray X-Axis Motor (Drive) Upper Limit" },
            { "1", "Align BWD" },
            { "2", "Shutter Door Open" },
            { "3", "Safety Door Open" },
            { "4", "Emergency Alarm" },
            { "5", "Smoke Alarm" },
            { "6", "Tray X-Axis Motor (Drive) STO Deactive" },
            { "7", "Leak Check Nozzle FWD" },
            { "8", "DMC Supply Z Cylinder Down" },
            { "9", "DMC Supply Y Cylinder FWD" },
            { "10", "DMC Drain Y Cylinder FWD" }
        };

        public static string[,] PLC_INTERLOCK_DriverBwd_Interlock_DMC =
        {
            { "0", "Tray X-Axis Motor (Drive) Upper Limit" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Tray X-Axis Motor (Drive) STO Deactive" },
            { "4", "Nozzle Vacuum Pressure" },
            { "5", "Leak Check Nozzle FWD" },
            { "6", "DMC Supply Z Cylinder Down" },
            { "7", "DMC Supply Y Cylinder FWD" },
            { "8", "DMC Drain Y Cylinder FWD" }
        };

        public static string[,] PLC_INTERLOCK_ZPipeFwd_Interlock_DMC =
        {
            { "0", "Shutter Door Open" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "4", "Align BWD" },
            { "5", "Tray X-Axis Home" },
            { "6", "DMC Supply Y Cylinder FWD" },
            { "7", "DMC Drain Y Cylinder FWD" }
        };

        public static string[,] PLC_INTERLOCK_ZPipeBwd_Interlock_DMC =
        {
            { "0", "Shutter Door Open" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "4", "Align BWD" },
            { "5", "Tray X-Axis Home" },
            { "6", "DMC Supply Y Cylinder FWD" },
            { "7", "DMC Drain Y Cylinder FWD" }
        };

        public static string[,] PLC_INTERLOCK_SupplyFWD_Interlock_DMC =
        {
            { "0", "Shutter Door Open" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "4", "Align BWD" },
            { "5", "Tray X-Axis Home" },
            { "6", "DMC Supply Z Cylinder BWD" },
            { "7", "DMC Drain Y Cylinder FWD" },
            { "8", "Supply Valve Open" },
            { "9", "Drain Valve Open" }

        };

        public static string[,] PLC_INTERLOCK_SupplyBWD_Interlock_DMC =
        {
            { "0", "Shutter Door Open" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "4", "Align BWD" },
            { "5", "Tray X-Axis Home" },
            { "6", "DMC Supply Z Cylinder BWD" },
            { "7", "DMC Drain Y Cylinder FWD" },
            { "8", "Supply Valve Open" },
            { "9", "Drain Valve Open" }

        };

        public static string[,] PLC_INTERLOCK_DrainYFwd_Interlock_DMC =
        {
            { "0", "Shutter Door Open" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "4", "Align BWD" },
            { "5", "Tray X-Axis Home" },
            { "6", "DMC Supply Z Cylinder FWD" },
            { "7", "DMC Supply Y Cylinder FWD" },
            { "8", "Supply Valve Open" },
            { "9", "Drain Valve Open" }

        };

        public static string[,] PLC_INTERLOCK_DrainYBwd_Interlock_DMC =
        {
            { "0", "Shutter Door Open" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "4", "Align BWD" },
            { "5", "Tray X-Axis Home" },
            { "6", "DMC Supply Z Cylinder FWD" },
            { "7", "DMC Supply Y Cylinder FWD" },
            { "8", "Supply Valve Open" },
            { "9", "Drain Valve Open" }
        };

        public static string[,] PLC_INTERLOCK_TrayAutoCouplerN2ValveOpen_Interlock_DMC =
        {
            { "0", "Shutter Door Open" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "4", "Tray X-Axis Home" },
            { "5", "Align BWD" },
            { "6", "Supply Axis Cylinder FWD" },
            { "7", "Drain Y Axis Cylinder BWD" },
            { "8", "Supply Valve Open" },
            { "9", "Drain Vent Valve Open" },
            { "10", "Drain N2 Valve Open" },
            { "11", "Drain Out Valve Open" }
        };

        public static string[,] PLC_INTERLOCK_TrayAutoCouplerN2ValveClose_Interlock_DMC =
        {
            // PLC_AddressMap_20240829 기준 공란
        };

        public static string[,] PLC_INTERLOCK_SupplyMainValveOpen_Interlock_DMC =
        {
            { "0", "Shutter Door Open" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "4", "Tray X-Axis Home" },
            { "5", "DMC Supply Z Cylinder FWD" },
            { "6", "DMC Supply Y Cylinder FWD" },
            { "7", "Supply N2 Valve Open" },
            { "8", "Supply Tray Cyl Open" },
            { "9", "Drain Valve Open" }
        };

        public static string[,] PLC_INTERLOCK_SupplyMainValveClose_Interlock_DMC =
        {
            // PLC_AddressMap_20240829 기준 공란
        };

        public static string[,] PLC_INTERLOCK_SupplyVentValveOpen_Interlock_DMC =
        {
            { "0", "Shutter Door Open" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "4", "Align BWD" },
            { "5", "Tray X-Axis Home" },
            { "6", "DMC Supply Z Cylinder FWD" },
            { "7", "DMC Supply Y Cylinder FWD" },
            { "8", "Supply Main Valve Open" },
            { "9", "Supply Tray Cylinder Open" },
            { "10", "Drain Valve Open" }
        };

        public static string[,] PLC_INTERLOCK_SupplyVentValveClose_Interlock_DMC =
        {
            // PLC_AddressMap_20240829 기준 공란
        };

        public static string[,] PLC_INTERLOCK_SupplyN2ValveOpen_Interlock_DMC =
        {
            { "0", "Shutter Door Open" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "4", "Tray X-Axis Home" },
            { "5", "Supply Main Valve Open" },
            { "6", "Supply Vent Valve Open" },
            { "7", "Drain Valve Open" }
        };

        public static string[,] PLC_INTERLOCK_SupplyN2ValveClose_Interlock_DMC =
        {
            // PLC_AddressMap_20240829 기준 공란
        };

        public static string[,] PLC_INTERLOCK_SupplyTrayValveOpen_Interlock_DMC =
        {
            { "0", "Shutter Door Open" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "4", "Tray X-Axis Home" },
            { "5", "Align BWD" },
            { "6", "Supply Axis Cylinder BWD" },
            { "7", "Drain Y Axis Cylinder FWD" },
            { "8", "Supply Main Valve Open" },
            { "9", "Supply Vent Valve Open" },
            { "10", "Supply N2 Valve Close" },
            { "11", "Drain Valve Open" }
        };

        public static string[,] PLC_INTERLOCK_SupplyTrayValveClose_Interlock_DMC =
        {
            // PLC_AddressMap_20240829 기준 공란
        };

        public static string[,] PLC_INTERLOCK_DrainVentValveOpen_Interlock_DMC =
        {
            { "0", "Shutter Door Open" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "4", "Tray X-Axis Home" },
            { "5", "Align BWD" },
            { "6", "Supply Axis Cylinder FWD" },
            { "7", "Drain Y Axis Cylinder BWD" },
            { "8", "Supply Valve Open" },
            { "9", "Tray Auto Coupler N2 Valve Close" },
            { "10", "Drain N2 Valve Open" },
            { "11", "Drain Tray Cylinder Open" }
        };

        public static string[,] PLC_INTERLOCK_DrainVentValveClose_Interlock_DMC =
        {
            // PLC_AddressMap_20240829 기준 공란
        };

        public static string[,] PLC_INTERLOCK_DrainN2ValveOpen_Interlock_DMC =
        {
            { "0", "Shutter Door Open" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "4", "Tray X-Axis Home" },
            { "5", "Align BWD" },
            { "6", "Supply Axis Cylinder FWD" },
            { "7", "Drain Y Axis Cylinder FWD" },
            { "8", "Supply Valve Open" },
            { "9", "Drain Vent Valve Close" },
            { "10", "Drain Out Cylinder Open" }
        };

        public static string[,] PLC_INTERLOCK_DrainN2ValveClose_Interlock_DMC =
        {
            // PLC_AddressMap_20240829 기준 공란
        };

        public static string[,] PLC_INTERLOCK_DrainOutValveOpen_Interlock_DMC =
        {
            { "0", "Shutter Door Open" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "4", "Tray X-Axis Home" },
            { "5", "Align BWD" },
            { "6", "Supply Axis Cylinder FWD" },
            { "7", "Drain Y Axis Cylinder FWD" },
            { "8", "Supply Valve Open" },
            { "9", "Tray Auto Coupler N2 Valve Open" },
            { "10", "Drain Vent Valve Open" },
            { "11", "Drain N2 Valve Close" }
        };

        public static string[,] PLC_INTERLOCK_DrainOutValveClose_Interlock_DMC =
        {
            // PLC_AddressMap_20240829 기준 공란
        };

        #endregion

        #region MANUAL_PORT Interlcok

        public static string[,] PLC_INTERLOCK_AlignSideFWD_Manu =
        {
            { "0", "Fork Detection" },
            { "1", "Tray Detection Alarm (Inc. Tray Error Detection)" },
            { "2", "Shutter Door Open" },
            { "3", "Safety Door Open" },
            { "4", "Emergency Alarm" },
            { "5", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" }
        };

        public static string[,] PLC_INTERLOCK_AlignSideBWD_Manu =
        {
            { "0", "Shutter Door Open" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" }
        };

        public static string[,] PLC_INTERLOCK_AlignFrontFWD_Manu =
        {
            { "0", "Fork Detection" },
            { "1", "Tray Detection Alarm (Inc. Tray Error Detection)" },
            { "2", "Shutter Door Open" },
            { "3", "Safety Door Open" },
            { "4", "Emergency Alarm" },
            { "5", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" }
        };

        public static string[,] PLC_INTERLOCK_AlignFrontBWD_Manu =
        {
            { "0", "Shutter Door Open" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" }

        };

        public static string[,] PLC_INTERLOCK_TrayShiftFWD_Manu =
        {
            { "0", "Fork Detection" },
            { "1", "Tray Detection Alarm (Inc. Tray Error Detection)" },
            { "2", "Shutter Door Open" },
            { "3", "Safety Door Open" },
            { "4", "Emergency Alarm" },
            { "5", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" }

        };

        public static string[,] PLC_INTERLOCK_TrayShiftBWD_Manu =
        {
            { "0", "Shutter Door Open" },
            { "1", "Safety Door Open" },
            { "2", "Emergency Alarm" },
            { "3", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" }

        };

        public static string[,] PLC_INTERLOCK_ShutterOpen_Manu =
        {
            { "0", "Safety Door Open" },
            { "1", "Emergency Alarm" },
            { "2", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "3", "Align FWD" }

        };

        public static string[,] PLC_INTERLOCK_ShutterClose_Manu =
        {
            { "0", "Fork Detection" },
            { "1", "Tray Detection Alarm (Inc. Tray Error Detection)" },
            { "2", "Safety Door Open" },
            { "3", "Emergency Alarm" },
            { "4", "Pneumatic Distribution System Flow Safety Control Valve Close (Residual Pressure Exhaust)" },
            { "5", "Align FWD" }

        };

        public static string[,] PLC_INTERLOCK_SafetyDoor_Manu =
        {
            { "0", "Remote / Production mode / Manual mode" }
        };


        #endregion


        public enum ALARM_STATE
        {
            NONE = 0,
            OCCUR,
            REMOVE,
            REFRESH
        }



        public enum STARTING_STATE
        {
            NONE = 0,
            HV_ON,
            HV_OFF,
            LEAK_CHECK,
            WIRE_CHECK,
            FAN_ON,
            ALARM_CHECK,
            HV_ON_CHECK,
            RUN_CHECK
        }


        public enum MES_REQUEST_INDEX
        {
            HOLDER_AUTHORIZATION = 0,
            RECIPE_INFORMATION,
            TRACEABILITY,
            HOLDER_AND_RECIPE,
            INFEED,
            OUTFEED
        };

        public enum MES_MSG_INDEX
        {
            TYPE = 0,
            BOXINDEX,
            ERRORINFO
        };

        public enum STRESS_TEST_END_TYPE
        {
            COUNT = 0,
            TIME
        };

        public enum STRESS_TEST_STATE
        {
            STOP = 0,
            START,
            PAUSE_TO_START,
            PAUSE,
        };

        public enum EXECUTE_STATE
        {
            NONE = 0,
            LOAD_TRAY_REQ,
            SHUTTER_CLOSE_AND_CHECK_TRAY,
            HOLDER_AUTHORIZATION,
            RECIPE_RECIEVE_AND_VERIFICATION,
            SBC_SETTING_AND_TRAY_UP,
            CELL_CONNECT_CHECK,
            SBC_PRE_CHECK,
            TEMP_CONTROL_OPERATION,
            CHARGE_DISCHARGE_START,
            HOLDING_CHECK,
            CHARGE_DISCHARGE_COMPLETE,
            TRACEABILITY_REPORT,
            UNLOAD_TRAY_REQ,
            FACILITY_INIT = 14,
            SUSPENDING_CHECK,
            STOPPING_CHECK
        };

        public enum PRODUCT_COMMAND
        {
            NONE = 0,
            START,
            RESET,
            COMPLETE,
            ABORT,
            STOP,
            HOLD,
            UNHOLD,
        }; 
        
        public enum ALIGN_STATE
        {
            BWD = 0,
            FWD,
            MOVE,
            ERROR
        };

    }
}