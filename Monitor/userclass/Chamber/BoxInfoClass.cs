using Monitor.MES_Modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Monitor.MES_Modules.TraceabilityRequest;

namespace Monitor.userclass.Chamber
{
    public class BoxInfoClass
    {
        public RecipeInfoClass recipe = new RecipeInfoClass();
        public MNTPayload mnt;
        public bool[] oldErrCheck = new bool[GlobalClass.MAX_CHANNEL];
        public WireCheck wire;
        //public Queue<TraceabilityRequest> traceabilityQueue = new Queue<TraceabilityRequest>();
        public DateTime pre_cal_time { get; set; }
        public DateTime next_cal_time { get; set; }
        public CALRet[] cal_before_ret = new CALRet[GlobalClass.MAX_CHANNEL];
        public CALRet[] cal_after_ret = new CALRet[GlobalClass.MAX_CHANNEL];
        public CALResultHead cal_head = new CALResultHead();
        public DateTime end_cal_time { get; set; }
        public int response_time = 100;//ms
        public FAN_CONTROL fan_info = new FAN_CONTROL();
        public WATERCOOLING_CONTROL wc_info = new WATERCOOLING_CONTROL();
        // public CellId cell = new CellId(); // 25.06.19 ChamberClass에 이미 있어서, calibrationControl처럼 base.cell_id로 접근하면 더 쉬울 것 같아서 일단 주석처리

        public BoxInfoClass()
        {

            pre_cal_time = new DateTime();
            next_cal_time = new DateTime();
            end_cal_time = new DateTime();
            wire = new WireCheck();
            wire.ch = new WireCH[GlobalClass.MAX_CHANNEL];
            for (int i = 0; i < wire.ch.Length; i++)
            {
                wire.ch[i] = new WireCH();
            }

            mnt.ch_ver = new byte[GlobalClass.MAX_CHANNEL_BOARD];
            Array.Clear(mnt.ch_ver, 0, mnt.ch_ver.Length);
            mnt.smc_value = new float[GlobalClass.MAX_SMC];
            mnt.fan_step = new byte[GlobalClass.MAX_FAN_CNT];
            mnt.fan_fault = new byte[GlobalClass.MAX_FAN_CNT];
            mnt.hv_status = new HVStatus[GlobalClass.MAX_HV_CNT];
            mnt.hv_cal = new HVCal[GlobalClass.MAX_HV_CNT];
            mnt.system_temperature = new float[GlobalClass.MAX_AMBIENT_TEMP];
            mnt.batttemperature = new float[GlobalClass.MAX_CHANNEL];
            mnt.ch = new ChannelData[GlobalClass.MAX_CHANNEL];
            fan_info.ControlList = new string[GlobalClass.MAX_FAN_CONTROL_LIST];
            // 24.09.09 AControlList 이니셜 추가 - yth
            fan_info.AControlList = new string[GlobalClass.MAX_FAN_CONTROL_LIST];
            fan_info.BatteryGroupData1 = new FAN_GROUP_DATA();
            fan_info.BatteryGroupData2 = new FAN_GROUP_DATA();
            fan_info.BatteryGroupData3 = new FAN_GROUP_DATA();
            fan_info.AmbientGroupData1 = new FAN_GROUP_DATA();
            fan_info.AmbientGroupData2 = new FAN_GROUP_DATA();

            wc_info.ControlList = new string[GlobalClass.MAX_WATERCOOLING_CONTROL_LIST];

            for (int ch = 0; ch < GlobalClass.MAX_CHANNEL; ch++)
            {
                oldErrCheck[ch] = new bool();
                oldErrCheck[ch] = false;

                cal_before_ret[ch] = new CALRet();
                cal_before_ret[ch].success = 1;
                cal_before_ret[ch].current_charge = new CALCheck[GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT];
                cal_before_ret[ch].current_discharge = new CALCheck[GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT];

                {
                    cal_before_ret[ch].volt = new CALCheck();
                    cal_before_ret[ch].volt.ad = new UInt32[GlobalClass.MAX_CAL_VOLT_CALI_POINT];
                    cal_before_ret[ch].volt.da = new UInt32[GlobalClass.MAX_CAL_VOLT_CALI_POINT];
                    cal_before_ret[ch].volt.set = new UInt32[GlobalClass.MAX_CAL_VOLT_CALI_POINT];
                    for (int i = 0; i < GlobalClass.MAX_CAL_VOLT_CALI_POINT; i++)
                    {
                        cal_before_ret[ch].volt.ad[i] = 0;
                        cal_before_ret[ch].volt.da[i] = 0;
                        cal_before_ret[ch].volt.set[i] = 0;
                    }
                }

                for (int j = 0; j < GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT; j++)
                {
                    cal_before_ret[ch].current_charge[j] = new CALCheck();
                    cal_before_ret[ch].current_discharge[j] = new CALCheck();

                    cal_before_ret[ch].current_charge[j].ad = new UInt32[GlobalClass.MAX_CAL_VOLT_CALI_POINT];
                    cal_before_ret[ch].current_charge[j].da = new UInt32[GlobalClass.MAX_CAL_VOLT_CALI_POINT];
                    cal_before_ret[ch].current_charge[j].set = new UInt32[GlobalClass.MAX_CAL_VOLT_CALI_POINT];
                    cal_before_ret[ch].current_discharge[j].ad = new UInt32[GlobalClass.MAX_CAL_VOLT_CALI_POINT];
                    cal_before_ret[ch].current_discharge[j].da = new UInt32[GlobalClass.MAX_CAL_VOLT_CALI_POINT];
                    cal_before_ret[ch].current_discharge[j].set = new UInt32[GlobalClass.MAX_CAL_VOLT_CALI_POINT];
                    for (int i = 0; i < GlobalClass.MAX_CAL_VOLT_CALI_POINT; i++)
                    {
                        cal_before_ret[ch].current_charge[j].ad[i] = 0;
                        cal_before_ret[ch].current_charge[j].da[i] = 0;
                        cal_before_ret[ch].current_charge[j].set[i] = 0;
                        cal_before_ret[ch].current_discharge[j].ad[i] = 0;
                        cal_before_ret[ch].current_discharge[j].da[i] = 0;
                        cal_before_ret[ch].current_discharge[j].set[i] = 0;

                    }
                }

                cal_after_ret[ch] = new CALRet();
                cal_after_ret[ch].success = 0;
                cal_after_ret[ch].current_charge = new CALCheck[GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT];
                cal_after_ret[ch].current_discharge = new CALCheck[GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT];

                {
                    cal_after_ret[ch].volt = new CALCheck();
                    cal_after_ret[ch].volt.ad = new UInt32[GlobalClass.MAX_CAL_VOLT_CALI_POINT];
                    cal_after_ret[ch].volt.da = new UInt32[GlobalClass.MAX_CAL_VOLT_CALI_POINT];
                    cal_after_ret[ch].volt.set = new UInt32[GlobalClass.MAX_CAL_VOLT_CALI_POINT];
                    for (int i = 0; i < GlobalClass.MAX_CAL_VOLT_CALI_POINT; i++)
                    {
                        cal_after_ret[ch].volt.ad[i] = 0;
                        cal_after_ret[ch].volt.da[i] = 0;
                        cal_after_ret[ch].volt.set[i] = 0;
                    }
                }

                for (int j = 0; j < GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT; j++)
                {
                    cal_after_ret[ch].current_charge[j] = new CALCheck();
                    cal_after_ret[ch].current_discharge[j] = new CALCheck();

                    cal_after_ret[ch].current_charge[j].ad = new UInt32[GlobalClass.MAX_CAL_VOLT_CALI_POINT];
                    cal_after_ret[ch].current_charge[j].da = new UInt32[GlobalClass.MAX_CAL_VOLT_CALI_POINT];
                    cal_after_ret[ch].current_charge[j].set = new UInt32[GlobalClass.MAX_CAL_VOLT_CALI_POINT];
                    cal_after_ret[ch].current_discharge[j].ad = new UInt32[GlobalClass.MAX_CAL_VOLT_CALI_POINT];
                    cal_after_ret[ch].current_discharge[j].da = new UInt32[GlobalClass.MAX_CAL_VOLT_CALI_POINT];
                    cal_after_ret[ch].current_discharge[j].set = new UInt32[GlobalClass.MAX_CAL_VOLT_CALI_POINT];
                    for (int i = 0; i < GlobalClass.MAX_CAL_VOLT_CALI_POINT; i++)
                    {
                        cal_after_ret[ch].current_charge[j].ad[i] = 0;
                        cal_after_ret[ch].current_charge[j].da[i] = 0;
                        cal_after_ret[ch].current_charge[j].set[i] = 0;
                        cal_after_ret[ch].current_discharge[j].ad[i] = 0;
                        cal_after_ret[ch].current_discharge[j].da[i] = 0;
                        cal_after_ret[ch].current_discharge[j].set[i] = 0;

                    }
                }
            }
        }

    }
}
